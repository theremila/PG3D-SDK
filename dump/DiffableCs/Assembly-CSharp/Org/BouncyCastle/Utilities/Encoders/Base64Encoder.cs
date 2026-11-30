namespace Org.BouncyCastle.Utilities.Encoders;

public class Base64Encoder : IEncoder
{
	protected readonly Byte[] encodingTable; //Field offset: 0x10
	protected byte padding; //Field offset: 0x18
	protected readonly Byte[] decodingTable; //Field offset: 0x20

	public Base64Encoder() { }

	public override int Decode(Byte[] data, int off, int length, Stream outStream) { }

	private int decodeLastBlock(Stream outStream, char c1, char c2, char c3, char c4) { }

	public override int DecodeString(string data, Stream outStream) { }

	public override int Encode(Byte[] data, int off, int length, Stream outStream) { }

	private bool ignore(char c) { }

	protected void InitialiseDecodingTable() { }

	private int nextI(Byte[] data, int i, int finish) { }

	private int nextI(string data, int i, int finish) { }

}
