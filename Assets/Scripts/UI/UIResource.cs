using System.Collections.Generic;
using UnityEngine;

public class UIResource : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform mainContainer;
    [SerializeField] private UIResourcePair pairPrefab;

    [Header("Tracked Resources (In Display Order)")]
    [SerializeField] private List<ResourceDataSO> trackedResources = new();

    private ResourceManager resourceManager;
    private readonly Dictionary<ResourceDataSO, UIResourcePair> _spawnedPairs = new();
    private bool _isSubscribed;

    private void Awake()
    {
        UIMainHUD parentHud = GetComponentInParent<UIMainHUD>();
        if (parentHud != null && parentHud.UIResource == null)
            parentHud.UIResource = this;
    }

    private void OnEnable()
    {
        TryBindAndRefresh();
    }

    private void OnDisable()
    {
        Subscribe(false);
    }

    private void Update()
    {
        if (resourceManager == null || !_isSubscribed)
        {
            TryBindAndRefresh();
        }
    }

    private bool ResolveManager()
    {
        if (resourceManager != null)
            return true;

        if (GameManager.Instance != null && GameManager.Instance.ResourceManager != null)
            resourceManager = GameManager.Instance.ResourceManager;

        return resourceManager != null;
    }

    private bool TryBindAndRefresh()
    {
        if (!ResolveManager())
            return false;

        Subscribe(true);
        RebuildOrRefresh();
        return true;
    }

    private void Subscribe(bool enable)
    {
        if (resourceManager == null)
        {
            _isSubscribed = false;
            return;
        }

        if (enable && !_isSubscribed)
        {
            resourceManager.OnResourceChanged += HandleResourceChanged;
            _isSubscribed = true;
        }
        else if (!enable && _isSubscribed)
        {
            resourceManager.OnResourceChanged -= HandleResourceChanged;
            _isSubscribed = false;
        }
    }

    public void RebuildOrRefresh()
    {
        if (mainContainer == null || pairPrefab == null) return;

        if (!ResolveManager())
            return;

        for (int i = mainContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(mainContainer.GetChild(i).gameObject);
        }
        _spawnedPairs.Clear();

        Subscribe(true);

        foreach (ResourceDataSO res in trackedResources)
        {
            if (res == null) continue;

            UIResourcePair pair = Instantiate(pairPrefab, mainContainer);
            pair.name = $"UIResourcePair_{res.ResourceName}";
            int currentAmount = resourceManager.GetAmount(res);
            pair.Setup(res, currentAmount);
            _spawnedPairs[res] = pair;
        }
    }

    private void HandleResourceChanged(ResourceDataSO resource, int newAmount, int delta)
    {
        if (resource == null) return;

        if (_spawnedPairs.TryGetValue(resource, out UIResourcePair pair) && pair != null)
        {
            pair.SetAmount(newAmount);
        }
    }
}