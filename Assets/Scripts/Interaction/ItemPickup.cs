using UnityEngine;

[RequireComponent(typeof(Collider))]
public abstract class ItemPickup : MonoBehaviour
{
    [SerializeField] private AudioClip pickupSound;

    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerInventory inventory = other.GetComponentInParent<PlayerInventory>();

        if (inventory == null)
        {
            return;
        }

        Debug.Log($"Picked {gameObject.name}");
        Collect(inventory);
        Sound.Play(pickupSound);
        Destroy(gameObject);
    }

    protected abstract void Collect(PlayerInventory inventory);
}