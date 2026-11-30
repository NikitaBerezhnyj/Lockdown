using UnityEngine;

public class Tracer : MonoBehaviour
{
    [SerializeField] private float speed = 120f;

    private Vector3 _target;

    public void Launch(Vector3 target)
    {
        _target = target;
        transform.LookAt(target);
    }

    private void Update()
    {
        if (transform.position == _target)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, _target, speed * Time.deltaTime);
    }
}
