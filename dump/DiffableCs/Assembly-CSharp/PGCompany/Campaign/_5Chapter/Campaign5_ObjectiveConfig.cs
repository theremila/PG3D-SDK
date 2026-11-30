namespace PGCompany.Campaign._5Chapter;

[CreateAssetMenu(fileName = "Campaign5_ObjectiveConfig", menuName = "Campaign/Campaign5 Objective Config")]
public class Campaign5_ObjectiveConfig : ScriptableObject
{
	internal class Campaign5Objective
	{
		[SerializeField]
		private string _lvlTitle; //Field offset: 0x10
		[SerializeField]
		private 丐丝丒丘七丆专丙七 _stageId; //Field offset: 0x18
		[SerializeField]
		private StarRule _firstStarRule; //Field offset: 0x20
		[SerializeField]
		private StarRule _secondStarRule; //Field offset: 0x28
		[SerializeField]
		private StarRule _thirdStarRule; //Field offset: 0x30

		public StarRule FirstStarRule
		{
			 get { } //Length: 5
		}

		public string LvlTitle
		{
			 get { } //Length: 77
		}

		public string SceneName
		{
			 get { } //Length: 288
		}

		public StarRule SecondStarRule
		{
			 get { } //Length: 5
		}

		public 丐丝丒丘七丆专丙七 StageId
		{
			 get { } //Length: 4
		}

		public StarRule ThirdStarRule
		{
			 get { } //Length: 5
		}

		public Campaign5Objective() { }

		public StarRule get_FirstStarRule() { }

		public string get_LvlTitle() { }

		public string get_SceneName() { }

		public StarRule get_SecondStarRule() { }

		public 丐丝丒丘七丆专丙七 get_StageId() { }

		public StarRule get_ThirdStarRule() { }

	}

	internal class StarRule
	{
		[SerializeField]
		private 丐世世丙业三与丟丘 _conditionType; //Field offset: 0x10
		[SerializeField]
		private string _starLocalizeKey; //Field offset: 0x18
		[SerializeField]
		private float _floatValue; //Field offset: 0x20

		public 丐世世丙业三与丟丘 ConditionType
		{
			 get { } //Length: 4
		}

		public float FloatValue
		{
			 get { } //Length: 6
		}

		public string StarLocalizeKey
		{
			 get { } //Length: 5
		}

		public StarRule() { }

		public 丐世世丙业三与丟丘 get_ConditionType() { }

		public float get_FloatValue() { }

		public string get_StarLocalizeKey() { }

	}

	internal enum 丐世世丙业三与丟丘 : int
	{
		LegacyDefault = 0,
		Win = 1,
		MaxDifficulty = 2,
		WithoutHits = 3,
		FinishUnderTime = 4,
		KillAtLeastEnemies = 5,
		WithoutKills = 6,
		BuildBaseAtLeastPercent = 7,
		CollectAllGems = 8,
		NoDeaths = 9,
		NoMistakes = 10,
		IsBaseGetDamaged = 11,
		ParkourTotalEnemiesToKill = 12,
		IsEnoughMobsKilled = 13,
		ParkourTimeForGetThreeStars = 14,
		IsEnoughSecretSniperHeadshots = 15,
		MaxDifficultyOrWithoutHits = 16,
	}

	internal enum 丐丝丒丘七丆专丙七 : int
	{
		None = 0,
		Level1_Campaign5 = 1,
		Level1_Additional_Campaign5 = 2,
		Level2_Campaign5 = 3,
		Level3_Campaign5 = 4,
		Level4_Campaign5 = 5,
		Level4_2stage_Campaign5 = 6,
		Level4_3stage_Campaign5 = 7,
		Level4_4stage_Campaign5 = 8,
		Level4_5stage_Campaign5 = 9,
		Level5_Campaign5 = 10,
		Level6_Campaign5 = 11,
	}

	[SerializeField]
	private List<Campaign5Objective> _campaign5Objectives; //Field offset: 0x18
	private Dictionary<String, Campaign5Objective> _lookup; //Field offset: 0x20

	public Campaign5_ObjectiveConfig() { }

	private void 丐下一丁丙丈丟丟丈() { }

	public bool 丕丁万世东丗丏丅丘(string 丕丙丐丈丄万专丄丞, out Campaign5Objective 丅丐不丛丂丟丐一下) { }

	public static string 业丑丂丆丂且丐丌下(丐丝丒丘七丆专丙七 丘丌世丛万上丌七丏) { }

}
