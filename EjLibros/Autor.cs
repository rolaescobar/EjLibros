namespace EjLibros
{
    public class Autor
    {
        public string Nombre { get; set; }
        public string Nacionalidad { get; set; }
        public int Edad { get; set; }

        public Autor(string _nombre,string _nacionalidad,int _edad) 
        
        {
            Nombre = _nombre;
            Nacionalidad = _nacionalidad;
            Edad = _edad;
        
        }


    }
}
