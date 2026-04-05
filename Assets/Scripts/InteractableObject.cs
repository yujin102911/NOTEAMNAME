using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    public GameObject interactionUI;

    private void Start()
    {
        if (interactionUI != null)
            interactionUI.SetActive(false);
    }

    public void ShowUI(bool show)
    {
        if (interactionUI != null)
            interactionUI.SetActive(show);
    }

    public void Interact()
    {
        Debug.Log(gameObject.name + "과 상호작용했습니다!");
    }
}
