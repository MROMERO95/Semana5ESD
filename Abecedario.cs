using System.Collections.Generic;

// Clase que maneja el abecedario
public class Abecedario
{
    // Lista que almacena las letras
    private List<char> letras;

    // Constructor
    public Abecedario()
    {
        letras = new List<char>();

        // Se llena la lista con el abecedario
        for (char c = 'A'; c <= 'Z'; c++)
        {
            letras.Add(c);
        }
    }

    // Elimina las letras que están en posiciones múltiplos de 3
    public void EliminarMultiplosDeTres()
    {
        // Se recorre la lista desde el final para evitar errores
        for (int i = letras.Count - 1; i >= 0; i--)
        {
            // Las posiciones se consideran desde 1
            if ((i + 1) % 3 == 0)
            {
                letras.RemoveAt(i);
            }
        }
    }

    // Devuelve la lista resultante
    public List<char> ObtenerLetras()
    {
        return letras;
    }
}
