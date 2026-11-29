using System.Collections.Generic;
using UnityEngine;

public class BillboardManager : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private bool lockYAxis = false;

    private readonly List<Transform> _activeTargets = new();

    private void Awake() => ResolveCamera();

    public void Register(Transform target)
    {
        if (target != null && !_activeTargets.Contains(target))
            _activeTargets.Add(target);
    }

    public void Unregister(Transform target)
    {
        if (target != null)
            _activeTargets.Remove(target);
    }

    private void LateUpdate()
    {
        if (_activeTargets.Count == 0) return;

        if (targetCamera == null || !targetCamera.isActiveAndEnabled)
            targetCamera = Camera.main;

        if (targetCamera == null) return;

        Vector3 camPos = targetCamera.transform.position;
        Vector3 camUp = targetCamera.transform.up;

        for (int i = _activeTargets.Count - 1; i >= 0; i--)
        {
            Transform t = _activeTargets[i];
            if (t == null)
            {
                _activeTargets.RemoveAt(i);
                continue;
            }

            if (!t.gameObject.activeInHierarchy) continue;

            Vector3 dir = t.position - camPos;
            if (lockYAxis)
                dir.y = 0f;

            if (dir.sqrMagnitude > 0.0001f)
                t.rotation = Quaternion.LookRotation(dir.normalized, lockYAxis ? Vector3.up : camUp);
        }
    }

    private void ResolveCamera()
    {
        if (targetCamera == null || !targetCamera.isActiveAndEnabled)
            targetCamera = Camera.main;
    }
}