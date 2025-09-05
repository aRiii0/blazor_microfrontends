using System.Reflection;

namespace WebShop.App.Models;

public class Module
{
    public string Name { get; set; }
    public Assembly Assembly { get; set; }
    public Type Type { get; set; }
}