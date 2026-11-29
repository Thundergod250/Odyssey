using UnityEngine;

public class OneShotHarvestable : HarvestableBase
{
    private bool _consumed;

    protected override void OnInteracted()
    {
        if (_consumed) return;
        _consumed = true;

        GrantYields();
        Destroy(gameObject);
    }
}