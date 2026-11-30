namespace HuaweiMobileServices.Ads;

public class InterstitialAd : JavaObjectWrapper
{

	public string AdId
	{
		 set { } //Length: 196
	}

	public IAdListener AdListener
	{
		 set { } //Length: 247
	}

	public bool Loaded
	{
		 get { } //Length: 103
	}

	public bool Loading
	{
		 get { } //Length: 103
	}

	public IRewardAdListener RewardAdListener
	{
		 set { } //Length: 247
	}

	public InterstitialAd() { }

	public bool get_Loaded() { }

	public bool get_Loading() { }

	public void LoadAd(AdParam paramAdParam) { }

	public void set_AdId(string value) { }

	public void set_AdListener(IAdListener value) { }

	public void set_RewardAdListener(IRewardAdListener value) { }

	public void Show() { }

}
