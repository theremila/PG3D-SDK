//Type is in global namespace

public class ConnectSceneMainMenu : MonoBehaviour
{
	public GameObject goBtn; //Field offset: 0x20
	public GameObject battleRoyalePlayMethodContainer; //Field offset: 0x28
	public UILabel rulesLabel; //Field offset: 0x30
	public DisableObjectFromTimer serverIsNotAvalible; //Field offset: 0x38
	public DisableObjectFromTimer accountBlockedLabel; //Field offset: 0x40
	public CategoryButtonsController categoryButtonsController; //Field offset: 0x48
	public BtnCategory deathmatchToggle; //Field offset: 0x50
	public BtnCategory teamFightToogle; //Field offset: 0x58
	public BtnCategory spleefToogle; //Field offset: 0x60
	public BtnCategory flagCaptureToogle; //Field offset: 0x68
	public BtnCategory capturePointsToogle; //Field offset: 0x70
	public BtnCategory freePlayToggle; //Field offset: 0x78
	public BtnCategory duelToggle; //Field offset: 0x80
	public BtnCategory deadlyToogle; //Field offset: 0x88
	public BtnCategory TeamDuelToggle; //Field offset: 0x90
	public BtnCategory competitionToggle; //Field offset: 0x98
	public BtnCategory battleRoyaleToggle; //Field offset: 0xA0
	public BtnCategory armRaceToggle; //Field offset: 0xA8
	public Transform battlePassHolder; //Field offset: 0xB0
	public Transform pixelPassHolder; //Field offset: 0xB8
	public BtnCategory[] modeButtonByLevel; //Field offset: 0xC0
	public UILabel[] modeUnlockLabelByLevel; //Field offset: 0xC8
	public BtnCategory modeButtonDuel; //Field offset: 0xD0
	public UILabel modeDuelRatingNeedLabel; //Field offset: 0xD8
	public GameObject modeDuelRatingNeed; //Field offset: 0xE0
	public GameObject gameEventInfoObject; //Field offset: 0xE8
	public DoubleRewardConnectScene doubleRewardConnectScene; //Field offset: 0xF0
	public NeedSquadLevelConnectScene needSquadLevelConncectScene; //Field offset: 0xF8
	[SerializeField]
	internal MapHint mapHint; //Field offset: 0x100
	[SerializeField]
	internal CategoryHint miniGameHint; //Field offset: 0x108

	public ConnectSceneMainMenu() { }

}
