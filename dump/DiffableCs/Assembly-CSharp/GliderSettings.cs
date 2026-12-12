//Type is in global namespace

public class GliderSettings : MonoBehaviour
{
	internal enum 丐丅丄东丞丑丙上丄 : int
	{
		Glider = 0,
		Wings = 1,
		Sitting = 2,
		Board = 3,
		Cape = 4,
		AeroSuit = 5,
		Windsurf = 6,
	}

	private const string 丗丅丂三丙丑丙与丆; //Field offset: 0x0
	private string 专东丟丝丐上丕东丛; //Field offset: 0x20
	public 丐丅丄东丞丑丙上丄 gliderType; //Field offset: 0x28
	public Transform[] trailPoints; //Field offset: 0x30
	[SerializeField]
	internal bool hidePlayer; //Field offset: 0x38
	internal PlayerGliderSettings 丞丏上丈不丏万丅丏; //Field offset: 0x40
	internal bool 与万万丝专上三业丟; //Field offset: 0x48
	private int 丁丅丒丅丕一七丞丛; //Field offset: 0x4C
	private int 一业丁丂丌一不与世; //Field offset: 0x50
	private int 丁丞丝业下丕丄丅万; //Field offset: 0x54
	private int 丞丐丌三一丟一丟业; //Field offset: 0x58
	private int 且丆丒丄丁东万丆专; //Field offset: 0x5C
	private Animator 东与丛世且丆丙丌万; //Field offset: 0x60
	private bool 丄丞丅丙丈与丒丝与; //Field offset: 0x68

	internal string 业不丐丅丅下丒一万
	{
		internal get { } //Length: 124
	}

	public GliderSettings() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal string 丁丙丁七丅上一七丝() { }

	internal void 丆丅丂丈一万丆丟丙(float 不丒丑业一丑七丞东, float 丝丆丙丐三丈丘丐丂) { }

	private void 与七丁专丘丙不不丘(Animator 丟一且世丆丕世丟丙) { }

}
