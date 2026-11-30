//Type is in global namespace

[CreateAssetMenu(fileName = "LobbyVanScaleData", menuName = "Rilisoft/SO/LobbyVanScaleData")]
internal sealed class LobbyVanScaleData : ScriptableObject
{
	public sealed class LobbyDataEntry
	{
		[SerializeField]
		internal string lobbyName; //Field offset: 0x10
		[Header("Default Scale")]
		[SerializeField]
		internal Vector3 defaultVanScale; //Field offset: 0x18
		[SerializeField]
		internal Vector3 defaultHeaderScale; //Field offset: 0x24
		[SerializeField]
		private List<VanDataEntry> vanOverrides; //Field offset: 0x30
		private Dictionary<String, VanDataEntry> _vanOverridesDict; //Field offset: 0x38

		internal Dictionary<String, VanDataEntry> VanOverridesDict
		{
			internal get { } //Length: 43
		}

		public LobbyDataEntry() { }

		internal Dictionary<String, VanDataEntry> get_VanOverridesDict() { }

		internal void 东不丞东丂不丄不丕() { }

	}

	public sealed class VanDataEntry
	{
		[SerializeField]
		internal string vanName; //Field offset: 0x10
		[Header("Override Scale")]
		[SerializeField]
		internal Vector3 vanScale; //Field offset: 0x18
		[SerializeField]
		internal Vector3 headerScale; //Field offset: 0x24
		[Header("Override Offset")]
		[SerializeField]
		internal Vector3 vanOffset; //Field offset: 0x30
		[SerializeField]
		internal Vector3 headerOffset; //Field offset: 0x3C

		public VanDataEntry() { }

	}

	private static LobbyVanScaleData _instance; //Field offset: 0x0
	[SerializeField]
	private List<LobbyDataEntry> scaleData; //Field offset: 0x18
	private Dictionary<String, LobbyDataEntry> _scaleDataDict; //Field offset: 0x20

	internal static LobbyVanScaleData Instance
	{
		internal get { } //Length: 206
	}

	internal Dictionary<String, LobbyDataEntry> ScaleDataDict
	{
		internal get { } //Length: 43
	}

	public LobbyVanScaleData() { }

	internal static LobbyVanScaleData get_Instance() { }

	internal Dictionary<String, LobbyDataEntry> get_ScaleDataDict() { }

	internal static Vector3 七丒万丘不万东丂丌(string 三丈丛丒且上丈一丂, string 丗丂世丟下丄一丙世) { }

	internal static Vector3 万且万东丕丈专丈三(string 三丈丛丒且上丈一丂, string 丗丂世丟下丄一丙世) { }

	internal static Vector3 与丕丗下专下一世丑(string 三丈丛丒且上丈一丂, string 丗丂世丟下丄一丙世) { }

	internal static Vector3 丏丟下丅丞一丐且丈(string 三丈丛丒且上丈一丂, string 丗丂世丟下丄一丙世) { }

	private void 东不丞东丂不丄不丕() { }

}
