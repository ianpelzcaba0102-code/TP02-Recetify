namespace TP02.Models;

public class SeguidorReceta
{
    public string nombre { get; set; }
    public DateTime fechaNac { get; set; }
    public string tipoDeComida { get; set; }
    public int presupuesto { get; set; }
    public int cantPersonas { get; set; }

    private DateTime CalcularEdad(DateTime fechaNac)
    {
        int edad;
        DateTime hoy = DateTime.Today;
        edad = hoy.Year - fechaNac.Year;
        return edad;

    }

    private string DeterminarPlato(string tipoDeComida, int presupuesto)
    {
        string plato;
        if(tipoDeComida = "caliente")
        {
            if(presupuesto < 3000)
            {  
                plato = "Fideos con manteca"
            }

            if(presupuesto => 3000 && presupuesto < 7000)
            {
                plato = "Arroz con verduras salteadas"
            }

            if(presupuesto => 7000)
            {
                plato = "Pollo al horno con guarnicion" 
            }
        }
        else
        {
            if(presupuesto < 3000)
            {
                plato = "Ensalada simple"
            }

            if(presupuesto => 3000 && presupuesto < 7000)
            {
                plato = "Ensalada completa con proteina"
            }

            if(presupuesto => 7000)
            {
                plato = "Tabla de fiambres y quesos" 
            }

            
        }

        return plato;
    }

    private int CalcularTiempo(int cantPersonas, string tipoDeComida)
    {  
        int tiempo;

        if(tipoDeComida = "caliente")
        {
            if(cantPersonas = 1)
            {  
                tiempo = 20
            }

            if(cantPersonas >= 2 || cantPersonas <= 3)
            {
                tiempo = 20
            }

            if(cantPersonas >= 4 || cantPersonas <= 7)
            {
                tiempo = 40
            }

             if(cantPersonas >= 8)
            {
                tiempo = 80
            }
        }

        else
        {

            if(cantPersonas >= 1 || cantPersonas <= 3)
            {
                tiempo = 10
            }

            if(cantPersonas >= 4 || cantPersonas <= 7)
            {
                tiempo = 20
            }

             if(cantPersonas >= 8)
            {
                tiempo = 40
            }
        }

        return tiempo;
    }

    private string DeterminarDificultad(int presupuesto, int cantPersonas)
    {
        string dificultad;

        if (presupuesto < 3000)
        {
            if(cantPersonas <= 3)
            {
                dificultad = "principiante";
            }

            else
            {
                dificultad = "Intermedio"
            }

        }

        if (presupuesto >= 3000 && presupuesto < 7000)
        {
            if(cantPersonas <= 3)
            {
                dificultad = "Intermedio";
            }

            else
            {
                dificultad = "Intermedio"
            }
        }

        if (presupuesto >= 7000)
        {
            if(cantPersonas <= 7)
            {
                dificultad = "Intermedio";
            }

            else
            {
                dificultad = "Avanzado"
            }

        }




    }
   
}
