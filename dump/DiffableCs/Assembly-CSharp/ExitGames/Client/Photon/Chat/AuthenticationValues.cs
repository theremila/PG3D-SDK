namespace ExitGames.Client.Photon.Chat;

public class AuthenticationValues
{
	private CustomAuthenticationType authType; //Field offset: 0x10
	[CompilerGenerated]
	private string <AuthGetParameters>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private object <AuthPostData>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Token>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <UserId>k__BackingField; //Field offset: 0x30

	public string AuthGetParameters
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private object AuthPostData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CustomAuthenticationType AuthType
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public string Token
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string UserId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public AuthenticationValues() { }

	public AuthenticationValues(string userId) { }

	public override void AddAuthParameter(string key, string value) { }

	[CompilerGenerated]
	public string get_AuthGetParameters() { }

	[CompilerGenerated]
	public object get_AuthPostData() { }

	public CustomAuthenticationType get_AuthType() { }

	[CompilerGenerated]
	public string get_Token() { }

	[CompilerGenerated]
	public string get_UserId() { }

	[CompilerGenerated]
	public void set_AuthGetParameters(string value) { }

	[CompilerGenerated]
	private void set_AuthPostData(object value) { }

	public void set_AuthType(CustomAuthenticationType value) { }

	[CompilerGenerated]
	public void set_Token(string value) { }

	[CompilerGenerated]
	public void set_UserId(string value) { }

	public override void SetAuthPostData(string stringData) { }

	public override void SetAuthPostData(Byte[] byteData) { }

	public virtual string ToString() { }

}
