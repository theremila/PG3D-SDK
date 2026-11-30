namespace Unity.Burst;

public static class BurstCompiler
{
	private class FakeDelegate
	{
		[CompilerGenerated]
		private readonly MethodInfo <Method>k__BackingField; //Field offset: 0x10

		[Preserve]
		public MethodInfo Method
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		[CompilerGenerated]
		public MethodInfo get_Method() { }

	}

	internal static bool _IsEnabled; //Field offset: 0x0
	public static readonly BurstCompilerOptions Options; //Field offset: 0x8
	private static readonly MethodInfo DummyMethodInfo; //Field offset: 0x10

	private static BurstCompiler() { }

	private static void DummyMethod() { }

}
