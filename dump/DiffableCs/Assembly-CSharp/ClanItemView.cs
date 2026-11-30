//Type is in global namespace

public class ClanItemView : MonoBehaviour
{
	[SerializeField]
	private UIBasicSprite _backgroundTexture; //Field offset: 0x20
	[SerializeField]
	private GameObject _crafted; //Field offset: 0x28
	[SerializeField]
	[七世与丄专丌丁七东]
	protected ClanItem _item; //Field offset: 0x30
	[SerializeField]
	protected UILabel _labelCount; //Field offset: 0x38
	[SerializeField]
	protected UILabel _labelName; //Field offset: 0x40
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x48
	public Func<ClanItem, String> CountFormatter; //Field offset: 0x50
	public Func<ClanItem, String> NameAndCountFormatter; //Field offset: 0x58
	public Func<ClanItem, String> NameFormatter; //Field offset: 0x60
	[CompilerGenerated]
	private Action<ClanItemView> 丄一一东丐丑世丕丗; //Field offset: 0x68

	public event Action<ClanItemView> 丄一一东丐丑世丕丗
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	protected UIBasicSprite 万一丂三丞丝与且丐
	{
		 get { } //Length: 107
	}

	public ClanItem 丗丕一且丕丂一专丟
	{
		 get { } //Length: 5
	}

	protected UIBasicSprite 世丟东丗三丐丄三丛
	{
		 get { } //Length: 107
	}

	public ClanItemView() { }

	[CompilerGenerated]
	public void add_OnClicked(Action<ClanItemView> 丞丟丟上七丗不下丐) { }

	public ClanItem get_Item() { }

	public override void OnClick() { }

	[CompilerGenerated]
	public void remove_OnClicked(Action<ClanItemView> 丞丟丟上七丗不下丐) { }

	public override void Set(ClanItem 世丅丐丆丘业丂丒丂) { }

	protected UIBasicSprite 丂丗专专上丑丈丘丏() { }

	protected override void 丄上上不东丟东丛万() { }

	protected override void 丅三丝世万一东与丄() { }

	protected override void 丅专丗丏丏丞东丅丌() { }

	protected UIBasicSprite 上丁丝三丗且三下上() { }

	protected override void 且三东上丄且一三世() { }

}
