using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIBuildingButton : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text newBadgeText;
    [SerializeField] private TMP_Text infoText;
    [SerializeField] private TMP_Text ownedText;

    private Button button;
    private StructureDataSO _structure;
    private BuildingManager _buildingManager;
    private Action<StructureDataSO> _onSelected;
    private bool _isSubscribed;

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        Subscribe(true);
        RefreshCounts();
    }

    private void OnDisable()
    {
        Subscribe(false);
    }

    public void Setup(StructureDataSO structure, BuildingManager buildingManager, Action<StructureDataSO> onSelected)
    {
        Subscribe(false);

        _structure = structure;
        _buildingManager = buildingManager;
        _onSelected = onSelected;

        if (_structure == null) return;

        if (iconImage != null)
        {
            iconImage.sprite = _structure.Picture;
            iconImage.enabled = _structure.Picture != null;
        }

        if (nameText != null)
            nameText.text = _structure.StructureName;

        if (infoText != null)
            infoText.text = _structure.Description;

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => _onSelected?.Invoke(_structure));
        }

        Subscribe(true);
        RefreshCounts();
    }

    public void RefreshCounts()
    {
        if (_structure == null) return;

        if (_buildingManager == null && GameManager.Instance != null)
            _buildingManager = GameManager.Instance.BuildingManager;

        int ownedCount = _buildingManager != null ? _buildingManager.GetCount(_structure) : 0;

        if (ownedText != null)
        {
            ownedText.text = _structure.MaxCount > 0
                ? $"Owned: {ownedCount}/{_structure.MaxCount}"
                : $"Owned: {ownedCount}";
        }

        if (newBadgeText != null)
            newBadgeText.gameObject.SetActive(ownedCount == 0);

        if (button != null && _buildingManager != null)
            button.interactable = _buildingManager.CanBuildMore(_structure);
    }

    private void Subscribe(bool enable)
    {
        if (_buildingManager == null && GameManager.Instance != null)
            _buildingManager = GameManager.Instance.BuildingManager;

        if (_buildingManager == null)
        {
            _isSubscribed = false;
            return;
        }

        if (enable && !_isSubscribed)
        {
            _buildingManager.OnStructureCountChanged += HandleStructureCountChanged;
            _isSubscribed = true;
        }
        else if (!enable && _isSubscribed)
        {
            _buildingManager.OnStructureCountChanged -= HandleStructureCountChanged;
            _isSubscribed = false;
        }
    }

    private void HandleStructureCountChanged(StructureDataSO changedStructure, int newCount, int delta)
    {
        if (changedStructure == _structure)
            RefreshCounts();
    }
}