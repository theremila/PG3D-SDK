namespace HuaweiMobileServices.Utils;

public class AndroidIntent : JavaObjectWrapper
{

	public AndroidJavaObject Intent
	{
		 get { } //Length: 20
	}

	public AndroidIntent(AndroidJavaObject javaObject) { }

	public AndroidIntent(AndroidJavaClass activityClass) { }

	public AndroidJavaObject get_Intent() { }

	public bool GetBoolExtra(string name, bool defaultValue) { }

	public bool GetHasExtra(string name) { }

	public int GetIntExtra(string name) { }

	public AndroidBundle GetParcelableExtra(string name) { }

	public string GetStringExtra(string name) { }

}
