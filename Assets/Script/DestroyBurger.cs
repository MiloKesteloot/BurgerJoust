using System.Collections;
using UnityEngine;

// A flying ingredient. Skewered if it meets the player's stab hitbox; splats
// (and costs a star) if it touches any other part of the player.
public class DestroyBurger : MonoBehaviour
{
    public Rigidbody2D rb;

    [Tooltip("Destroyed once |x| goes past this (off screen).")]
    [SerializeField] private float despawnX = 12f;

    [Header("Splat")]
    [SerializeField] private float splatDuration = 0.3f;
    [SerializeField] private Color splatColor = new Color(0.8f, 0.1f, 0.1f, 1f);

    private bool done;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Called by BurgerRain right after spawning.
    public void Launch(Vector2 velocity)
    {
        rb.gravityScale = 0f;
        rb.linearVelocity = velocity;

        // Face the direction of travel.
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) sr.flipX = velocity.x < 0f;
    }

    void Update()
    {
        if (!done && Mathf.Abs(transform.position.x) > despawnX)
        {
            Destroy(gameObject);
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (done) return;

        if (other.CompareTag("Floor"))
        {
            // Bounce: send it back upward at the same angle.
            Vector2 v = rb.linearVelocity;
            if (v.y < 0f) rb.linearVelocity = new Vector2(v.x, -v.y);
            return;
        }

        PlayerJoust joust = other.GetComponentInParent<PlayerJoust>();
        if (joust == null) return;

        Collider2D self = GetComponent<Collider2D>();
        if (joust.IsHitbox(other) || joust.HitboxOverlaps(self))
        {
            Catch(joust);
        }
        else
        {
            Splat();
        }
    }

    private void Catch(PlayerJoust joust)
    {
        done = true;
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        foreach (Collider2D c in GetComponents<Collider2D>()) c.enabled = false;

        // Skewered food doesn't fly anymore.
        Transform wings = transform.Find("Wings");
        if (wings != null) Destroy(wings.gameObject);

        joust.Skewer(transform);

        if (OrderManager.Instance != null)
        {
            SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
            OrderManager.Instance.IngredientCaught(gameObject, sr != null ? sr.sprite : null);
        }
    }

    private void Splat()
    {
        done = true;
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        foreach (Collider2D c in GetComponents<Collider2D>()) c.enabled = false;

        if (StarManager.Instance != null) StarManager.Instance.LoseStar();

        StartCoroutine(SplatRoutine());
    }

    // Squash flat, tint, fade out, then destroy.
    private IEnumerator SplatRoutine()
    {
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        Vector3 startScale = transform.localScale;
        Vector3 flatScale = new Vector3(startScale.x * 1.6f, startScale.y * 0.3f, startScale.z);
        Color startColor = sr != null ? sr.color : Color.white;

        float t = 0f;
        while (t < splatDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / splatDuration);
            transform.localScale = Vector3.Lerp(startScale, flatScale, Mathf.Min(1f, k * 3f));
            if (sr != null)
            {
                Color c = Color.Lerp(startColor, splatColor, Mathf.Min(1f, k * 3f));
                c.a = 1f - k;
                sr.color = c;
            }
            yield return null;
        }

        Destroy(gameObject);
    }
}
