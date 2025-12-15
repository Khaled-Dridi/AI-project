using UnityEngine;
public class CellVisuals : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Color hunterColor;
    public Color preyColor;
    public LayerMask hunterLayer;
    public LayerMask preyLayer;
    void Start()
    {

        if (((1 << gameObject.layer) & hunterLayer.value) != 0)
        {
            SetColor(hunterColor);
        }
        else if (((1 << gameObject.layer) & preyLayer.value) != 0)
        {
            SetColor(preyColor);
        }
    }
    public void SetColor(Color color)
    {
        spriteRenderer.color = color;
    }
}