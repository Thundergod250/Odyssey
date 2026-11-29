using UnityEngine;

public class BaseInputs : MonoBehaviour
{
    [SerializeField] private InputManager inputManager;
    [SerializeField] private BuildPlacementController placementController;

    private UIController uiController;

    private void Awake()
    {
        uiController = GameManager.Instance.UIController; 
    }

    private void Start()
    {
        if (inputManager != null)
        {
            inputManager.OnBuild.AddListener(OnBuildButtonPressed);
            inputManager.OnRightClick.AddListener(OnRightClickPressed);
            inputManager.OnEscape.AddListener(OnEscapeButtonPressed);
        }
        else
        {
            Debug.LogWarning("[BaseInputs] InputManager reference is missing.");
        }
    }

    private void OnDestroy()
    {
        if (inputManager != null)
        {
            inputManager.OnBuild.RemoveListener(OnBuildButtonPressed);
            inputManager.OnRightClick.RemoveListener(OnRightClickPressed);
            inputManager.OnEscape.RemoveListener(OnEscapeButtonPressed);
        }
    }

    private void OnBuildButtonPressed()
    {
        if (placementController != null && placementController.IsPlacing)
        {
            // Return to building selection while keeping camera movement locked
            placementController.ExitBuildMode(enableCameraMovement: false);

            if (uiController != null)
                uiController.OpenUI<UIBuilding>(this);
            else
                Debug.LogWarning("[BaseInputs] UIController reference is missing.", this);

            return;
        }

        if (uiController != null)
            uiController.ToggleUI<UIBuilding>(this);
        else
            Debug.LogWarning("[BaseInputs] UIController reference is missing.", this);
    }

    private void OnRightClickPressed()
    {
        if (placementController != null && placementController.IsPlacing)
            placementController.ExitBuildMode(enableCameraMovement: true);
    }

    private void OnEscapeButtonPressed()
    {
        if (placementController != null)
            placementController.ExitBuildMode(enableCameraMovement: true);

        if (uiController != null)
            uiController.CloseAllUI(this);
        else
            Debug.LogWarning("[BaseInputs] UIController reference is missing.", this);
    }
}