//Type is in global namespace

public class CameraFacingBilloard : PGBehaviour
{
	public static bool allowBacklighting; //Field offset: 0x0
	public bool Invert; //Field offset: 0x50
	private BotHpIndicator 且东丑丂丏丑业七七; //Field offset: 0x58
	private bool 丅东不上且丏不丂丂; //Field offset: 0x60
	[SerializeField]
	private bool UseCustomCamera; //Field offset: 0x61
	[SerializeField]
	private Transform customCamera; //Field offset: 0x68
	public bool onlyYRotation; //Field offset: 0x70
	public bool BacklitBillboard; //Field offset: 0x71
	private Color 与丆丂丐业且万丒丒; //Field offset: 0x74
	public MeshRenderer billboardRender; //Field offset: 0x88
	public float backlitFadeSpeed; //Field offset: 0x90
	public bool hideByCamouflage; //Field offset: 0x94
	private bool 丄丏上万万与专丏丝; //Field offset: 0x95
	private float 业丄丁丟丌丗专丒丁; //Field offset: 0x98
	private Material 万东专世七业与丞七; //Field offset: 0xA0

	[HideInInspector]
	public float 七丐丂丌上与专丌丆
	{
		 get { } //Length: 9
		 set { } //Length: 173
	}

	public CameraFacingBilloard() { }

	private void Awake() { }

	public void ForceBlockingBacklight(bool 丈丞丗丞丞丂世丆丒) { }

	public float get_billboardAlpha() { }

	private void LateUpdate() { }

	public void set_billboardAlpha(float 丞丟丟上七丗不下丐) { }

	internal void 丁且丄一丒丒丅业万() { }

	private bool 万东丝丄专万丐丟丟() { }

	internal void 丌丆三丄不且一下丌() { }

	internal void 且业丏丐丟丟与丞与() { }

}
