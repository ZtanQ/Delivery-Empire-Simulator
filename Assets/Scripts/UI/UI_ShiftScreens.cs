
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UI_ShiftScreens : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject panelShiftBriefing;
    [SerializeField] private GameObject panelShiftSummary;
    [SerializeField] private GameObject panelContractWon;
    [SerializeField] private GameObject panelShiftFailed;

    [Header("Screen Background")]
    [SerializeField] private GameObject backgroundDark;
    [SerializeField] private GameObject panelContainer;

    [Header("Briefing")]
    [SerializeField] private TMP_Text briefingMessage;
    [SerializeField] private TMP_Text wonMessage;
    [SerializeField] private TMP_Text failedMessage;

    [Header("Summary")]
    [SerializeField] private TMP_Text ordersDeliveredText;
    [SerializeField] private TMP_Text ordersExpiredText;
    [SerializeField] private TMP_Text cashEarnedText;
    [SerializeField] private TMP_Text finalRatingText;
    [SerializeField] private TMP_Text summaryTitle;

    [Header("Stars")]
    [SerializeField] private Image star1;
    [SerializeField] private Image star2;
    [SerializeField] private Image star3;

    [SerializeField] private Sprite starFilled;
    [SerializeField] private Sprite starEmpty;

    private void Awake()
    {
        HideAllPanels();
    }

    private void OnEnable()
    {
        MGR_Shift.OnShiftBriefing += HandleShiftBriefing;
        MGR_Shift.OnShiftEnded += HandleShiftEnded;
        MGR_Shift.OnContractWon += HandleContractWon;
        MGR_Shift.OnShiftStarted += HandleShiftStarted;
    }

    private void OnDisable()
    {
        MGR_Shift.OnShiftBriefing -= HandleShiftBriefing;
        MGR_Shift.OnShiftEnded -= HandleShiftEnded;
        MGR_Shift.OnContractWon -= HandleContractWon;
        MGR_Shift.OnShiftStarted -= HandleShiftStarted;
    }

    private void HandleShiftBriefing(MGR_Shift shift)
    {
        if (shift == null || shift.CurrentTarget == null)
            return;

        int minutes = Mathf.CeilToInt(shift.Contract.shiftSeconds / 60f);
        int amount = shift.CurrentTarget.amount;

        string goalText;

        switch (shift.CurrentTarget.goal)
        {
            case ShiftGoalType.DeliverOrders:
                goalText = $"Deliver {amount} orders in {minutes} min.";
                break;

            case ShiftGoalType.EarnCash:
                goalText = $"Earn ${amount} in {minutes} min.";
                break;

            default:
                goalText = $"Complete the goal in {minutes} min.";
                break;
        }

        // New game: keep the intro story from the contract (it was on the
        // placeholder card) so a new player knows why the shifts matter.
        string message = shift.IsNewGameIntro
            ? $"Welcome to your warehouse!\n{shift.Contract.introText}\n\nShift 1 of {shift.ShiftCount}: {goalText}"
            : $"Get ready for Shift {shift.ShiftIndex + 1}!\n{goalText}";

        if (briefingMessage != null)
        {
            // The intro is longer than a normal briefing: let it shrink to fit the panel.
            briefingMessage.enableAutoSizing = shift.IsNewGameIntro;
            briefingMessage.fontSizeMin = 16f;
            briefingMessage.fontSizeMax = 26f;
        }

        ShowBriefing(message);
    }

    private void HandleShiftEnded(MGR_Shift.ShiftResult result)
    {
        if (result.Success)
        {
            UpdateSummary(result);
            ShowSummary();
        }
        else
        {
            if (failedMessage != null)
            {
                if (result.Reason == MGR_Shift.EndReason.TimeUp)
                    failedMessage.text = "Time is up! Shift failed.";
                else if (result.Reason == MGR_Shift.EndReason.CustomersLeft)
                    failedMessage.text = "Too many customers left!";
                else
                    failedMessage.text = "Shift goal not reached.";
            }

            ShowShiftFailed();
        }
    }

    private void HandleContractWon(MGR_Shift shift)
    {
        if (wonMessage != null)
            wonMessage.text = "Congratulations! You completed all shifts!";

        ShowContractWon();
    }

    private void UpdateSummary(MGR_Shift.ShiftResult result)
    {
        if (result == null)
            return;

        if (summaryTitle != null)
            summaryTitle.text = "SHIFT SUMMARY";

        if (ordersDeliveredText != null)
            ordersDeliveredText.text = $"Orders Delivered: {result.Delivered}";

        if (ordersExpiredText != null)
            ordersExpiredText.text = $"Orders Expired: {result.Expired}";

        if (cashEarnedText != null)
            cashEarnedText.text = $"Cash Earned: ${result.CashEarned:0.00}";

        if (finalRatingText != null)
            finalRatingText.text = $"Final Rating: {result.RatingEnd:0.0}";

        if (starFilled != null && starEmpty != null)
        {
            if (star1 != null)
                star1.sprite = result.Stars >= 1 ? starFilled : starEmpty;

            if (star2 != null)
                star2.sprite = result.Stars >= 2 ? starFilled : starEmpty;

            if (star3 != null)
                star3.sprite = result.Stars >= 3 ? starFilled : starEmpty;
        }
    }

    private void HandleShiftStarted(MGR_Shift shift)
    {
        HideAllPanels();

        if (backgroundDark != null)
            backgroundDark.SetActive(false);

        if (panelContainer != null)
            panelContainer.SetActive(false);

        MGR_Audio.PlayShiftStart();
    }

    private void ActivateScreen()
    {
        if (backgroundDark != null)
            backgroundDark.SetActive(true);

        if (panelContainer != null)
            panelContainer.SetActive(true);
    }
    private void HideAllPanels()
    {
        panelShiftBriefing.SetActive(false);
        panelShiftSummary.SetActive(false);
        panelContractWon.SetActive(false);
        panelShiftFailed.SetActive(false);
    }

    public void ShowBriefing(string message)
    {
        HideAllPanels();
        ActivateScreen();

        if (briefingMessage != null)
            briefingMessage.text = message;

        panelShiftBriefing.SetActive(true);
    }

    public void StartShift()
    {
        if (MGR_Shift.Instance == null)
            return;

        MGR_Shift.Instance.StartShift();
    }

    public void NextShift()
    {
        MGR_Audio.PlayUITap();

        if (MGR_Shift.Instance == null)
            return;

        MGR_Shift.Instance.NextShift();
    }

    public void StartFreePlay()
    {
        MGR_Audio.PlayUITap();

        if (MGR_Shift.Instance == null)
            return;

        MGR_Shift.Instance.StartFreePlay();
    }

    public void RetryShift()
    {
        MGR_Audio.PlayUITap();

        if (MGR_Shift.Instance == null)
            return;

        MGR_Shift.Instance.RetryShift();
    }

    public void ShowSummary()
    {
        bool wasOpen = panelShiftSummary != null && panelShiftSummary.activeSelf;
        HideAllPanels();
        ActivateScreen();
        panelShiftSummary.SetActive(true);

        if (!wasOpen)
            MGR_Audio.PlayShiftSummary();
    }

    public void ShowContractWon()
    {
        bool wasOpen = panelContractWon != null && panelContractWon.activeSelf;
        HideAllPanels();
        ActivateScreen();
        panelContractWon.SetActive(true);

        if (!wasOpen)
            MGR_Audio.PlayContractWon();
    }

    public void ShowShiftFailed()
    {
        bool wasOpen = panelShiftFailed != null && panelShiftFailed.activeSelf;
        HideAllPanels();
        ActivateScreen();
        panelShiftFailed.SetActive(true);

        if (!wasOpen)
            MGR_Audio.PlayShiftFailed();
    }

    public void HideScreens()
    {
        HideAllPanels();
    }
}