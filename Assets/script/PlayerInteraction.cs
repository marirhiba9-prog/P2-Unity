using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public float interactRange = 10f;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(
                Mouse.current.position.ReadValue()
            );
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, interactRange))
            {
                ClickableObject obj = hit.collider
                    .GetComponent<ClickableObject>();

                if (obj != null)
                {
                    obj.OnClicked();
                    DataLogger.Instance.LogClick(
                        hit.collider.gameObject.name
                    );
                }
            }
        }
    }
}