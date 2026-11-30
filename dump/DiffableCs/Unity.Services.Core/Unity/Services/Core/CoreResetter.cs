namespace Unity.Services.Core;

public static class CoreResetter
{
	private static readonly List<Action> s_ResetCallbacks; //Field offset: 0x0
	[CompilerGenerated]
	private static Action OnResetComplete; //Field offset: 0x8

	private static CoreResetter() { }

	internal static void ExecuteResets() { }

	public static void Register(Action resetCallback) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void RegisterCoreCallbacks() { }

}
