using UnityEngine;

[CreateAssetMenu(fileName = "NewStructureData", menuName = "ScriptableObject/Structure Data")]
public class StructureDataSO : ScriptableObject
{
    [Header("Display Info")]
    [SerializeField] private Sprite picture;
    [TextArea(2, 5)]
    [SerializeField] private string description;

    [Header("Build Limits & Prefab")]
    [SerializeField] private int maxCount = -1; // -1 = uncapped
    [SerializeField] private GameObject prefab;

    public string StructureName => name;
    public Sprite Picture => picture;
    public string Description => description;
    public int MaxCount => maxCount;
    public GameObject Prefab => prefab;
}