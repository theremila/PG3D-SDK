namespace Unity.Services.Core.Device;

internal class UnityEngineIdentifier : IUserIdentifierProvider
{
	internal IEngineInstallationId EngineInstallationId; //Field offset: 0x10

	public override string UserId
	{
		 get { } //Length: 70
		 set { } //Length: 3
	}

	public UnityEngineIdentifier(IEngineInstallationId engineInstallationId) { }

	public override string get_UserId() { }

	public override void set_UserId(string value) { }

}
