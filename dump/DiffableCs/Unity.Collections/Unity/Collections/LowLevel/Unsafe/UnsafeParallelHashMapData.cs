namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility]
internal struct UnsafeParallelHashMapData
{
	internal Byte* values; //Field offset: 0x0
	internal Byte* keys; //Field offset: 0x8
	internal Byte* next; //Field offset: 0x10
	internal Byte* buckets; //Field offset: 0x18
	internal int keyCapacity; //Field offset: 0x20
	internal int bucketCapacityMask; //Field offset: 0x24
	internal int allocatedIndexLength; //Field offset: 0x28

	internal static void DeallocateHashMap(UnsafeParallelHashMapData* data, AllocatorHandle allocator) { }

}
