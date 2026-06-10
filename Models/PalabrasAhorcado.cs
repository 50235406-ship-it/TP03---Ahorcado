namespace TP03PoniachikGrinblatDana.Models;

public class PalabrasAhorcado
{
    
    private List<string> palabras = new List<string>();
    
    public PalabrasAhorcado()
    {
        
        palabras.Add("INFORMATICA");
        palabras.Add("PROGRAMACION");
        palabras.Add("MANDARINA");
        palabras.Add("SACAPUNTAS");
        palabras.Add("FRAMBUESA");
        palabras.Add("COMPUTADORA");
        palabras.Add("TERMOTANQUE");
        palabras.Add("CARRUSEL");
        palabras.Add("CALABAZA");
        palabras.Add("MATEMATICA");
        palabras.Add("BIBLIOTECA");
        palabras.Add("HELICOPTERO");
        palabras.Add("TELEFONO");
        palabras.Add("ASCENSOR");
        palabras.Add("ESCRITORIO");
        palabras.Add("UNIVERSIDAD");
        palabras.Add("REFRIGERADOR");
        palabras.Add("MICROSCOPIO");
        palabras.Add("LABORATORIO");
        palabras.Add("AEROPUERTO");
        palabras.Add("ESTADISTICA");
        palabras.Add("ARQUITECTURA");
        palabras.Add("ELECTRICIDAD");
        palabras.Add("SUPERMERCADO");
        palabras.Add("DICCIONARIO");
        palabras.Add("BICICLETERIA");
        palabras.Add("CARPINTERIA");
        palabras.Add("PANTALONES");
        palabras.Add("DESAYUNADOR");
        palabras.Add("FOTOGRAFIA");
        palabras.Add("NATURALEZA");
        palabras.Add("VELOCIDAD");
        palabras.Add("RESPONSABLE");
        palabras.Add("CONSTRUCTOR");
        palabras.Add("SECRETARIA");
        palabras.Add("HERRAMIENTA");
        palabras.Add("METEOROLOGIA");
        palabras.Add("ASTRONOMIA");
        palabras.Add("GEOGRAFIA");
        palabras.Add("AUTOMOVILES");
            
    }
    public string obtenerPalabra()
    {
        
        Random rand = new Random();
        int numero = rand.Next(0,palabras.Count);
        return palabras[numero];

    }

}