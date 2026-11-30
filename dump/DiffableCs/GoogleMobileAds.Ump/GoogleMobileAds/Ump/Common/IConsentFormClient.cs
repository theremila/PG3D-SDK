namespace GoogleMobileAds.Ump.Common;

public interface IConsentFormClient
{

	public void Load(Action onFormLoaded, Action<FormError> onError) { }

	public void LoadAndShowConsentFormIfRequired(Action<FormError> onDismissed) { }

	public void Show(Action<FormError> onDismissed) { }

}
