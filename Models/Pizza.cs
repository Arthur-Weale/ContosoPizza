using System.Security.Cryptography.X509Certificates;

namespace ContosoPizza.Models;

public class Pizza
{
    public int Id {get; set;}
    public string? Name {get; set;}
    public bool isGlutenFree {get; set;}
}