//Type is in global namespace

public class ClanItemView : MonoBehaviour
{
	[SerializeField]
	private UIBasicSprite _backgroundTexture; //Field offset: 0x20
	[SerializeField]
	private GameObject _crafted; //Field offset: 0x28
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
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
	private Action<ClanItemView> 丟不丙东下丟丏丒专; //Field offset: 0x68

	public event Action<ClanItemView> 丟不丙东下丟丏丒专
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	protected UIBasicSprite 丌丕丅丄且丙下且一
	{
		 get { } //Length: 107
	}

	public ClanItem 世丄丞万上丞丞丄丆
	{
		 get { } //Length: 5
	}

	protected UIBasicSprite 丞万丆丄丗世七上丈
	{
		 get { } //Length: 107
	}

	public ClanItemView() { }

	[CompilerGenerated]
	public void add_OnClicked(Action<ClanItemView> 丞丟丙丅下万丒丙七) { }

	public ClanItem get_Item() { }

	public override void OnClick() { }

	[CompilerGenerated]
	public void remove_OnClicked(Action<ClanItemView> 丞丟丙丅下万丒丙七) { }

	public override void Set(ClanItem 万丙且丕丑丛丕下下) { }

	protected override void 下不东丆丒一业丂丅() { }

	protected override void 与专丒丌丛下一上丁() { }

	protected UIBasicSprite 丑丁丒专且丐丐三专() { }

	protected override void 丗世世丌丂丟业且丕() { }

	protected override void 世丆七丝丂七丞三业() { }

	protected UIBasicSprite 丞丟丄且世丌丆丑丙() { }

}
