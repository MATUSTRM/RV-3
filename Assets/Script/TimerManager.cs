
using UnityEngine;
using UnityEngine.Events;
using System;

public class TimerManager : MonoBehaviour
{
    public static Action OnTimeFinished;

    [Header("Configuracion")]
    public float tiempoInicial = 60f;

    [Header("Eventos")]
    public UnityEvent alTerminarTiempo;

    public float TiempoRestante { get; private set; }
    public float TiempoTranscurrido { get; private set; }

    public bool tiempoActivo { get; private set; }

    private void Start()
    {
        IniciarTiempo();
    }

    private void Update()
    {
        if (!tiempoActivo)
            return;

        TiempoRestante -= Time.deltaTime;
        TiempoTranscurrido += Time.deltaTime;

        if (TiempoRestante <= 0)
        {
            TiempoRestante = 0;
            tiempoActivo = false;

            OnTimeFinished?.Invoke();

            alTerminarTiempo?.Invoke();

            Debug.Log("¡Tiempo terminado!");
        }
    }

    public void IniciarTiempo()
    {
        TiempoRestante = tiempoInicial;
        TiempoTranscurrido = 0;
        tiempoActivo = true;
    }

    public void PausarTiempo()
    {
        tiempoActivo = false;
    }

    public void ReanudarTiempo()
    {
        if (TiempoRestante > 0)
            tiempoActivo = true;
    }

    public void ReiniciarTiempo()
    {
        IniciarTiempo();
    }

    public string ObtenerTiempoFormateado()
    {
        int minutos = Mathf.FloorToInt(TiempoTranscurrido / 60);
        int segundos = Mathf.FloorToInt(TiempoTranscurrido % 60);

        return string.Format("{0:00}:{1:00}", minutos, segundos);
    }
}
