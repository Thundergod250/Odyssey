using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Global References")]
    public ObjectPooling objectPooling;
    public InputManager InputManager;
    public BaseInputs BaseInputs;
    public CursorManager CursorManager;
    public ClickInteractor ClickInteractor;
    public UIController UIController;
    public CameraMovement CameraMovement;
    public BuildPlacementController BuildPlacementController; 
    public ResourceManager ResourceManager;
    public BuildingManager BuildingManager;
    public BillboardManager BillboardManager;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
}