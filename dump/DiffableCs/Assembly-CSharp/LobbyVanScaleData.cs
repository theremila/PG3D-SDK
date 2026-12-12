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

		internal void 丝丞丄下丝且丞丙丒() { }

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

	internal static Vector3 丆丅丕不丆业专丏丌(string 丑丏上万七丈丆丁不, string 丑东世世下丟且世丙) { }

	internal static Vector3 上丟且东丈七专业丈(string 丑丏上万七丈丆丁不, string 丑东世世下丟且世丙) { }

	internal static Vector3 丑丈丅丙上丒丈丌丈(string 丑丏上万七丈丆丁不, string 丑东世世下丟且世丙) { }

	internal static Vector3 专上不丄一丐万专三(string 丑丏上万七丈丆丁不, string 丑东世世下丟且世丙) { }

	private void 丝丞丄下丝且丞丙丒() { }

}
