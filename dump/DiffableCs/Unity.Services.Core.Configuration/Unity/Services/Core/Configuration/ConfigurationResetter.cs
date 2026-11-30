namespace Unity.Services.Core.Configuration;

internal static class ConfigurationResetter
{

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void RegisterCallbacks() { }

}
