namespace HuaweiMobileServices.RemoteConfig;

internal class AGConnectConfigWrapper : JavaObjectWrapper, IAGConnectConfig
{

	public override bool DeveloperMode
	{
		 set { } //Length: 279
	}

	public AGConnectConfigWrapper(AndroidJavaObject javaObject) { }

	public override void Apply(ConfigValues values) { }

	public override void ApplyDefault(Dictionary<String, Object> map) { }

	public override void ApplyDefault(string xmlPath) { }

	public override void ClearAll() { }

	public override ITask<ConfigValues> Fetch() { }

	public override ITask<ConfigValues> Fetch(long intervalSeconds) { }

	public override Dictionary<String, Object> GetMergedAll() { }

	public override string GetSource(string key) { }

	public override bool GetValueAsBoolean(string paramString) { }

	public override Byte[] GetValueAsByteArray(string paramString) { }

	public override double GetValueAsDouble(string paramString) { }

	public override long GetValueAsLong(string paramString) { }

	public override string GetValueAsString(string paramString) { }

	public override ConfigValues LoadLastFetched() { }

	public override void set_DeveloperMode(bool value) { }

}
