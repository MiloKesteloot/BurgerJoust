using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Tracks the player's stars. Losing the last one shows the game over screen.
public class StarManager : MonoBehaviour
{
    public static StarManager Instance { get; private set; }

    [Tooltip("Star images, left to right. The starting star count equals the number of images.")]
    [SerializeField] private List<Image> starImages = new List<Image>();
    [Tooltip("Optional: sprite for a lost star. If empty, lost stars are hidden.")]
    [SerializeField] private Sprite emptyStarSprite;

    [Header("Lose-star flash")]
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private int flashCount = 4;
    [Tooltip("Seconds for each on and each off phase of a flash.")]
    [SerializeField] private float flashInterval = 0.1f;

    private int stars;
    private bool gameOver;
    private Color[] originalColors;
    private Sprite[] originalSprites;
    private Coroutine flashRoutine;

    private void Awake()
    {
        Instance = this;
        stars = starImages.Count;
        originalColors = new Color[starImages.Count];
        originalSprites = new Sprite[starImages.Count];
        for (int i = 0; i < starImages.Count; i++)
        {
            originalColors[i] = starImages[i].color;
            originalSprites[i] = starImages[i].sprite;
        }
    }

    // Restores one star, up to the starting count.
    public void GainStar()
    {
        if (gameOver || stars >= starImages.Count) return;

        Image regained = starImages[stars]; // refill from the left
        regained.sprite = originalSprites[stars];
        regained.enabled = true;
        stars++;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void LoseStar()
    {
        if (gameOver || stars <= 0) return;

        // Immunity frames: no further star loss while the stars are still flashing.
        if (flashRoutine != null) return;

        stars--;
        Image lost = starImages[stars]; // remove from the right
        if (emptyStarSprite != null) lost.sprite = emptyStarSprite;
        else lost.enabled = false;

        // Flash stars red
        flashRoutine = StartCoroutine(Flash());

        if (stars <= 0)
        {
            gameOver = true;
            GameOverScreen.Show();
        }
    }

    private IEnumerator Flash()
    {
        for (int i = 0; i < flashCount; i++)
        {
            SetStarColors(true);
            yield return new WaitForSecondsRealtime(flashInterval);
            SetStarColors(false);
            yield return new WaitForSecondsRealtime(flashInterval);
        }
        flashRoutine = null;
    }

    private void SetStarColors(bool red)
    {
        for (int i = 0; i < starImages.Count; i++)
            starImages[i].color = red ? flashColor : originalColors[i];
    }
}
