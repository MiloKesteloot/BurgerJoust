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
        PoseLance(stabbing);
    }

    // Flip the lance to point down while stabbing, back up otherwise.
    private void PoseLance(bool down)
    {
        if (lance == null) return;
        if (down)
        {
            lance.localPosition = new Vector3(lanceRestPos.x, -lanceRestPos.y, lanceRestPos.z);
            lance.localRotation = lanceRestRot * Quaternion.Euler(0f, 0f, 180f);
        }
        else
        {
            lance.localPosition = lanceRestPos;
            lance.localRotation = lanceRestRot;
        }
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
