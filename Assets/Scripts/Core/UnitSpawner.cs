using UnityEngine;

public class UnitSpawner : MonoBehaviour
{
    [Header("Prefab")]
    public UnitController unitPrefab;

    public UnitController Spawn(UnitStats stats, Vector3 position, bool isUserTeam)
    {
        UnitController u = Instantiate(unitPrefab, position, Quaternion.identity);
        u.stats = stats;
        u.isUserTeam = isUserTeam;
        return u;
    }
}
