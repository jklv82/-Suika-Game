using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class MuteButton : MonoBehaviour
{
    [SerializeField] private Image icon;

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
        Refresh();
    }

    private void OnClick()
    {
        SoundManager.Instance.ToggleMute();
        Refresh();
    }

    private void Refresh()
    {
        if (icon == null) return;
        bool muted = SoundManager.Instance.IsMuted;
        icon.color = muted ? new Color(1f, 1f, 1f, 0.4f) : Color.white;
    }
}
