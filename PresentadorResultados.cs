using System;

/// <summary>
/// Clase responsable de presentar los resultados
/// de forma formateada al usuario.
/// </summary>
public class PresentadorResultados
{
    /// <summary>
    /// Muestra el encabezado del programa con decoración.
    /// </summary>
    public void MostrarEncabezado()
    {
        Console.WriteLine("╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║  MÓDULO DE CAPITALIZACIÓN RECURSIVA                   ║");
        Console.WriteLine("║  Calcula interés compuesto anual                      ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        Console.WriteLine();
    }

    /// <summary>
    /// Muestra los resultados finales del cálculo en formato de tabla.
    /// </summary>
    /// <param name="capitalInicial">Capital inicial invertido</param>
    /// <param name="tasaPorcentaje">Tasa de interés en porcentaje</param>
    /// <param name="factorInteres">Factor de interés convertido (tasa/100)</param>
    /// <param name="años">Número de años de inversión</param>
    /// <param name="montoFinal">Monto total acumulado</param>
    /// <param name="interésGanado">Interés ganado durante el período</param>
    public void MostrarResultados(decimal capitalInicial, decimal tasaPorcentaje,
                                   decimal factorInteres, int años,
                                   decimal montoFinal, decimal interésGanado)
    {
        Console.WriteLine();
        Console.WriteLine("╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║ RESULTADO DEL CÁLCULO                                 ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        Console.WriteLine($"Capital Inicial (m):        ${capitalInicial:N2}");
        Console.WriteLine($"Tasa de Interés (X):        {tasaPorcentaje:N2}%");
        Console.WriteLine($"Factor de Interés (i):      {factorInteres:N4}");
        Console.WriteLine($"Período (n):                {años} años");
        Console.WriteLine($"{"─────────────────────────────────────────"}");
        Console.WriteLine($"Monto Total Acumulado C(n): ${montoFinal:N2}");
        Console.WriteLine($"Interés Ganado:             ${interésGanado:N2}");
        Console.WriteLine();
    }

    /// <summary>
    /// Muestra el desglose año a año del cálculo.
    /// Solo se muestra si el número de años es mayor a 0 y menor o igual a 20.
    /// </summary>
    /// <param name="años">Número total de años</param>
    /// <param name="calculadora">Instancia de la calculadora para obtener montos</param>
    /// <param name="capitalInicial">Capital inicial</param>
    /// <param name="factorInteres">Factor de interés</param>
    public void MostrarDesgloseAnual(int años, CalculadoraCapitalizacion calculadora,
                                     decimal capitalInicial, decimal factorInteres)
    {
        if (años > 0 && años <= 20)
        {
            Console.WriteLine("Desglose año a año:");
            for (int i = 0; i <= años; i++)
            {
                decimal monto = calculadora.ObtenerMontoEnAño(capitalInicial, factorInteres, i);
                decimal interes = calculadora.CalcularInterésGanado(capitalInicial, monto);
                Console.WriteLine($"  Año {i}: ${monto:N2} (Interés acumulado: ${interes:N2})");
            }
        }
    }
}
