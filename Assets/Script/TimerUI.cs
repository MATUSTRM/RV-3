
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimerUI : MonoBehaviour
{
    [Header("Referencias")]
    public Image imagenTiempo;
    public TMP_Text textoTiempo;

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

        if (textoTiempo != null)
            textoTiempo.text = Mathf.CeilToInt(tiempoActual).ToString();
    }
}
