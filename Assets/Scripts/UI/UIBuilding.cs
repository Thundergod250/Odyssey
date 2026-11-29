using UnityEngine;
using UnityEngine.UI;

public class UIBuilding : UIPanel
{
    [SerializeField] private Button buildButton;
    [SerializeField] private BuildPlacementController placementController;
    [SerializeField] private UIController uiController;

    private void Awake()
    {
        if (uiController == null && GameManager.Instance != null)
            uiController = GameManager.Instance.UIController;
    }

    private void OnEnable()
    {
        if (buildButton != null)
            buildButton.onClick.AddListener(HandleBuildButtonClicked);
    }

    private void OnDisable()
    {
        if (buildButton != null)
            buildButton.onClick.RemoveListener(HandleBuildButtonClicked);
    }

    private void HandleBuildButtonClicked()
    {
        if (placementController != null)
            placementController.StartPlacement();
        else
            Debug.LogWarning("[UIBuilding] BuildPlacementController reference is missing.", this);

        UIController activeUI = uiController != null
            ? uiController
            : (GameManager.Instance != null ? GameManager.Instance.UIController : null);

        if (activeUI != null)
            activeUI.CloseAllUI(this, keepCameraLocked: true);
    }
}