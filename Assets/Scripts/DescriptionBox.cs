using TMPro;
using UnityEngine;

public class DescriptionBox : MonoBehaviour
{
    [SerializeField] private GameObject parentBox;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;

    private void Start()
    {
        parentBox.SetActive(false);
    }
    public void Open(string name, string desc)
    {
        nameText.text = name;
        descriptionText.text = desc;
        parentBox.SetActive (true);
    }


}
