namespace Org.BouncyCastle.Utilities.Encoders;

public class HexEncoder : IEncoder
{
	protected readonly Byte[] encodingTable; //Field offset: 0x10
	protected readonly Byte[] decodingTable; //Field offset: 0x18

	public HexEncoder() { }

	public override int Decode(Byte[] data, int off, int length, Stream outStream) { }

	public override int DecodeString(string data, Stream outStream) { }

	public override int Encode(Byte[] data, int off, int length, Stream outStream) { }

	private static bool Ignore(char c) { }

	protected void InitialiseDecodingTable() { }

}
