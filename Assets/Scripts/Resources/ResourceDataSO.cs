using UnityEngine;

[CreateAssetMenu(fileName = "NewResourceData", menuName = "ScriptableObject/Resource Data")]
public class ResourceDataSO : ScriptableObject
{
    [Header("Display Info")]
    [SerializeField] private Sprite picture;

    [Header("Defaults")]
    [SerializeField] private int startingAmount = 0;
    [SerializeField] private int maxAmount = -1; // -1 = uncapped

    public string ResourceName => name;
    public Sprite Picture => picture;
    public int StartingAmount => Mathf.Max(0, startingAmount);
    public int MaxAmount => maxAmount;
}