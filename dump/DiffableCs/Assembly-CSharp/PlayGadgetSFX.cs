//Type is in global namespace

public class PlayGadgetSFX : MonoBehaviour
{
	internal enum 下七丏万与丈丑丞上 : int
	{
		noParticles = 0,
		noSpriteSfx = 1,
		both = 2,
		doNothing = 3,
	}

	public 下七丏万与丈丑丞上 ifLowDevice; //Field offset: 0x20
	public float time; //Field offset: 0x24
	public AnimationCurve alphaChange; //Field offset: 0x28
	public UIWidget sfxSpriteContainer; //Field offset: 0x30
	public GameObject[] particles; //Field offset: 0x38
	private UILabel 丒专丗丂丈且丂丅与; //Field offset: 0x40
	private float 丙世万丟丞丅上与丂; //Field offset: 0x48
	private bool 丕下丈上丁下丁七丟; //Field offset: 0x4C
	private bool 丄丑丘丙丑丆且与上; //Field offset: 0x4D
	private bool 丒丈丅不万三下七专; //Field offset: 0x4E
	private bool 丅丐专上下丕一三世; //Field offset: 0x4F
	private float 丐世丂丁东且丐丐且; //Field offset: 0x50
	public ParticleSystemRenderer[] particleRenderers; //Field offset: 0x58
	[Header("Включается для проигрывания анимации")]
	public GameObject sfx; //Field offset: 0x60

	public bool 丞丐下丟不丐丕一丄
	{
		 get { } //Length: 5
	}

	public PlayGadgetSFX() { }

	private void Awake() { }

	public bool get_IsPlaying() { }

	public void Play() { }

	public void Play(float 且与丆一丒丌业丒业) { }

	public void Play(bool 世东七丏丈丅一东与) { }

	private void Start() { }

	public void Stop() { }

	private void Update() { }

	internal void 与下上丐丁上七不三(string 丘业丑丕丕丅丙与不) { }

}
