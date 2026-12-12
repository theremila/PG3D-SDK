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

	public int 七丌丝丒丂丘丅不丁
	{
		 get { } //Length: 4
		 set { } //Length: 8
	}

	public String[] 丅丟丄丌丙三上一专
	{
		 get { } //Length: 313
	}

	public UITextInputStateController() { }

	public void ApplyState(int 东三丑丗丟丟丑丘与) { }

	public void ApplyState(string 丄丒丘丒丑丌丄且丝) { }

	public int get_CurrentStateIndex() { }

	public String[] get_StateNames() { }

	private void OnEnable() { }

	public void set_CurrentStateIndex(int 丞丟丙丅下万丒丙七) { }

}
