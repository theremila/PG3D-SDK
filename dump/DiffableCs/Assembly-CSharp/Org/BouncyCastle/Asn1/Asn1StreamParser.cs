namespace Org.BouncyCastle.Asn1;

public class Asn1StreamParser
{
	private readonly Stream _in; //Field offset: 0x10
	private readonly int _limit; //Field offset: 0x18
	private readonly Byte[][] tmpBuffers; //Field offset: 0x20

	public Asn1StreamParser(Stream inStream) { }

	public Asn1StreamParser(Stream inStream, int limit) { }

	public Asn1StreamParser(Byte[] encoding) { }

	internal IAsn1Convertible ReadImplicit(bool constructed, int tag) { }

	internal IAsn1Convertible ReadIndef(int tagValue) { }

	public override IAsn1Convertible ReadObject() { }

	internal Asn1Object ReadTaggedObject(bool constructed, int tag) { }

	internal Asn1EncodableVector ReadVector() { }

	private void Set00Check(bool enabled) { }

}
