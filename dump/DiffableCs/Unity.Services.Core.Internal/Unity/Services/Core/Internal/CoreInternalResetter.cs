namespace Unity.Services.Core.Internal;

internal static class CoreInternalResetter
{

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void RegisterCallbacks() { }

}
