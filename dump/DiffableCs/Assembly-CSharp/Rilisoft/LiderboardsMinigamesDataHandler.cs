namespace Rilisoft;

internal class LiderboardsMinigamesDataHandler
{
	[JsonProperty("d", NullValueHandling = NullValueHandling::Ignore (1))]
	public List<LiderboardsMinigamesGameModeData> Data; //Field offset: 0x10

	public LiderboardsMinigamesDataHandler() { }

}
