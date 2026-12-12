//Type is in global namespace

public class ServerSettings : ScriptableObject
{
	internal enum 七丞丁丌世丟不与与 : int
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
	public 七丞丁丌世丟不与与 HostType; //Field offset: 0x30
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

	public static bool 万不丞丐丐三丟三丂(string 丟不丏丐三丈丏不业) { }

	public void 下丛三且丂丑丄丛丈(string 丄丂丑七业丅丛丛丈) { }

	public void 不东下丒丂丝丈丑一(string 丂丞丂不上丂与世丈, int 丂东丛丈丅世丘丈丈, string 丄七丒丞丙丕丁不万) { }

	public void 丐七不丏万与万不世(string 丄丂丑七业丅丛丛丈) { }

	public void 丐七不丏万与万不世(string 丄丂丑七业丅丛丛丈, CloudRegionCode 三丐与丆丕丂丞丄且) { }

	public static void 丙丑丞东上上丏与上() { }

}
