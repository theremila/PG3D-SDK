namespace Org.BouncyCastle.Asn1;

public class BerOctetString : DerOctetString, IEnumerable
{
	private const int MaxLength; //Field offset: 0x0
	private readonly IEnumerable octs; //Field offset: 0x18

	public BerOctetString(Byte[] str) { }

	public BerOctetString(IEnumerable octets) { }

	public BerOctetString(Asn1Object obj) { }

	public BerOctetString(Asn1Encodable obj) { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public static BerOctetString FromSequence(Asn1Sequence seq) { }

	private IList GenerateOcts() { }

	public override IEnumerator GetEnumerator() { }

	[Obsolete("Use GetEnumerator() instead")]
	public IEnumerator GetObjects() { }

	public virtual Byte[] GetOctets() { }

	private static Byte[] ToBytes(IEnumerable octs) { }

}
