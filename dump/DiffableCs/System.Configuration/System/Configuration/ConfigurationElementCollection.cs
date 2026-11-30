namespace System.Configuration;

[DebuggerDisplay("Count = {Count}")]
public abstract class ConfigurationElementCollection : ConfigurationElement
{

	public override ConfigurationElementCollectionType CollectionType
	{
		 get { } //Length: 44
	}

	protected override string ElementName
	{
		 get { } //Length: 44
	}

	protected override bool ThrowOnDuplicate
	{
		 get { } //Length: 44
	}

	protected abstract ConfigurationElement CreateNewElement() { }

	public override ConfigurationElementCollectionType get_CollectionType() { }

	protected override string get_ElementName() { }

	protected override bool get_ThrowOnDuplicate() { }

	protected abstract object GetElementKey(ConfigurationElement element) { }

}
