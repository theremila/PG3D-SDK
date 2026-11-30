namespace System.Collections.Specialized;

[DefaultMember("Item")]
public class StringDictionary : IEnumerable
{
	internal Hashtable contents; //Field offset: 0x10

	public override int Count
	{
		 get { } //Length: 42
	}

	public override string Item
	{
		 get { } //Length: 184
		 set { } //Length: 157
	}

	public override ICollection Keys
	{
		 get { } //Length: 42
	}

	public override ICollection Values
	{
		 get { } //Length: 42
	}

	public StringDictionary() { }

	public override void Add(string key, string value) { }

	internal IDictionary<String, String> AsGenericDictionary() { }

	public override void Clear() { }

	public override bool ContainsKey(string key) { }

	public override bool ContainsValue(string value) { }

	public override int get_Count() { }

	public override string get_Item(string key) { }

	public override ICollection get_Keys() { }

	public override ICollection get_Values() { }

	public override IEnumerator GetEnumerator() { }

	public override void Remove(string key) { }

	public override void set_Item(string key, string value) { }

}
