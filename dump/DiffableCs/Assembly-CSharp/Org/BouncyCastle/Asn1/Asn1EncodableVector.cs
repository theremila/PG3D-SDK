namespace Org.BouncyCastle.Asn1;

[DefaultMember("Item")]
public class Asn1EncodableVector : IEnumerable
{
	private IList v; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 73
	}

	public Asn1Encodable Item
	{
		 get { } //Length: 160
	}

	[Obsolete("Use 'Count' property instead")]
	public int Size
	{
		 get { } //Length: 73
	}

	public Asn1EncodableVector(Asn1Encodable[] v) { }

	public void Add(Asn1Encodable[] objs) { }

	public void AddOptional(Asn1Encodable[] objs) { }

	public static Asn1EncodableVector FromEnumerable(IEnumerable e) { }

	[Obsolete("Use 'object[index]' syntax instead")]
	public Asn1Encodable Get(int index) { }

	public int get_Count() { }

	public Asn1Encodable get_Item(int index) { }

	public int get_Size() { }

	public override IEnumerator GetEnumerator() { }

}
