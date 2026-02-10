using UnityEngine;

public class UnitShopUI : MonoBehaviour
{
    [Header("Shop Units (assign in Inspector)")]
    [Tooltip("Drag your UnitStats assets here (Unit1.asset, Unit2.asset, etc.).")]
    public UnitStats[] shopUnits; // e.g. size 5

    [Header("References (assign in Inspector)")]
    public EconomyManager economy;
    public UnitSpawner spawner;
    public Transform userSpawnPoint;
    public GameManager gameManager;

    [Header("Debug")]
    public bool enableDebugLogs = true;

    public void BuyUnitIndex(int index)
    {
        if (enableDebugLogs) Debug.Log("CLICKED BuyUnitIndex: " + index);

        // Block purchases if game ended
        if (gameManager != null && gameManager.IsEnded)
        {
            if (enableDebugLogs) Debug.Log("Game ended; blocked.");
            return;
        }

        // Validate shop array + selected unit
        if (shopUnits == null || shopUnits.Length == 0)
        {
            Debug.LogError("Shop units array is NULL/empty. Set Shop Units size and assign UnitStats assets in Inspector.");
            return;
        }

        if (index < 0 || index >= shopUnits.Length)
        {
            Debug.LogError($"BuyUnitIndex out of range. index={index}, shopUnits.Length={shopUnits.Length}");
            return;
        }

        UnitStats stats = shopUnits[index];
        if (stats == null)
        {
            Debug.LogError($"Shop unit at index {index} is NULL. Drag a UnitStats asset into Shop Units[{index}] in Inspector.");
            return;
        }

        // Validate references
        if (economy == null) { Debug.LogError("Economy ref missing. Assign EconomyManager in Inspector."); return; }
        if (spawner == null) { Debug.LogError("Spawner ref missing. Assign UnitSpawner in Inspector."); return; }
        if (userSpawnPoint == null) { Debug.LogError("UserSpawnPoint ref missing. Assign a Transform in Inspector."); return; }

        if (enableDebugLogs) Debug.Log($"Trying to buy {stats.unitName}, cost={stats.cost}");

        // Spend & spawn
        if (!economy.TrySpend(stats.cost))
        {
            if (enableDebugLogs) Debug.Log("Not enough gold.");
            return;
        }

        if (enableDebugLogs) Debug.Log("Purchase success. Spawning now...");

        spawner.Spawn(stats, userSpawnPoint.position, isUserTeam: true);
    }
}
