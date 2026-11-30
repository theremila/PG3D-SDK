namespace System.Collections.Specialized;

[DefaultMember("Item")]
internal class GenericAdapter : IDictionary<String, String>, ICollection<KeyValuePair`2<String, String>>, IEnumerable<KeyValuePair`2<String, String>>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__25 : IEnumerator<KeyValuePair`2<String, String>>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<String, String> <>2__current; //Field offset: 0x18
		public GenericAdapter <>4__this; //Field offset: 0x28
		private IEnumerator <>7__wrap1; //Field offset: 0x30

		private override KeyValuePair<String, String> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.String>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 11
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 69
		}

		[DebuggerHidden]
		public <GetEnumerator>d__25(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override KeyValuePair<String, String> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.String>>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private class ICollectionToGenericCollectionAdapter : ICollection<String>, IEnumerable<String>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__14 : IEnumerator<String>, IDisposable, IEnumerator
		{
			private int <>1__state; //Field offset: 0x10
			private string <>2__current; //Field offset: 0x18
			public ICollectionToGenericCollectionAdapter <>4__this; //Field offset: 0x20
			private IEnumerator <>7__wrap1; //Field offset: 0x28

			private override string System.Collections.Generic.IEnumerator<System.String>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 5
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 5
			}

			[DebuggerHidden]
			public <GetEnumerator>d__14(int <>1__state) { }

			private void <>m__Finally1() { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		private StringDictionary _internal; //Field offset: 0x10
		private KeyOrValue _keyOrValue; //Field offset: 0x18

		public override int Count
		{
			 get { } //Length: 42
		}

		public override bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public ICollectionToGenericCollectionAdapter(StringDictionary source, KeyOrValue keyOrValue) { }

		public override void Add(string item) { }

		public override void Clear() { }

		public override bool Contains(string item) { }

		public override void CopyTo(String[] array, int arrayIndex) { }

		public override int get_Count() { }

		public override bool get_IsReadOnly() { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__14))]
		public override IEnumerator<String> GetEnumerator() { }

		private ICollection GetUnderlyingCollection() { }

		public override bool Remove(string item) { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public void ThrowNotSupportedException() { }

	}

	public enum KeyOrValue : int
	{
		Key = 0,
		Value = 1,
	}

	private StringDictionary m_stringDictionary; //Field offset: 0x10
	private ICollectionToGenericCollectionAdapter _values; //Field offset: 0x18
	private ICollectionToGenericCollectionAdapter _keys; //Field offset: 0x20

	public override int Count
	{
		 get { } //Length: 42
	}

	public override string Item
	{
		 get { } //Length: 238
		 set { } //Length: 129
	}

	public override ICollection<String> Keys
	{
		 get { } //Length: 219
	}

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.String>>.IsReadOnly
	{
		private get { } //Length: 3
	}

	public override ICollection<String> Values
	{
		 get { } //Length: 219
	}

	internal GenericAdapter(StringDictionary stringDictionary) { }

	public override void Add(string key, string value) { }

	public override void Clear() { }

	public override bool ContainsKey(string key) { }

	public override int get_Count() { }

	public override string get_Item(string key) { }

	public override ICollection<String> get_Keys() { }

	public override ICollection<String> get_Values() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__25))]
	public override IEnumerator<KeyValuePair`2<String, String>> GetEnumerator() { }

	public override bool Remove(string key) { }

	public override void set_Item(string key, string value) { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.String>>.Add(KeyValuePair<String, String> item) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.String>>.Contains(KeyValuePair<String, String> item) { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.String>>.CopyTo(KeyValuePair<String, String>[] array, int arrayIndex) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.String>>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.String>>.Remove(KeyValuePair<String, String> item) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGetValue(string key, out string value) { }

}
