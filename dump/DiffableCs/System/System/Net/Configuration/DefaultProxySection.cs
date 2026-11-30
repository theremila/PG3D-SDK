namespace System.Net.Configuration;

public sealed class DefaultProxySection : ConfigurationSection
{

	public BypassElementCollection BypassList
	{
		 get { } //Length: 44
	}

	public bool Enabled
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	public ModuleElement Module
	{
		 get { } //Length: 44
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public ProxyElement Proxy
	{
		 get { } //Length: 44
	}

	public bool UseDefaultCredentials
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	public DefaultProxySection() { }

	public BypassElementCollection get_BypassList() { }

	public bool get_Enabled() { }

	public ModuleElement get_Module() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public ProxyElement get_Proxy() { }

	public bool get_UseDefaultCredentials() { }

	protected virtual void PostDeserialize() { }

	protected virtual void Reset(ConfigurationElement parentElement) { }

	public void set_Enabled(bool value) { }

	public void set_UseDefaultCredentials(bool value) { }

}
