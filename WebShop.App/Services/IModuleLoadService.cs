using System.Reflection;

namespace WebShop.App.Services;

public interface IModuleLoadService
{
    Task RegisterModule(string moduleName);
    Task<IList<Models.Module>> GetLoadedModules();
    bool IsModuleLoaded(string moduleName);
    Models.Module GetModule(string moduleName);
    
}