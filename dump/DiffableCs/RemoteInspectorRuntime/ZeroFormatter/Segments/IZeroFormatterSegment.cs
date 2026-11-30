namespace ZeroFormatter.Segments;

internal interface IZeroFormatterSegment
{

	public bool CanDirectCopy() { }

	public ArraySegment<Byte> GetBufferReference() { }

	public int Serialize(ref Byte[] targetBytes, int offset) { }

}
