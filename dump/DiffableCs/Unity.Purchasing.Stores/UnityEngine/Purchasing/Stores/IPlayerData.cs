namespace UnityEngine.Purchasing.Stores;

[NullableContext(1)]
internal interface IPlayerData
{

	public string DisplayName
	{
		 get { } //Length: 0
	}

	public bool FirebaseDefaultAppConfigured
	{
		 get { } //Length: 0
	}

	public Task<PlayerIdentity> CreatePlayerIdentityAsync(string impressionId = null) { }

	public string get_DisplayName() { }

	public bool get_FirebaseDefaultAppConfigured() { }

	public CheckoutLocation GetCheckoutLocation() { }

}
