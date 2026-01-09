using System.Collections.Generic;

// Clase que representa la lotería primitiva
public class Loteria
{
    // Lista que almacena los números ganadores
    private List<int> numeros;

    // Constructor
    public Loteria()
    {
        numeros = new List<int>();
    }

    // Agrega un número a la lista
    public void AgregarNumero(int numero)
    {
        numeros.Add(numero);
    }

    // Ordena los números de menor a mayor
    public void OrdenarNumeros()
    {
        numeros.Sort();
    }

    // Devuelve la lista de números
    public List<int> ObtenerNumeros()
    {
        return numeros;
    }
}
