//Type is in global namespace

[CreateAssetMenu(fileName = "SetsConfig", menuName = "ScriptableObjects/SetsConfig", order = 2)]
internal sealed class SetsConfig : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SetsSettings, Single> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal float 丗丙不丕丕丅丗专不(SetsSettings x) { }

	}

	private static SetsConfig _instance; //Field offset: 0x0
	[SerializeField]
	internal List<SetsSettings> listSetSettings; //Field offset: 0x18
	[SerializeField]
	internal Dictionary<String, SetsSettings> dictionarySetSettings; //Field offset: 0x20

	internal static SetsConfig Instance
	{
		internal get { } //Length: 383
	}

	public SetsConfig() { }

	internal static SetsConfig get_Instance() { }

	public void 丄丒一下丛万丗丙丞() { }

	public void 丗丞下丛丆丞丄丑上() { }

	private void 东不丞东丂不丄不丕() { }

}
