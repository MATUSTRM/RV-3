
using UnityEngine;
using System;

public class ScoreManager : MonoBehaviour
{
    public static Action<int> OnComboChanged;

    [Header("Puntaje")]
    public int puntajeActual { get; private set; }

    [Header("Combo")]
    public int comboActual { get; private set; }
    public int multiplicadorMaximo = 5;

    private void OnEnable()
    {
        ScoreEventInvoker.OnScoreEvent += AgregarPuntos;
    }

    private void OnDisable()
    {
        ScoreEventInvoker.OnScoreEvent -= AgregarPuntos;
    }

    private void AgregarPuntos(int puntos)
    {
        comboActual++;

        int multiplicador = Mathf.Clamp(
            comboActual, 1, multiplicadorMaximo
        );

        int puntosFinales = puntos * multiplicador;

        puntajeActual += puntosFinales;

        OnComboChanged?.Invoke(comboActual);

        Debug.Log("Puntos obtenidos: " + puntosFinales);
        Debug.Log("Combo: x" + multiplicador);
        Debug.Log("Puntaje total: " + puntajeActual);
    }

    public void ReiniciarCombo()
    {
        comboActual = 0;
        OnComboChanged?.Invoke(comboActual);
    }

    public void ReiniciarPuntaje()
    {
        puntajeActual = 0;
        ReiniciarCombo();

        Debug.Log("Puntaje reiniciado.");
    }

    public void RomperCombo()
    {
        ReiniciarCombo();
        Debug.Log("¡Combo perdido!");
    }
}
