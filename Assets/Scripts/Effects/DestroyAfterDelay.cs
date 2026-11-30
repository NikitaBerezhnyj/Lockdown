using UnityEngine;

public class DestroyAfterDelay : MonoBehaviour
{
    [SerializeField] private float delay = 0.1f;

    private void Start()
    {
        Destroy(gameObject, delay);
    }
}
