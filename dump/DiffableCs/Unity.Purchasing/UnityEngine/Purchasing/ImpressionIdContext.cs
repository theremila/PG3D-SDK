namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal static class ImpressionIdContext
{
	[Nullable(2)]
	private static string s_Current; //Field offset: 0x0

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetStaticsOnLoad() { }

	public static string TakeOrMint() { }

}
