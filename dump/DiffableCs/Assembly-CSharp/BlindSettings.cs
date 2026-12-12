//Type is in global namespace

[CreateAssetMenu(fileName = "BlindSettings", menuName = "ScriptableObjects/BlindSettings", order = 0)]
internal class BlindSettings : ScriptableObject
{
	private static BlindSettings _instance; //Field offset: 0x0
	[SerializeField]
	private List<丙不丄丗丐丗东与三> names; //Field offset: 0x18
	[SerializeField]
	private List<String> effectPaths; //Field offset: 0x20

	internal static BlindSettings Instance
	{
		internal get { } //Length: 206
	}

	public BlindSettings() { }

	internal static BlindSettings get_Instance() { }

	internal string 一丆专丟丞丘业七万(丙不丄丗丐丗东与三 丐丌丏丈丝专丕丗丘) { }

	internal bool 丑专一丐业七七丕丄(丙不丄丗丐丗东与三 七不与丅丛丌下东三) { }

}
