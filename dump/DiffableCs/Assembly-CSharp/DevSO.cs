//Type is in global namespace

[CreateAssetMenu(fileName = "DevSO", menuName = "Rilisoft/SO/DevSO")]
public class DevSO : ScriptableObject
{
	private static DevSO _instance; //Field offset: 0x0
	[CompilerGenerated]
	private static Action 不丗丈业丘下上一丂; //Field offset: 0x8
	[Header("Universal Reward Window")]
	public bool disableUniversalRewardWindow; //Field offset: 0x18
	[Header("Season lobby")]
	public string SeasonLobbyName; //Field offset: 0x20
	[Header("Key mapping")]
	[SerializeField]
	internal 一丞丘丘不丟丟丈下 typeDevice; //Field offset: 0x28
	[SerializeField]
	internal 且七丕东丂下丈丟上 newButtonTypeDEBUG; //Field offset: 0x2C
	[Header("Task Hub AB")]
	[SerializeField]
	internal bool taskHubAB; //Field offset: 0x30
	[Header("Pixel Pass AB")]
	[SerializeField]
	internal bool pixelPassAB; //Field offset: 0x31

	internal static event Action 不丗丈业丘下上一丂
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	internal static DevSO Instance
	{
		internal get { } //Length: 239
	}

	public DevSO() { }

	internal static DevSO get_Instance() { }

	internal void 一三上丗丆且丑丅丂() { }

	[CompilerGenerated]
	internal static void 丁一丏丈丑一丆丛丑(Action 丞丟丟上七丗不下丐) { }

	internal bool 专丝丕丐丕丕一丘七() { }

	[CompilerGenerated]
	internal static void 丘下丁丑专七下七丐(Action 丞丟丟上七丗不下丐) { }

}
