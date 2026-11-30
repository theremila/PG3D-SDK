namespace HuaweiMobileServices.AppLinking;

public interface IReferrerProvider
{

	public ITask<String> GetCustomReferrer() { }

}
