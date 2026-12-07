using UnityEngine;

public class DoorButton : MonoBehaviour, IInteractable
{
    [SerializeField] private Door door;
    [SerializeField] private MeshFilter model;
    [SerializeField] private Mesh pressedMesh;
    [SerializeField] private AudioClip pressSound;

    private Mesh _normalMesh;

    public string InteractionPrompt => Localization.Get(door.IsOpen ? "Close door" : "Open door");
    public bool CanInteract => door != null;

    private void Awake()
    {
        _normalMesh = model.sharedMesh;
    }

    public void Interact(GameObject interactor)
    {
        Sound.PlayAt(pressSound, transform.position);

        if (door.IsOpen)
        {
            door.Close();
        }
        else
        {
            door.Open();
        }

        model.sharedMesh = door.IsOpen ? pressedMesh : _normalMesh;
    }
}