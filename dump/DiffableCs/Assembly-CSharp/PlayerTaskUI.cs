//Type is in global namespace

internal sealed class PlayerTaskUI : PGBehaviour
{
	[SerializeField]
	internal UILabel taskLabel; //Field offset: 0x50
	[SerializeField]
	internal UILabel timerLabel; //Field offset: 0x58
	[SerializeField]
	internal UISprite backgroundSprite; //Field offset: 0x60

	public PlayerTaskUI() { }

}
