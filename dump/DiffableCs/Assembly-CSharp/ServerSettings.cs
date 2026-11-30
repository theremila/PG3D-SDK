//Type is in global namespace

public class ServerSettings : ScriptableObject
{
	internal enum 三丂丙上丘上世丕七 : int
	{
		NotSet = 0,
		PhotonCloud = 1,
		SelfHosted = 2,
		OfflineMode = 3,
		BestRegion = 4,
	}

	public string AppID; //Field offset: 0x18
	public string VoiceAppID; //Field offset: 0x20
	public string ChatAppID; //Field offset: 0x28
	public 三丂丙上丘上世丕七 HostType; //Field offset: 0x30
	public CloudRegionCode PreferredRegion; //Field offset: 0x34
	public CloudRegionFlag EnabledRegions; //Field offset: 0x38
	public ConnectionProtocol Protocol; //Field offset: 0x3C
	public string ServerAddress; //Field offset: 0x40
	public int ServerPort; //Field offset: 0x48
	public int VoiceServerPort; //Field offset: 0x4C
	public bool JoinLobby; //Field offset: 0x50
	public bool EnableLobbyStatistics; //Field offset: 0x51
	public PhotonLogLevel PunLogging; //Field offset: 0x54
	public DebugLevel NetworkLogging; //Field offset: 0x58
	public bool RunInBackground; //Field offset: 0x59
	public List<String> RpcList; //Field offset: 0x60
	[HideInInspector]
	public bool DisableAutoOpenWizard; //Field offset: 0x68

	public static CloudRegionCode BestRegionCodeInPreferences
	{
		 get { } //Length: 7
	}

	public ServerSettings() { }

	public static CloudRegionCode get_BestRegionCodeInPreferences() { }

	public virtual string ToString() { }

	public static bool 丁丌专丘丁三七东丄(string 世丑业丄东丁世丙丕) { }

	public void 万丂世万丝丑丟丐丑(string 丂不东七丆丐丈业丁) { }

	public void 万丂世万丝丑丟丐丑(string 丂不东七丆丐丈业丁, CloudRegionCode 与丌丂丙丅丟丟专丛) { }

	public static void 丈丘一丈且上丘丏三() { }

	public void 丌丅丕丈一丘丆丌专(string 丂不东七丆丐丈业丁) { }

	public void 丐丝七丐一丁丟世丁(string 丙且与东丆丝丏专丂, int 七丆丙丞专东丛丑丈, string 丝丈丏专丑丘不丛丁) { }

}
