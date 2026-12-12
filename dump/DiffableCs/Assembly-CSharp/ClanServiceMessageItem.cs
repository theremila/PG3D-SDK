//Type is in global namespace

public class ClanServiceMessageItem : AbstractMessageItem
{
	private bool 丏上三丌上东丅丅丐; //Field offset: 0x48
	[Header("Service Message obj")]
	public GameObject parentObject; //Field offset: 0x50
	public UISprite background; //Field offset: 0x58
	public UILabel executorNick; //Field offset: 0x60
	public UILabel targetNick; //Field offset: 0x68
	public UILabel messageLabel; //Field offset: 0x70
	public UILabel timeLabel; //Field offset: 0x78
	public UIWidget widget; //Field offset: 0x80
	[Header("Your message obj")]
	public GameObject yourFonSprite; //Field offset: 0x88
	public UILabel yourMessageLabel; //Field offset: 0x90
	public UILabel yourTimeLabel; //Field offset: 0x98
	public UISprite yourSmileSprite; //Field offset: 0xA0
	public UIWidget yourWidget; //Field offset: 0xA8
	[Header("Other message obj")]
	public GameObject otherFonSprite; //Field offset: 0xB0
	public UILabel otherMessageLabel; //Field offset: 0xB8
	public UILabel otherTimeLabel; //Field offset: 0xC0
	public UISprite otherSmileSprite; //Field offset: 0xC8
	public UIWidget otherWidget; //Field offset: 0xD0

	public ClanServiceMessageItem() { }

	private void Awake() { }

	public virtual void SetBackground(丁东与上丈七世上一 七丏与七丆丐丞丞下) { }

	public virtual void SetFon(bool 丘丌三丝丆丙一专丈) { }

	public void SetMyMessage() { }

	public void SetOtherMessage() { }

	public void SetServiceMessage() { }

	public virtual void SetWidth(int 丗丅不丝万丝丂丁上) { }

	private void Start() { }

	private void Update() { }

	private void 丈丕且丈丅业世专丕(bool 一丕丝且丌业丕不业) { }

	private void 三丞丟丏丆下丘丙东(bool 一丕丝且丌业丕不业) { }

	private void 丙丟丕丗不丌丒丆业(bool 一丕丝且丌业丕不业) { }

}
