namespace HuaweiMobileServices.Ads;

public class BannerView : JavaObjectWrapper
{

	public override string AdId
	{
		 get { } //Length: 87
	}

	public override IAdListener AdListener
	{
		 set { } //Length: 247
	}

	public override BannerAdSize BannerAdSize
	{
		 get { } //Length: 103
		 set { } //Length: 196
	}

	public override long BannerRefresh
	{
		 set { } //Length: 222
	}

	public override bool Loading
	{
		 get { } //Length: 103
	}

	public BannerView(AndroidJavaObject javaObject) { }

	public override void Destroy() { }

	public override string get_AdId() { }

	public override BannerAdSize get_BannerAdSize() { }

	public override bool get_Loading() { }

	public override void LoadAd(AdParam paramAdParam) { }

	public override void Pause() { }

	public override void Resume() { }

	public override void set_AdListener(IAdListener value) { }

	public override void set_BannerAdSize(BannerAdSize value) { }

	public override void set_BannerRefresh(long value) { }

}
