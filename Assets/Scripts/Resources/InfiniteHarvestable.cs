using System.Collections;
using UnityEngine;

public class InfiniteHarvestable : HarvestableBase
{
    [Header("Infinite Harvest Settings")]
    [SerializeField] private float harvestInterval = 1f;

    private Coroutine _harvestRoutine;

    protected override void OnInteracted()
    {
        if (_harvestRoutine != null)
        {
            StopCoroutine(_harvestRoutine);
            _harvestRoutine = null;
            return;
        }

        _harvestRoutine = StartCoroutine(HarvestLoop());
    }

    private IEnumerator HarvestLoop()
    {
        WaitForSeconds wait = new(Mathf.Max(0.05f, harvestInterval));

        while (true)
        {
            GrantYields();
            yield return wait;
        }
    }
}