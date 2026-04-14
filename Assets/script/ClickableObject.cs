using UnityEngine;

public class ClickableObject : MonoBehaviour
{
    private Renderer rend;
    private Color originalColor;

    void Start()
    {
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color;
    }

    public void OnClicked()
    {
        Color newColor = new Color(
            Random.value,
            Random.value,
            Random.value
        );
        rend.material.color = newColor;
        Debug.Log("Objet cliqué : " + gameObject.name);
    }
}