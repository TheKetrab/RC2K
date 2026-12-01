
namespace RC2K.DataAccess.Interfaces;

public interface IEnvironmentProvider
{
    string GetPersistentServerAuthKeyName();
    string ResolveContainerName(string entityName);
}
