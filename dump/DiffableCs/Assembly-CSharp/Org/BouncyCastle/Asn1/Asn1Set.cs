namespace Org.BouncyCastle.Asn1;

[DefaultMember("Item")]
public abstract class Asn1Set : Asn1Object, IEnumerable
{
	private class Asn1SetParserImpl : Asn1SetParser, IAsn1Convertible
	{
		private readonly Asn1Set outer; //Field offset: 0x10
		private readonly int max; //Field offset: 0x18
		private int index; //Field offset: 0x1C

		public Asn1SetParserImpl(Asn1Set outer) { }

		public override IAsn1Convertible ReadObject() { }

		public override Asn1Object ToAsn1Object() { }

	}

	private class DerComparer : IComparer
	{

		public DerComparer() { }

		private bool AllZeroesFrom(Byte[] bs, int pos) { }

		public override int Compare(object x, object y) { }

	}

	private readonly IList _set; //Field offset: 0x10

	public override int Count
	{
		 get { } //Length: 73
	}

	public override Asn1Encodable Item
	{
		 get { } //Length: 160
	}

	public Asn1SetParser Parser
	{
		 get { } //Length: 132
	}

	[Obsolete("Use 'Count' property instead")]
	public int Size
	{
		 get { } //Length: 20
	}

	protected private Asn1Set(int capacity) { }

	protected private void AddObject(Asn1Encodable obj) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	protected virtual int Asn1GetHashCode() { }

	public override int get_Count() { }

	public override Asn1Encodable get_Item(int index) { }

	public Asn1SetParser get_Parser() { }

	public int get_Size() { }

	private Asn1Encodable GetCurrent(IEnumerator e) { }

	public override IEnumerator GetEnumerator() { }

	public static Asn1Set GetInstance(object obj) { }

	public static Asn1Set GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	[Obsolete("Use 'object[index]' syntax instead")]
	public Asn1Encodable GetObjectAt(int index) { }

	[Obsolete("Use GetEnumerator() instead")]
	public IEnumerator GetObjects() { }

	protected private void Sort() { }

	public override Asn1Encodable[] ToArray() { }

	public virtual string ToString() { }

}
