namespace UnityEngine.Purchasing.Registration;

[NullableContext(2)]
internal interface ICoreRegistryHelper
{

	public string CloudEnvironment
	{
		 get { } //Length: 0
	}

	public string CloudProjectId
	{
		 get { } //Length: 0
	}

	public string EnvironmentId
	{
		 get { } //Length: 0
	}

	public string ExternalUserId
	{
		 get { } //Length: 0
	}

	public string InstallationId
	{
		 get { } //Length: 0
	}

	public string PlayerId
	{
		 get { } //Length: 0
	}

	public string get_CloudEnvironment() { }

	public string get_CloudProjectId() { }

	public string get_EnvironmentId() { }

	public string get_ExternalUserId() { }

	public string get_InstallationId() { }

	public string get_PlayerId() { }

}
