namespace ZeroFormatter;

public static class ZeroFormatterInitializer
{
	private static bool registered; //Field offset: 0x0

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	public static void Register() { }

}
