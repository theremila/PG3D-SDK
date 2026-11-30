//Type is in global namespace

public class UITextInputStateController : MonoBehaviour
{
	[Header("Color Maps")]
	[SerializeField]
	private UIColorMap bgColorMap; //Field offset: 0x20
	[SerializeField]
	private UIColorMap frameColorMap; //Field offset: 0x28
	[SerializeField]
	private UIColorMap textColorMap; //Field offset: 0x30
	[Header("Targets")]
	[SerializeField]
	private UISprite background; //Field offset: 0x38
	[SerializeField]
	private UISprite frame; //Field offset: 0x40
	[SerializeField]
	private UILabel label; //Field offset: 0x48
	[SerializeField]
	private GameObject icon; //Field offset: 0x50
	[Header("State")]
	[SerializeField]
	private int currentStateIndex; //Field offset: 0x58

	public String[] 丁丘丂且丅丅丐丒万
	{
		 get { } //Length: 313
	}

	public int 世不万丁业不丙与丐
	{
		 get { } //Length: 4
		 set { } //Length: 8
	}

	public UITextInputStateController() { }

	public void ApplyState(int 丏丛七专三丕丆世一) { }

	public void ApplyState(string 丏七丁丁丌不下七丝) { }

	public int get_CurrentStateIndex() { }

	public String[] get_StateNames() { }

	private void OnEnable() { }

	public void set_CurrentStateIndex(int 丞丟丟上七丗不下丐) { }

}
