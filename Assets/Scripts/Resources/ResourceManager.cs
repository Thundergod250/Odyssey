using System;
using System.Collections.Generic;
using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    [Serializable]
    public struct StartingResourceEntry
    {
        public ResourceDataSO resource;
        public int amountOverride;
        public bool useOverride;
    }

    [Header("Initial Resources")]
    [SerializeField] private List<StartingResourceEntry> initialResources = new();

    [Header("Debug")]
    [SerializeField] private bool enableDebugLogs = true;

    private readonly Dictionary<ResourceDataSO, int> _quantities = new();

    public event Action<ResourceDataSO, int, int> OnResourceChanged;

    private void Awake()
    {
        InitializeResources();
    }

    private void InitializeResources()
    {
        _quantities.Clear();

        foreach (var entry in initialResources)
        {
            if (entry.resource == null) continue;

            int initialAmount = entry.useOverride
                ? Mathf.Max(0, entry.amountOverride)
                : entry.resource.StartingAmount;

            _quantities[entry.resource] = ClampToMax(entry.resource, initialAmount);
        }
    }

    public int GetAmount(ResourceDataSO resource)
    {
        if (resource == null) return 0;
        return _quantities.TryGetValue(resource, out int amount) ? amount : 0;
    }

    public bool HasEnough(ResourceDataSO resource, int amount)
    {
        if (resource == null || amount <= 0) return true;
        return GetAmount(resource) >= amount;
    }

    public int AddResource(ResourceDataSO resource, int amount)
    {
        if (resource == null || amount <= 0) return GetAmount(resource);

        int current = GetAmount(resource);
        int updated = ClampToMax(resource, current + amount);
        int actualDelta = updated - current;

        _quantities[resource] = updated;

        if (actualDelta != 0)
        {
            if (enableDebugLogs)
                Debug.Log($"[ResourceManager] ADDED +{actualDelta} {resource.ResourceName} (Total: {updated})", this);

            OnResourceChanged?.Invoke(resource, updated, actualDelta);
        }

        return updated;
    }

    public int HarvestResource(ResourceDataSO resource, int amount) => AddResource(resource, amount);

    public bool TryUseResource(ResourceDataSO resource, int amount)
    {
        if (resource == null) return false;
        if (amount <= 0) return true;

        int current = GetAmount(resource);
        if (current < amount) return false;

        int updated = Mathf.Max(0, current - amount);
        int actualDelta = updated - current;

        _quantities[resource] = updated;

        if (actualDelta != 0 && enableDebugLogs)
            Debug.Log($"[ResourceManager] DEDUCTED {Mathf.Abs(actualDelta)} {resource.ResourceName} (Total: {updated})", this);

        OnResourceChanged?.Invoke(resource, updated, actualDelta);
        return true;
    }

    public int DecreaseResourceClamped(ResourceDataSO resource, int amount)
    {
        if (resource == null || amount <= 0) return GetAmount(resource);

        int current = GetAmount(resource);
        int updated = Mathf.Max(0, current - amount);
        int actualDelta = updated - current;

        _quantities[resource] = updated;

        if (actualDelta != 0)
        {
            if (enableDebugLogs)
                Debug.Log($"[ResourceManager] DEDUCTED {Mathf.Abs(actualDelta)} {resource.ResourceName} (Total: {updated})", this);

            OnResourceChanged?.Invoke(resource, updated, actualDelta);
        }

        return updated;
    }

    public bool TryBuyResource(ResourceDataSO paymentResource, int cost, ResourceDataSO itemToReceive, int receiveAmount = 1)
    {
        if (paymentResource == null || itemToReceive == null || cost <= 0 || receiveAmount <= 0)
            return false;

        if (!HasEnough(paymentResource, cost))
            return false;

        if (!TryUseResource(paymentResource, cost))
            return false;

        AddResource(itemToReceive, receiveAmount);
        return true;
    }

    private int ClampToMax(ResourceDataSO resource, int value)
    {
        if (value < 0) value = 0;
        if (resource.MaxAmount >= 0 && value > resource.MaxAmount)
            return resource.MaxAmount;
        return value;
    }
}