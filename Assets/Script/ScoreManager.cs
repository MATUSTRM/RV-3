
using UnityEngine;
using System;

public class ScoreManager : MonoBehaviour
{
    public static Action<int> OnComboChanged;
    public static Action<int> OnScoreChanged;

    [Header("Puntaje")]
    public int puntajeActual { get; private set; }

    [Header("Combo")]
    public int comboActual { get; private set; }
    public int multiplicadorMaximo = 5;

    [Header("Tiempo de Combo")]
    public float tiempoMaximoCombo = 2f;
    public float tiempoRestanteCombo { get; private set; }

    private void OnEnable()
    {
        ScoreEventInvoker.OnScoreEvent += AgregarPuntos;
    }

    private void OnDisable()
    {
        ScoreEventInvoker.OnScoreEvent -= AgregarPuntos;
    }

    private void Update()
    {
        if (comboActual <= 0)
            return;

        tiempoRestanteCombo -= Time.deltaTime;

        if (tiempoRestanteCombo <= 0)
        {
            RomperCombo();
        }
    }

    private void AgregarPuntos(int puntos)
    {
        // Aumentar combo
        comboActual++;

        // Reiniciar ventana de tiempo
        tiempoRestanteCombo = tiempoMaximoCombo;

        // Calcular multiplicador
        int multiplicador = Mathf.Clamp(
            comboActual,
            1,
            multiplicadorMaximo
        );

        // Aplicar multiplicador
        int puntosFinales = puntos * multiplicador;

        puntajeActual += puntosFinales;

        // Actualizar UI
        OnComboChanged?.Invoke(comboActual);
        OnScoreChanged?.Invoke(puntajeActual);

        Debug.Log("========== PUNTAJE ==========");
        Debug.Log("Combo actual: " + comboActual);
        Debug.Log("Multiplicador: x" + multiplicador);
        Debug.Log("Puntos base: " + puntos);
        Debug.Log("Puntos obtenidos: " + puntosFinales);
        Debug.Log("Puntaje total: " + puntajeActual);
    }

    public void RomperCombo()
    {
        if (comboActual <= 0)
            return;

        comboActual = 0;
        tiempoRestanteCombo = 0;

        OnComboChanged?.Invoke(comboActual);

        Debug.Log("¡COMBO PERDIDO!");
    }

    public void ReiniciarCombo()
    {
        RomperCombo();
    }

    public void ReiniciarPuntaje()
    {
        puntajeActual = 0;
        RomperCombo();

        OnScoreChanged?.Invoke(puntajeActual);
    }

    public int ObtenerMultiplicador()
    {
        return comboActual <= 0
            ? 1
            : Mathf.Clamp(comboActual, 1, multiplicadorMaximo);
    }
}
