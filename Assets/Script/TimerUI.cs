
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimerUI : MonoBehaviour
{
    [Header("Referencias")]
    public Image imagenTiempo;

    [Header("Configuracion")]
    public TimerManager timerManager;

    private void Update()
    {
        if (timerManager == null)
            return;

        ActualizarUI();
    }

    private void ActualizarUI()
    {
        float tiempoActual = timerManager.TiempoRestante;
        float tiempoMaximo = timerManager.tiempoInicial;

        float porcentaje = tiempoActual / tiempoMaximo;

        if (imagenTiempo != null)
            imagenTiempo.fillAmount = porcentaje;
    }
}
