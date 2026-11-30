namespace Org.BouncyCastle.Asn1;

public abstract class Asn1TaggedObject : Asn1Object, Asn1TaggedObjectParser, IAsn1Convertible
{
	internal int tagNo; //Field offset: 0x10
	internal bool explicitly; //Field offset: 0x14
	internal Asn1Encodable obj; //Field offset: 0x18

	public override int TagNo
	{
		 get { } //Length: 4
	}

	protected Asn1TaggedObject(int tagNo, Asn1Encodable obj) { }

	protected Asn1TaggedObject(bool explicitly, int tagNo, Asn1Encodable obj) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	protected virtual int Asn1GetHashCode() { }

	public override int get_TagNo() { }

	public static Asn1TaggedObject GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static Asn1TaggedObject GetInstance(object obj) { }

	public Asn1Object GetObject() { }

	public override IAsn1Convertible GetObjectParser(int tag, bool isExplicit) { }

	internal static bool IsConstructed(bool isExplicit, Asn1Object obj) { }

	public bool IsEmpty() { }

	public bool IsExplicit() { }

	public virtual string ToString() { }

}
