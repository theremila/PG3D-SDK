namespace Org.BouncyCastle.Asn1;

public class DerBitString : DerStringBase
{
	private static readonly Char[] table; //Field offset: 0x0
	protected readonly Byte[] mData; //Field offset: 0x10
	protected readonly int mPadBits; //Field offset: 0x18

	public override int IntValue
	{
		 get { } //Length: 232
	}

	public override int PadBits
	{
		 get { } //Length: 4
	}

	private static DerBitString() { }

	public DerBitString(Byte[] data, int padBits) { }

	public DerBitString(Byte[] data) { }

	public DerBitString(int namedBits) { }

	public DerBitString(Asn1Encodable obj) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	protected virtual int Asn1GetHashCode() { }

	internal virtual void Encode(DerOutputStream derOut) { }

	internal static DerBitString FromAsn1Octets(Byte[] octets) { }

	public override int get_IntValue() { }

	public override int get_PadBits() { }

	public override Byte[] GetBytes() { }

	public static DerBitString GetInstance(object obj) { }

	public static DerBitString GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public override Byte[] GetOctets() { }

	public virtual string GetString() { }

}
