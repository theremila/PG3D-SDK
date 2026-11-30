namespace Unity.Services.Core.Device.Internal;

public interface IEngineInstallationId : IServiceComponent
{

	public string GetOrCreateIdentifier() { }

}
