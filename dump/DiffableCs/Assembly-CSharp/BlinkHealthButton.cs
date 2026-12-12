//Type is in global namespace

public sealed class BlinkHealthButton : MonoBehaviour
{
	internal enum 丝丞丛专三丂丏丂不 : int
	{
		Health = 0,
		Ammo = 1,
	}

	internal static bool 丄丕丐且不与与世丄; //Field offset: 0x0
	public 丝丞丛专三丂丏丂不 typeButton; //Field offset: 0x20
	private bool 下丙丒丟万不丏丕丞; //Field offset: 0x24
	public float timerBlink; //Field offset: 0x28
	public float maxTimerBlink; //Field offset: 0x2C
	public Color blinkColor; //Field offset: 0x30
	public Color unBlinkColor; //Field offset: 0x40
	public bool isBlinkState; //Field offset: 0x50
	public UISprite[] blinkObjs; //Field offset: 0x58
	public bool isBlinkTemp; //Field offset: 0x60
	public UISprite shine; //Field offset: 0x68
	private Player_move_c 万丝丑丈上世且丗丄; //Field offset: 0x70
	private Color 丑丐丈丞丏与丘丕上; //Field offset: 0x78

	public BlinkHealthButton() { }

	private void Start() { }

	private void Update() { }

}
