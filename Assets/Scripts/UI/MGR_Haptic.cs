using UnityEngine;
using UnityEngine.SceneManagement;

public class MGR_Haptic : MonoBehaviour
{
    private static MGR_Haptic instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;

        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Main_level" || instance != null)
            return;

        GameObject managerObject = new GameObject("MGR_Haptic");
        SceneManager.MoveGameObjectToScene(managerObject, scene);
        managerObject.AddComponent<MGR_Haptic>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    private void OnEnable()
    {
        MGR_Shift.OnTargetReached += HandleTargetReached;
    }

    private void OnDisable()
    {
        MGR_Shift.OnTargetReached -= HandleTargetReached;
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    private void HandleTargetReached(MGR_Shift shift)
    {
        if (!GameSettings.Vibration)
            return;

#if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
#endif
    }
}