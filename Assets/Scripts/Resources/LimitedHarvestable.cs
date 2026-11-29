using System.Collections;
using UnityEngine;

public class LimitedHarvestable : HarvestableBase
{
    [Header("Limited Harvest Settings")]
    [SerializeField] private float harvestDuration = 1.5f;
    [SerializeField] private int totalCycles = 10;
    [SerializeField] private bool destroyWhenDepleted = true;

    private int _remainingCycles;
    private Coroutine _harvestRoutine;

    protected override void Start()
    {
        base.Start();
        _remainingCycles = Mathf.Max(0, totalCycles);
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        StopHarvesting();
    }

    protected override void OnInteracted()
    {
        if (_remainingCycles <= 0) return;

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
        while (_remainingCycles > 0)
        {
            yield return LoadHarvestRoutine(harvestDuration, () =>
            {
                GrantYields();
                _remainingCycles--;
            });

            if (_remainingCycles <= 0)
            {
                _harvestRoutine = null;
                harvestProgress = 0f;

                if (destroyWhenDepleted)
                    Destroy(gameObject);

                yield break;
            }
        }

        _harvestRoutine = null;
        SetProgress(0f);
        SetLoadingBarActive(false);

        if (destroyWhenDepleted)
            Destroy(gameObject);
    }
}