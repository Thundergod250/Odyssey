using UnityEngine;

public class BillboardTarget : MonoBehaviour
{
    private bool _isRegistered;

    private void OnEnable() => TryRegister();

    private void OnDisable() => TryUnregister();

    private void TryRegister()
    {
        if (_isRegistered) return;

        BillboardManager manager = ResolveManager();
        if (manager == null) return;

        manager.Register(transform);
        _isRegistered = true;
    }

    private void TryUnregister()
    {
        if (!_isRegistered) return;

        BillboardManager manager = ResolveManager();
        if (manager != null)
            manager.Unregister(transform);

        _isRegistered = false;
    }

    private BillboardManager ResolveManager()
    {
        if (GameManager.Instance != null && GameManager.Instance.BillboardManager != null)
            return GameManager.Instance.BillboardManager;

        Debug.LogWarning($"[BillboardTarget] Missing BillboardManager on {gameObject.name}.", this);
        return null;
    }
}