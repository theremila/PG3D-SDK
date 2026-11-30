namespace UnityEngine.Purchasing.Registration;

[Nullable(0)]
[NullableContext(2)]
internal sealed class CoreRegistryHelper : ICoreRegistryHelper
{
	private IEngineInstallationId m_InstallationId; //Field offset: 0x10
	private ICloudProjectId m_CloudProjectId; //Field offset: 0x18
	private IEnvironmentId m_EnvironmentId; //Field offset: 0x20
	private IPlayerId m_PlayerId; //Field offset: 0x28
	private IExternalUserId m_ExternalUserId; //Field offset: 0x30
	private IProjectConfiguration m_ProjectConfiguration; //Field offset: 0x38

	public override string CloudEnvironment
	{
		 get { } //Length: 123
	}

	public override string CloudProjectId
	{
		 get { } //Length: 98
	}

	public override string EnvironmentId
	{
		 get { } //Length: 98
	}

	public override string ExternalUserId
	{
		 get { } //Length: 98
	}

	public override string InstallationId
	{
		 get { } //Length: 98
	}

	public override string PlayerId
	{
		 get { } //Length: 98
	}

	public CoreRegistryHelper() { }

	public override string get_CloudEnvironment() { }

	public override string get_CloudProjectId() { }

	public override string get_EnvironmentId() { }

	public override string get_ExternalUserId() { }

	public override string get_InstallationId() { }

	public override string get_PlayerId() { }

	[NullableContext(1)]
	private static T Resolve(ref T cached) { }

}
