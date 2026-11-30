using System.Collections;
using UnityEngine;

public class OneShotHarvestable : HarvestableBase
{
    [Header("One-Shot Harvest Settings")]
    [SerializeField] private float harvestDuration = 2f;

    private Coroutine _loadRoutine;
    private bool _consumed;

    protected override void OnDisable()
    {
        base.OnDisable();
        StopLoad();
    }

    protected override void OnInteracted()
    {
        if (_consumed) return;

        if (_loadRoutine != null)
        {
            StopLoad();
            return;
        }

        _loadRoutine = StartCoroutine(HarvestOnceRoutine());
    }

    private void StopLoad()
    {
        if (_loadRoutine != null)
        {
            StopCoroutine(_loadRoutine);
            _loadRoutine = null;
        }

        SetProgress(0f);
        SetLoadingBarActive(false);
    }

    private IEnumerator HarvestOnceRoutine()
    {
        yield return LoadHarvestRoutine(harvestDuration, () =>
        {
            _consumed = true;
            GrantYields();
        });

        _loadRoutine = null;

        if (_consumed)
            Destroy(gameObject);
        else
            SetLoadingBarActive(false);
    }
}