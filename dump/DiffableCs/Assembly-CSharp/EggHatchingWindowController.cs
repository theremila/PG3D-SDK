//Type is in global namespace

public class EggHatchingWindowController : GeneralBannerWindow
{
	public Camera petCamera; //Field offset: 0x30
	public Transform _3dModelsParent; //Field offset: 0x38
	public GameObject confirmButton; //Field offset: 0x40
	public List<UILabel> currentGrade; //Field offset: 0x48
	public List<UILabel> nextGrade; //Field offset: 0x50
	public List<UILabel> points; //Field offset: 0x58
	public List<UILabel> rarity; //Field offset: 0x60
	public List<UILabel> petNameUpgrade; //Field offset: 0x68
	public List<UILabel> maximumLevel; //Field offset: 0x70
	public UISprite oldUpgradeIndicator; //Field offset: 0x78
	public UISprite newUpgradeIndicator; //Field offset: 0x80
	public UIInput petsNameInput; //Field offset: 0x88
	public UISprite darkenSprite; //Field offset: 0x90
	private bool 东丞世丘丞业七一丞; //Field offset: 0x98
	public AnimationCoroutineRunner petProfileAnimationRunner; //Field offset: 0xA0
	[Header("panel upgrade settings")]
	public GameObject btnClose; //Field offset: 0xA8

	public EggHatchingWindowController() { }

	public virtual void HandleClose() { }

	public void HandleDArkBackgroundPressed() { }

	public override void HandleHatchButton() { }

	private void OnDestroy() { }

	public void SavePetsName() { }

	public void SetPetsNameToInput(string 七丏七丒一丆七丁丂) { }

	public void SetRenameMode() { }

	private void Start() { }

	private void 下丙与丄丄一丈三丕() { }

	protected virtual void 丞丗丙丆七丂一一丙() { }

}
