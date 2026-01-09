using System.Collections.Generic;

// Clase que se encarga de contar las vocales
public class ContadorVocales
{
    // Lista que almacena las vocales
    private List<char> vocales;

    // Lista que almacena la cantidad de cada vocal
    private List<int> contadores;

    // Constructor
    public ContadorVocales()
    {
        vocales = new List<char> { 'a', 'e', 'i', 'o', 'u' };
        contadores = new List<int> { 0, 0, 0, 0, 0 };
    }

    // Cuenta las vocales en la palabra ingresada
    public void Contar(string palabra)
    {
        palabra = palabra.ToLower();

        // Recorre cada letra de la palabra
        foreach (char letra in palabra)
        {
            // Recorre la lista de vocales
            for (int i = 0; i < vocales.Count; i++)
            {
                if (letra == vocales[i])
                {
                    contadores[i]++;
                }
            }
        }
    }

    // Devuelve la lista de vocales
    public List<char> ObtenerVocales()
    {
        return vocales;
    }

    // Devuelve la lista de contadores
    public List<int> ObtenerContadores()
    {
        return contadores;
    }
}
