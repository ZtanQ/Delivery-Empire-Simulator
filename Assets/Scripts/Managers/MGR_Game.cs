using System;
using System.Collections.Generic;
using UnityEngine;

public class MGR_Game : Manager<MGR_Game>
{
    [Header("Starting Values")]
    [SerializeField] private int startingCash = 50000; // $500.00
    [SerializeField] private int startingXP = 0;
    [SerializeField] private int startingLevel = 1;

    [Header("Rating")]
    [SerializeField] private float startingRating = 4.0f;

    [Header("Day Timer")]
    [SerializeField] private float dayDuration = 24f * 60f;

    private int currentCash;
    private int currentXP;
    private int currentLevel;
    private float currentRating;

    private float dayTimer;

    private bool stage1Purchasable;
    private int currentDay;

    public int CurrentCash => currentCash;
    public int CurrentXP => currentXP;
    public int CurrentLevel => currentLevel;
    public float CurrentRating => currentRating;
    public bool IsStage1Purchasable => stage1Purchasable;
    public int CurrentDay => currentDay;

    public static event Action<int, int> OnCashChanged;
    public static event Action<int, int> OnXPChanged;
    public static event Action<int> OnLevelUp;
    public static event Action OnDayTick;
    public static event Action<float> OnRatingChanged;
    public static event Action<float, float> OnRatingDeltaChanged;
    public static event Action<OrderData, int, float> OnOrderFeedbackReady;

    public static event Action<SupplierOrder> OnSupplierOrderCreated;
    public static event Action<PurchaseResult> OnPurchaseRejected;

    private void OnEnable()
    {
        MGR_Order.OnOrderFulfilled += HandleOrderFulfilled;
        MGR_Order.OnOrderExpired += HandleOrderExpired;
    }

    private void OnDisable()
    {
        MGR_Order.OnOrderFulfilled -= HandleOrderFulfilled;
        MGR_Order.OnOrderExpired -= HandleOrderExpired;
    }

    protected override void OnInitialise()
    {
        currentCash = startingCash;
        currentXP = startingXP;
        currentLevel = startingLevel;
        currentRating = startingRating;

        stage1Purchasable =
            currentLevel >= 5;

        dayTimer = dayDuration;
        currentDay = 1;

        Debug.Log("5. MGR_Game initialised.");

        Debug.Log(
            $"Starting cash: ${CurrentCash / 100f:F2}"
        );

        Debug.Log(
            $"Starting XP: {CurrentXP}"
        );

        Debug.Log(
            $"Starting level: {CurrentLevel}"
        );

        Debug.Log(
            $"Starting rating: {CurrentRating:F2}"
        );
    }

    private void Update()
    {
        UpdateDayTimer();
    }

    private void UpdateDayTimer()
    {
        dayTimer -= Time.deltaTime;

        if (dayTimer > 0f)
        {
            return;
        }

        dayTimer += dayDuration;

        currentDay++;

        Debug.Log(
            $"A new game day has started. Day {currentDay}."
        );

        OnDayTick?.Invoke();
    }

    public bool TrySpendCash(float amount)
    {
        int amountCents =
            Mathf.RoundToInt(amount * 100f);

        if (amountCents <= 0)
        {
            return false;
        }

        if (currentCash < amountCents)
        {
            return false;
        }

        currentCash -= amountCents;

        OnCashChanged?.Invoke(
            currentCash,
            -amountCents
        );

        Debug.Log(
            $"Spent ${amountCents / 100f:F2}. " +
            $"Current cash: ${currentCash / 100f:F2}"
        );

        return true;
    }

    public void AddCash(float amount)
    {
        int amountCents =
            Mathf.RoundToInt(amount * 100f);

        if (amountCents <= 0)
        {
            return;
        }

        currentCash += amountCents;

        OnCashChanged?.Invoke(
            currentCash,
            amountCents
        );

        Debug.Log(
            $"Added ${amountCents / 100f:F2} cash. " +
            $"Current cash: ${CurrentCash / 100f:F2}"
        );
    }

    public void AddXP(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        currentXP += amount;

        int previousLevel =
            currentLevel;

        while (
            currentXP >=
            GetRequiredXPForLevel(
                currentLevel + 1
            )
        )
        {
            currentLevel++;

            ApplyLevelUnlocks();

            OnLevelUp?.Invoke(
                currentLevel
            );

            Debug.Log(
                $"Level up! " +
                $"New level: {currentLevel}"
            );
        }

        OnXPChanged?.Invoke(
            currentXP,
            currentLevel
        );

        if (currentLevel != previousLevel)
        {
            Debug.Log(
                $"XP progression updated. " +
                $"XP: {currentXP}, " +
                $"Level: {currentLevel}"
            );
        }
    }

    public int GetRequiredXPForLevel(int level)
    {
        if (level <= 1)
        {
            return 0;
        }

        return Mathf.RoundToInt(
            100f *
            Mathf.Pow(level, 1.2f)
        );
    }

    private void ApplyLevelUnlocks()
    {
        if (
            currentLevel >= 5 &&
            !stage1Purchasable
        )
        {
            stage1Purchasable = true;

            Debug.Log(
                "Level 5 reached. " +
                "Stage 1 expansion is now purchasable."
            );
        }
    }

    private void HandleOrderFulfilled(
        OrderData order)
    {
        if (order == null)
        {
            return;
        }

        float ratingIncrease =
            0.02f +
            (5.0f - currentRating) * 0.03f;

        float previousRating = currentRating;

        currentRating += ratingIncrease;

        ClampRating();

        float actualDelta = currentRating - previousRating;

        OnRatingChanged?.Invoke(currentRating);
        OnRatingDeltaChanged?.Invoke(currentRating, actualDelta);

        OnOrderFeedbackReady?.Invoke(
            order,
            Mathf.RoundToInt(order.CashReward),
            actualDelta
        );

        Debug.Log(
            $"Order {order.OrderID} fulfilled. " +
            $"Rating increased by " +
            $"{ratingIncrease:F2}. " +
            $"Current rating: {currentRating:F2}"
        );
    }

    private void HandleOrderExpired(OrderData order)
    {
        if (order == null)
        {
            return;
        }

        float previousRating = currentRating;

        currentRating -= 0.15f;

        ClampRating();

        float actualDelta = currentRating - previousRating;

        OnRatingChanged?.Invoke(currentRating);
        OnRatingDeltaChanged?.Invoke(currentRating, actualDelta);

        Debug.Log(
            $"Order {order.OrderID} expired. " +
            $"Rating decreased by {Mathf.Abs(actualDelta):F2}. " +
            $"Current rating: {currentRating:F2}"
        );
    }

    private void ClampRating()
    {
        currentRating =
            Mathf.Clamp(
                currentRating,
                1.0f,
                5.0f
            );
    }

    public int GetTotalCost(
        List<PurchaseItem> lines)
    {
        int totalCents = 0;

        if (lines == null)
        {
            return 0;
        }

        foreach (
            PurchaseItem line in lines)
        {
            if (
                line == null ||
                line.Product == null ||
                line.Quantity <= 0
            )
            {
                continue;
            }

            totalCents +=
                Mathf.RoundToInt(
                    line.Product.BaseCost * 100f
                ) * line.Quantity;
        }

        return totalCents;
    }

    public PurchaseResult TryPurchase(
        List<PurchaseItem> lines)
    {
        if (
            lines == null ||
            lines.Count == 0
        )
        {
            OnPurchaseRejected?.Invoke(
                PurchaseResult.EmptyOrder
            );

            return PurchaseResult.EmptyOrder;
        }

        int totalCostCents =
            GetTotalCost(lines);

        if (totalCostCents <= 0)
        {
            OnPurchaseRejected?.Invoke(
                PurchaseResult.EmptyOrder
            );

            return PurchaseResult.EmptyOrder;
        }

        if (CTRL_TruckDelivery.Instance != null &&
            CTRL_TruckDelivery.Instance.IsDockBusy)
        {
            OnPurchaseRejected?.Invoke(PurchaseResult.DockBusy);
            return PurchaseResult.DockBusy;
        }

        int maximumBoxes = CTRL_TruckDelivery.Instance != null
            ? CTRL_TruckDelivery.Instance.BoxesPerTruck
            : 6;
        if (GetRequiredBoxCount(lines) > maximumBoxes)
        {
            OnPurchaseRejected?.Invoke(PurchaseResult.TooManyBoxes);
            return PurchaseResult.TooManyBoxes;
        }

        if (currentCash < totalCostCents)
        {
            OnPurchaseRejected?.Invoke(
                PurchaseResult.NotEnoughCash
            );

            return PurchaseResult.NotEnoughCash;
        }

        currentCash -= totalCostCents;

        OnCashChanged?.Invoke(
            currentCash,
            -totalCostCents
        );

        SupplierOrder order =
            new SupplierOrder(lines);

        OnSupplierOrderCreated?.Invoke(
            order
        );

        Debug.Log(
            $"Purchase successful. " +
            $"Total cost: ${totalCostCents / 100f:F2}. " +
            $"Remaining cash: ${currentCash / 100f:F2}"
        );

        return PurchaseResult.Success;
    }

    private static int GetRequiredBoxCount(List<PurchaseItem> lines)
    {
        const int unitsPerBox = 5;
        Dictionary<DATA_ProductSO, int> unitsByProduct =
            new Dictionary<DATA_ProductSO, int>();

        foreach (PurchaseItem line in lines)
        {
            if (line == null || line.Product == null || line.Quantity <= 0)
            {
                continue;
            }

            if (!unitsByProduct.ContainsKey(line.Product))
            {
                unitsByProduct[line.Product] = 0;
            }

            unitsByProduct[line.Product] += line.Quantity;
        }

        int totalBoxes = 0;
        foreach (KeyValuePair<DATA_ProductSO, int> entry in unitsByProduct)
        {
            totalBoxes += (entry.Value - 1) / unitsPerBox + 1;
        }

        return totalBoxes;
    }

    public void LoadGameState(
    int cash,
    int xp,
    int level,
    float rating,
    int day)
    {
        currentCash = Mathf.Max(0, cash);
        currentXP = Mathf.Max(0, xp);
        currentLevel = Mathf.Max(1, level);
        currentRating = Mathf.Clamp(rating, 1.0f, 5.0f);
        currentDay = Mathf.Max(1, day);

        stage1Purchasable =
            currentLevel >= 5;

        OnCashChanged?.Invoke(
            currentCash,
            0
        );

        OnXPChanged?.Invoke(
            currentXP,
            currentLevel
        );

        OnRatingChanged?.Invoke(
            currentRating
        );

        Debug.Log(
        $"Game state loaded. " +
        $"Cash: ${currentCash / 100f:F2}, " +
        $"XP: {currentXP}, " +
        $"Level: {currentLevel}, " +
        $"Rating: {currentRating:F2}, " +
        $"Day: {currentDay}"
       );
    }
}
