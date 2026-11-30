namespace UnityEngine.Profiling;

[MovedFrom("UnityEngine")]
[NativeHeader("Runtime/Profiler/ScriptBindings/Profiler.bindings.h")]
[NativeHeader("Runtime/ScriptingBackend/ScriptingApi.h")]
[NativeHeader("NativeKernel/Allocator/MemoryManager.h")]
[NativeHeader("NativeKernel/Utilities/MemoryUtilities.h")]
[NativeHeader("Runtime/Profiler/MemoryProfiler.h")]
[NativeHeader("Runtime/Profiler/Profiler.h")]
[UsedByNativeCode]
public sealed class Profiler
{

	public static bool enabled
	{
		[NativeConditional("ENABLE_PROFILER")]
		[NativeMethod(Name = "profiler_is_enabled", IsFreeFunction = True, IsThreadSafe = True)]
		 get { } //Length: 42
	}

	public static long usedHeapSizeLong
	{
		[NativeMethod(Name = "GetUsedHeapSize", IsFreeFunction = True)]
		 get { } //Length: 42
	}

	[NativeConditional("ENABLE_PROFILER")]
	[NativeMethod(Name = "profiler_is_enabled", IsFreeFunction = True, IsThreadSafe = True)]
	public static bool get_enabled() { }

	[NativeMethod(Name = "GetUsedHeapSize", IsFreeFunction = True)]
	public static long get_usedHeapSizeLong() { }

	[NativeConditional("ENABLE_PROFILER")]
	[NativeMethod(Name = "GetRegisteredGFXDriverMemory", IsThreadSafe = True)]
	[StaticAccessor("MemoryProfiler", StaticAccessorType::DoubleColon (2))]
	public static long GetAllocatedMemoryForGraphicsDriver() { }

	[NativeMethod(Name = "scripting_gc_get_heap_size", IsFreeFunction = True)]
	public static long GetMonoHeapSizeLong() { }

	[NativeMethod(Name = "scripting_gc_get_used_size", IsFreeFunction = True)]
	public static long GetMonoUsedSizeLong() { }

	[NativeMethod(Name = "ProfilerBindings::GetRuntimeMemorySizeLong", IsFreeFunction = True)]
	public static long GetRuntimeMemorySizeLong(object o) { }

	private static long GetRuntimeMemorySizeLong_Injected(IntPtr o) { }

	[NativeConditional("ENABLE_MEMORY_MANAGER")]
	[NativeMethod(Name = "GetTotalAllocatedMemory")]
	[StaticAccessor("GetMemoryManager()", StaticAccessorType::Dot (0))]
	public static long GetTotalAllocatedMemoryLong() { }

}
