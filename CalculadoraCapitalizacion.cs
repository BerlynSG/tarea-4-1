/// <summary>
/// Clase responsable de la lógica de cálculo recursivo
/// de capitalización con interés compuesto.
/// </summary>
public class CalculadoraCapitalizacion
{
    /// <summary>
    /// Calcula el monto total acumulado después de n años con interés compuesto.
    /// 
    /// Caso Base: C(0) = m (si n = 0, devuelve el capital inicial)
    /// Caso Recursivo: C(n) = C(n-1) * (1 + i) (capitaliza año a año)
    /// </summary>
    /// <param name="capitalInicial">Capital inicial depositado</param>
    /// <param name="factorInteres">Factor de interés (tasa/100)</param>
    /// <param name="años">Número de años</param>
    /// <returns>Monto total acumulado</returns>
    public decimal Calcular(decimal capitalInicial, decimal factorInteres, int años)
    {
        // Caso base: cuando n = 0, retorna el capital inicial
        if (años == 0)
        {
            return capitalInicial;
        }

        // Caso recursivo: multiplica el año anterior por (1 + interés)
        return Calcular(capitalInicial, factorInteres, años - 1) * (1 + factorInteres);
    }

    /// <summary>
    /// Obtiene el monto acumulado para un año específico.
    /// </summary>
    /// <param name="capitalInicial">Capital inicial</param>
    /// <param name="factorInteres">Factor de interés</param>
    /// <param name="año">Año específico a consultar</param>
    /// <returns>Monto en el año especificado</returns>
    public decimal ObtenerMontoEnAño(decimal capitalInicial, decimal factorInteres, int año)
    {
        return Calcular(capitalInicial, factorInteres, año);
    }

    /// <summary>
    /// Calcula el interés ganado en el período.
    /// </summary>
    /// <param name="capitalInicial">Capital inicial</param>
    /// <param name="montoFinal">Monto final después del período</param>
    /// <returns>Interés ganado (montoFinal - capitalInicial)</returns>
    public decimal CalcularInterésGanado(decimal capitalInicial, decimal montoFinal)
    {
        return montoFinal - capitalInicial;
    }
}
