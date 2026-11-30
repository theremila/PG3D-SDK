namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
public static class CollectionHelper
{
	[BurstCompile]
	internal struct DummyJob : IJob
	{

		public override void Execute() { }

	}


	internal static int AssumePositive(int value) { }

	public static int Log2Floor(int value) { }

	internal static bool ShouldDeallocate(AllocatorHandle allocator) { }

}
