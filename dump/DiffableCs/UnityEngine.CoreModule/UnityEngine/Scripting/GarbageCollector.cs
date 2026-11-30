namespace UnityEngine.Scripting;

[NativeHeader("Runtime/Scripting/GarbageCollector.h")]
public static class GarbageCollector
{

	public static ulong incrementalTimeSliceNanoseconds
	{
		 get { } //Length: 42
	}

	public static bool isIncremental
	{
		[NativeMethod("GetIncrementalEnabled")]
		 get { } //Length: 42
	}

	[NativeMethod("CollectIncrementalWrapper")]
	[NativeThrows]
	public static bool CollectIncremental(ulong nanoseconds = 0) { }

	public static ulong get_incrementalTimeSliceNanoseconds() { }

	[NativeMethod("GetIncrementalEnabled")]
	public static bool get_isIncremental() { }

}
