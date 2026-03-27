using UnityEngine;

public class Exploder : MonoBehaviour
{
    [SerializeField] private float _explosionForce = 100f;
    [SerializeField] private float _explosionRadius = 5f;

    public void Explode()
    {
        Vector3 position = transform.position;

        float currentScale = transform.localScale.x;
        float multiplier = 1f / currentScale;
        float radius = _explosionRadius * multiplier;
        float force = _explosionForce * multiplier;

        Collider[] colliders = Physics.OverlapSphere(position, radius);

        foreach (Collider hit in colliders)
        {
            if (hit.TryGetComponent(out Rigidbody rigibody))
            {
                rigibody.AddExplosionForce(force, position, radius, 1f, ForceMode.Impulse);
            }
        }
    }
}