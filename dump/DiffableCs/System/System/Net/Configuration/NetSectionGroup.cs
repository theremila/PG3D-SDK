namespace System.Net.Configuration;

public sealed class NetSectionGroup : ConfigurationSectionGroup
{

	public AuthenticationModulesSection AuthenticationModules
	{
		 get { } //Length: 44
	}

	public ConnectionManagementSection ConnectionManagement
	{
		 get { } //Length: 44
	}

	public DefaultProxySection DefaultProxy
	{
		 get { } //Length: 44
	}

	public MailSettingsSectionGroup MailSettings
	{
		 get { } //Length: 44
	}

	public RequestCachingSection RequestCaching
	{
		 get { } //Length: 44
	}

	public SettingsSection Settings
	{
		 get { } //Length: 44
	}

	public WebRequestModulesSection WebRequestModules
	{
		 get { } //Length: 44
	}

	public NetSectionGroup() { }

	public AuthenticationModulesSection get_AuthenticationModules() { }

	public ConnectionManagementSection get_ConnectionManagement() { }

	public DefaultProxySection get_DefaultProxy() { }

	public MailSettingsSectionGroup get_MailSettings() { }

	public RequestCachingSection get_RequestCaching() { }

	public SettingsSection get_Settings() { }

	public WebRequestModulesSection get_WebRequestModules() { }

	public static NetSectionGroup GetSectionGroup(Configuration config) { }

}
