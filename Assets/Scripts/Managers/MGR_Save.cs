using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ProductStockSaveData
{
    public string productID;
    public int quantity;
}

[Serializable]
public class ShelfSaveData
{
    public string shelfID;
    public string productID;
    public int units;
    public ProductCategory category;
}

[Serializable]
public class DockBoxSaveData
{
    public string productID;
    public int units;
    public bool hasCargoTransform;
    public Vector3 cargoLocalPosition;
    public Quaternion cargoLocalRotation = Quaternion.identity;
}

[Serializable]
public class GameSaveData
{
    public int saveVersion = 2;

    // Contract progress
    public int shiftIndex;
    public int shiftStartCashCents;
    public float shiftStartRating;
    public bool hasShiftSnapshot;
    public int[] shiftStars = new int[5];
    public int bestResult;
    public bool contractWon;

    public int cash;
    public int xp;
    public int level;
    public float rating;

    public int stage;
    public int riders;
    public int day;

    public bool tutorialInitialized;
    public int tutorialStep = 0;
    public bool hintsDone = false;

    public List<ProductStockSaveData> productStock =
        new List<ProductStockSaveData>();

    public List<ShelfSaveData> shelfContents =
    new List<ShelfSaveData>();

    public List<DockBoxSaveData> dockBoxes =
        new List<DockBoxSaveData>();
    public bool hasDockedTruck;
    public bool hasDockedTruckTransform;
    public Vector3 dockedTruckPosition;
    public Quaternion dockedTruckRotation;
}

public class MGR_Save : Manager<MGR_Save>
{
    private const int CurrentSaveVersion = 2;

    private string SavePath =>
    System.IO.Path.Combine(
        Application.persistentDataPath,
        "save.json"
    );

    public bool HasLoadedSave { get; private set; }
    public int TutorialStep { get; private set; }
    public bool HintsDone { get; private set; }
    public bool TutorialInitialized { get; private set; }
    public bool SaveFileExists =>
          System.IO.File.Exists(SavePath);

    private List<DockBoxSaveData> savedDockBoxes =
        new List<DockBoxSaveData>();
    private bool savedHasDockedTruck;
    private bool savedHasDockedTruckTransform;
    private Vector3 savedDockedTruckPosition;
    private Quaternion savedDockedTruckRotation = Quaternion.identity;

    // Contract save data
    private int savedShiftIndex;
    private int savedShiftStartCashCents;
    private float savedShiftStartRating;
    private bool savedHasShiftSnapshot;
    private int[] savedShiftStars = new int[5];
    private int savedBestResult;
    private bool savedContractWon;

    protected override void OnInitialise()
    {
        HasLoadedSave = false;

        Debug.Log(
            $"4. MGR_Save initialised. Save path: {SavePath}"
        );
    }

    public void InitialiseNewGameHints()
    {
        TutorialInitialized = true;
        TutorialStep = 0;
        HintsDone = false;

        Debug.Log("MGR_Save: First-time hints enabled for new game.");
    }

    public void UpdateTutorialProgress(int step, bool done)
    {
        TutorialInitialized = true;
        TutorialStep = Mathf.Clamp(step, 0, 4);
        HintsDone = done;

        SaveGame();

        Debug.Log(
            $"MGR_Save: Tutorial progress updated. Step: {TutorialStep}, Done: {HintsDone}"
        );
    }

    public void SaveGame()
    {
        if (MGR_Game.Instance == null ||
            MGR_Inventory.Instance == null)
        {
            return;
        }

        GameSaveData data =
            new GameSaveData();

        data.saveVersion = CurrentSaveVersion;
        data.tutorialInitialized = TutorialInitialized;
        data.tutorialStep = TutorialStep;
        data.hintsDone = HintsDone;

        // Contract progress
        data.shiftIndex = savedShiftIndex;
        data.shiftStartCashCents = savedShiftStartCashCents;
        data.shiftStartRating = savedShiftStartRating;
        data.hasShiftSnapshot = savedHasShiftSnapshot;
        data.shiftStars = savedShiftStars != null
            ? (int[])savedShiftStars.Clone()
            : new int[5];
        data.bestResult = savedBestResult;
        data.contractWon = savedContractWon;

        data.cash = MGR_Game.Instance.CurrentCash;
        data.xp = MGR_Game.Instance.CurrentXP;
        data.level = MGR_Game.Instance.CurrentLevel;
        data.rating = MGR_Game.Instance.CurrentRating;
        data.day = MGR_Game.Instance.CurrentDay;

        if (MGR_Delivery.Instance != null)
        {
            data.stage =
                MGR_Delivery.Instance.CurrentStage;

            data.riders =
                MGR_Delivery.Instance.ActiveRiderCount;
        }

        Dictionary<string, int> stock =
            MGR_Inventory.Instance.GetStockForSave();

        foreach (KeyValuePair<string, int> entry in stock)
        {
            ProductStockSaveData productData =
                new ProductStockSaveData();

            productData.productID = entry.Key;
            productData.quantity = entry.Value;

            data.productStock.Add(productData);
        }

        List<ShelfSaveData> shelfContents =
            MGR_Inventory.Instance.GetShelfContentsForSave();

        foreach (ShelfSaveData shelfData in shelfContents)
        {
            data.shelfContents.Add(shelfData);
        }

        if (CTRL_TruckDelivery.Instance != null)
        {
            CTRL_TruckDelivery truckDelivery = CTRL_TruckDelivery.Instance;
            data.dockBoxes = truckDelivery.GetDockBoxesForSave();
            data.hasDockedTruck = truckDelivery.HasTruckForSave;
            data.hasDockedTruckTransform = truckDelivery.HasTruckForSave;
            if (data.hasDockedTruckTransform)
            {
                data.dockedTruckPosition = truckDelivery.TruckPositionForSave;
                data.dockedTruckRotation = truckDelivery.TruckRotationForSave;
            }
        }
        else
        {
            data.dockBoxes = new List<DockBoxSaveData>(savedDockBoxes);
            data.hasDockedTruck = savedHasDockedTruck;
            data.hasDockedTruckTransform = savedHasDockedTruckTransform;
            data.dockedTruckPosition = savedDockedTruckPosition;
            data.dockedTruckRotation = savedDockedTruckRotation;
        }

        savedDockBoxes = new List<DockBoxSaveData>(data.dockBoxes);
        savedHasDockedTruck = data.hasDockedTruck;
        savedHasDockedTruckTransform = data.hasDockedTruckTransform;
        savedDockedTruckPosition = data.dockedTruckPosition;
        savedDockedTruckRotation = data.dockedTruckRotation;

        // Restore contract progress
        savedShiftIndex = data.shiftIndex;
        savedShiftStartCashCents = data.shiftStartCashCents;
        savedShiftStartRating = data.shiftStartRating;
        savedHasShiftSnapshot = data.hasShiftSnapshot;

        savedShiftStars = data.shiftStars != null
            ? (int[])data.shiftStars.Clone()
            : new int[5];

        savedBestResult = data.bestResult;
        savedContractWon = data.contractWon;

        string json =
            JsonUtility.ToJson(
                data,
                true
            );

        try
        {
            System.IO.File.WriteAllText(
                SavePath,
                json
            );

            Debug.Log(
                $"MGR_Save: Game saved successfully to {SavePath}"
            );
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"MGR_Save: Failed to save game. {exception.Message}"
            );
        }
    }

    public bool LoadGame()
    {
        HasLoadedSave = false;

        if (!System.IO.File.Exists(SavePath))
        {
            Debug.Log(
                "MGR_Save: No save file found. Starting a new game."
            );

            return false;
        }

        try
        {
            string json =
                System.IO.File.ReadAllText(SavePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                Debug.LogWarning(
                    "MGR_Save: Save file is empty. Starting a new game."
                );

                return false;
            }

            GameSaveData data =
                JsonUtility.FromJson<GameSaveData>(json);

            if (data == null)
            {
                Debug.LogWarning(
                    "MGR_Save: Save data could not be read."
                );

                return false;
            }

            // Existing saves created before the tutorial system
            // should not show first-time hints.
            if (!data.tutorialInitialized)
            {
                data.tutorialInitialized = true;
                data.tutorialStep = 4;
                data.hintsDone = true;

                Debug.Log(
                    "MGR_Save: Existing save detected. First-time hints disabled."
                );
            }

            if (!MigrateSaveData(data))
            {
                Debug.LogWarning(
                    $"MGR_Save: Unable to migrate save version {data.saveVersion}."
                );

                return false;
            }

            if (MGR_Game.Instance == null ||
                MGR_Inventory.Instance == null ||
                MGR_Delivery.Instance == null)
            {
                Debug.LogError(
                    "MGR_Save: Required managers are unavailable."
                );

                return false;
            }

            MGR_Game.Instance.LoadGameState(
                data.cash,
                data.xp,
                data.level,
                data.rating,
                data.day
            );

            MGR_Delivery.Instance.LoadDeliveryState(
                data.stage,
                data.riders
            );

            Dictionary<string, int> loadedStock =
                new Dictionary<string, int>();

            if (data.productStock != null)
            {
                foreach (ProductStockSaveData product
                    in data.productStock)
                {
                    if (product == null ||
                        string.IsNullOrEmpty(product.productID))
                    {
                        continue;
                    }

                    loadedStock[product.productID] =
                        Mathf.Max(0, product.quantity);
                }
            }

            MGR_Inventory.Instance.LoadStock(
                loadedStock
            );

            MGR_Inventory.Instance.LoadShelfContents(
                data.shelfContents
            );


            savedDockBoxes = data.dockBoxes != null
                ? new List<DockBoxSaveData>(data.dockBoxes)
                : new List<DockBoxSaveData>();
            // Saves from the earlier dock-box format contain the box list but
            // no truck transform. Restore that cargo at the configured dock.
            savedHasDockedTruck = data.hasDockedTruck || savedDockBoxes.Count > 0;
            savedHasDockedTruckTransform = data.hasDockedTruckTransform;
            savedDockedTruckPosition = data.dockedTruckPosition;
            savedDockedTruckRotation = data.dockedTruckRotation;

            // Restore contract progress
            savedShiftIndex = data.shiftIndex;
            savedShiftStartCashCents = data.shiftStartCashCents;
            savedShiftStartRating = data.shiftStartRating;
            savedHasShiftSnapshot = data.hasShiftSnapshot;

            savedShiftStars = data.shiftStars != null
                ? (int[])data.shiftStars.Clone()
                : new int[5];

            savedBestResult = data.bestResult;
            savedContractWon = data.contractWon;

            TutorialInitialized = data.tutorialInitialized;
            TutorialStep = data.tutorialStep;
            HintsDone = data.hintsDone;
            HasLoadedSave = true;

            Debug.Log(
                $"MGR_Save: Save loaded successfully. " +
                $"Version: {data.saveVersion}, " +
                $"Day: {data.day}, " +
                $"Stage: {data.stage}, " +
                $"Riders: {data.riders}"
            );

            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"MGR_Save: Failed to load save. {exception.Message}"
            );

            return false;
        }
    }

    private bool MigrateSaveData(GameSaveData data)
    {
        if (data == null)
            return false;

        // Already on the current version.
        if (data.saveVersion == CurrentSaveVersion)
        {
            if (data.shiftStars == null)
                data.shiftStars = new int[5];

            return true;
        }

        // Migrate version 1 to version 2.
        if (data.saveVersion == 1)
        {
            Debug.Log("MGR_Save: Migrating save from v1 to v2.");

            // Start at shift 1 (index 0).
            data.shiftIndex = 0;

            // Preserve existing player cash and rating.
            data.shiftStartCashCents = data.cash;
            data.shiftStartRating = data.rating;
            data.hasShiftSnapshot = false;

            // Initialize contract progress.
            data.shiftStars = new int[5];
            data.bestResult = 0;
            data.contractWon = false;

            // Preserve existing tutorial information.
            if (!data.tutorialInitialized)
            {
                data.tutorialInitialized = true;
                data.tutorialStep = 4;
                data.hintsDone = true;
            }

            // Preserve existing docked-truck information.
            data.saveVersion = CurrentSaveVersion;

            Debug.Log("MGR_Save: Migration to v2 successful.");

            return true;
        }

        return false;
    }

    public void GetContractSaveData(
    out int shiftIndex,
    out int startCash,
    out float startRating,
    out bool hasSnapshot,
    out int[] stars,
    out int bestResult,
    out bool contractWon)
    {
        shiftIndex = savedShiftIndex;
        startCash = savedShiftStartCashCents;
        startRating = savedShiftStartRating;
        hasSnapshot = savedHasShiftSnapshot;

        stars = savedShiftStars != null
            ? (int[])savedShiftStars.Clone()
            : new int[5];

        bestResult = savedBestResult;
        contractWon = savedContractWon;
    }

    public void SetContractSaveData(
        int shiftIndex,
        int startCash,
        float startRating,
        bool hasSnapshot,
        int[] stars,
        int bestResult,
        bool contractWon)
    {
        savedShiftIndex = shiftIndex;
        savedShiftStartCashCents = startCash;
        savedShiftStartRating = startRating;
        savedHasShiftSnapshot = hasSnapshot;

        savedShiftStars = stars != null
            ? (int[])stars.Clone()
            : new int[5];

        savedBestResult = bestResult;
        savedContractWon = contractWon;
    }

    public List<DockBoxSaveData> ConsumeSavedDockBoxes(
        out bool hasTruck,
        out bool hasTruckTransform,
        out Vector3 truckPosition,
        out Quaternion truckRotation)
    {
        List<DockBoxSaveData> result = savedDockBoxes != null
            ? new List<DockBoxSaveData>(savedDockBoxes)
            : new List<DockBoxSaveData>();
        savedDockBoxes = new List<DockBoxSaveData>();

        hasTruck = savedHasDockedTruck;
        hasTruckTransform = savedHasDockedTruckTransform;
        truckPosition = savedDockedTruckPosition;
        truckRotation = savedDockedTruckRotation;

        savedHasDockedTruck = false;
        savedHasDockedTruckTransform = false;
        savedDockedTruckPosition = Vector3.zero;
        savedDockedTruckRotation = Quaternion.identity;
        return result;
    }

    public bool HasValidSaveFile()
    {
        if (!System.IO.File.Exists(SavePath))
        {
            return false;
        }

        try
        {
            string json =
                System.IO.File.ReadAllText(SavePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            GameSaveData data =
                JsonUtility.FromJson<GameSaveData>(json);

            if (data == null)
            {
                return false;
            }

            return data.saveVersion == CurrentSaveVersion;
        }
        catch (Exception exception)
        {
            Debug.LogWarning(
                $"MGR_Save: Save validation failed. {exception.Message}"
            );

            return false;
        }
    }

    private void OnApplicationQuit()
    {
        if (!IsInitialised)
        {
            return;
        }

        SaveGame();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (!pauseStatus ||
            !IsInitialised)
        {
            return;
        }

        SaveGame();
    }

}
