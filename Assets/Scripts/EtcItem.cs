using UnityEngine;
using TMPro;

public class EtcItem : MonoBehaviour, IInteractable
{
    public GameObject uiElement;
    public TextMeshProUGUI DescriptionText;
    public string Description;

    public void ShowUI(bool show) => uiElement.SetActive(show);

    public void Interact()
    {
        DescriptionText.text = Description;
    }
}
