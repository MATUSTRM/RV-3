
using UnityEngine;

public class ObjectFloating : MonoBehaviour
{
    [Header("Configuracion de movimiento")]
    public float amplitud = 0.2f;
    public float velocidad = 2f;

    private Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        float movimiento = Mathf.Sin(Time.time * velocidad) * amplitud;

        transform.position = posicionInicial + Vector3.up * movimiento;
    }
}
