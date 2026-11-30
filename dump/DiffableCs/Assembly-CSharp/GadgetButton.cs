//Type is in global namespace

public class GadgetButton : MonoBehaviour
{
	internal const int 丗丕丈一专丄丘丂丒; //Field offset: 0x0
	internal const int 专丒与丅一丅上丞丆; //Field offset: 0x0
	public GameObject thirdAvailableGadgetCell; //Field offset: 0x20
	public GameObject thirdAvailableGadgetFrame; //Field offset: 0x28
	public GameObject yazichok; //Field offset: 0x30
	[Header("Duration Sprites")]
	public UISprite duration; //Field offset: 0x38
	public UISprite duration1; //Field offset: 0x40
	public UISprite duration2; //Field offset: 0x48
	[Header("Cooldown Sprites")]
	public UISprite cooldown; //Field offset: 0x50
	public UISprite cooldown1; //Field offset: 0x58
	public UISprite cooldown2; //Field offset: 0x60
	[Header("Cooldown Sprites")]
	public GameObject cooldownEnds; //Field offset: 0x68
	public GameObject cooldown1Ends; //Field offset: 0x70
	public GameObject cooldown2Ends; //Field offset: 0x78
	[Header("Count Labels")]
	public UILabel count; //Field offset: 0x80
	public UILabel count1; //Field offset: 0x88
	public UILabel count2; //Field offset: 0x90
	[Header("Gadget Icons")]
	[SerializeField]
	private UIBasicSprite gadgetIcon; //Field offset: 0x98
	[SerializeField]
	private UIBasicSprite gadgetIcon1; //Field offset: 0xA0
	[SerializeField]
	private UIBasicSprite gadgetIcon2; //Field offset: 0xA8
	[Header("Containers With Count Labels")]
	public GameObject counter; //Field offset: 0xB0
	public GameObject counter1; //Field offset: 0xB8
	public GameObject counter2; //Field offset: 0xC0
	public Animator gadgetAnimator; //Field offset: 0xC8
	public bool isOpen; //Field offset: 0xD0
	public Transform ContainerForScale; //Field offset: 0xD8
	private UISprite 专丕万丛七丕丑业专; //Field offset: 0xE0

	public UIBasicSprite 丄丛丗丈丛上且业与
	{
		 get { } //Length: 119
	}

	public UIBasicSprite 上丅丄世丗丏一丑丛
	{
		 get { } //Length: 119
	}

	public UIBasicSprite 丒七丛万东七一丄丐
	{
		 get { } //Length: 119
	}

	public UISprite 丕丒丟丘丛业下丑七
	{
		 get { } //Length: 153
	}

	public GadgetButton() { }

	public UISprite get_cachedSprite() { }

	public UIBasicSprite get_GadgetIcon() { }

	public UIBasicSprite get_GadgetIcon1() { }

	public UIBasicSprite get_GadgetIcon2() { }

	public void OnPanelOpen() { }

	public void OpenGadgetPanel(bool 丝丒丑丒与三且丗丟) { }

	private void Update() { }

}
