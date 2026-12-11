
using UnityEngine;
using System;

public class ScoreEventInvoker : MonoBehaviour
{
    public static Action<int> OnScoreEvent;

    [Header("Configuracion")]
    public int puntosOtorgados = 1;

    public void InvocarPuntaje()
    {
        OnScoreEvent?.Invoke(puntosOtorgados);
    }
}
