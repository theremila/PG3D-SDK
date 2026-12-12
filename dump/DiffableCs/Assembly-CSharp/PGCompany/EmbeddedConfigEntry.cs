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

	public EmbeddedConfigEntry(ConfigId 丆丈丁业丄世丌丗丒, string 丄丙丁丙下丗丟丛丞) { }

	public string get_ConfigHash() { }

	public ConfigId get_ConfigId() { }

	public string get_ConfigJson() { }

	internal void 下丆丙一东丑丒丘一() { }

	internal static string 丞业丅丆业与丄丝丙(string 丂丂业丏丆且万丛丞) { }

}
