using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CTRL_Interactable : MonoBehaviour
{
    public enum ActionType
    {
        PickUp,
        Place,
        Use
    }

    [SerializeField] private ActionType _actionType;

    public ActionType Action => _actionType;

    private sealed class RendererHighlightState
    {
        public Renderer Renderer;
        public MaterialPropertyBlock[] OriginalPropertyBlocks;
        public MaterialPropertyBlock[] WorkingPropertyBlocks;
        public int[] ColourPropertyIds;
        public Color[] OriginalColours;
    }

    private static readonly int BaseColourId = Shader.PropertyToID("_BaseColor");
    private static readonly int LegacyColourId = Shader.PropertyToID("_Color");
    [SerializeField, Range(0f, 1f)] private float _highlightTintStrength = 0.3f;
    [Header("Pick Pop")]
    [SerializeField, Min(0f)] private float _pickPopDuration = 0.15f;
    [SerializeField, Min(1f)] private float _pickPopScale = 1.15f;
    private static readonly string[] BoxIndicatorNames = { "QuadTop", "QuadFront" };

    private readonly List<RendererHighlightState> _rendererStates =
        new List<RendererHighlightState>();
    private bool _isHighlighted;
    private Vector3 _baseScale = Vector3.one;
    private float _pickPopTimer = -1f;
    private bool _wasHeldByPlayer;

    private void Awake()
    {
        _baseScale = transform.localScale;
        bool isProductBox = GetComponent<CTRL_BoxContents>() != null;
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

        foreach (Renderer targetRenderer in renderers)
        {
            if (targetRenderer == null ||
                targetRenderer.GetComponent<TMP_Text>() != null ||
                (isProductBox && IsBoxIndicator(targetRenderer)))
            {
                continue;
            }

            Material[] sharedMaterials = targetRenderer.sharedMaterials;
            RendererHighlightState state = new RendererHighlightState
            {
                Renderer = targetRenderer,
                OriginalPropertyBlocks = new MaterialPropertyBlock[sharedMaterials.Length],
                WorkingPropertyBlocks = new MaterialPropertyBlock[sharedMaterials.Length],
                ColourPropertyIds = new int[sharedMaterials.Length],
                OriginalColours = new Color[sharedMaterials.Length]
            };

            bool hasTintableMaterial = false;
            for (int materialIndex = 0; materialIndex < sharedMaterials.Length; materialIndex++)
            {
                MaterialPropertyBlock originalBlock = new MaterialPropertyBlock();
                targetRenderer.GetPropertyBlock(originalBlock, materialIndex);
                state.OriginalPropertyBlocks[materialIndex] = originalBlock;
                state.WorkingPropertyBlocks[materialIndex] = new MaterialPropertyBlock();

                Material sharedMaterial = sharedMaterials[materialIndex];
                if (sharedMaterial == null)
                {
                    continue;
                }

                int colourPropertyId = GetColourPropertyId(sharedMaterial);
                if (colourPropertyId == 0)
                {
                    continue;
                }

                state.ColourPropertyIds[materialIndex] = colourPropertyId;
                state.OriginalColours[materialIndex] = originalBlock.HasColor(colourPropertyId)
                    ? originalBlock.GetColor(colourPropertyId)
                    : sharedMaterial.GetColor(colourPropertyId);
                hasTintableMaterial = true;
            }

            if (hasTintableMaterial)
            {
                _rendererStates.Add(state);
            }
        }
    }

    public void SetHighlighted(bool highlighted, Material highlightMaterial)
    {
        if (highlightMaterial == null || _isHighlighted == highlighted)
        {
            return;
        }

        _isHighlighted = highlighted;

        Color highlightColour = highlightMaterial.HasProperty(BaseColourId)
            ? highlightMaterial.GetColor(BaseColourId)
            : highlightMaterial.color;

        foreach (RendererHighlightState state in _rendererStates)
        {
            if (state.Renderer == null)
            {
                continue;
            }

            for (int materialIndex = 0;
                 materialIndex < state.ColourPropertyIds.Length;
                 materialIndex++)
            {
                if (state.ColourPropertyIds[materialIndex] == 0)
                {
                    continue;
                }

                if (!highlighted)
                {
                    state.Renderer.SetPropertyBlock(
                        state.OriginalPropertyBlocks[materialIndex],
                        materialIndex);
                    continue;
                }

                MaterialPropertyBlock propertyBlock = state.WorkingPropertyBlocks[materialIndex];
                state.Renderer.GetPropertyBlock(propertyBlock, materialIndex);
                Color tintedColour = Color.Lerp(
                    state.OriginalColours[materialIndex],
                    highlightColour,
                    _highlightTintStrength);
                propertyBlock.SetColor(
                    state.ColourPropertyIds[materialIndex],
                    tintedColour);
                state.Renderer.SetPropertyBlock(propertyBlock, materialIndex);
            }
        }
    }

    private static int GetColourPropertyId(Material material)
    {
        if (material.HasProperty(BaseColourId))
        {
            return BaseColourId;
        }

        if (material.HasProperty(LegacyColourId))
        {
            return LegacyColourId;
        }

        return 0;
    }

    private bool IsBoxIndicator(Renderer targetRenderer)
    {
        if (targetRenderer.transform.parent != transform)
        {
            return false;
        }

        foreach (string indicatorName in BoxIndicatorNames)
        {
            if (targetRenderer.gameObject.name == indicatorName)
            {
                return true;
            }
        }

        return false;
    }

    private void OnTransformParentChanged()
    {
        bool isHeldByPlayer =
            _actionType == ActionType.PickUp &&
            gameObject.activeInHierarchy &&
            transform.parent != null &&
            GetComponentInParent<CTRL_InteractionRaycast>() != null;

        if (isHeldByPlayer && !_wasHeldByPlayer)
        {
            PlayPickPop();
        }
        else if (!isHeldByPlayer && _wasHeldByPlayer)
        {
            StopPickPop();
        }

        _wasHeldByPlayer = isHeldByPlayer;
    }

    private void OnDisable()
    {
        _wasHeldByPlayer = false;
        StopPickPop();
    }

    private void Update()
    {
        if (_pickPopTimer < 0f)
        {
            return;
        }

        if (_pickPopDuration <= 0f)
        {
            StopPickPop();
            return;
        }

        _pickPopTimer += Time.deltaTime;
        float t = Mathf.Clamp01(_pickPopTimer / _pickPopDuration);
        transform.localScale = _baseScale * EvaluatePopScale(t, _pickPopScale);

        if (t >= 1f)
        {
            StopPickPop();
        }
    }

    public void PlayPickPop()
    {
        if (_pickPopDuration <= 0f)
        {
            StopPickPop();
            return;
        }

        _pickPopTimer = 0f;
        transform.localScale = _baseScale;
    }

    private void StopPickPop()
    {
        if (_pickPopTimer >= 0f)
        {
            transform.localScale = _baseScale;
        }

        _pickPopTimer = -1f;
    }

    private static float EvaluatePopScale(float t, float peakScale)
    {
        const float peakTime = 0.35f;
        if (t < peakTime)
        {
            float up = t / peakTime;
            float easedUp = 1f - (1f - up) * (1f - up);
            return Mathf.LerpUnclamped(1f, peakScale, easedUp);
        }

        float down = (t - peakTime) / (1f - peakTime);
        float easedDown = down * down * (3f - 2f * down);
        return Mathf.LerpUnclamped(peakScale, 1f, easedDown);
    }
}
