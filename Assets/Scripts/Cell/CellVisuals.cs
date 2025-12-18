using UnityEngine;

/// <summary>
/// Handles visual representation of cells.
/// Colors are based on species (hunter=red, prey=green) plus genome signature (blue channel).
/// Eyes are added as child sprites facing forward.
/// </summary>
public class CellVisuals : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Color hunterColor;
    public Color preyColor;
    public LayerMask hunterLayer;
    public LayerMask preyLayer;

    [Header("Eye Sprites")]
    [Tooltip("Eye sprite for hunters (cat eyes)")]
    public Sprite hunterEyesSprite;
    [Tooltip("Eye sprite for prey (cartoon eyes)")]
    public Sprite preyEyesSprite;
    [Tooltip("Size of eyes (1.0 = same size as sprite, 2.0 = double)")]
    [Range(0.5f, 5f)]
    public float eyeScale = 2f;
    [Tooltip("How far forward the eyes are positioned (0 = center, 0.3 = near edge)")]
    [Range(0f, 0.5f)]
    public float eyeForwardOffset = 0.2f;

    private bool isHunter;
    private bool genomeColorApplied = false;
    private SpriteRenderer eyesRenderer;

    void Awake()
    {
        // Determine if this cell is a hunter or prey based on layer
        // Do this in Awake so it's ready before any Start() calls
        isHunter = ((1 << gameObject.layer) & hunterLayer.value) != 0;

        // Create eyes
        CreateEyes();
    }

    void Start()
    {
        // Only set default color if genome color hasn't been applied yet
        // This handles the case where SetGenomeColor was called before Start
        if (!genomeColorApplied)
        {
            if (isHunter)
            {
                SetColor(hunterColor);
            }
            else if (((1 << gameObject.layer) & preyLayer.value) != 0)
            {
                SetColor(preyColor);
            }
        }
    }

    /// <summary>
    /// Creates eye sprite as a child object, positioned forward and small.
    /// </summary>
    private void CreateEyes()
    {
        // Select the appropriate eye sprite
        Sprite eyeSprite = isHunter ? hunterEyesSprite : preyEyesSprite;

        if (eyeSprite == null) return;

        // Create child GameObject for eyes
        GameObject eyesObj = new GameObject("Eyes");
        eyesObj.transform.SetParent(transform);

        // Position eyes forward (local Y is forward/up direction)
        eyesObj.transform.localPosition = new Vector3(0f, eyeForwardOffset, 0f);
        eyesObj.transform.localRotation = Quaternion.identity;
        eyesObj.transform.localScale = new Vector3(eyeScale, eyeScale, 1f);

        // Add and configure SpriteRenderer
        eyesRenderer = eyesObj.AddComponent<SpriteRenderer>();
        eyesRenderer.sprite = eyeSprite;
        eyesRenderer.sortingOrder = spriteRenderer != null ? spriteRenderer.sortingOrder + 1 : 1;

        // Match sorting layer with body
        if (spriteRenderer != null)
        {
            eyesRenderer.sortingLayerID = spriteRenderer.sortingLayerID;
        }
    }

    public void SetColor(Color color)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = color;
        }
    }

    /// <summary>
    /// Set color based on species and genome blue value.
    /// Hunters: Red (R=1, G=0) + Blue varies with genome
    /// Prey: Green (R=0, G=1) + Blue varies with genome
    /// This creates visual "tribes" where related entities have similar colors.
    /// </summary>
    /// <param name="blueValue">Genome color signature (0-1 range)</param>
    public void SetGenomeColor(float blueValue)
    {
        // Re-check isHunter in case Awake hasn't run yet
        if (!genomeColorApplied)
        {
            isHunter = ((1 << gameObject.layer) & hunterLayer.value) != 0;
        }

        Color color;
        if (isHunter)
        {
            // Hunter: Red base + Blue from genome
            color = new Color(1f, 0f, blueValue);
        }
        else
        {
            // Prey: Green base + Blue from genome
            color = new Color(0f, 1f, blueValue);
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = color;
        }

        genomeColorApplied = true;
        Debug.Log($"[CellVisuals] {gameObject.name} genome color applied: {color} (blue={blueValue:F3}, isHunter={isHunter})");
    }
}
