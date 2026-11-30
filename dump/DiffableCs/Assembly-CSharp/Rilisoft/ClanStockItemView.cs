namespace Rilisoft;

public class ClanStockItemView : ClanItemView
{
	[SerializeField]
	private GameObject _baseContentObject; //Field offset: 0x70
	[SerializeField]
	private GameObject _emptyContentObject; //Field offset: 0x78
	[SerializeField]
	private UISprite _notInStockBorderSprite; //Field offset: 0x80
	[SerializeField]
	private GameObject _notInStockObject; //Field offset: 0x88
	[SerializeField]
	private UISprite _notInStockRareSprite; //Field offset: 0x90

	public ClanStockItemView() { }

	public virtual void Set(ClanItem 世丅丐丆丘业丂丒丂) { }

	protected virtual void 丄上上不东丟东丛万() { }

}
