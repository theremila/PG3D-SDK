//Type is in global namespace

public class GliderSettings : MonoBehaviour
{
	internal enum 丗丐丆七丟丝上丌丘 : int
	{
		Glider = 0,
		Wings = 1,
		Sitting = 2,
		Board = 3,
		Cape = 4,
		AeroSuit = 5,
		Windsurf = 6,
	}

	private const string 业上丆不与丒丞丈专; //Field offset: 0x0
	private string 不专丁下丘丟世丄丐; //Field offset: 0x20
	public 丗丐丆七丟丝上丌丘 gliderType; //Field offset: 0x28
	public Transform[] trailPoints; //Field offset: 0x30
	[SerializeField]
	internal bool hidePlayer; //Field offset: 0x38
	internal PlayerGliderSettings 丕丂东世丄丅丈东上; //Field offset: 0x40
	internal bool 丁丘世丂三上丕丒丒; //Field offset: 0x48
	private int 丕丟丅七业丞丑万下; //Field offset: 0x4C
	private int 丘丗丁丄万丄丛与丆; //Field offset: 0x50
	private int 三丕业丗丂丄丁万七; //Field offset: 0x54
	private int 丙丏丟丆丂丕丆万丌; //Field offset: 0x58
	private int 丝丝丑东丆专丅丞东; //Field offset: 0x5C
	private Animator 不丈丕与丘与丛丏丌; //Field offset: 0x60
	private bool 丕丒万丌七丟与世丁; //Field offset: 0x68

	internal string 东万丕下一东丐东上
	{
		internal get { } //Length: 124
	}

	public GliderSettings() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void 丁丛下不丙七丟专专(Animator 东上丏丗上丗丄丙业) { }

	internal void 丈丟三不世丄东丘不(float 七丅丝丕丅专与丒七, float 且下业东丏三东下丁) { }

	internal string 丙丐丒丝业三且丏丙() { }

}
