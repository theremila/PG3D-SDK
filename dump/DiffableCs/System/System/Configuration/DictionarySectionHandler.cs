namespace System.Configuration;

public class DictionarySectionHandler : IConfigurationSectionHandler
{

	protected override string KeyAttributeName
	{
		 get { } //Length: 44
	}

	protected override string ValueAttributeName
	{
		 get { } //Length: 44
	}

	public DictionarySectionHandler() { }

	public override object Create(object parent, object context, XmlNode section) { }

	protected override string get_KeyAttributeName() { }

	protected override string get_ValueAttributeName() { }

}
