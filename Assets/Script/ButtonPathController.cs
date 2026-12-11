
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

    [Header("Inicio por golpes")]
    public int golpesParaIniciar = 2;

    private int golpesIniciales = 0;
    private bool esperandoInicio = true;


    [Header("Boton")]
    public GameObject boton;

    [Header("Etapas")]
    public List<PathStage> etapas = new List<PathStage>();

    [Header("Configuracion")]
    public bool loopInfinito = false;

    [Header("Inicio de ronda")]
    public bool iniciarRonda = false;

    [Header("Eventos")]
    public UnityEvent alIniciarRonda;
    public UnityEvent alCompletarJuego;

    private int etapaActual = 0;
    private int indiceActual = 0;
    private int repeticionesActuales = 0;

    private TargetObject target;

    private bool recorridoActivo = false;
    private bool eventoInicioEjecutado = false;

    private void Start()
    {
        if (boton != null)
        {
            target = boton.GetComponent<TargetObject>();
            boton.SetActive(true);
        }

        if (iniciarRonda)
        {
            golpesIniciales = golpesParaIniciar;
            IniciarRecorrido();
        }
    }

    public void IniciarRecorrido()
    {
        if (recorridoActivo)
            return;

        golpesIniciales++;

        Debug.Log("Golpe inicial: " + golpesIniciales);

        // Primer golpe: solamente preparación
        if (golpesIniciales < golpesParaIniciar)
        {
            Debug.Log("Esperando segundo golpe...");

            if (target != null)
                target.ReiniciarToque();

            return;
        }

        // Segundo golpe: comienza el gameplay
        esperandoInicio = false;

        etapaActual = 0;
        indiceActual = 0;
        repeticionesActuales = 0;

        recorridoActivo = true;

        if (!eventoInicioEjecutado)
        {
            eventoInicioEjecutado = true;
            alIniciarRonda?.Invoke();
        }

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

    public void ForzarFinalizarJuego()
{
    if (!recorridoActivo)
        return;

    Debug.Log("¡Partida finalizada por tiempo!");

    recorridoActivo = false;

    if (boton != null)
        boton.SetActive(false);

    alCompletarJuego?.Invoke();
}
}
