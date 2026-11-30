//Type is in global namespace

public sealed class BlinkHealthButton : MonoBehaviour
{
	internal enum 丌丌上丅世丒丝东丗 : int
	{
		Health = 0,
		Ammo = 1,
	}

	internal static bool 且丒丄丂丄丞丛丛丞; //Field offset: 0x0
	public 丌丌上丅世丒丝东丗 typeButton; //Field offset: 0x20
	private bool 丏丙丏丙丑一丘丏丞; //Field offset: 0x24
	public float timerBlink; //Field offset: 0x28
	public float maxTimerBlink; //Field offset: 0x2C
	public Color blinkColor; //Field offset: 0x30
	public Color unBlinkColor; //Field offset: 0x40
	public bool isBlinkState; //Field offset: 0x50
	public UISprite[] blinkObjs; //Field offset: 0x58
	public bool isBlinkTemp; //Field offset: 0x60
	public UISprite shine; //Field offset: 0x68
	private Player_move_c 三丆丄下业丞丘丏一; //Field offset: 0x70
	private Color 丌丟与丆丝世三专上; //Field offset: 0x78

	public BlinkHealthButton() { }

	private void Start() { }

	private void Update() { }

}
