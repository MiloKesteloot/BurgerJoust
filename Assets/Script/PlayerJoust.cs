using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Press the Jump action (Space) to stab the lance downward. For a short window a
// hitbox below the player is live; food it touches is skewered on the lance.
// Food that touches any other part of the player splats.
public class PlayerJoust : MonoBehaviour
{
    [Tooltip("The lance transform (the Joust child). Caught food is parented to it.")]
    [SerializeField] private Transform lance;

    [Header("Stab")]
    [SerializeField] private float stabDuration = 0.5f;
    [Tooltip("Seconds from pressing stab until you can stab again.")]
    [SerializeField] private float stabCooldown = 1f;
    [Tooltip("Width and depth of the hitbox below the player.")]
    [SerializeField] private Vector2 hitboxSize = new Vector2(0.6f, 1.2f);

    [Header("Thrust animation")]
    [Tooltip("Lance Z rotation while thrusting. 180 = tip pointing straight down.")]
    [SerializeField] private float thrustAngle = 180f;
    [Tooltip("World distance the lance shoots out toward its tip.")]
    [SerializeField] private float thrustDistance = 0.7f;
    [Tooltip("Seconds to reach full extension.")]
    [SerializeField] private float thrustOutTime = 0.08f;
    [Tooltip("Seconds at the end of the stab spent pulling back.")]
    [SerializeField] private float retractTime = 0.15f;

    [Header("Skewer stack")]
    [Tooltip("World distance along the lance from its pivot to the first caught item.")]
    [SerializeField] private float stackStart = 0.6f;
    [SerializeField] private float stackSpacing = 0.25f;

    public bool IsStabbing => Time.time < stabEndTime;

    private InputAction stabAction;
    private BoxCollider2D hitbox;
    private float stabEndTime = -1f;
    private float nextStabTime;
    private Vector3 lanceRestPos;
    private Quaternion lanceRestRot;
    private Collider2D[] lanceColliders = new Collider2D[0];
    private readonly List<Transform> skewered = new List<Transform>();

    private void Awake()
    {
        if (lance == null)
        {
            GameObject tagged = FindTaggedChild("Joust");
            if (tagged != null) lance = tagged.transform;
        }
        if (lance != null)
        {
            lanceRestPos = lance.localPosition;
            lanceRestRot = lance.localRotation;
            lanceColliders = lance.GetComponents<Collider2D>();
        }

        // Build the stab hitbox under the player's feet.
        float feetY = -0.5f;
        if (TryGetComponent(out BoxCollider2D body)) feetY = body.offset.y - body.size.y * 0.5f;

        GameObject go = new GameObject("StabHitbox");
        go.transform.SetParent(transform, false);
        hitbox = go.AddComponent<BoxCollider2D>();
        hitbox.isTrigger = true;
        // hitboxSize is in world units; the collider lives in the player's (scaled) space.
        Vector3 s = transform.lossyScale;
        Vector2 localSize = new Vector2(hitboxSize.x / Mathf.Abs(s.x), hitboxSize.y / Mathf.Abs(s.y));
        hitbox.size = localSize;
        hitbox.offset = new Vector2(0f, feetY - localSize.y * 0.5f);
        hitbox.enabled = false;
    }

    private void Start()
    {
        stabAction = InputSystem.actions.FindAction("Jump");
        // Enable explicitly: with Domain Reload off, project-wide actions aren't always enabled yet.
        stabAction?.Enable();

        SpriteRenderer lanceSprite = lance != null ? lance.GetComponent<SpriteRenderer>() : null;
        SpearHint.Show(lanceSprite != null ? lanceSprite.sprite : null);
    }

    private void Update()
    {
        if (stabAction != null && stabAction.WasPressedThisFrame() && Time.time >= nextStabTime)
        {
            stabEndTime = Time.time + stabDuration;
            nextStabTime = Time.time + stabCooldown;
        }

        bool stabbing = IsStabbing;
        hitbox.enabled = stabbing;
        // The lance only has a hitbox mid-stab, so food can't splat on it otherwise.
        foreach (Collider2D c in lanceColliders) c.enabled = stabbing;
        AnimateThrust();

        SpearHint.SetReady(Time.time >= nextStabTime);
    }

    // Snap the lance to point straight down and thrust it downward, hold,
    // then pull it back to its rest pose.
    private void AnimateThrust()
    {
        if (lance == null) return;

        float extend = 0f;
        if (IsStabbing)
        {
            float elapsed = stabDuration - (stabEndTime - Time.time);
            float remaining = stabEndTime - Time.time;
            if (elapsed < thrustOutTime)
            {
                float k = elapsed / thrustOutTime;
                extend = 1f - (1f - k) * (1f - k); // ease out: snappy jab
            }
            else if (remaining < retractTime)
            {
                extend = remaining / retractTime;
            }
            else
            {
                extend = 1f;
            }
        }

        // Snap straight down for the whole stab, back to the resting angle otherwise.
        lance.localRotation = IsStabbing ? Quaternion.Euler(0f, 0f, thrustAngle) : lanceRestRot;

        Transform parent = lance.parent;
        Vector3 restWorld = parent != null ? parent.TransformPoint(lanceRestPos) : lanceRestPos;
        lance.position = restWorld + Vector3.down * (thrustDistance * extend);
    }

    // The stab hitbox and the (stabbing) lance both skewer food.
    public bool IsHitbox(Collider2D col) => col == hitbox || System.Array.IndexOf(lanceColliders, col) >= 0;

    // True if this food overlaps the live stab hitbox. Used so a stab wins over
    // a body hit when the food touches both at once.
    public bool HitboxOverlaps(Collider2D food)
    {
        return IsStabbing && hitbox.enabled && food != null && hitbox.Distance(food).isOverlapped;
    }

    // Skewer the food onto the lance, kebab style: newest item at the tip.
    public void Skewer(Transform food)
    {
        skewered.RemoveAll(t => t == null);

        if (lance == null)
        {
            food.SetParent(transform, true);
            return;
        }

        food.SetParent(lance, true);
        skewered.Insert(0, food);
        for (int i = 0; i < skewered.Count; i++)
        {
            skewered[i].position = lance.position + lance.up * (stackStart - i * stackSpacing);
        }
    }

    private GameObject FindTaggedChild(string tag)
    {
        foreach (Transform t in GetComponentsInChildren<Transform>(true))
        {
            if (t != transform && t.CompareTag(tag)) return t.gameObject;
        }
        return null;
    }
}
