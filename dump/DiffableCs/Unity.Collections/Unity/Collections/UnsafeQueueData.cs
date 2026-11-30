namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
internal struct UnsafeQueueData
{
	public IntPtr m_FirstBlock; //Field offset: 0x0
	public IntPtr m_LastBlock; //Field offset: 0x8
	public int m_MaxItems; //Field offset: 0x10
	public int m_CurrentRead; //Field offset: 0x14
	public Byte* m_CurrentWriteBlockTLS; //Field offset: 0x18

	public static void DeallocateQueue(UnsafeQueueData* data, AllocatorHandle allocator) { }

}
