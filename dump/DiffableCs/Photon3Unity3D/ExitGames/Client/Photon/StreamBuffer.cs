namespace ExitGames.Client.Photon;

public class StreamBuffer : Stream
{
	private const int DefaultInitialSize; //Field offset: 0x0
	private int pos; //Field offset: 0x28
	private int len; //Field offset: 0x2C
	private Byte[] buf; //Field offset: 0x30

	public virtual bool CanRead
	{
		 get { } //Length: 5
	}

	public virtual bool CanSeek
	{
		 get { } //Length: 5
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 5
	}

	public virtual long Length
	{
		 get { } //Length: 7
	}

	public virtual long Position
	{
		 get { } //Length: 7
		 set { } //Length: 20
	}

	public StreamBuffer(int size = 0) { }

	public StreamBuffer(Byte[] buf) { }

	private bool CheckSize(int size) { }

	public void Compact() { }

	public virtual void Flush() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	public Byte[] GetBuffer() { }

	public Byte[] GetBufferAndAdvance(int length, out int offset) { }

	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual int ReadByte() { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public virtual void set_Position(long value) { }

	public void SetCapacityMinimum(int neededSize) { }

	public virtual void SetLength(long value) { }

	public Byte[] ToArray() { }

	public virtual void Write(Byte[] buffer, int srcOffset, int count) { }

	public virtual void WriteByte(byte value) { }

}
