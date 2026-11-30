using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIBuilding : UIPanel
{
    [Header("Tabs & Container")]
    [SerializeField] private Button powerTabButton;
    [SerializeField] private Button housingTabButton;
    [SerializeField] private Button productionTabButton;
    [SerializeField] private Button defenseTabButton;
    [SerializeField] private Transform buttonsContainer;
    [SerializeField] private UIBuildingButton buttonPrefab;

    [Header("Controllers")]
    [SerializeField] private UIController uiController;
    private BuildPlacementController placementController;
    private BuildingManager buildingManager;

    private readonly List<GameObject> _spawnedButtons = new();
    private readonly List<StructureDataSO> _cachedStructures = new();
    private BuildingCategory _currentCategory = BuildingCategory.Power;

    private void Awake()
    {
        ResolveReferences();

        if (buttonPrefab != null && buttonPrefab.transform.parent == buttonsContainer)
            buttonPrefab.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        ResolveReferences();
        BindTabs(true);
        RefreshStructuresFromManager();
        SelectCategory(_currentCategory);
    }

    private void OnDisable()
    {
        BindTabs(false);
    }

    private void Update()
    {
        if (placementController == null || uiController == null || buildingManager == null)
        {
            ResolveReferences();
            if (buildingManager != null && _cachedStructures.Count == 0)
            {
                RefreshStructuresFromManager();
                RebuildButtonsForCategory(_currentCategory);
            }
        }
    }

    private void ResolveReferences()
    {
        if (GameManager.Instance == null) return;

        if (placementController == null)
            placementController = GameManager.Instance.BuildPlacementController;

        if (uiController == null)
            uiController = GameManager.Instance.UIController;

        if (buildingManager == null)
            buildingManager = GameManager.Instance.BuildingManager;
    }

    public void SetStructures(IEnumerable<StructureDataSO> structures)
    {
        _cachedStructures.Clear();
        if (structures != null)
            _cachedStructures.AddRange(structures);

        if (gameObject.activeInHierarchy)
            RebuildButtonsForCategory(_currentCategory);
    }

    private void RefreshStructuresFromManager()
    {
        if (buildingManager == null) return;
        SetStructures(buildingManager.AvailableStructures);
    }

    private void BindTabs(bool bind)
    {
        if (bind)
        {
            if (powerTabButton != null) powerTabButton.onClick.AddListener(() => SelectCategory(BuildingCategory.Power));
            if (housingTabButton != null) housingTabButton.onClick.AddListener(() => SelectCategory(BuildingCategory.Housing));
            if (productionTabButton != null) productionTabButton.onClick.AddListener(() => SelectCategory(BuildingCategory.Production));
            if (defenseTabButton != null) defenseTabButton.onClick.AddListener(() => SelectCategory(BuildingCategory.Defense));
        }
        else
        {
            if (powerTabButton != null) powerTabButton.onClick.RemoveAllListeners();
            if (housingTabButton != null) housingTabButton.onClick.RemoveAllListeners();
            if (productionTabButton != null) productionTabButton.onClick.RemoveAllListeners();
            if (defenseTabButton != null) defenseTabButton.onClick.RemoveAllListeners();
        }
    }

    public void SelectCategory(BuildingCategory category)
    {
        _currentCategory = category;
        RefreshStructuresFromManager();
        RebuildButtonsForCategory(category);
    }

    private void RebuildButtonsForCategory(BuildingCategory category)
    {
        if (buttonsContainer == null || buttonPrefab == null) return;

        for (int i = _spawnedButtons.Count - 1; i >= 0; i--)
        {
            if (_spawnedButtons[i] != null)
                Destroy(_spawnedButtons[i]);
        }
        _spawnedButtons.Clear();

        foreach (StructureDataSO structure in _cachedStructures)
        {
            if (structure == null || structure.Category != category) continue;

            UIBuildingButton card = Instantiate(buttonPrefab, buttonsContainer);
            card.gameObject.SetActive(true);
            card.name = $"BuildingBtn_{structure.StructureName}";
            card.Setup(structure, buildingManager, HandleStructureSelected);

            _spawnedButtons.Add(card.gameObject);
        }
    }

    private void HandleStructureSelected(StructureDataSO structure)
    {
        ResolveReferences();

        if (placementController != null)
            placementController.StartPlacement(structure);
        else
            Debug.LogWarning("[UIBuilding] BuildPlacementController reference is missing.", this);

        if (uiController != null)
            uiController.CloseAllUI(this, keepCameraLocked: true);
    }
}