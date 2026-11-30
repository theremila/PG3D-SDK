namespace UnityEngine.Purchasing;

public interface IRetryPolicyInformation
{

	public int NumberOfAttempts
	{
		 get { } //Length: 0
	}

	public int get_NumberOfAttempts() { }

}
