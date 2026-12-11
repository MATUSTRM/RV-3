
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Configuracion de partida")]
    public float tiempoInicial = 30f;
    public float tiempoExtra = 5f;
    public int puntosPorObjeto = 100;

    [Header("Interfaz")]
    public TMP_Text textoTiempo;
    public TMP_Text textoPuntos;
    public GameObject panelGameOver;

    private float tiempoActual;
    private int puntuacion;
    private bool partidaActiva;

    void Start()
    {
        IniciarPartida();
    }

    void Update()
    {
        if (!partidaActiva)
            return;

        tiempoActual -= Time.deltaTime;

        if (tiempoActual <= 0)
        {
            tiempoActual = 0;
            TerminarPartida();
        }

        ActualizarInterfaz();
    }

    public void IniciarPartida()
    {
        tiempoActual = tiempoInicial;
        puntuacion = 0;
        partidaActiva = true;

        if (panelGameOver != null)
            panelGameOver.SetActive(false);

        ActualizarInterfaz();


    }

    public void ObjetoDestruido()
    {
        if (!partidaActiva)
            return;

        puntuacion += puntosPorObjeto;
        tiempoActual += tiempoExtra;

        ActualizarInterfaz();


    }

    void ActualizarInterfaz()
    {
        if (textoTiempo != null)
            textoTiempo.text = "Tiempo: " +
                Mathf.CeilToInt(tiempoActual);

        if (textoPuntos != null)
            textoPuntos.text = "Puntos: " + puntuacion;
    }

    void TerminarPartida()
    {
        partidaActiva = false;

        

        if (panelGameOver != null)
            panelGameOver.SetActive(true);

        ActualizarInterfaz();
    }
}
