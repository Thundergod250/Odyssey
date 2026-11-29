using System.Collections;
using UnityEngine;

public class LimitedHarvestable : HarvestableBase
{
    [Header("Limited Harvest Settings")]
    [SerializeField] private float harvestInterval = 1f;
    [SerializeField] private int totalCycles = 10;
    [SerializeField] private bool destroyWhenDepleted = true;

    private int _remainingCycles;
    private Coroutine _harvestRoutine;

    protected override void Awake()
    {
        base.Awake();
        _remainingCycles = Mathf.Max(0, totalCycles);
    }

    protected override void OnInteracted()
    {
        if (_remainingCycles <= 0) return;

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

        while (_remainingCycles > 0)
        {
            GrantYields();
            _remainingCycles--;

            if (_remainingCycles <= 0)
            {
                _harvestRoutine = null;
                if (destroyWhenDepleted)
                    Destroy(gameObject);
                yield break;
            }

            yield return wait;
        }
    }
}