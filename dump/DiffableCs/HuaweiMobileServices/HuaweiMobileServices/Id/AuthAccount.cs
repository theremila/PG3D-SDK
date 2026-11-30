namespace HuaweiMobileServices.Id;

public class AuthAccount : JavaObjectWrapper
{

	public string AccessToken
	{
		 get { } //Length: 87
	}

	public int AccountFlag
	{
		 get { } //Length: 103
	}

	public string AuthorizationCode
	{
		 get { } //Length: 87
	}

	public ISet<Scope> AuthorizedScopes
	{
		 get { } //Length: 201
	}

	public string AvatarUriString
	{
		 get { } //Length: 87
	}

	public int CarrierId
	{
		 get { } //Length: 103
	}

	public string CountryCode
	{
		 get { } //Length: 87
	}

	public AuthAccount CreateDefault
	{
		 get { } //Length: 103
	}

	public string DisplayName
	{
		 get { } //Length: 87
	}

	public string Email
	{
		 get { } //Length: 87
	}

	public long ExpirationTimeSecs
	{
		 get { } //Length: 103
	}

	public bool Expired
	{
		 get { } //Length: 103
	}

	public ISet<Scope> ExtensionScopes
	{
		 get { } //Length: 166
	}

	public string FamilyName
	{
		 get { } //Length: 87
	}

	public int Gender
	{
		 get { } //Length: 103
	}

	public string GivenName
	{
		 get { } //Length: 87
	}

	public AndroidAccount HuaweiAccount
	{
		 get { } //Length: 252
	}

	public string IdToken
	{
		 get { } //Length: 87
	}

	public string OpenId
	{
		 get { } //Length: 87
	}

	public ISet<Scope> RequestedScopes
	{
		 get { } //Length: 166
	}

	public string ServiceCountryCode
	{
		 get { } //Length: 87
	}

	public int Status
	{
		 get { } //Length: 103
	}

	public string Uid
	{
		 get { } //Length: 87
	}

	public string UnionId
	{
		 get { } //Length: 87
	}

	public AuthAccount(AndroidJavaObject javaObject) { }

	public AuthAccount build(string openId, string uid, string displayName, string photoUri, string accessToken, string serviceCountryCode, int status, int gender, Set<Scope> scopes, string serverAuthCode, string unionId, string countryCode, int carrierId) { }

	public string get_AccessToken() { }

	public int get_AccountFlag() { }

	public string get_AuthorizationCode() { }

	public ISet<Scope> get_AuthorizedScopes() { }

	public string get_AvatarUriString() { }

	public int get_CarrierId() { }

	public string get_CountryCode() { }

	public AuthAccount get_CreateDefault() { }

	public string get_DisplayName() { }

	public string get_Email() { }

	public long get_ExpirationTimeSecs() { }

	public bool get_Expired() { }

	public ISet<Scope> get_ExtensionScopes() { }

	public string get_FamilyName() { }

	public int get_Gender() { }

	public string get_GivenName() { }

	public AndroidAccount get_HuaweiAccount() { }

	public string get_IdToken() { }

	public string get_OpenId() { }

	public ISet<Scope> get_RequestedScopes() { }

	public string get_ServiceCountryCode() { }

	public int get_Status() { }

	public string get_Uid() { }

	public string get_UnionId() { }

	public AuthAccount RequestExtraScopes(IList<Scope> list) { }

}
