namespace HuaweiMobileServices.Ads;

public interface IAdListener
{

	public void OnAdClicked() { }

	public void OnAdClosed() { }

	public void OnAdFailed(int reason) { }

	public void OnAdImpression() { }

	public void OnAdLeave() { }

	public void OnAdLoaded() { }

	public void OnAdOpened() { }

}
