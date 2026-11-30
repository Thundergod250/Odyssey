using System;
using System.Collections.Generic;
using UnityEngine;

public class BuildingManager : MonoBehaviour
{
    [Header("Available Structures")]
    [SerializeField] private List<StructureDataSO> availableStructures = new();

    [Header("Debug")]
    [SerializeField] private bool enableDebugLogs = true;

    private readonly Dictionary<StructureDataSO, int> _activeCounts = new();

    public IReadOnlyList<StructureDataSO> AvailableStructures => availableStructures;
    public event Action<StructureDataSO, int, int> OnStructureCountChanged;

    public int GetCount(StructureDataSO structure)
    {
        if (structure == null) return 0;
        return _activeCounts.TryGetValue(structure, out int count) ? count : 0;
    }

    public bool CanBuildMore(StructureDataSO structure)
    {
        if (structure == null) return false;
        if (structure.MaxCount < 0) return true;
        return GetCount(structure) < structure.MaxCount;
    }

    public int RegisterStructure(StructureDataSO structure, int amount = 1)
    {
        if (structure == null || amount <= 0) return GetCount(structure);

        int current = GetCount(structure);
        int updated = current + amount;
        _activeCounts[structure] = updated;

        if (enableDebugLogs)
            Debug.Log($"[BuildingManager] + {amount} {structure.StructureName} in field (Active: {updated})", this);

        OnStructureCountChanged?.Invoke(structure, updated, amount);
        return updated;
    }

    public int UnregisterStructure(StructureDataSO structure, int amount = 1)
    {
        if (structure == null || amount <= 0) return GetCount(structure);

        int current = GetCount(structure);
        int updated = Mathf.Max(0, current - amount);
        int actualDelta = updated - current;

        _activeCounts[structure] = updated;

        if (actualDelta != 0)
        {
            if (enableDebugLogs)
                Debug.Log($"[BuildingManager] - {Mathf.Abs(actualDelta)} {structure.StructureName} in field (Active: {updated})", this);

            OnStructureCountChanged?.Invoke(structure, updated, actualDelta);
        }

        return updated;
    }

    public void ClearAllCounts()
    {
        _activeCounts.Clear();
    }
}