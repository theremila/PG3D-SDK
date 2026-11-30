namespace HuaweiMobileServices.RemoteConfig;

public interface IAGConnectConfig
{

	public bool DeveloperMode
	{
		 set { } //Length: 0
	}

	public void Apply(ConfigValues values) { }

	public void ApplyDefault(Dictionary<String, Object> map) { }

	public void ApplyDefault(string xmlPath) { }

	public void ClearAll() { }

	public ITask<ConfigValues> Fetch() { }

	public ITask<ConfigValues> Fetch(long intervalSeconds) { }

	public Dictionary<String, Object> GetMergedAll() { }

	public string GetSource(string key) { }

	public bool GetValueAsBoolean(string key) { }

	public Byte[] GetValueAsByteArray(string key) { }

	public double GetValueAsDouble(string key) { }

	public long GetValueAsLong(string key) { }

	public string GetValueAsString(string key) { }

	public ConfigValues LoadLastFetched() { }

	public void set_DeveloperMode(bool value) { }

}
