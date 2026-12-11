
using UnityEngine;

public class RandomRotation : MonoBehaviour
{
    [Header("Velocidad de rotacion")]
    public float velocidad = 90f;

    private Vector3 direccionRotacion;

    private void Start()
    {
        direccionRotacion = Random.insideUnitSphere.normalized;
    }
    //
    private void Update()
    {
        transform.Rotate(
            direccionRotacion * velocidad * Time.deltaTime,
            Space.Self
        );
    }
}
