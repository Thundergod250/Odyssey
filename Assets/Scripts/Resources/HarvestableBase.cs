using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class HarvestableBase : MonoBehaviour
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

    protected Interactables Interactable { get; private set; }
    protected ResourceManager ResourceManager { get; private set; }

    protected virtual void Awake()
    {
        Interactable = GetComponent<Interactables>();

        if (GameManager.Instance != null)
            ResourceManager = GameManager.Instance.ResourceManager;

        if (ResourceManager == null)
            ResourceManager = FindAnyObjectByType<ResourceManager>();

        if (Interactable != null)
            Interactable.EvtOnInteract.AddListener(OnInteracted);
        else
            Debug.LogWarning($"[{GetType().Name}] Missing Interactables on {gameObject.name}.", this);
    }

    protected virtual void OnDestroy()
    {
        if (Interactable != null)
            Interactable.EvtOnInteract.RemoveListener(OnInteracted);
    }

    protected abstract void OnInteracted();

    protected void GrantYields()
    {
        if (ResourceManager == null || yields == null || yields.Count == 0) return;

        foreach (ResourceYield entry in yields)
        {
            if (entry.resourceData == null || entry.amount <= 0) continue;
            ResourceManager.HarvestResource(entry.resourceData, entry.amount);
        }
    }
}