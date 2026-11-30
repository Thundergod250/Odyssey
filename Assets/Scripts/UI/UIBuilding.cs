using UnityEngine;
using UnityEngine.UI;

public class UIBuilding : UIPanel
{
    [SerializeField] private Button buildButton;
    [SerializeField] private UIController uiController;
    private BuildPlacementController placementController;

    private void Awake() => ResolveReferences();

    private void OnEnable()
    {
        ResolveReferences();

        if (buildButton != null)
            buildButton.onClick.AddListener(HandleBuildButtonClicked);
    }

    private void OnDisable()
    {
        if (buildButton != null)
            buildButton.onClick.RemoveListener(HandleBuildButtonClicked);
    }

    private void Update()
    {
        if (placementController == null || uiController == null)
        {
            ResolveReferences();
        }
    }

    private void ResolveReferences()
    {
        if (GameManager.Instance == null) return;

        if (placementController == null)
            placementController = GameManager.Instance.BuildPlacementController;

        if (uiController == null)
            uiController = GameManager.Instance.UIController;
    }

    private void HandleBuildButtonClicked()
    {
        ResolveReferences();

        if (placementController != null)
            placementController.StartPlacement();
        else
            Debug.LogWarning("[UIBuilding] BuildPlacementController reference is missing.", this);

        if (uiController != null)
            uiController.CloseAllUI(this, keepCameraLocked: true);
    }
}