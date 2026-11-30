namespace System.Net.Configuration;

public sealed class ModuleElement : ConfigurationElement
{

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public string Type
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	public ModuleElement() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public string get_Type() { }

	public void set_Type(string value) { }

}
