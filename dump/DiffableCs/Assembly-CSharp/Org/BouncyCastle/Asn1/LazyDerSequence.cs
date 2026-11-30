namespace Org.BouncyCastle.Asn1;

[DefaultMember("Item")]
internal class LazyDerSequence : DerSequence
{
	private Byte[] encoded; //Field offset: 0x18

	public virtual int Count
	{
		 get { } //Length: 31
	}

	public virtual Asn1Encodable Item
	{
		 get { } //Length: 45
	}

	internal LazyDerSequence(Byte[] encoded) { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public virtual int get_Count() { }

	public virtual Asn1Encodable get_Item(int index) { }

	public virtual IEnumerator GetEnumerator() { }

	private void Parse() { }

}
