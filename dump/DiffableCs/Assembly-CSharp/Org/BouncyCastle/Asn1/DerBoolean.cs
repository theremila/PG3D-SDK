namespace Org.BouncyCastle.Asn1;

public class DerBoolean : Asn1Object
{
	public static readonly DerBoolean False; //Field offset: 0x0
	public static readonly DerBoolean True; //Field offset: 0x8
	private readonly byte value; //Field offset: 0x10

	public bool IsTrue
	{
		 get { } //Length: 8
	}

	private static DerBoolean() { }

	public DerBoolean(Byte[] val) { }

	private DerBoolean(bool value) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	protected virtual int Asn1GetHashCode() { }

	internal virtual void Encode(DerOutputStream derOut) { }

	internal static DerBoolean FromOctetString(Byte[] value) { }

	public bool get_IsTrue() { }

	public static DerBoolean GetInstance(object obj) { }

	public static DerBoolean GetInstance(bool value) { }

	public static DerBoolean GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public virtual string ToString() { }

}
