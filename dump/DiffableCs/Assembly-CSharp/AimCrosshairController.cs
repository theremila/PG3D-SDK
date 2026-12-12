//Type is in global namespace

public class AimCrosshairController : MonoBehaviour
{
	public UISprite aimUpSprite; //Field offset: 0x20
	public UISprite aimDownSprite; //Field offset: 0x28
	public UISprite aimRightSprite; //Field offset: 0x30
	public UISprite aimLeftSprite; //Field offset: 0x38
	public UISprite aimCenterSprite; //Field offset: 0x40
	public UISprite aimUpLeftSprite; //Field offset: 0x48
	public UISprite aimDownLeftSprite; //Field offset: 0x50
	public UISprite aimDownRightSprite; //Field offset: 0x58
	public UISprite aimUpRightSprite; //Field offset: 0x60
	[Header("Headshot Hitmarker")]
	public GameObject headshotHitmarker; //Field offset: 0x68
	public List<UITexture> headshotHitmarkerSprites; //Field offset: 0x70
	[SerializeField]
	private float headshotHitmarkerLifeTime; //Field offset: 0x78
	private float 丌三丟丌东丅丛丌丂; //Field offset: 0x7C
	private bool 丘专丒东丅丆丆丙东; //Field offset: 0x80
	private Color 丁丗丆丂丂丘丙业丛; //Field offset: 0x84
	public TweenAlpha aimHitTweenAlpha; //Field offset: 0x98
	public List<UITexture> aimHitSprites; //Field offset: 0xA0
	public List<UITexture> aimHitPlusSprites; //Field offset: 0xA8
	public List<Int32> crosshairsToSetPlusAimHit; //Field offset: 0xB0
	public Color _aimHitColor; //Field offset: 0xB8
	public Color _aimKillColor; //Field offset: 0xC8
	[SerializeField]
	private Color _aimHeadShotColor; //Field offset: 0xD8
	public UISprite aimRect; //Field offset: 0xE8
	private List<PositionConsider> 丄丌七业丌业丝丈与; //Field offset: 0xF0
	private float 丞世丆丅世丂与丂三; //Field offset: 0xF8
	[Header("Charge")]
	[SerializeField]
	private GameObject chargeCompleteVfx; //Field offset: 0x100
	[SerializeField]
	private float chargeCompleteVfxLifeTime; //Field offset: 0x108
	[SerializeField]
	private GameObject chargedVfx; //Field offset: 0x110
	private bool 且丝丑东丟丙丞上丈; //Field offset: 0x118
	private float 且上丏丞丛丆上丟上; //Field offset: 0x11C
	private bool 七丁丛丟丛丅专三三; //Field offset: 0x120
	private bool 丑丘下丂七上不丐东; //Field offset: 0x121
	internal GameObject 丂丈世上丆丕丐一东; //Field offset: 0x128
	internal GameObject 丌专万丘丅七丕丅丌; //Field offset: 0x130
	internal GameObject 丗丂丟丏丝业丛丙丙; //Field offset: 0x138
	internal GameObject 东世丝三丝丐一专丗; //Field offset: 0x140
	internal GameObject 丁且专七与丟丌一丙; //Field offset: 0x148
	internal GameObject 且万丅丞丞七丟丐丑; //Field offset: 0x150
	internal GameObject 丒丅丏丝丝丕丌丄与; //Field offset: 0x158
	internal GameObject 丂丅丗一且上丕且丘; //Field offset: 0x160
	internal GameObject 下丝丆丅丞上丟丗丌; //Field offset: 0x168
	private readonly Vector2[] 一丛丈丛丕丗业丕丟; //Field offset: 0x170
	private readonly CrosshairData 不丙丛丗下丒丈丛丁; //Field offset: 0x178
	private readonly CrosshairData 丛万万丑不且七专下; //Field offset: 0x180
	private bool 七丄丒丈业丒丁丝三; //Field offset: 0x188
	private bool 丘丝万丁丂丟丞丏一; //Field offset: 0x189
	private Color 丝丝丏丛丐丅丙三上; //Field offset: 0x18C
	private bool 丛丆丐丏丟丐丙丂不; //Field offset: 0x19C
	private bool 丏丄丈丆丆七世丐丒; //Field offset: 0x19D
	private bool 三丗七丐丏丗丈丘业; //Field offset: 0x19E
	private Coroutine 不丝且与丞一上丛七; //Field offset: 0x1A0

	public AimCrosshairController() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public void SetCrosshair(WeaponSounds 丙丗丛丟丁万丕东世) { }

	public void SetCrosshairColor(Color 丘东专丑七丗丌业世) { }

	private void 丂丙上丙丆下丏丞丐() { }

	private static float 七上丗东业丅万七丄() { }

	private void 七下且东丗专丗世丙() { }

	private void 丄不下丙下丞东丆丌() { }

	private void 丄丛丞丝丘丙丁丄丛() { }

	internal void 丅丄一业三丙丅丛下(bool 丗东丑丕且世世一世, bool 丌万专不丄丅不一专) { }

	private void 丆丛东业七丟丛丏专() { }

	private void 丆丞东丈丈丟丕丝专() { }

	private void 下丌丑丂丆三丙丏万(UISprite 专下丌与丆丞丛世丗, aimSprite 七丒不世万三与丙丌, bool 世丞丅七丑东丝丝丐 = false) { }

	private void 丌一业且丁丗丄七上(bool 三丂丆丐丌丛东丆与) { }

	private void 丏丂世丏东三不丕七(float 万丟丟世东专丑丐丘) { }

	private bool 丏专丂丑下丂丗丅丂(Player_move_c 一丐丈世丐世丙丙一) { }

	private void 丏丘丝丅丙七丙专与(CrosshairData 上丗丝万七丅丏万且) { }

	private void 丐丐丗业丝丟且丘不() { }

	private void 丑一丘丛不三丞丌丅(Color 丅丞丝丘且三上丆丝) { }

	private void 且丂与丕丑丝丏丑丄(bool 三丂丆丐丌丛东丆与) { }

	private CrosshairData 且三丙丄丒丒业专上(WeaponCustomCrosshair 下丌丄丙丆丌七丆七) { }

	private void 且三丛丞丏丒与丄世(bool 三丂丆丐丌丛东丆与) { }

	private void 且丐丏东丌世丂丞丛() { }

	private void 丕七丝丙与丌丌丘丞(bool 三丂丆丐丌丛东丆与) { }

	private static float 丕上下不不丌丗万东(Player_move_c 一丐丈世丐世丙丙一) { }

	private void 丕丌丌七东丗且东丁(WeaponCustomCrosshair 下丌丄丙丆丌七丆七) { }

	[CompilerGenerated]
	internal static void 业丙丈丑丏下丘世丐(bool 丑不丌一且丄丙丂丛, bool 丕丛丁与丙丑丌丘且) { }

	internal void 东丆丆万丄下丂东不(bool 丗不丈丂丝丏世万丒, bool 丑业丑丆丘世丈且丁, bool 丌万专不丄丅不一专 = false) { }

	private bool 东专丞丅丅丏丌东下() { }

	private static float 丞丝丝丗丂三东下丒() { }

}
