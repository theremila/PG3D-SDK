namespace Org.BouncyCastle.Asn1;

internal class IndefiniteLengthInputStream : LimitedInputStream
{
	private int _lookAhead; //Field offset: 0x40
	private bool _eofOn00; //Field offset: 0x44

	internal IndefiniteLengthInputStream(Stream inStream, int limit) { }

	private bool CheckForEof() { }

	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual int ReadByte() { }

	private int RequireByte() { }

	internal void SetEofOn00(bool eofOn00) { }

}
