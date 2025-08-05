namespace EjLibros
{
    public class Libro
    {
        public string Titulo { get; set; }

        public  Autor Autor {get;set;}
        public Libro(string _titulo,Autor _autor) 
        { 
            Titulo = _titulo;
            Autor = _autor;  
        
        }

        public void MostrarInfo()
        {
            Console.WriteLine("**************************************************");
            Console.WriteLine($"Título: {Titulo}");
            Console.WriteLine($"Autor: {Autor.Nombre}");
            Console.WriteLine($"Nacionalidad: {Autor.Nacionalidad}");
            Console.WriteLine($"Edad: {Autor.Edad}");
            Console.WriteLine("**************************************************");

        }


    }
}
