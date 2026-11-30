//Type is in global namespace

public class ClanServiceMessageItem : AbstractMessageItem
{
	private bool 上三专丁丅丄东丕丐; //Field offset: 0x48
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

	public virtual void SetBackground(丞一丈丄专与丘且不 丗丏且上七丑丂丒专) { }

	public virtual void SetFon(bool 丌丐上丟三丐丛丕丛) { }

	public void SetMyMessage() { }

	public void SetOtherMessage() { }

	public void SetServiceMessage() { }

	public virtual void SetWidth(int 丘丒下丛丒丂丅丄丐) { }

	private void Start() { }

	private void Update() { }

	private void 丈不万丛三与丂丒且(bool 下丛万丄丈一丗丘丕) { }

	private void 专丄业丙丌丛丘与丐(bool 下丛万丄丈一丗丘丕) { }

	private void 且丕丅世丛丐丐丝下(bool 下丛万丄丈一丗丘丕) { }

}
