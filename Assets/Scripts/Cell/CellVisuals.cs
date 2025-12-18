using UnityEngine;
public class CellVisuals : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Color hunterColor;
    public Color preyColor;
    [Header("Selection Highlight")]
    public Color highlightColor = Color.white;
    private Color _baseColor;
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
        _baseColor = color;
    }

    public void SetHighlighted(bool highlighted)
    {
        if (spriteRenderer == null)
            return;

        spriteRenderer.color = highlighted ? highlightColor : _baseColor;
    }
}