namespace System.Text.Json;

internal sealed class PooledByteBufferWriter : IBufferWriter<Byte>, IDisposable
{
	private Byte[] _rentedBuffer; //Field offset: 0x10
	private int _index; //Field offset: 0x18

	public ReadOnlyMemory<Byte> WrittenMemory
	{
		 get { } //Length: 144
	}

	private PooledByteBufferWriter() { }

	public PooledByteBufferWriter(int initialCapacity) { }

	public override void Advance(int count) { }

	private void CheckAndResizeBuffer(int sizeHint) { }

	public void ClearAndReturnBuffers() { }

	private void ClearHelper() { }

	public static PooledByteBufferWriter CreateEmptyInstanceForCaching() { }

	public override void Dispose() { }

	public ReadOnlyMemory<Byte> get_WrittenMemory() { }

	public override Memory<Byte> GetMemory(int sizeHint = 256) { }

	public void InitializeEmptyInstance(int initialCapacity) { }

}
