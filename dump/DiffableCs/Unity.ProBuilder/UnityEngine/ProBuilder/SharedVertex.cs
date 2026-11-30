namespace UnityEngine.ProBuilder;

[DefaultMember("Item")]
public sealed class SharedVertex : ICollection<Int32>, IEnumerable<Int32>, IEnumerable
{
	[FormerlySerializedAs("array")]
	[FormerlySerializedAs("m_Vertexes")]
	[SerializeField]
	private Int32[] m_Vertices; //Field offset: 0x10

	public override int Count
	{
		 get { } //Length: 26
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 29
	}

	public int Item
	{
		 get { } //Length: 43
	}

	public SharedVertex(IEnumerable<Int32> indexes) { }

	public SharedVertex(SharedVertex sharedVertex) { }

	public override void Add(int item) { }

	public override void Clear() { }

	public override bool Contains(int item) { }

	public override void CopyTo(Int32[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public int get_Item(int i) { }

	public override IEnumerator<Int32> GetEnumerator() { }

	public static void GetSharedVertexLookup(IList<SharedVertex> sharedVertices, Dictionary<Int32, Int32> lookup) { }

	public static SharedVertex[] GetSharedVerticesWithPositions(IList<Vector3> positions) { }

	public override bool Remove(int item) { }

	internal static void SetCoincident(ref Dictionary<Int32, Int32>& lookup, IEnumerable<Int32> vertices) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	internal static SharedVertex[] ToSharedVertices(IEnumerable<KeyValuePair`2<Int32, Int32>> lookup) { }

	private static SharedVertex[] ToSharedVertices(List<List`1<Int32>> list) { }

	public virtual string ToString() { }

}
