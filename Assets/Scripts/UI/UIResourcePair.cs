using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIResourcePair : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text amountText;

    public void Setup(ResourceDataSO resource, int amount)
    {
        if (iconImage != null && resource != null)
            iconImage.sprite = resource.Picture;

        SetAmount(amount);
    }

    public void SetAmount(int amount)
    {
        if (amountText != null)
            amountText.text = amount.ToString();
    }
}
