using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(SpriteRenderer))]
public class MergeItem : MonoBehaviour
{
    public int Level { get; private set; }
    public bool IsMerging { get; private set; }
    public bool IsDropped { get; private set; }

    // Character art isn't a perfect circle (ears, horns, manes, wings), so a collider sized to
    // exactly match the visual diameter still lets those bits visually poke into a neighbor once
    // two items are resting circle-to-circle. Shrinking the collider a bit leaves room for the
    // decoration to overlap into empty space instead of into the neighbor's face.
    private const float ColliderShrinkFactor = 0.82f;

    private SpriteRenderer spriteRenderer;
    private CircleCollider2D circleCollider;
    private Rigidbody2D rb;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        circleCollider = GetComponent<CircleCollider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void Init(int level)
    {
        Level = level;
        IsMerging = false;
        IsDropped = false;
        MergeManager.LevelConfig config = MergeManager.Instance.GetLevelConfig(level);
        float targetDiameter = config.radius * 2f;
        float scale;
        float nativeDiameter;

        if (config.sprite != null)
        {
            spriteRenderer.sprite = config.sprite;
            spriteRenderer.color = Color.white;

            // Character art comes in at whatever native pixel size it was drawn at, so scale
            // relative to its own bounds instead of assuming a 1-unit sprite like the plain circle.
            // Each Character_Lv* sub-sprite is cropped to a square (padded with transparent margin
            // on its shorter axis at slice time - see the Character.png import settings) so a single
            // scale factor keeps level order visually monotonic with no per-level aspect-ratio skew.
            Vector2 nativeSize = config.sprite.bounds.size;
            nativeDiameter = Mathf.Sqrt(nativeSize.x * nativeSize.y);
            scale = nativeDiameter > 0f ? targetDiameter / nativeDiameter : 1f;
        }
        else
        {
            spriteRenderer.color = config.color;
            nativeDiameter = 1f;
            scale = targetDiameter;
        }

        transform.localScale = Vector3.one * scale;

        // A circle collider sized to the visual radius, not the sprite's detailed alpha outline.
        // The character art's tight outline (ears, horns, wings - all concave) auto-generates a
        // ~200-vertex PolygonCollider2D per item; several of those overlapping deeply at once
        // (e.g. right when a freshly-merged bigger item spawns on top of small neighbors) made the
        // physics solver chew through many expensive polygon-vs-polygon contacts per frame, and the
        // concave bits could mechanically snag each other instead of sliding apart. A circle keeps
        // merge contact behavior simple and predictable like the genre convention, and is one cheap
        // circle-circle test per pair regardless of how detailed the art gets.
        circleCollider.radius = (nativeDiameter / 2f) * ColliderShrinkFactor;

        circleCollider.enabled = false;
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    public void MarkDropped()
    {
        IsDropped = true;
        circleCollider.enabled = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        bool wasMerging = IsMerging;
        TryMergeWith(collision.gameObject);

        // Skip the thud when this contact just triggered a merge (the merge sound covers that
        // moment) and skip trivial resting contact so settling balls don't spam the sound.
        if (!wasMerging && !IsMerging && collision.relativeVelocity.magnitude > 0.5f && SoundManager.Instance != null)
            SoundManager.Instance.PlayObjectCollision();
    }

    // Enter alone can miss a pair that settles into contact without a clean "begin touching"
    // moment (e.g. nudged together by a third ball, or waking from sleep already touching).
    private void OnCollisionStay2D(Collision2D collision)
    {
        TryMergeWith(collision.gameObject);
    }

    private void TryMergeWith(GameObject other)
    {
        if (MergeManager.Instance.IsGameOver || !IsDropped || IsMerging) return;

        MergeItem otherItem = other.GetComponent<MergeItem>();
        if (otherItem == null || otherItem.Level != Level || otherItem.IsMerging || !otherItem.IsDropped) return;

        // Max-level items have nowhere higher to merge into - MergeManager.MergeItems already
        // treats that case as "no next level" and just clears the pair instead of spawning one,
        // so let them through instead of leaving two maxed-out items stuck sitting in contact.

        // Only the lower instance ID triggers the merge so the pair isn't processed twice.
        if (GetInstanceID() > otherItem.GetInstanceID()) return;

        IsMerging = true;
        otherItem.IsMerging = true;
        MergeManager.Instance.MergeItems(this, otherItem);
    }
}
