namespace System.Net.Configuration;

public sealed class ConnectionManagementSection : ConfigurationSection
{

	public ConnectionManagementElementCollection ConnectionManagement
	{
		 get { } //Length: 44
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public ConnectionManagementSection() { }

	public ConnectionManagementElementCollection get_ConnectionManagement() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

}
