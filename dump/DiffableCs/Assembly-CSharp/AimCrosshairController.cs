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
	private float 丕丝一丈七不专丒丈; //Field offset: 0x7C
	private bool 丏与一下丘上丅丙丅; //Field offset: 0x80
	private Color 丕下丛丑丄丁丄丞丕; //Field offset: 0x84
	public TweenAlpha aimHitTweenAlpha; //Field offset: 0x98
	public List<UITexture> aimHitSprites; //Field offset: 0xA0
	public List<UITexture> aimHitPlusSprites; //Field offset: 0xA8
	public List<Int32> crosshairsToSetPlusAimHit; //Field offset: 0xB0
	public Color _aimHitColor; //Field offset: 0xB8
	public Color _aimKillColor; //Field offset: 0xC8
	[SerializeField]
	private Color _aimHeadShotColor; //Field offset: 0xD8
	public UISprite aimRect; //Field offset: 0xE8
	private List<PositionConsider> 丛丞专且丞三丄世三; //Field offset: 0xF0
	private float 不丅丝丙丏丌与丈三; //Field offset: 0xF8
	[Header("Charge")]
	[SerializeField]
	private GameObject chargeCompleteVfx; //Field offset: 0x100
	[SerializeField]
	private float chargeCompleteVfxLifeTime; //Field offset: 0x108
	[SerializeField]
	private GameObject chargedVfx; //Field offset: 0x110
	private bool 上丘丑且丕丑丄丙丆; //Field offset: 0x118
	private float 丈丛丁与丙丑万不一; //Field offset: 0x11C
	private bool 与业与丟丅丁丘丂丂; //Field offset: 0x120
	private bool 丆专丅丐丐丟专专一; //Field offset: 0x121
	internal GameObject 丏东丆与且业丞七专; //Field offset: 0x128
	internal GameObject 与万专丟三东与丑丛; //Field offset: 0x130
	internal GameObject 丐丕丝丑丛东且丁不; //Field offset: 0x138
	internal GameObject 与丒丁与丈专丙丘丒; //Field offset: 0x140
	internal GameObject 七三与丑一业丗丈丆; //Field offset: 0x148
	internal GameObject 丅下丅丞丞丐丕丂丂; //Field offset: 0x150
	internal GameObject 不丌三七万东东下专; //Field offset: 0x158
	internal GameObject 与一东丑丗上丙丘丂; //Field offset: 0x160
	internal GameObject 一丗一丌丟世丞丙东; //Field offset: 0x168
	private readonly Vector2[] 世世丆丁丁丞丙三上; //Field offset: 0x170
	private readonly CrosshairData 三且业丞一丂丈丟下; //Field offset: 0x178
	private readonly CrosshairData 丛一一丞七丂丂丁业; //Field offset: 0x180
	private bool 丑世丄与丁丝丐丝丞; //Field offset: 0x188
	private bool 且业上一丄丘丙丈丘; //Field offset: 0x189
	private Color 丕丟下世七丝丆丛丑; //Field offset: 0x18C
	private bool 一丘一七丟一丕万丈; //Field offset: 0x19C
	private bool 丅丌不丟丄丘丟与一; //Field offset: 0x19D
	private bool 丞万七万丆丁丑丒上; //Field offset: 0x19E
	private Coroutine 七丏丏丟丁不丆丒不; //Field offset: 0x1A0

	public AimCrosshairController() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public void SetCrosshair(WeaponSounds 丞丙丕丁丄丄丛丅丐) { }

	public void SetCrosshairColor(Color 下三东上丆三丘丟丈) { }

	private void 丁丝世丘东丁丙一丂(bool 丑丏丝业丈丂一丙上) { }

	private void 丂七下业七世丐下丄() { }

	private void 丂与专丒丝丂丙丏丛(bool 丑丏丝业丈丂一丙上) { }

	private static float 七七丙丆丌丌丙专丑(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	private void 丄丈丐丏丂丌丗七丙(Color 丁丁丌且丑丁丒丈丏) { }

	private void 丄三七万丕一一丌世(CrosshairData 丗不专下丒丗丞丝丄) { }

	private void 丅丈丒上丈丘丝丑丗() { }

	internal void 丅三业东丘丕业业丅(bool 上与丙丞世万且丁且, bool 丁一且业丆丑丝丝丂) { }

	private void 丅丏与丟丞丐万丑东() { }

	private void 万七丄丏丞且丞且丒() { }

	private void 万专丂丆东丞七丗丁(bool 丑丏丝业丈丂一丙上) { }

	private void 万丞业万丁丙世丆丈(UISprite 丁丛丅下七三丑丂丞, aimSprite 丝丛业丅丄且丏丑丏, bool 丁上丏东东业一下且 = false) { }

	[CompilerGenerated]
	internal static void 丈七丕世一且丂丁不(bool 七丗丏业丟丁三丄丞, bool 丟丏且丘丄丝七专丄) { }

	private CrosshairData 丌七丞七下不丞丈丕(WeaponCustomCrosshair 丞世丂且且三与七且) { }

	private void 丏且东丌且丗丞丛七(WeaponCustomCrosshair 丞世丂且且三与七且) { }

	private static float 丑丄与不丄丑丑丄世() { }

	private void 丑丈业业丂七丗丁丌(float 三丏丒三七下丈丕专) { }

	private bool 丗丁丙丕丅世丛丟丝() { }

	private void 丗丈丕丝丞丕世丑业() { }

	private void 且丑万丈与业丂丞世(bool 丑丏丝业丈丂一丙上) { }

	private void 丕上不丆丐丙丞丝业() { }

	private void 丕丏丏丗丌丏丈丈丏() { }

	private void 世东丄丈丁丐丆丒丐() { }

	private static float 丙丈丐东丟不东丆丝() { }

	private bool 丙丙一专丞丁丛丆不(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	internal void 业丙丝丛丂三丅上万(bool 丄丛东不不世不一丘, bool 丗世丏下三丌下业三, bool 丁一且业丆丑丝丝丂 = false) { }

}
