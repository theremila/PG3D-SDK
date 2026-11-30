namespace MoonSharp.Interpreter;

[DefaultMember("Item")]
internal class Table : RefIdObject, IScriptPrivateResource
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<TablePair, TablePair> <>9__56_0; //Field offset: 0x8
		public static Func<TablePair, DynValue> <>9__58_0; //Field offset: 0x10
		public static Func<TablePair, DynValue> <>9__60_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal DynValue <get_Keys>b__58_0(TablePair n) { }

		internal TablePair <get_Pairs>b__56_0(TablePair n) { }

		internal DynValue <get_Values>b__60_0(TablePair n) { }

	}

	private readonly LinkedList<TablePair> m_Values; //Field offset: 0x18
	private readonly LinkedListIndex<DynValue, TablePair> m_ValueMap; //Field offset: 0x20
	private readonly LinkedListIndex<String, TablePair> m_StringMap; //Field offset: 0x28
	private readonly LinkedListIndex<Int32, TablePair> m_ArrayMap; //Field offset: 0x30
	private readonly Script m_Owner; //Field offset: 0x38
	private int m_InitArray; //Field offset: 0x40
	private int m_CachedLength; //Field offset: 0x44
	private bool m_ContainsNilEntries; //Field offset: 0x48
	private Table m_MetaTable; //Field offset: 0x50

	public object Item
	{
		 get { } //Length: 36
		 set { } //Length: 477
	}

	public object Item
	{
		 get { } //Length: 180
		 set { } //Length: 133
	}

	public IEnumerable<DynValue> Keys
	{
		 get { } //Length: 273
	}

	public int Length
	{
		 get { } //Length: 258
	}

	public Table MetaTable
	{
		 get { } //Length: 5
		 set { } //Length: 54
	}

	public override Script OwnerScript
	{
		 get { } //Length: 5
	}

	public IEnumerable<TablePair> Pairs
	{
		 get { } //Length: 273
	}

	public IEnumerable<DynValue> Values
	{
		 get { } //Length: 273
	}

	public Table(Script owner) { }

	public Table(Script owner, DynValue[] arrayValues) { }

	public void Append(DynValue value) { }

	public void Clear() { }

	public void CollectDeadKeys() { }

	public DynValue Get(object key) { }

	public DynValue Get(DynValue key) { }

	public DynValue Get(int key) { }

	public DynValue Get(string key) { }

	public DynValue Get(Object[] keys) { }

	public object get_Item(object key) { }

	public object get_Item(Object[] keys) { }

	public IEnumerable<DynValue> get_Keys() { }

	public int get_Length() { }

	public Table get_MetaTable() { }

	public override Script get_OwnerScript() { }

	public IEnumerable<TablePair> get_Pairs() { }

	public IEnumerable<DynValue> get_Values() { }

	private int GetIntegralKey(double d) { }

	private Nullable<TablePair> GetNextOf(LinkedListNode<TablePair> linkedListNode) { }

	internal void InitNextArrayKeys(DynValue val, bool lastpos) { }

	public Nullable<TablePair> NextKey(DynValue v) { }

	private bool PerformTableRemove(LinkedListIndex<T, TablePair> listIndex, T key, bool isNumber) { }

	private void PerformTableSet(LinkedListIndex<T, TablePair> listIndex, T key, DynValue keyDynValue, DynValue value, bool isNumber, int appendKey) { }

	public DynValue RawGet(Object[] keys) { }

	public DynValue RawGet(object key) { }

	public DynValue RawGet(int key) { }

	public DynValue RawGet(string key) { }

	public DynValue RawGet(DynValue key) { }

	private static DynValue RawGetValue(LinkedListNode<TablePair> linkedListNode) { }

	public bool Remove(string key) { }

	public bool Remove(int key) { }

	public bool Remove(DynValue key) { }

	public bool Remove(object key) { }

	public bool Remove(Object[] keys) { }

	private Table ResolveMultipleKeys(Object[] keys, out object key) { }

	public void Set(Object[] keys, DynValue value) { }

	public void Set(object key, DynValue value) { }

	public void Set(DynValue key, DynValue value) { }

	public void Set(int key, DynValue value) { }

	public void Set(string key, DynValue value) { }

	public void set_Item(Object[] keys, object value) { }

	public void set_Item(object key, object value) { }

	public void set_MetaTable(Table value) { }

}
