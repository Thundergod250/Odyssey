using System.Collections.Generic;
using UnityEngine;

public class UIResource : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform mainContainer;
    [SerializeField] private UIResourcePair pairPrefab;
    [SerializeField] private ResourceManager resourceManager;

    [Header("Tracked Resources (In Display Order)")]
    [SerializeField] private List<ResourceDataSO> trackedResources = new();

    private readonly Dictionary<ResourceDataSO, UIResourcePair> _spawnedPairs = new();
    private ResourceManager _subscribedManager;

    private void Awake()
    {
        if (mainContainer == null)
            mainContainer = transform.Find("Main Container");

        UIMainHUD parentHud = GetComponentInParent<UIMainHUD>();
        if (parentHud != null && parentHud.UIResource == null)
            parentHud.UIResource = this;
    }

    private void OnEnable()
    {
        ResolveManager();
        Subscribe(true);
        RebuildOrRefresh();
    }

    private void OnDisable()
    {
        Subscribe(false);
    }

    private void ResolveManager()
    {
        if (resourceManager == null && GameManager.Instance != null)
            resourceManager = GameManager.Instance.ResourceManager;

        if (resourceManager == null)
            resourceManager = FindAnyObjectByType<ResourceManager>();
    }

    private void Subscribe(bool enable)
    {
        if (enable)
        {
            if (resourceManager != null && _subscribedManager != resourceManager)
            {
                if (_subscribedManager != null)
                    _subscribedManager.OnResourceChanged -= HandleResourceChanged;

                resourceManager.OnResourceChanged += HandleResourceChanged;
                _subscribedManager = resourceManager;
            }
        }
        else if (_subscribedManager != null)
        {
            _subscribedManager.OnResourceChanged -= HandleResourceChanged;
            _subscribedManager = null;
        }
    }

    public void RebuildOrRefresh()
    {
        if (mainContainer == null || pairPrefab == null) return;

        // Clear any pre-placed template/duplicate children under Main Container
        for (int i = mainContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(mainContainer.GetChild(i).gameObject);
        }
        _spawnedPairs.Clear();

        ResolveManager();
        Subscribe(true);

        foreach (ResourceDataSO res in trackedResources)
        {
            if (res == null) continue;

            UIResourcePair pair = Instantiate(pairPrefab, mainContainer);
            pair.name = $"UIResourcePair_{res.ResourceName}";
            int currentAmount = resourceManager != null ? resourceManager.GetAmount(res) : res.StartingAmount;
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