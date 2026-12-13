using System.Collections.Generic;
using UnityEngine;

public class GameOverZone : MonoBehaviour
{
    [SerializeField] private float graceTime = 2f;

    private readonly Dictionary<MergeItem, float> lingerTimers = new Dictionary<MergeItem, float>();

    private void OnTriggerStay2D(Collider2D other)
    {
        MergeItem item = other.GetComponent<MergeItem>();
        if (item == null || !item.IsDropped) return;

        if (!lingerTimers.ContainsKey(item))
            lingerTimers[item] = 0f;

        lingerTimers[item] += Time.deltaTime;
        if (lingerTimers[item] >= graceTime)
        {
            MergeManager.Instance.TriggerGameOver();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        MergeItem item = other.GetComponent<MergeItem>();
        if (item != null)
            lingerTimers.Remove(item);
    }
}
