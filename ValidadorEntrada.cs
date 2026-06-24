using System;

/// <summary>
/// Clase responsable de validar la entrada del usuario.
/// </summary>
public class ValidadorEntrada
{
    /// <summary>
    /// Obtiene un valor decimal del usuario con validación.
    /// Solo acepta números no negativos.
    /// </summary>
    /// <param name="mensaje">Mensaje a mostrar al usuario</param>
    /// <returns>Número decimal validado y no negativo</returns>
    public decimal ObtenerDecimal(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (decimal.TryParse(Console.ReadLine(), out decimal valor) && valor >= 0)
            {
                return valor;
            }
            Console.WriteLine("❌ Error: Ingrese un valor numérico válido y no negativo.");
        }
    }

    /// <summary>
    /// Obtiene un número entero del usuario con validación.
    /// Solo acepta valores no negativos.
    /// </summary>
    /// <param name="mensaje">Mensaje a mostrar al usuario</param>
    /// <returns>Número entero validado y no negativo</returns>
    public int ObtenerEntero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out int valor) && valor >= 0)
            {
                return valor;
            }
            Console.WriteLine("❌ Error: Ingrese un número entero no negativo válido.");
        }
    }

    /// <summary>
    /// Valida que el capital inicial sea válido.
    /// Si es 0, muestra una advertencia.
    /// </summary>
    /// <param name="capitalInicial">Valor del capital inicial a validar</param>
    public void ValidarCapitalInicial(decimal capitalInicial)
    {
        if (capitalInicial == 0)
        {
            Console.WriteLine("\n⚠️  Advertencia: Capital inicial es 0.");
        }
    }
}
