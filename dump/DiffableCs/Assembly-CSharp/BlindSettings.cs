//Type is in global namespace

[CreateAssetMenu(fileName = "BlindSettings", menuName = "ScriptableObjects/BlindSettings", order = 0)]
internal class BlindSettings : ScriptableObject
{
	private static BlindSettings _instance; //Field offset: 0x0
	[SerializeField]
	private List<丄与下丞下下丄丏丟> names; //Field offset: 0x18
	[SerializeField]
	private List<String> effectPaths; //Field offset: 0x20

	internal static BlindSettings Instance
	{
		internal get { } //Length: 206
	}

	public BlindSettings() { }

	internal static BlindSettings get_Instance() { }

	internal string 一丌且且不一专专丕(丄与下丞下下丄丏丟 丂丙丟丞丈丆丄丟丄) { }

	internal bool 下丌东东世丗与丙丌(丄与下丞下下丄丏丟 丘丄且丌丁丐丝丂丅) { }

}
