using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private Transform panel;
    [SerializeField] private Vector3 openOffset = new Vector3(0f, 3f, 0f);
    [SerializeField] private float openSpeed = 2f;
    [SerializeField] private bool canClose = true;
    [SerializeField] private AudioClip moveSound;

    private Vector3 _closedPosition;
    private Vector3 _openPosition;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        _closedPosition = panel.localPosition;
        _openPosition = _closedPosition + openOffset;
    }

    private void Update()
    {
        Vector3 targetPosition = IsOpen ? _openPosition : _closedPosition;

        panel.localPosition = Vector3.MoveTowards(
            panel.localPosition,
            targetPosition,
            openSpeed * Time.deltaTime
        );
    }

    public void Open()
    {
        if (IsOpen)
        {
            return;
        }

        IsOpen = true;
        Sound.PlayAt(moveSound, transform.position);
    }

    public void Close()
    {
        if (!canClose || !IsOpen)
        {
            return;
        }

        IsOpen = false;
        Sound.PlayAt(moveSound, transform.position);
    }
}