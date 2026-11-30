namespace System;

public static class AppContext
{
	[Flags]
	private enum SwitchValueState : int
	{
		HasFalseValue = 1,
		HasTrueValue = 2,
		HasLookedForOverride = 4,
		UnknownValue = 8,
	}

	private static readonly Dictionary<String, SwitchValueState> s_switchMap; //Field offset: 0x0
	private static bool s_defaultsInitialized; //Field offset: 0x8

	public static string BaseDirectory
	{
		 get { } //Length: 131
	}

	private static AppContext() { }

	public static string get_BaseDirectory() { }

	private static void InitializeDefaultSwitchValues() { }

	public static bool TryGetSwitch(string switchName, out bool isEnabled) { }

}
