namespace Firebase.Analytics;

internal static class FirebaseAnalyticsInternal
{
	private static FirebaseApp app; //Field offset: 0x0

	private static FirebaseAnalyticsInternal() { }

	public static Task<String> GetAnalyticsInstanceIdAsync() { }

	public static void LogEvent(string name, string parameterName, string parameterValue) { }

	public static void LogEvent(string name, string parameterName, double parameterValue) { }

	public static void LogEvent(string name, string parameterName, long parameterValue) { }

	public static void LogEvent(string name, string parameterName, int parameterValue) { }

	public static void LogEvent(string name) { }

	public static void LogEvent(string name, StringList parameterNames, VariantList parameterValues) { }

	public static void SetAnalyticsCollectionEnabled(bool enabled) { }

	public static void SetUserId(string userId) { }

	public static void SetUserProperty(string name, string property) { }

}
