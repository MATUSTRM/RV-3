
using UnityEngine;
using System.Collections.Generic;

public class ApuntarHaciaObjetivo : MonoBehaviour
{
    [Header("Objetos A posibles")]
    public List<Transform> objetosA = new List<Transform>();

    [Header("Objetivo B")]
    public Transform objetoB;

    [Header("Configuracion")]
    public float velocidadRotacion = 8f;

    private Transform objetoMasCercano;

    private void Update()
    {
        if (objetoB == null || objetosA.Count == 0)
            return;

        BuscarObjetoMasCercano();

        if (objetoMasCercano == null)
            return;

        Vector3 direccion = objetoB.position - objetoMasCercano.position;

        if (direccion.sqrMagnitude < 0.001f)
            return;

        Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);

        transform.position = objetoMasCercano.position;

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotacionObjetivo,
            velocidadRotacion * Time.deltaTime
        );
    }

    private void BuscarObjetoMasCercano()
    {
        float menorDistancia = Mathf.Infinity;
        objetoMasCercano = null;

        foreach (Transform objeto in objetosA)
        {
            if (objeto == null)
                continue;

            float distancia = Vector3.Distance(
                objeto.position,
                objetoB.position
            );

            if (distancia < menorDistancia)
            {
                menorDistancia = distancia;
                objetoMasCercano = objeto;
            }
        }
    }
}
