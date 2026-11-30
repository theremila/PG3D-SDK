namespace com.amazon.mas.cpt.ads;

public interface IAmazonMobileAds
{

	public void AddAdCollapsedListener(AdCollapsedDelegate responseDelegate) { }

	public void AddAdDismissedListener(AdDismissedDelegate responseDelegate) { }

	public void AddAdExpandedListener(AdExpandedDelegate responseDelegate) { }

	public void AddAdFailedToLoadListener(AdFailedToLoadDelegate responseDelegate) { }

	public void AddAdLoadedListener(AdLoadedDelegate responseDelegate) { }

	public void AddAdResizedListener(AdResizedDelegate responseDelegate) { }

	public IsEqual AreAdsEqual(AdPair adPair) { }

	public void CloseFloatingBannerAd(Ad ad) { }

	public Ad CreateFloatingBannerAd(Placement placement) { }

	public Ad CreateInterstitialAd() { }

	public void EnableGeoLocation(ShouldEnable shouldEnable) { }

	public void EnableLogging(ShouldEnable shouldEnable) { }

	public void EnableTesting(ShouldEnable shouldEnable) { }

	public IsReady IsInterstitialAdReady() { }

	public LoadingStarted LoadAndShowFloatingBannerAd(Ad ad) { }

	public LoadingStarted LoadInterstitialAd() { }

	public void RegisterApplication() { }

	public void RemoveAdCollapsedListener(AdCollapsedDelegate responseDelegate) { }

	public void RemoveAdDismissedListener(AdDismissedDelegate responseDelegate) { }

	public void RemoveAdExpandedListener(AdExpandedDelegate responseDelegate) { }

	public void RemoveAdFailedToLoadListener(AdFailedToLoadDelegate responseDelegate) { }

	public void RemoveAdLoadedListener(AdLoadedDelegate responseDelegate) { }

	public void RemoveAdResizedListener(AdResizedDelegate responseDelegate) { }

	public void SetApplicationKey(ApplicationKey applicationKey) { }

	public AdShown ShowInterstitialAd() { }

	public void UnityFireEvent(string jsonMessage) { }

}
