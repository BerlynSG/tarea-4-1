using System;

/// <summary>
/// Clase principal que orquesta el flujo del programa
/// de capitalización recursiva.
/// </summary>
class Program
{
    static void Main()
    {
        // Instanciar las clases especializadas
        var validador = new ValidadorEntrada();
        var calculadora = new CalculadoraCapitalizacion();
        var presentador = new PresentadorResultados();

        // Mostrar encabezado
        presentador.MostrarEncabezado();

        // Obtener datos del usuario con validación
        decimal capitalInicial = validador.ObtenerDecimal("Ingrese el capital inicial (m): $");
        decimal tasaPorcentaje = validador.ObtenerDecimal("Ingrese la tasa de interés anual (%): ");
        int años = validador.ObtenerEntero("Ingrese el número de años (n): ");

        // Calcular el factor de interés (i = X / 100)
        decimal factorInteres = tasaPorcentaje / 100;

        // Validar capital inicial (advertencia si es 0)
        validador.ValidarCapitalInicial(capitalInicial);

        // Realizar el cálculo recursivo
        decimal montoFinal = calculadora.Calcular(capitalInicial, factorInteres, años);

        // Calcular interés ganado
        decimal interésGanado = calculadora.CalcularInterésGanado(capitalInicial, montoFinal);

        // Mostrar resultados formateados
        presentador.MostrarResultados(capitalInicial, tasaPorcentaje, factorInteres,
                                      años, montoFinal, interésGanado);

        // Mostrar desglose año a año (si aplica)
        presentador.MostrarDesgloseAnual(años, calculadora, capitalInicial, factorInteres);
    }
}
