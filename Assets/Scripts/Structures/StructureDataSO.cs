using UnityEngine;

public enum BuildingCategory
{
    Power,
    Housing,
    Production,
    Defense
}

[CreateAssetMenu(fileName = "NewStructureData", menuName = "ScriptableObject/Structure Data")]
public class StructureDataSO : ScriptableObject
{
    [Header("Display Info")]
    [SerializeField] private BuildingCategory category = BuildingCategory.Power;
    [SerializeField] private Sprite picture;
    [TextArea(2, 5)]
    [SerializeField] private string description;

    [Header("Build Limits & Prefabs")]
    [SerializeField] private int maxCount = -1; // -1 = uncapped
    [SerializeField] private GameObject ghostPrefab;
    [SerializeField] private GameObject prefab;

    public BuildingCategory Category => category;
    public string StructureName => name;
    public Sprite Picture => picture;
    public string Description => description;
    public int MaxCount => maxCount;
    public GameObject GhostPrefab => ghostPrefab;
    public GameObject Prefab => prefab;
}