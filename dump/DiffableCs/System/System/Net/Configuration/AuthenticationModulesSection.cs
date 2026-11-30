namespace System.Net.Configuration;

public sealed class AuthenticationModulesSection : ConfigurationSection
{

	public AuthenticationModuleElementCollection AuthenticationModules
	{
		 get { } //Length: 44
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public AuthenticationModulesSection() { }

	public AuthenticationModuleElementCollection get_AuthenticationModules() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	protected virtual void InitializeDefault() { }

	protected virtual void PostDeserialize() { }

}
