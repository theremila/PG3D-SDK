namespace Rilisoft;

[Obsolete("Use TokenMetadata instead")]
internal struct RemotePushRegistrationMemento : IEquatable<RemotePushRegistrationMemento>
{
	[SerializeField]
	private string registrationId; //Field offset: 0x0
	[SerializeField]
	private string registrationTime; //Field offset: 0x8
	[SerializeField]
	private string version; //Field offset: 0x10

	public string RegistrationId
	{
		 get { } //Length: 26
	}

	public string RegistrationTime
	{
		 get { } //Length: 27
	}

	public string Version
	{
		 get { } //Length: 27
	}

	public RemotePushRegistrationMemento(string 丂丝丙丈上丈丄下东, DateTime 丕丏且丏七丆专东丂, string 丘且一丞业丈丕丂丛) { }

	public override bool Equals(RemotePushRegistrationMemento 东丙丘丘万七且专丗) { }

	public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

	public string get_RegistrationId() { }

	public string get_RegistrationTime() { }

	public string get_Version() { }

	public virtual int GetHashCode() { }

}
