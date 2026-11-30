//Type is in global namespace

public class InGameGUIPart_TeamDuel : InGameGUIPartContainer
{
	[Header("Score container")]
	public TeamDuelPlayerIcons teamDuelPlayerIcons; //Field offset: 0x28
	public TeamDuelPlayerIcon[] teamDuelRedPlayerIcons; //Field offset: 0x30
	public TeamDuelPlayerIcon[] teamDuelBluePlayerIcons; //Field offset: 0x38
	[Header("RoundUI")]
	public GameObject roundUI; //Field offset: 0x40
	public UISprite[] roundShields; //Field offset: 0x48
	public UILabel labelRoundScore; //Field offset: 0x50
	public UILabel labelRoundTime; //Field offset: 0x58
	public UILabel[] labelRound; //Field offset: 0x60
	public GameObject stickers; //Field offset: 0x68

	public InGameGUIPart_TeamDuel() { }

	private void Awake() { }

}
