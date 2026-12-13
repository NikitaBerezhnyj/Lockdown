using TMPro;
using UnityEngine;

// What the tutorial shows on screen: the controls card and a one-line reminder.
public class TutorialHint : MonoBehaviour
{
    [Header("Controls card")]
    [SerializeField] private CanvasGroup card;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text body;

    [Header("Reminder")]
    [SerializeField] private CanvasGroup reminder;
    [SerializeField] private TMP_Text reminderText;

    [SerializeField] private float fadeSpeed = 4f;

    private const float BodyTop = 44f;
    private const float BottomPadding = 14f;

    private float _cardAlpha;
    private float _reminderAlpha;

    private void Awake()
    {
        card.alpha = 0f;
        reminder.alpha = 0f;
    }

    private void Update()
    {
        card.alpha = Mathf.MoveTowards(card.alpha, _cardAlpha, fadeSpeed * Time.deltaTime);
        reminder.alpha = Mathf.MoveTowards(reminder.alpha, _reminderAlpha, fadeSpeed * Time.deltaTime);
    }

    public void ShowControls(string heading, string controls)
    {
        title.text = heading;
        body.text = controls;
        _cardAlpha = 1f;

        // The card is as tall as its lines.
        RectTransform panel = (RectTransform)card.transform;
        panel.sizeDelta = new Vector2(panel.sizeDelta.x, BodyTop + body.preferredHeight + BottomPadding);
    }

    public void HideControls()
    {
        _cardAlpha = 0f;
    }

    public void ShowReminder(string message)
    {
        reminderText.text = message;
        _reminderAlpha = 1f;
    }

    public void HideReminder()
    {
        _reminderAlpha = 0f;
    }
}
