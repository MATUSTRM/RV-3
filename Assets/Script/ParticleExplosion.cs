
using UnityEngine;

public class ParticleExplosion : MonoBehaviour
{
    [Header("Particulas")]
    public ParticleSystem particulaPrefab;

    public void Explode()
    {
        if (particulaPrefab == null)
            return;

        ParticleSystem particula = Instantiate(
            particulaPrefab,
            transform.position,
            Quaternion.identity
        );

        particula.Play();

        Destroy(
            particula.gameObject,
            particula.main.duration +
            particula.main.startLifetime.constantMax
        );
    }
}
