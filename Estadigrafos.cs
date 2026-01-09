using System;
using System.Collections.Generic;

// Clase que calcula estadígrafos básicos
public class Estadigrafos
{
    // Lista que almacena los números ingresados
    private List<double> numeros;

    // Constructor de la clase
    public Estadigrafos()
    {
        numeros = new List<double>();
    }

    // Agrega un número a la lista
    public void AgregarNumero(double numero)
    {
        numeros.Add(numero);
    }

    // Calcula la media de los números
    public double CalcularMedia()
    {
        double suma = 0;

        // Suma todos los valores de la lista
        foreach (double n in numeros)
        {
            suma += n;
        }

        // Devuelve la media
        return suma / numeros.Count;
    }

    // Calcula la desviación típica
    public double CalcularDesviacionTipica()
    {
        double media = CalcularMedia();
        double suma = 0;

        // Calcula la suma de las diferencias al cuadrado
        foreach (double n in numeros)
        {
            suma += Math.Pow(n - media, 2);
        }

        // Devuelve la desviación típica
        return Math.Sqrt(suma / numeros.Count);
    }
}
