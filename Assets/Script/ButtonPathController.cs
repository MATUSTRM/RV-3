
using UnityEngine.Events;
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class PathStage
{
    public string nombre;

    [Header("Configuracion")]
    public int repeticionesNecesarias = 1;

    [Header("Recorrido")]
    public List<Point> puntos = new List<Point>();
}

public class ButtonPathController : MonoBehaviour
{
    [Header("Boton")]
    public GameObject boton;

    [Header("Etapas")]
    public List<PathStage> etapas = new List<PathStage>();

    [Header("Configuracion")]
    public bool loopInfinito = false;

    [Header("Eventos")]
    public UnityEvent alCompletarJuego;

    private int etapaActual = 0;
    private int indiceActual = 0;
    private int repeticionesActuales = 0;

    private TargetObject target;

    private bool recorridoActivo = false;

    private void Start()
    {
        if (boton != null)
        {
            target = boton.GetComponent<TargetObject>();
            boton.SetActive(false);
        }
    }

    public void IniciarRecorrido()
    {
        if (recorridoActivo)
            return;

        etapaActual = 0;
        indiceActual = 0;
        repeticionesActuales = 0;

        recorridoActivo = true;

        if (boton != null)
            boton.SetActive(true);

        CargarEtapa();
    }

    public void DetenerRecorrido()
    {
        recorridoActivo = false;

        if (boton != null)
            boton.SetActive(false);

        Debug.Log("Recorrido detenido.");
    }

    private void CargarEtapa()
    {
        if (etapaActual >= etapas.Count)
        {
            FinalizarJuego();
            return;
        }

        if (etapas[etapaActual].puntos.Count == 0)
        {
            Debug.LogError("La etapa no tiene puntos.");
            DetenerRecorrido();
            return;
        }

        indiceActual = 0;
        repeticionesActuales = 0;

        Debug.Log("Comenzando: " + etapas[etapaActual].nombre);

        MoverBoton();
    }

    public void AvanzarPunto()
    {
        if (!recorridoActivo)
            return;

        indiceActual++;

        if (indiceActual >= etapas[etapaActual].puntos.Count)
        {
            CompletarRecorrido();
            return;
        }

        MoverBoton();
    }

    private void CompletarRecorrido()
    {
        repeticionesActuales++;

        Debug.Log(
            "Recorrido completado: " +
            repeticionesActuales + "/" +
            etapas[etapaActual].repeticionesNecesarias
        );

        if (repeticionesActuales >= etapas[etapaActual].repeticionesNecesarias)
        {
            etapaActual++;
            CargarEtapa();
        }
        else
        {
            indiceActual = 0;
            MoverBoton();
        }
    }

    private void MoverBoton()
    {
        if (!recorridoActivo)
            return;

        Point punto = etapas[etapaActual].puntos[indiceActual];

        if (punto == null)
        {
            Debug.LogError("Hay un punto sin asignar.");
            DetenerRecorrido();
            return;
        }

        boton.transform.position = punto.transform.position;

        if (target != null)
            target.ReiniciarToque();
    }

    private void FinalizarJuego()
    {
        if (loopInfinito)
        {
            Debug.Log("¡Recorrido completado! Reiniciando ciclo.");

            etapaActual = 0;
            indiceActual = 0;
            repeticionesActuales = 0;

            CargarEtapa();
            return;
        }

        Debug.Log("¡Todos los recorridos completados!");

        recorridoActivo = false;

        if (boton != null)
            boton.SetActive(false);

        alCompletarJuego?.Invoke();
    }

    public int ObtenerEtapaActual()
    {
        return etapaActual;
    }

    public int ObtenerRepeticionesActuales()
    {
        return repeticionesActuales;
    }
}
