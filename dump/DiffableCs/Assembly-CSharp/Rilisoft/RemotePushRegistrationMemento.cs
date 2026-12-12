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

	public RemotePushRegistrationMemento(string 上三专丗丐丈丛专丐, DateTime 万丐万丕丅丏丂下不, string 丝丗丙丛丈专丁丒丙) { }

	public override bool Equals(RemotePushRegistrationMemento 丙丁不下下丅东丄三) { }

	public virtual bool Equals(object 丕世上丌丆丌丑丆且) { }

	public string get_RegistrationId() { }

	public string get_RegistrationTime() { }

	public string get_Version() { }

	public virtual int GetHashCode() { }

}
