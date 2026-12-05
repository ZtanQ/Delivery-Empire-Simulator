using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DeliveryEmpire.UI
{
    /// <summary>
    /// Manages non-blocking in-game feedback: Level-Up banner, Rating change animations,
    /// and Order success/failure toasts. Compliant with Core Design Pillar §4.4 & GDD §28/§30.
    /// Authored for Will (1007-UI) and Himanshu (Gameplay Developer).
    /// </summary>
    public class FeedbackUIController : MonoBehaviour
    {
        [Header("Level Up Banner Components")]
        [SerializeField] private GameObject levelUpBanner;
        [SerializeField] private CanvasGroup levelUpCanvasGroup;
        [SerializeField] private TextMeshProUGUI levelNumberText;
        [SerializeField] private TextMeshProUGUI warehouseTierText;
        [SerializeField] private TextMeshProUGUI stageTitleText;
        [SerializeField] private TextMeshProUGUI stageDescriptionText;
        [SerializeField] private TextMeshProUGUI courierTitleText;
        [SerializeField] private TextMeshProUGUI courierDescriptionText;
        [SerializeField] private ParticleSystem confettiParticles;

        [Header("Rating HUD Widget")]
        [SerializeField] private Image ratingStarImage;
        [SerializeField] private TextMeshProUGUI ratingValueText;
        [SerializeField] private TextMeshProUGUI ratingStatusText;
        [SerializeField] private GameObject ratingBoostPill;
        [SerializeField] private GameObject ratingDangerPill;
        [SerializeField] private Sprite[] ratingUpSprites;   // 6 frames
        [SerializeField] private Sprite[] ratingDownSprites; // 6 frames

        [Header("Order Feedback Toasts")]
        [SerializeField] private GameObject successToast;
        [SerializeField] private CanvasGroup successToastCanvasGroup;
        [SerializeField] private TextMeshProUGUI successCashText;
        [SerializeField] private TextMeshProUGUI successRatingText;
        [SerializeField] private TextMeshProUGUI successSpeedTipText;

        [SerializeField] private GameObject failedToast;
        [SerializeField] private CanvasGroup failedToastCanvasGroup;
        [SerializeField] private TextMeshProUGUI failedPenaltyText;
        [SerializeField] private TextMeshProUGUI failedRatingText;
        [SerializeField] private TextMeshProUGUI returnValueText;

        private Coroutine activeToastCoroutine;
        private Coroutine activeRatingAnimCoroutine;

        private void Awake()
        {
            if (levelUpBanner != null) levelUpBanner.SetActive(false);
            if (successToast != null) successToast.SetActive(false);
            if (failedToast != null) failedToast.SetActive(false);
        }

        
        private void OnEnable()
        {
            MGR_Order.OnOrderExpired += HandleOrderExpired;
            MGR_Game.OnRatingDeltaChanged += HandleRatingDeltaChanged;
            MGR_Game.OnOrderFeedbackReady += HandleOrderFeedbackReady;
            MGR_Game.OnLevelUp += HandleLevelUp;

            if (MGR_Game.Instance != null)
            {
                float currentRating = MGR_Game.Instance.CurrentRating;

                if (ratingValueText != null)
                    ratingValueText.text = currentRating.ToString("F1");

                bool isDanger = currentRating < 2.5f;

                if (ratingDangerPill != null)
                    ratingDangerPill.SetActive(isDanger);

                if (ratingBoostPill != null)
                    ratingBoostPill.SetActive(false);

                if (ratingStatusText != null)
                {
                    ratingStatusText.text = isDanger
                        ? "CAUTION: LOW RATING"
                        : "STORE RATING";

                    ratingStatusText.color = isDanger
                        ? new Color32(254, 202, 202, 255)
                        : new Color32(148, 163, 184, 255);
                }
            }
        }


        private void OnDisable()
        {
            MGR_Order.OnOrderExpired -= HandleOrderExpired;
            MGR_Game.OnRatingDeltaChanged -= HandleRatingDeltaChanged;
            MGR_Game.OnOrderFeedbackReady -= HandleOrderFeedbackReady;
            MGR_Game.OnLevelUp -= HandleLevelUp;
        }

        private void HandleLevelUp(int newLevel)
        {
            string warehouseTier = $"WAREHOUSE TIER {newLevel}";

            string stageTitle = "STAGE PROGRESSION";
            string stageDescription = "Keep growing your warehouse";

            string courierTitle = "COURIER PROGRESSION";
            string courierDescription = "Keep improving your delivery network";

            TriggerLevelUp(
                newLevel,
                warehouseTier,
                stageTitle,
                stageDescription,
                courierTitle,
                courierDescription
            );
        }

        private void HandleRatingDeltaChanged(float currentRating, float delta)
        {
            TriggerRatingChange(currentRating, delta);
        }

        private void HandleOrderFeedbackReady(
            OrderData order,
            int cashEarned,
            float ratingDelta)
        {
            if (order == null)
            {
                return;
            }

            TriggerOrderSuccess(cashEarned, ratingDelta);
        }

       private void HandleOrderExpired(OrderData order)
        {
            if (order == null) return;
            TriggerOrderFailed(0, 0.15f, order.OrderID);
        }

        /// <summary>
        /// Triggers the Level-Up celebration banner and milestone perks.
        /// </summary>
        public void TriggerLevelUp(int newLevel, string warehouseTier, string stageTitle,
            string stageDescription, string courierTitle, string courierDescription)
        {
            StartCoroutine(LevelUpRoutine(
                newLevel,
                warehouseTier,
                stageTitle,
                stageDescription,
                courierTitle,
                courierDescription
            ));
        }

        
        private IEnumerator LevelUpRoutine(
            int newLevel,
            string warehouseTier,
            string stageTitle,
            string stageDescription,
            string courierTitle,
            string courierDescription)
        {
            if (levelNumberText != null)
                levelNumberText.text = newLevel.ToString();

            if (warehouseTierText != null)
                warehouseTierText.text = warehouseTier;

            if (stageTitleText != null)
                stageTitleText.text = stageTitle;

            if (stageDescriptionText != null)
                stageDescriptionText.text = stageDescription;

            if (courierTitleText != null)
                courierTitleText.text = courierTitle;

            if (courierDescriptionText != null)
                courierDescriptionText.text = courierDescription;

            if (levelUpBanner == null || levelUpCanvasGroup == null)
                yield break;

            levelUpBanner.SetActive(true);
            levelUpBanner.transform.localScale = Vector3.one * 0.4f;
            levelUpCanvasGroup.alpha = 0f;

            if (confettiParticles != null)
                confettiParticles.Play();

            float elapsed = 0f;

            while (elapsed < 0.35f)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / 0.35f;

                float scale = Mathf.LerpUnclamped(
                    0.4f,
                    1.15f,
                    Mathf.Sin(t * Mathf.PI * 0.5f));

                if (t >= 0.8f)
                    scale = Mathf.Lerp(1.15f, 1.0f, (t - 0.8f) / 0.2f);

                levelUpBanner.transform.localScale = Vector3.one * scale;
                levelUpCanvasGroup.alpha = Mathf.Clamp01(t * 2f);

                yield return null;
            }

            levelUpBanner.transform.localScale = Vector3.one;
            levelUpCanvasGroup.alpha = 1f;

            yield return new WaitForSecondsRealtime(2.2f);

            elapsed = 0f;

            while (elapsed < 0.45f)
            {
                elapsed += Time.unscaledDeltaTime;
                levelUpCanvasGroup.alpha = 1f - (elapsed / 0.45f);

                    yield return null;
                }

            levelUpBanner.SetActive(false);
        }


        /// <summary>
        /// Plays rating change animation on the HUD plate (+0.1 boost or -0.2 penalty).
        /// </summary>
        public void TriggerRatingChange(float currentRating, float delta)
        {
            if (activeRatingAnimCoroutine != null) StopCoroutine(activeRatingAnimCoroutine);
            activeRatingAnimCoroutine = StartCoroutine(RatingAnimRoutine(currentRating, delta));
        }

        private IEnumerator RatingAnimRoutine(float currentRating, float delta)
        {
            bool isUp = delta >= 0f;
            Sprite[] frames = isUp ? ratingUpSprites : ratingDownSprites;
            if (ratingValueText != null) ratingValueText.text = currentRating.ToString("F1");

            if (frames != null && frames.Length > 0)
            {
                float frameDelay = 0.06f; // 60ms per frame
                for (int i = 0; i < frames.Length; i++)
                {
                    if (ratingStarImage != null) ratingStarImage.sprite = frames[i];
                    yield return new WaitForSecondsRealtime(frameDelay);
                }
            }

            // GDD §28.3 Danger Zone indicator check (<2.5 stars)
            if (currentRating < 2.5f)
            {
                if (ratingDangerPill != null) ratingDangerPill.SetActive(true);
                if (ratingBoostPill != null) ratingBoostPill.SetActive(false);
                if (ratingStatusText != null)
                {
                    ratingStatusText.text = "CAUTION: LOW RATING";
                    ratingStatusText.color = new Color32(254, 202, 202, 255);
                }
            }
            else
            {
                if (ratingDangerPill != null) ratingDangerPill.SetActive(false);
                if (ratingStatusText != null)
                {
                    ratingStatusText.text = isUp ? "RATING BOOSTED!" : "STORE RATING";
                    ratingStatusText.color = isUp ? new Color32(134, 239, 172, 255) : new Color32(148, 163, 184, 255);
                }
            }
        }

        /// <summary>
        /// Displays celebratory Order Delivered toast banner.
        /// </summary>
        public void TriggerOrderSuccess(int cashEarned, float ratingDelta, int speedTip = 0)
        {
            if (activeToastCoroutine != null) StopCoroutine(activeToastCoroutine);
            activeToastCoroutine = StartCoroutine(OrderToastRoutine(true, cashEarned, ratingDelta, speedTip, 0));
        }

        /// <summary>
        /// Displays urgent Order Expired toast banner.
        /// </summary>
        public void TriggerOrderFailed(int penaltyAmount, float ratingPenalty, int orderId = 0)
        {
            if (activeToastCoroutine != null)
                StopCoroutine(activeToastCoroutine);

            activeToastCoroutine = StartCoroutine(
                OrderToastRoutine(false, penaltyAmount, ratingPenalty, 0, orderId)
            );
        }

        private IEnumerator OrderToastRoutine(bool success, int amount, float ratingDelta, int speedTip, int orderId)
        {
            GameObject toast = success ? successToast : failedToast;
            CanvasGroup cg = success ? successToastCanvasGroup : failedToastCanvasGroup;

            if (success)
            {
                if (successCashText != null)
                    successCashText.text = $"+${amount}";

                if (successRatingText != null)
                {
                    successRatingText.text = $"+{ratingDelta:F2}";
                }
                if (successSpeedTipText != null)
                {
                    successSpeedTipText.transform.parent.gameObject.SetActive(speedTip > 0);
                    successSpeedTipText.text = $"+${speedTip}";
                }
                if (failedToast != null) failedToast.SetActive(false);
            }
            else
            {
                if (returnValueText != null)
                {
                    returnValueText.text = orderId > 0
                        ? $"ORDER #{orderId}"
                        : "ORDER RETURNED";
                }
                
                if (failedPenaltyText != null)
                {
                    failedPenaltyText.text = $"-${amount}";
                }

                if (failedRatingText != null)
                {
                    failedRatingText.text = $"-{Mathf.Abs(ratingDelta):F2}";
                }

                if (successToast != null)
                {
                    successToast.SetActive(false);
                }
            }

            toast.SetActive(true);
            cg.alpha = 0f;

            // Slide in & fade
            float elapsed = 0f;
            while (elapsed < 0.25f)
            {
                elapsed += Time.unscaledDeltaTime;
                cg.alpha = Mathf.Clamp01(elapsed / 0.25f);
                yield return null;
            }

            yield return new WaitForSecondsRealtime(2.0f);

            // Slide out & fade
            elapsed = 0f;
            while (elapsed < 0.35f)
            {
                elapsed += Time.unscaledDeltaTime;
                cg.alpha = 1f - (elapsed / 0.35f);
                yield return null;
            }

            toast.SetActive(false);
        }
    }
}
