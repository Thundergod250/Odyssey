using System;
using System.Collections.Generic;
using UnityEngine;

public class HarvestableResource : MonoBehaviour
{
    [Serializable]
    public struct ResourceYield
    {
        public ResourceDataSO resourceData;
        public int amount;
    }

    [Header("Yield")]
    [SerializeField]
    private List<ResourceYield> yields = new()
    {
        new ResourceYield { amount = 1 }
    };

    private ResourceManager resourceManager;
    private Interactables interactable;
    private bool isHarvested;

    private void Awake()
    {
        if (interactable == null)
            interactable = GetComponent<Interactables>();

        if (resourceManager == null && GameManager.Instance != null)
            resourceManager = GameManager.Instance.ResourceManager;

        if (interactable != null)
            interactable.EvtOnInteract.AddListener(Harvest);
        else
            Debug.LogWarning($"[HarvestableResource] Missing Interactables on {gameObject.name}.", this);
    }

    private void OnDestroy()
    {
        if (interactable != null)
            interactable.EvtOnInteract.RemoveListener(Harvest);
    }

    public void Harvest()
    {
        if (isHarvested) return;
        isHarvested = true;

        ResourceManager targetManager = resourceManager != null
            ? resourceManager
            : (GameManager.Instance != null ? GameManager.Instance.ResourceManager : null);

        if (targetManager == null)
        {
            Debug.LogWarning($"[HarvestableResource] Missing ResourceManager on {gameObject.name}.", this);
            Destroy(gameObject);
            return;
        }

        if (yields == null || yields.Count == 0)
        {
            Debug.LogWarning($"[HarvestableResource] No yields configured on {gameObject.name}.", this);
            Destroy(gameObject);
            return;
        }

        foreach (ResourceYield entry in yields)
        {
            if (entry.resourceData == null || entry.amount <= 0) continue;
            targetManager.HarvestResource(entry.resourceData, entry.amount);
        }

        Destroy(gameObject);
    }
}