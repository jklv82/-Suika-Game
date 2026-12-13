using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DropController : MonoBehaviour
{
    [SerializeField] private Transform spawnRow;
    [SerializeField] private float minX = -2.5f;
    [SerializeField] private float maxX = 2.5f;
    [SerializeField] private float dropCooldown = 0.6f;
    [SerializeField] private Image nextBallIcon;

    [Header("Drop Guide")]
    [SerializeField] private SpriteRenderer dropGuide;
    [SerializeField] private float floorY = -3.49f;
    [SerializeField] private float guideGrowDuration = 0.15f;

    private MergeItem heldItem;
    private float cooldownTimer;
    private int upcomingLevel;

    private float holdElapsed;
    private float guideNativeHeight;
    private static readonly RaycastHit2D[] GuideCastResults = new RaycastHit2D[4];

    private void Start()
    {
        RollUpcoming();

        if (dropGuide != null && dropGuide.sprite != null)
        {
            guideNativeHeight = dropGuide.sprite.bounds.size.y;
            SetGuideVisible(false);
        }
    }

    private void Update()
    {
        if (MergeManager.Instance.IsGameOver || PauseController.IsPaused || Time.timeScale == 0f) return;

        if (heldItem != null)
            UpdateHeldPosition();

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
            return;
        }

        // Pointer.current (rather than Mouse.current) covers touch and pen as well as mouse -
        // without this, dropping worked in desktop testing but never registered on a real phone.
        bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        bool isPressed = Pointer.current != null && Pointer.current.press.isPressed;
        bool pressedThisFrame = Pointer.current != null && Pointer.current.press.wasPressedThisFrame;
        bool releasedThisFrame = Pointer.current != null && Pointer.current.press.wasReleasedThisFrame;

        // The character only exists between press and release - pressing spawns it at the
        // spawn row and releasing drops it, instead of a ball sitting there from the start.
        if (pressedThisFrame && !overUI && heldItem == null)
        {
            holdElapsed = 0f;
            SpawnHeldItem(upcomingLevel);
            RollUpcoming();
            SetGuideVisible(true);
        }

        if (isPressed && heldItem != null)
        {
            holdElapsed += Time.deltaTime;
            UpdateGuide();
        }

        if (releasedThisFrame && heldItem != null)
        {
            heldItem.MarkDropped();
            heldItem = null;
            cooldownTimer = dropCooldown;
            SetGuideVisible(false);

            if (SoundManager.Instance != null)
                SoundManager.Instance.PlayObjectDrop();
        }
    }

    private void UpdateHeldPosition()
    {
        if (Pointer.current == null || Camera.main == null) return;

        Vector2 pointer = Pointer.current.position.ReadValue();
        Vector3 world = Camera.main.ScreenToWorldPoint(pointer);
        float clampedX = Mathf.Clamp(world.x, minX, maxX);

        Vector3 pos = heldItem.transform.position;
        pos.x = clampedX;
        heldItem.transform.position = pos;
    }

    private void UpdateGuide()
    {
        if (dropGuide == null || heldItem == null) return;

        // Cast the same radius the held ball would fall with, straight down from the spawn row,
        // so the guide stops right on top of whatever it would actually land on (the floor, or
        // the pile of already-settled balls) instead of drawing behind/through them the whole way.
        float radius = MergeManager.Instance.GetLevelConfig(heldItem.Level).radius;
        float spawnY = spawnRow.position.y;
        Vector2 origin = new Vector2(heldItem.transform.position.x, spawnY);
        float maxDistance = Mathf.Max(0f, spawnY - floorY);

        // Triggers (e.g. GameOverZone, which sits just above the spawn row) must not stop the
        // cast - queriesHitTriggers defaults to true, so without this the guide would immediately
        // hit that zone and collapse to a sliver regardless of how empty the container actually is.
        ContactFilter2D filter = new ContactFilter2D();
        filter.useTriggers = false;

        int hitCount = Physics2D.CircleCast(origin, radius, Vector2.down, filter, GuideCastResults, maxDistance);
        float targetY = hitCount > 0 ? GuideCastResults[0].point.y : floorY;

        float totalDistance = Mathf.Max(0f, spawnY - targetY);
        float fullScaleY = guideNativeHeight > 0f ? totalDistance / guideNativeHeight : 0f;

        float t = guideGrowDuration > 0f ? Mathf.Clamp01(holdElapsed / guideGrowDuration) : 1f;
        float scaleY = fullScaleY * t;

        Vector3 scale = dropGuide.transform.localScale;
        scale.y = scaleY;
        dropGuide.transform.localScale = scale;

        // Anchor the top of the guide to the ball rather than its center, so it visibly
        // grows downward from the ball toward the landing point instead of expanding both ways.
        Vector3 pos = dropGuide.transform.position;
        pos.x = origin.x;
        pos.y = spawnY - (guideNativeHeight * scaleY) / 2f;
        dropGuide.transform.position = pos;
    }

    private void SetGuideVisible(bool visible)
    {
        if (dropGuide == null) return;

        dropGuide.gameObject.SetActive(visible);
        if (visible)
        {
            holdElapsed = 0f;
            Vector3 scale = dropGuide.transform.localScale;
            scale.y = 0f;
            dropGuide.transform.localScale = scale;
        }
    }

    private void SpawnHeldItem(int level)
    {
        heldItem = MergeManager.Instance.SpawnItem(level, spawnRow.position);
    }

    // Rolls the level that will be spawned on the *next* press, and reflects it in the
    // "next ball" UI icon so the player can plan ahead one ball early.
    private void RollUpcoming()
    {
        upcomingLevel = MergeManager.Instance.GetRandomDropLevel();

        if (nextBallIcon == null) return;

        MergeManager.LevelConfig config = MergeManager.Instance.GetLevelConfig(upcomingLevel);
        if (config.sprite != null)
        {
            nextBallIcon.sprite = config.sprite;
            nextBallIcon.color = Color.white;
        }
        else
        {
            nextBallIcon.color = config.color;
        }
    }
}
