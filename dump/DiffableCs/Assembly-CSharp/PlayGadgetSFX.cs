//Type is in global namespace

public class PlayGadgetSFX : MonoBehaviour
{
	internal enum 七一丞专丌三丏专世 : int
	{
		noParticles = 0,
		noSpriteSfx = 1,
		both = 2,
		doNothing = 3,
	}

	public 七一丞专丌三丏专世 ifLowDevice; //Field offset: 0x20
	public float time; //Field offset: 0x24
	public AnimationCurve alphaChange; //Field offset: 0x28
	public UIWidget sfxSpriteContainer; //Field offset: 0x30
	public GameObject[] particles; //Field offset: 0x38
	private UILabel 一丑丑丘丐丗三丈丙; //Field offset: 0x40
	private float 丞丐丞丕丙丟丐专丛; //Field offset: 0x48
	private bool 丏丕与七丅丕万丒万; //Field offset: 0x4C
	private bool 丁丘丗丅丞丐三丑丕; //Field offset: 0x4D
	private bool 且一丁专丗下世东丅; //Field offset: 0x4E
	private bool 一丏三丕丛丂一丌丂; //Field offset: 0x4F
	private float 丒丈丘万丟丝丞七七; //Field offset: 0x50
	public ParticleSystemRenderer[] particleRenderers; //Field offset: 0x58
	[Header("Включается для проигрывания анимации")]
	public GameObject sfx; //Field offset: 0x60

	public bool 丗丑丁丑丏万丙丝上
	{
		 get { } //Length: 5
	}

	public PlayGadgetSFX() { }

	private void Awake() { }

	public bool get_IsPlaying() { }

	public void Play() { }

	public void Play(float 丏一东丕丝丅丌一专) { }

	public void Play(bool 丁一且丂丈丟一丐丄) { }

	private void Start() { }

	public void Stop() { }

	private void Update() { }

	internal void 东丆业万丅与专不丕(string 三上上丒东丘丝一丅) { }

}
