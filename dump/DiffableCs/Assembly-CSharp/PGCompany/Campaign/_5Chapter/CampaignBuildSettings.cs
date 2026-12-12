namespace PGCompany.Campaign._5Chapter;

[CreateAssetMenu(fileName = "CampaignBuildSettings", menuName = "ScriptableObjects/CampaignBuildSettings")]
public class CampaignBuildSettings : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CampaignBuildingData, Int32> <>9__1_1; //Field offset: 0x8
		public static Func<CampaignBuildingData, Int32> <>9__2_1; //Field offset: 0x10
		public static Func<CampaignBuildDifficultyGroup, Boolean> <>9__6_0; //Field offset: 0x18
		public static Func<CampaignBuildDifficultyGroup, 丄丌东三下世丐万丒> <>9__6_1; //Field offset: 0x20
		public static Comparison<CampaignBuildingData> <>9__7_0; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal int 丅丕且丙业丅上下丕(CampaignBuildingData left, CampaignBuildingData right) { }

		internal bool 三丈与下东一一丞丗(CampaignBuildDifficultyGroup x) { }

		internal int 上丘三丘上丙下丟丄(CampaignBuildingData x) { }

		internal 丄丌东三下世丐万丒 丝三一东丁万一不丘(CampaignBuildDifficultyGroup x) { }

		internal int 丝丑丛万丙七丝不与(CampaignBuildingData b) { }

	}

	[CompilerGenerated]
	private sealed class 下丌丒三丗万万丈丅
	{
		public int difficultyIndex; //Field offset: 0x10

		public 下丌丒三丗万万丈丅() { }

		internal bool 丑专东丞丛专丑丗丂(CampaignBuildDifficultyGroup x) { }

	}

	[CompilerGenerated]
	private sealed class 不一丏丅丗上丐丐丏
	{
		public 上下丘业且丙丛丟丂 buildType; //Field offset: 0x10
		public int currentLevel; //Field offset: 0x14

		public 不一丏丅丗上丐丐丏() { }

		internal bool 丝丈丅丐专丈丆丞万(CampaignBuildingData b) { }

	}

	[CompilerGenerated]
	private sealed class 丞丟且丑与丂丐丈丅
	{
		public 上下丘业且丙丛丟丂 buildType; //Field offset: 0x10

		public 丞丟且丑与丂丐丈丅() { }

		internal bool 丌专丙丏丗丈丈丂上(CampaignBuildingData x) { }

	}

	public List<CampaignBuildDifficultyGroup> DifficultyGroups; //Field offset: 0x18

	public CampaignBuildSettings() { }

	public List<CampaignBuildingData> 一丗下不世丐丂丙七() { }

	private static void 丄不丞业丈东下丗丛(List<CampaignBuildingData> 丌丅丝丛丞七丈丈三) { }

	private void 丄丕丌与与丙丛丁丅() { }

	public bool 万丒三一丅丐万丆丏(上下丘业且丙丛丟丂 世万丞丌东丑丄丂丏, int 丟丆丄且丄丂七专上, out CampaignBuildingData 丒业且丑与丂丌丘且) { }

	private static int 不丁丕东丘业下丑丛() { }

	public List<CampaignBuildingData> 与丏世一丄且一丌一(int 丐丘丄丒下万丙专丏) { }

	public int 丐丆丕丗下丈世丐丝(上下丘业且丙丛丟丂 世万丞丌东丑丄丂丏) { }

}
