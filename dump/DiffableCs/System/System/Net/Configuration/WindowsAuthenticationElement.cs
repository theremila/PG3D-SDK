namespace System.Net.Configuration;

public sealed class WindowsAuthenticationElement : ConfigurationElement
{

	public int DefaultCredentialsHandleCacheSize
	{
		 get { } //Length: 44
		 set { } //Length: 655
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public WindowsAuthenticationElement() { }

	public int get_DefaultCredentialsHandleCacheSize() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public void set_DefaultCredentialsHandleCacheSize(int value) { }

}
