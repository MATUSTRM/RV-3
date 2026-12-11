
using UnityEngine;
using System;

public class TimerManager : MonoBehaviour
{
    public static Action OnTimeFinished;

    [Header("Configuracion")]
    public float tiempoInicial = 60f;

    public float TiempoRestante { get; private set; }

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

        if (TiempoRestante <= 0)
        {
            TiempoRestante = 0;
            tiempoActivo = false;

            OnTimeFinished?.Invoke();

            Debug.Log("¡Tiempo terminado!");
        }
    }

    public void IniciarTiempo()
    {
        TiempoRestante = tiempoInicial;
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
}
