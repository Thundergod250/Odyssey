using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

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

    [Header("Overworld UI")]
    [SerializeField] private GameObject loadingBarRoot;
    [SerializeField] private Image fillRadial;

    [Header("Harvest Progress (0 to 1)")]
    [SerializeField] public float harvestProgress;

    protected Interactables Interactable { get; private set; }
    protected ResourceManager ResourceManager { get; private set; }

    protected virtual void Start()
    {
        Interactable = GetComponent<Interactables>();

        if (GameManager.Instance != null)
            ResourceManager = GameManager.Instance.ResourceManager;

        if (Interactable != null)
            Interactable.EvtOnInteract.AddListener(OnInteracted);
        else
            Debug.LogWarning($"[{GetType().Name}] Missing Interactables on {gameObject.name}.", this);

        SetLoadingBarActive(false);
        SetProgress(0f);
    }

    protected virtual void OnDisable()
    {
        SetProgress(0f);
        SetLoadingBarActive(false);
    }

    protected virtual void OnDestroy()
    {
        if (Interactable != null)
            Interactable.EvtOnInteract.RemoveListener(OnInteracted);
    }

    protected abstract void OnInteracted();

    protected void SetLoadingBarActive(bool active)
    {
        if (loadingBarRoot != null && loadingBarRoot.activeSelf != active)
            loadingBarRoot.SetActive(active);
    }

    protected void SetProgress(float value)
    {
        harvestProgress = Mathf.Clamp01(value);
        if (fillRadial != null)
            fillRadial.fillAmount = harvestProgress;
    }

    protected IEnumerator LoadHarvestRoutine(float duration, Action onCompleted)
    {
        SetLoadingBarActive(true);
        SetProgress(0f);

        float safeDuration = Mathf.Max(0.01f, duration);
        float elapsed = 0f;

        while (elapsed < safeDuration)
        {
            elapsed += Time.deltaTime;
            SetProgress(elapsed / safeDuration);
            yield return null;
        }

        SetProgress(1f);
        onCompleted?.Invoke();
        SetProgress(0f);
    }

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