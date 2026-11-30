namespace System.Net.Configuration;

public sealed class BypassElement : ConfigurationElement
{

	public string Address
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public BypassElement() { }

	public BypassElement(string address) { }

	public string get_Address() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public void set_Address(string value) { }

}
