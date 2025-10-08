using System.ComponentModel.DataAnnotations;

namespace API_Paises2.Models;

public class Country
{
    [Key]
    public int Id { get; set; }
    public string Pais { get; set; }
    public string Idioma { get; set; }
    public int Poblacion { get; set; }
    public string Bandera { get; set; }
    
}