namespace System.Collections.Specialized;

[DefaultMember("Item")]
internal class CaseSensitiveStringDictionary : StringDictionary
{

	public virtual string Item
	{
		 get { } //Length: 170
		 set { } //Length: 129
	}

	public CaseSensitiveStringDictionary() { }

	public virtual void Add(string key, string value) { }

	public virtual bool ContainsKey(string key) { }

	public virtual string get_Item(string key) { }

	public virtual void Remove(string key) { }

	public virtual void set_Item(string key, string value) { }

}
