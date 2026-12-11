
using UnityEngine;
using TMPro;

public class TimerResultUI : MonoBehaviour
{
    [Header("Referencias")]
    public TimerManager timer;
    public TMP_Text textoTiempo;

    private void OnEnable()
    {
        if (timer == null || textoTiempo == null)
            return;

        textoTiempo.text = "Tiempo " + timer.ObtenerTiempoFormateado();
    }
}
