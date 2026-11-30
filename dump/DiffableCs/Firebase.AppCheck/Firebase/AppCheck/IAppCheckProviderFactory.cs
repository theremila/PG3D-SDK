namespace Firebase.AppCheck;

public interface IAppCheckProviderFactory
{

	public IAppCheckProvider CreateProvider(FirebaseApp app) { }

}
