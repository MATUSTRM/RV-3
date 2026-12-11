
using UnityEngine;

public class TargetObject : MonoBehaviour
{
    public GameManager gameManager;
    public ButtonPathController pathController;
    public ParticleExplosion explosion;
    public AudioSource audio;
    private bool tocado = false;

    private void OnEnable()
    {
        tocado = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hand"))
            DestruirObjeto();
            explosion.Explode();
            audio.Play();
    }

    public void DestruirObjeto()
    {
        if (tocado)
            return;

        tocado = true;

        if (gameManager != null)
            gameManager.ObjetoDestruido();

        if (pathController != null)
            pathController.AvanzarPunto();
    }

    public void ReiniciarToque()
    {
        tocado = false;
    }
}
