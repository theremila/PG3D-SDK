namespace Org.BouncyCastle.Asn1;

public class Asn1InputStream : FilterStream
{
	private readonly int limit; //Field offset: 0x30
	private readonly Byte[][] tmpBuffers; //Field offset: 0x38

	public Asn1InputStream(Stream inputStream) { }

	public Asn1InputStream(Stream inputStream, int limit) { }

	public Asn1InputStream(Byte[] input) { }

	internal override Asn1EncodableVector BuildDerEncodableVector(DefiniteLengthInputStream dIn) { }

	internal Asn1EncodableVector BuildEncodableVector() { }

	private Asn1Object BuildObject(int tag, int tagNo, int length) { }

	internal override DerSequence CreateDerSequence(DefiniteLengthInputStream dIn) { }

	internal override DerSet CreateDerSet(DefiniteLengthInputStream dIn) { }

	internal static Asn1Object CreatePrimitiveDerObject(int tagNo, DefiniteLengthInputStream defIn, Byte[][] tmpBuffers) { }

	internal static int FindLimit(Stream input) { }

	internal static Byte[] GetBuffer(DefiniteLengthInputStream defIn, Byte[][] tmpBuffers) { }

	internal static int ReadLength(Stream s, int limit) { }

	public Asn1Object ReadObject() { }

	internal static int ReadTagNumber(Stream s, int tag) { }

}
