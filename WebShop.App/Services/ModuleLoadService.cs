using System.Reflection;
using System.Runtime.Loader;
using Microsoft.AspNetCore.Components;
using Module = WebShop.App.Models.Module;

namespace WebShop.App.Services;

public class ModuleLoadService: IModuleLoadService
{
    private List<Models.Module> _loadedModules = new List<Models.Module>();
    private const string url = "http://localhost:8080/modules/";

    public async Task RegisterModule(string moduleName)
    {
        try
        {
            var handler = new HttpClientHandler()
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };
            using var httpClient = new HttpClient(handler);
            
            var bytes = await httpClient.GetByteArrayAsync(url + moduleName + ".dll");
            using var ms = new MemoryStream(bytes);
            var assembly = AssemblyLoadContext.Default.LoadFromStream(ms);
            var type = assembly
                .GetTypes()
                .FirstOrDefault(t => typeof(ComponentBase).IsAssignableFrom(t));
            var module = new Models.Module()
            {
                Name = moduleName,
                Assembly = assembly,
                Type = type
            };
            Console.WriteLine(module.Name);
            _loadedModules.Add(module);
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public async Task<IList<Models.Module>> GetLoadedModules()
    {
        return _loadedModules;
    }

    public bool IsModuleLoaded(string moduleName)
    {
        return _loadedModules.Any(a => a.Name == moduleName);
    }

    public Models.Module GetModule(string moduleName)
    {
       return _loadedModules.FirstOrDefault(a => a.Name == moduleName);
    }
}