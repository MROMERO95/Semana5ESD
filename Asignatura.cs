// Clase representa una asignatura
public class Asignatura
{
    // Guarda el nombre de la asignatura
    private string nombre;

    // Constructor que recibe el nombre
    public Asignatura(string nombre)
    {
        this.nombre = nombre;
    }

    // Devuelve el nombre de la asignatura
    public string ObtenerNombre()
    {
        return nombre;
    }
}
