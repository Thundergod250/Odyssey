using System.Collections;
using UnityEngine;

public class InfiniteHarvestable : HarvestableBase
{
    [Header("Infinite Harvest Settings")]
    [SerializeField] private float harvestDuration = 1.5f;

    private Coroutine _harvestRoutine;

    protected override void OnDisable()
    {
        base.OnDisable();
        StopHarvesting();
    }

    protected override void OnInteracted()
    {
        if (_harvestRoutine != null)
        {
            StopHarvesting();
            return;
        }

        _harvestRoutine = StartCoroutine(HarvestLoop());
    }

    private void StopHarvesting()
    {
        if (_harvestRoutine != null)
        {
            StopCoroutine(_harvestRoutine);
            _harvestRoutine = null;
        }
        SetProgress(0f);
        SetLoadingBarActive(false);
    }

    private IEnumerator HarvestLoop()
    {
        while (true)
        {
            yield return LoadHarvestRoutine(harvestDuration, GrantYields);
        }
    }
}