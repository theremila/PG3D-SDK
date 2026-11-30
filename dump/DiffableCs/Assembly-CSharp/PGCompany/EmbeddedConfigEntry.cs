namespace PGCompany;

internal class EmbeddedConfigEntry
{
	private static readonly UTF8Encoding s_utf8Encoding; //Field offset: 0x0
	[SerializeField]
	private ConfigId _configId; //Field offset: 0x10
	[SerializeField]
	private string _configJson; //Field offset: 0x18
	[HideInInspector]
	[SerializeField]
	private string _configHash; //Field offset: 0x20

	public string ConfigHash
	{
		 get { } //Length: 5
	}

	public ConfigId ConfigId
	{
		 get { } //Length: 4
	}

	public string ConfigJson
	{
		 get { } //Length: 5
	}

	private static EmbeddedConfigEntry() { }

	public EmbeddedConfigEntry(ConfigId 丏七丛丙丞丑丝一专, string 丂世丟丘与业世丛丞) { }

	public string get_ConfigHash() { }

	public ConfigId get_ConfigId() { }

	public string get_ConfigJson() { }

	internal static string 丂业万世丄丄丕上上(string 丛丗一七下业上丄丞) { }

	internal void 丕丏丅丈三丗丞丝专() { }

}
