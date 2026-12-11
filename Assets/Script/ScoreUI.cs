
using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    [Header("Referencias")]
    public TMP_Text puntajeText;

    [Header("Formato")]
    public string prefijo = "Puntaje: ";

    private void OnEnable()
    {
        ScoreEventInvoker.OnScoreEvent += ActualizarPuntaje;
    }

    private void Start()
    {
        ActualizarTextoInicial();
    }

    private void OnDisable()
    {
        ScoreEventInvoker.OnScoreEvent -= ActualizarPuntaje;
    }

    private void ActualizarPuntaje(int puntos)
    {
        ActualizarTextoInicial();
    }

    private void ActualizarTextoInicial()
    {
        if (puntajeText == null)
            return;

        ScoreManager scoreManager = FindFirstObjectByType<ScoreManager>();

        if (scoreManager != null)
        {
            puntajeText.text = prefijo + scoreManager.puntajeActual;
        }
    }
}
