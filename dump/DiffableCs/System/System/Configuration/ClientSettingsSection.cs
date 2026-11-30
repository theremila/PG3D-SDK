namespace System.Configuration;

public sealed class ClientSettingsSection : ConfigurationSection
{

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public SettingElementCollection Settings
	{
		 get { } //Length: 44
	}

	public ClientSettingsSection() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public SettingElementCollection get_Settings() { }

}
