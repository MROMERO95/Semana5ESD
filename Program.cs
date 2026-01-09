using System;
using System.Collections.Generic; 

class Program
{
    static void Main()
    {
        
        // ===================== EJERCICIO 1 =====================
        Console.WriteLine("======================================");
        Console.WriteLine("           EJERCICIO 1");
        Console.WriteLine("======================================");

        // Lista para almacenar las asignaturas
        List<Asignatura> asignaturas = new List<Asignatura>();

        // Se agregan las asignaturas a la lista
        asignaturas.Add(new Asignatura("Fundamentos de Programación"));
        asignaturas.Add(new Asignatura("Sistemas Operativos"));
        asignaturas.Add(new Asignatura("Matemáticas"));
        asignaturas.Add(new Asignatura("Física"));
        asignaturas.Add(new Asignatura("Sistemas Digitales"));
        asignaturas.Add(new Asignatura("POO"));


        // Muestra las materias  en pantalla
        Console.WriteLine("Mis asignaturas en el nivel 2 y 3 :");

        // Recorre la lista y muestra cada asignatura
        foreach (Asignatura a in asignaturas)
        {
            Console.WriteLine("- " + a.ObtenerNombre());
        }
     // ===================== EJERCICIO 2 =====================
        Console.WriteLine("\n======================================");
        Console.WriteLine("           EJERCICIO 2");
        Console.WriteLine("======================================");

        // Objeto de la clase Loteria
        Loteria loteria = new Loteria();

        Console.WriteLine("Ingrese los 6 números ganadores de la lotería:");

        // Se piden los números al usuario
        for (int i = 1; i <= 6; i++)
        {
            Console.Write("Número " + i + ": ");
            int numero = int.Parse(Console.ReadLine());
            loteria.AgregarNumero(numero);
        }

        // Se ordenan los números
        loteria.OrdenarNumeros();

        Console.WriteLine("\nNúmeros ganadores ordenados:");

        // Se muestran los números ordenados
        foreach (int n in loteria.ObtenerNumeros())
        {
            Console.Write(n + " ");
        }
    
        // ===================== EJERCICIO 3 =====================
        Console.WriteLine("\n======================================");
        Console.WriteLine("           EJERCICIO 3");
        Console.WriteLine("======================================");

        // Objeto de la clase Abecedario
        Abecedario abecedario = new Abecedario();

        // Elimina las letras en posiciones múltiplos de 3
        abecedario.EliminarMultiplosDeTres();

        Console.WriteLine("Abecedario resultante:");

        // Muestra las letras restantes
        foreach (char letra in abecedario.ObtenerLetras())
        {
             Console.Write(letra + " ");
        }
        

        // ===================== EJERCICIO 4 =====================
        Console.WriteLine("\n======================================");
        Console.WriteLine("           EJERCICIO 4");
        Console.WriteLine("======================================");

        Console.Write("Ingrese una palabra: ");
        string palabra = Console.ReadLine();

        // Objeto de la clase ContadorVocales
        ContadorVocales contador = new ContadorVocales();

        // Cuenta las vocales de la palabra
        contador.Contar(palabra);

        Console.WriteLine("\nCantidad de vocales:");

        // Muestra cuántas veces aparece cada vocal
        for (int i = 0; i < contador.ObtenerVocales().Count; i++)
        {
        Console.WriteLine(
        contador.ObtenerVocales()[i] + ": " +
        contador.ObtenerContadores()[i]);
        }


        // ===================== EJERCICIO 5 =====================
        Console.WriteLine("\n======================================");
        Console.WriteLine("           EJERCICIO 5");
        Console.WriteLine("======================================");

        Console.Write("Ingrese números separados por comas: ");
        string entrada = Console.ReadLine();

        // Objeto de la clase Estadigrafos
        Estadigrafos estadigrafos = new Estadigrafos();

        // Se separa la cadena usando la coma
        string[] datos = entrada.Split(',');

        // Se recorren los datos y se agregan a la lista
        foreach (string dato in datos)
        {
            double numero = double.Parse(dato);
            estadigrafos.AgregarNumero(numero);
        }

        // Se muestran los resultados
        Console.WriteLine("\nMedia: " + estadigrafos.CalcularMedia());
        Console.WriteLine("Desviación típica: " + estadigrafos.CalcularDesviacionTipica());
    }
}
