using UnityEngine;
using TMPro;

public class UI_ShiftNotifications : MonoBehaviour
{
    [Header("Notification")]
    [SerializeField] private TMP_Text notificationText;
    [SerializeField] private float goalReachedDuration = 2.5f;
    [SerializeField] private float emergencyBoxDuration = 5f;

    private float notificationTimer;

    private void Awake()
    {
        HideNotification();
    }

    private void OnEnable()
    {
        MGR_Shift.OnTargetReached += HandleTargetReached;
        MGR_Shift.OnEmergencyBox += HandleEmergencyBox;
        MGR_Shift.OnShiftBriefing += HandleShiftBriefing;
        MGR_Shift.OnShiftEnded += HandleShiftEnded;
    }

    private void OnDisable()
    {
        MGR_Shift.OnTargetReached -= HandleTargetReached;
        MGR_Shift.OnEmergencyBox -= HandleEmergencyBox;
        MGR_Shift.OnShiftBriefing -= HandleShiftBriefing;
        MGR_Shift.OnShiftEnded -= HandleShiftEnded;
        HideNotification();
    }

    private void Update()
    {
        if (notificationText == null || !notificationText.gameObject.activeSelf)
            return;

        notificationTimer -= Time.unscaledDeltaTime;

        if (notificationTimer <= 0f)
            HideNotification();
    }

    private void HandleTargetReached(MGR_Shift shift)
    {
        ShowNotification("Goal reached!", goalReachedDuration);
    }

    private void HandleEmergencyBox()
    {
        ShowNotification(
            "Out of cash and stock: a free box is at the dock",
            emergencyBoxDuration
        );
    }

    private void HandleShiftBriefing(MGR_Shift shift)
    {
        HideNotification();
    }

    private void HandleShiftEnded(MGR_Shift.ShiftResult result)
    {
        HideNotification();
    }

    private void ShowNotification(string message, float duration)
    {
        if (notificationText == null)
            return;

        notificationText.text = message;
        notificationTimer = duration;
        notificationText.gameObject.SetActive(true);
    }

    private void HideNotification()
    {
        notificationTimer = 0f;

        if (notificationText != null)
            notificationText.gameObject.SetActive(false);
    }
}