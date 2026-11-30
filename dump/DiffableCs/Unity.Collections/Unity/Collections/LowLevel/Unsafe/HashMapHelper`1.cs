namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
internal struct HashMapHelper
{
	[NativeDisableUnsafePtrRestriction]
	internal Byte* Ptr; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	internal TKey* Keys; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	internal Int32* Next; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	internal Int32* Buckets; //Field offset: 0x0
	internal int Count; //Field offset: 0x0
	internal int Capacity; //Field offset: 0x0
	internal int Log2MinGrowth; //Field offset: 0x0
	internal int BucketCapacity; //Field offset: 0x0
	internal int AllocatedIndex; //Field offset: 0x0
	internal int FirstFreeIdx; //Field offset: 0x0
	internal int SizeOfTValue; //Field offset: 0x0
	internal AllocatorHandle Allocator; //Field offset: 0x0

	internal bool IsCreated
	{
		[IsReadOnly]
		internal get { } //Length: 8
	}

	internal void Dispose() { }

	internal static void Free(HashMapHelper<TKey>* data) { }

	[IsReadOnly]
	internal bool get_IsCreated() { }

}
