namespace Org.BouncyCastle.Asn1;

public class DerExternal : Asn1Object
{
	private DerObjectIdentifier directReference; //Field offset: 0x10
	private DerInteger indirectReference; //Field offset: 0x18
	private Asn1Object dataValueDescriptor; //Field offset: 0x20
	private int encoding; //Field offset: 0x28
	private Asn1Object externalContent; //Field offset: 0x30

	public Asn1Object DataValueDescriptor
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public DerObjectIdentifier DirectReference
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public int Encoding
	{
		 get { } //Length: 4
		 set { } //Length: 147
	}

	public Asn1Object ExternalContent
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public DerInteger IndirectReference
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public DerExternal(Asn1EncodableVector vector) { }

	public DerExternal(DerObjectIdentifier directReference, DerInteger indirectReference, Asn1Object dataValueDescriptor, DerTaggedObject externalData) { }

	public DerExternal(DerObjectIdentifier directReference, DerInteger indirectReference, Asn1Object dataValueDescriptor, int encoding, Asn1Object externalData) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	protected virtual int Asn1GetHashCode() { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public Asn1Object get_DataValueDescriptor() { }

	public DerObjectIdentifier get_DirectReference() { }

	public int get_Encoding() { }

	public Asn1Object get_ExternalContent() { }

	public DerInteger get_IndirectReference() { }

	private static Asn1Object GetObjFromVector(Asn1EncodableVector v, int index) { }

	public void set_DataValueDescriptor(Asn1Object value) { }

	public void set_DirectReference(DerObjectIdentifier value) { }

	public void set_Encoding(int value) { }

	public void set_ExternalContent(Asn1Object value) { }

	public void set_IndirectReference(DerInteger value) { }

	private static void WriteEncodable(MemoryStream ms, Asn1Encodable e) { }

}
