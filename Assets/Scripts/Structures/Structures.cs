using UnityEngine;

public class Structures : MonoBehaviour
{
    [Header("Data & Interaction")]
    [SerializeField] private StructureDataSO structureData;
    [SerializeField] private Interactables interactable;

    private bool isRegistered;

    public StructureDataSO StructureData => structureData;

    private void Awake()
    {
        if (interactable == null)
            interactable = GetComponent<Interactables>();

        if (interactable != null)
            interactable.EvtOnInteract.AddListener(StructureDebug);
        else
            Debug.LogWarning($"[Structures] Missing Interactables on {gameObject.name}.", this);
    }

    private void OnEnable()
    {
        RegisterStructure();
    }

    private void OnDisable()
    {
        UnregisterStructure();
    }

    private void OnDestroy()
    {
        if (interactable != null)
            interactable.EvtOnInteract.RemoveListener(StructureDebug);

        UnregisterStructure();
    }

    private void RegisterStructure()
    {
        if (isRegistered || structureData == null) return;

        BuildingManager manager = ResolveBuildingManager();
        if (manager == null) return;

        manager.RegisterStructure(structureData);
        isRegistered = true;
    }

    private void UnregisterStructure()
    {
        if (!isRegistered || structureData == null) return;

        BuildingManager manager = ResolveBuildingManager();
        if (manager != null)
            manager.UnregisterStructure(structureData);

        isRegistered = false;
    }

    private BuildingManager ResolveBuildingManager()
    {
        if (GameManager.Instance != null && GameManager.Instance.BuildingManager != null)
            return GameManager.Instance.BuildingManager;

        return FindAnyObjectByType<BuildingManager>();
    }

    public void StructureDebug()
    {
        if (GameManager.Instance != null && GameManager.Instance.UIController != null)
            GameManager.Instance.UIController.OpenUI<UIBuilding>();
    }
}