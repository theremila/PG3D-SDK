namespace Org.BouncyCastle.Asn1;

public class DerApplicationSpecific : Asn1Object
{
	private readonly bool isConstructed; //Field offset: 0x10
	private readonly int tag; //Field offset: 0x14
	private readonly Byte[] octets; //Field offset: 0x18

	public int ApplicationTag
	{
		 get { } //Length: 4
	}

	internal DerApplicationSpecific(bool isConstructed, int tag, Byte[] octets) { }

	public DerApplicationSpecific(int tag, Byte[] octets) { }

	public DerApplicationSpecific(int tag, Asn1Encodable obj) { }

	public DerApplicationSpecific(bool isExplicit, int tag, Asn1Encodable obj) { }

	public DerApplicationSpecific(int tagNo, Asn1EncodableVector vec) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	protected virtual int Asn1GetHashCode() { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public int get_ApplicationTag() { }

	public Byte[] GetContents() { }

	private int GetLengthOfHeader(Byte[] data) { }

	public Asn1Object GetObject() { }

	public Asn1Object GetObject(int derTagNo) { }

	public bool IsConstructed() { }

	private Byte[] ReplaceTagNumber(int newTag, Byte[] input) { }

}
