//Type is in global namespace

internal sealed class PlantTheBombNotificationsSystem : PGBehaviour
{
	private enum 上丌丝一东丗丝丟丏 : int
	{
		Bomb = 0,
		Cutters = 1,
	}

	[SerializeField]
	private string keyTitle_LoseInRound; //Field offset: 0x50
	[SerializeField]
	private string keyTitle_WinInRound; //Field offset: 0x58
	[SerializeField]
	private string keyTitle_Draw; //Field offset: 0x60
	[SerializeField]
	private string Key_TheBombHasBeenPlanted; //Field offset: 0x68
	[SerializeField]
	private string Key_DefendThePoint; //Field offset: 0x70
	[SerializeField]
	private string Key_DefuseIt; //Field offset: 0x78
	[SerializeField]
	private string Key_PlantingABomb; //Field offset: 0x80
	[SerializeField]
	private string Key_PlantABomb; //Field offset: 0x88
	[SerializeField]
	private string Key_OnOneOfThePointsBeforeRoundEnds; //Field offset: 0x90
	[SerializeField]
	private string Key_OrStopTheEnemy; //Field offset: 0x98
	[SerializeField]
	private string Key_PreventOpponents; //Field offset: 0xA0
	[SerializeField]
	private string Key_FromPlantingABombBeforeTheRoundEnds; //Field offset: 0xA8
	[SerializeField]
	private string Key_Ally; //Field offset: 0xB0
	[SerializeField]
	private string Key_Enemy; //Field offset: 0xB8
	[SerializeField]
	private string Key_EnemiesAreDefusingTheBomb; //Field offset: 0xC0
	[SerializeField]
	private string Key_DontLetThem; //Field offset: 0xC8
	[SerializeField]
	private string Key_AlliesDefuseTheBomb; //Field offset: 0xD0
	[SerializeField]
	private string Key_ProtectThem; //Field offset: 0xD8
	[SerializeField]
	private string Key_PlantedTheBomb; //Field offset: 0xE0
	[SerializeField]
	private string Key_DefusedTheBomb; //Field offset: 0xE8
	[SerializeField]
	private string Key_ThaBombHasBeenDefused; //Field offset: 0xF0
	[SerializeField]
	private string Key_OpposingTeamHasBeenEliminated; //Field offset: 0xF8
	[SerializeField]
	private string Key_YourTeamHasBeenEliminated; //Field offset: 0x100
	[SerializeField]
	private string keyDescription_EnemyTeamDefeated; //Field offset: 0x108
	[SerializeField]
	private string keyDescription_YourTeamDefeated; //Field offset: 0x110
	[SerializeField]
	private string keyDescription_TimeIsUpBombDontPlaced; //Field offset: 0x118
	[SerializeField]
	private string keyDescription_BombDefused; //Field offset: 0x120
	[SerializeField]
	private string keyDescription_BombExploded; //Field offset: 0x128
	[SerializeField]
	private Color colBlue; //Field offset: 0x130
	[SerializeField]
	private Color colRed; //Field offset: 0x140
	[SerializeField]
	private Color colOrange; //Field offset: 0x150
	[SerializeField]
	private Color colWhite; //Field offset: 0x160
	[SerializeField]
	private GameObject startingState; //Field offset: 0x170
	[SerializeField]
	private GameObject startingStateIconBomb; //Field offset: 0x178
	[SerializeField]
	private GameObject startingStateIconCutters; //Field offset: 0x180
	[SerializeField]
	private UILabel startingStateLabel; //Field offset: 0x188
	[SerializeField]
	private UILabel startingStateSublabel; //Field offset: 0x190
	[SerializeField]
	private UISprite[] startingStateBgSprites; //Field offset: 0x198
	[SerializeField]
	private GameObject bombProcessState; //Field offset: 0x1A0
	[SerializeField]
	private GameObject bombProcessStateIconBomb; //Field offset: 0x1A8
	[SerializeField]
	private GameObject bombProcessStateIconCutters; //Field offset: 0x1B0
	[SerializeField]
	private UILabel bombProcessStateLabel; //Field offset: 0x1B8
	[SerializeField]
	private UILabel bombProcessStateSublabel; //Field offset: 0x1C0
	[SerializeField]
	private UISprite[] bombProcessStateBgSprites; //Field offset: 0x1C8
	[SerializeField]
	private GameObject bombCompletedState; //Field offset: 0x1D0
	[SerializeField]
	private GameObject bombCompletedStateIconBomb; //Field offset: 0x1D8
	[SerializeField]
	private GameObject bombCompletedStateIconCutters; //Field offset: 0x1E0
	[SerializeField]
	private UILabel bombCompletedStateLabel; //Field offset: 0x1E8
	[SerializeField]
	private UILabel bombCompletedStateSublabel; //Field offset: 0x1F0
	[SerializeField]
	private UISprite[] bombCompletedStateBgSprites; //Field offset: 0x1F8
	[SerializeField]
	private GameObject taskCompletedWithSubHeaderState; //Field offset: 0x200
	[SerializeField]
	private GameObject taskCompletedWithSubHeaderStateIconBomb; //Field offset: 0x208
	[SerializeField]
	private GameObject taskCompletedWithSubHeaderStateIconCutters; //Field offset: 0x210
	[SerializeField]
	private UILabel taskCompletedWithSubHeaderStateNickLabel; //Field offset: 0x218
	[SerializeField]
	private UITexture taskCompletedWithSubHeaderStateClanTexture; //Field offset: 0x220
	[SerializeField]
	private UILabel taskCompletedWithSubHeaderStateLabel; //Field offset: 0x228
	[SerializeField]
	private UILabel taskCompletedWithSubHeaderStateSublabel; //Field offset: 0x230
	[SerializeField]
	private UISprite[] taskCompletedWithSubHeaderStateBgSprites; //Field offset: 0x238
	[SerializeField]
	private WidgetLayout taskCompletedWithSubHeaderStateWidgetLayout; //Field offset: 0x240
	[SerializeField]
	private GameObject taskCompletedState; //Field offset: 0x248
	[SerializeField]
	private GameObject taskCompletedStateIconBomb; //Field offset: 0x250
	[SerializeField]
	private GameObject taskCompletedStateIconCutters; //Field offset: 0x258
	[SerializeField]
	private UILabel taskCompletedStateNickLabel; //Field offset: 0x260
	[SerializeField]
	private UITexture taskCompletedStateClanTexture; //Field offset: 0x268
	[SerializeField]
	private UILabel taskCompletedStateLabel; //Field offset: 0x270
	[SerializeField]
	private UISprite[] taskCompletedStateBgSprites; //Field offset: 0x278
	[SerializeField]
	private WidgetLayout taskCompletedStateWidgetLayout; //Field offset: 0x280
	[SerializeField]
	private GameObject taskCompletedWithoutNameState; //Field offset: 0x288
	[SerializeField]
	private GameObject taskCompletedWithoutNameStateIconBomb; //Field offset: 0x290
	[SerializeField]
	private GameObject taskCompletedWithoutNameStateIconCutters; //Field offset: 0x298
	[SerializeField]
	private UILabel taskCompletedWithoutNameStateLabel; //Field offset: 0x2A0
	[SerializeField]
	private UISprite[] taskCompletedWithoutNameStateBgSprites; //Field offset: 0x2A8
	[SerializeField]
	private GameObject allEliminatedState; //Field offset: 0x2B0
	[SerializeField]
	private GameObject allEliminatedStateIconBomb; //Field offset: 0x2B8
	[SerializeField]
	private GameObject allEliminatedStateIconCutters; //Field offset: 0x2C0
	[SerializeField]
	private UILabel allEliminatedStateLabel; //Field offset: 0x2C8
	[SerializeField]
	private UISprite[] allEliminatedStateBgSprites; //Field offset: 0x2D0
	[SerializeField]
	private GameObject endingState; //Field offset: 0x2D8
	[SerializeField]
	private UILabel endingStateHeadLabel; //Field offset: 0x2E0
	[SerializeField]
	private UILabel endingStateDescriptionLabel; //Field offset: 0x2E8
	[SerializeField]
	private UISprite[] endingStateBgSprites; //Field offset: 0x2F0
	private float 丆丟东丕丝丂丒与丞; //Field offset: 0x2F8

	public PlantTheBombNotificationsSystem() { }

	private void Awake() { }

	public void ShowAlliesDefusingBomb() { }

	public void ShowAlliesSettingBomb() { }

	public void ShowAllyDefuseBomb() { }

	public void ShowBombIsPlacedDefuseIt() { }

	public void ShowBombIsPlacedProtectIt() { }

	public void ShowDontLetEnemiesSetBomb() { }

	public void ShowEnemiesDefusingBombDontLetThem() { }

	public void ShowEnemiesKilled() { }

	public void ShowEnemiesSettingBomb() { }

	public void ShowEnemyDefuseBomb() { }

	public void ShowMyTeamKilled() { }

	public void ShowResults(丛丒丑丞丐丗下丑丒 丁丒专丗专丌丘东丌, int 丗上下与丈东不丑与) { }

	public void ShowSetBombOnOneOfPoints() { }

	public void ShowSetBombOrDontLetEnemiesDo() { }

	public void ShowStartMessage() { }

	private void Update() { }

	private void 万丅丈丗上丏丟东丁(上丌丝一东丗丝丟丏 丑世万丝与上七丗丗, string 丞丝丒万丄上丒丅丑, string 丂丅世丌东业丟七丌, string 丕丟丗丁丘丙丌东丗) { }

	private void 万丐一下三业丝丑丂() { }

	private void 三丞丙丌丂丛丄且丟(上丌丝一东丗丝丟丏 丑世万丝与上七丗丗, string 丞丝丒万丄上丒丅丑, string 丕万万专七上业丞一, string 丂丅世丌东业丟七丌, string 丕丟丗丁丘丙丌东丗) { }

	private void 不下丑丐丌丌下世下(上丌丝一东丗丝丟丏 丑世万丝与上七丗丗, string 丞丝丒万丄上丒丅丑, string 丕万万专七上业丞一, string 丂丅世丌东业丟七丌, string 丕丟丗丁丘丙丌东丗) { }

	private void 与不丗万丒丙万七三(string 丒丛丒万专业业丏三, string 丌丛丆丌丁丟世丆丗, string 丂丅世丌东业丟七丌, string 丕丟丗丁丘丙丌东丗) { }

	internal void 丏一一业不丏上丒丄(bool 七东丟丈丂丂丒万不 = false) { }

	private void 丏丝丈东丛专三丝丘(上丌丝一东丗丝丟丏 丑世万丝与上七丗丗, string 丞丝丒万丄上丒丅丑, string 丕万万专七上业丞一, string 丂丅世丌东业丟七丌, string 丕丟丗丁丘丙丌东丗) { }

	private void 专一丂三万与专专万(上丌丝一东丗丝丟丏 丑世万丝与上七丗丗, string 丞丝丒万丄上丒丅丑, string 丂丅世丌东业丟七丌, string 丕丟丗丁丘丙丌东丗) { }

	private void 丛丗丟丄一丞丂与丞(string 丞丝丒万丄上丒丅丑, string 丂丅世丌东业丟七丌, string 丕丟丗丁丘丙丌东丗) { }

	private void 丝与丒七丞东世下世(上丌丝一东丗丝丟丏 丑世万丝与上七丗丗, string 丞丝丒万丄上丒丅丑, string 丕万万专七上业丞一, string 丂丅世丌东业丟七丌, string 丕丟丗丁丘丙丌东丗) { }

}
