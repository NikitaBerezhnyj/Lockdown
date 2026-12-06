using UnityEngine;

public abstract class Pickup : MonoBehaviour, IInteractable
{
    [SerializeField] private AudioClip pickupSound;

    public abstract string InteractionPrompt { get; }
    public virtual bool CanInteract => true;

    public void Interact(GameObject interactor)
    {
        PlayerInventory inventory = interactor.GetComponentInParent<PlayerInventory>();

        if (inventory != null && TryPickUp(inventory))
        {
            Sound.Play(pickupSound);
            Destroy(gameObject);
        }
    }

    protected abstract bool TryPickUp(PlayerInventory inventory);
}