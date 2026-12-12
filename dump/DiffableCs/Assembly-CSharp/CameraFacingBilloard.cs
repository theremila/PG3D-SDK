//Type is in global namespace

public class CameraFacingBilloard : PGBehaviour
{
	public static bool allowBacklighting; //Field offset: 0x0
	public bool Invert; //Field offset: 0x50
	private BotHpIndicator 丈丟丏丆与上丈东不; //Field offset: 0x58
	private bool 业业一上丆丁丐业丆; //Field offset: 0x60
	[SerializeField]
	private bool UseCustomCamera; //Field offset: 0x61
	[SerializeField]
	private Transform customCamera; //Field offset: 0x68
	public bool onlyYRotation; //Field offset: 0x70
	public bool BacklitBillboard; //Field offset: 0x71
	private Color 丑丆丅丕下丁丆丗与; //Field offset: 0x74
	public MeshRenderer billboardRender; //Field offset: 0x88
	public float backlitFadeSpeed; //Field offset: 0x90
	public bool hideByCamouflage; //Field offset: 0x94
	private bool 下一七丞丟丂丁丐丗; //Field offset: 0x95
	private float 不丑丛丏丘丕丙上不; //Field offset: 0x98
	private Material 丈丝丁业东一丘丙与; //Field offset: 0xA0

	[HideInInspector]
	public float 丞丑世丟丄丘且丁丗
	{
		 get { } //Length: 9
		 set { } //Length: 173
	}

	public CameraFacingBilloard() { }

	private void Awake() { }

	public void ForceBlockingBacklight(bool 丛丟丆丅丆丞丟丗丁) { }

	public float get_billboardAlpha() { }

	private void LateUpdate() { }

	public void set_billboardAlpha(float 丞丟丙丅下万丒丙七) { }

	internal void 丁丏丝专丂不丐丑丁() { }

	internal void 丂不且不丝丆丙上丏() { }

	internal void 丈上丈丗上丞世七专() { }

	private bool 上业与丅丗丒与且丛() { }

}
