namespace Firebase.AppCheck;

public interface IAppCheckProvider
{

	public Task<AppCheckToken> GetTokenAsync() { }

}
