using System.Collections.Generic;
using UnityEngine;

public class Exploder : MonoBehaviour
{
    [SerializeField] private float _explosionRadius = 100f;
    [SerializeField] private float _explosionForce = 100f;
    [SerializeField] private float _baseScale = 5f;

    public void Explode(Cube source, IEnumerable<Cube> newCubes = null)
    {
        float multiplier = source.transform.localScale.x / _baseScale;
        float radius = _explosionRadius * multiplier;
        float force = _explosionForce * multiplier;

        Vector3 center = source.transform.position;

        HashSet<Cube> targets = new HashSet<Cube>();

        foreach (Collider collider in Physics.OverlapSphere(center, radius))
        {
            if (collider.TryGetComponent(out Cube cube) && cube != source)
                targets.Add(cube);
        }

        if (newCubes != null)
        {
            foreach (Cube cube in newCubes)
                targets.Add(cube);
        }

        foreach (Cube cube in targets)
        {
            cube.Rigidbody.AddExplosionForce(force, center, radius, 0f, ForceMode.Impulse);
        }
    }
}