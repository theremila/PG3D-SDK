namespace PGCompany.Armory.UI.CollectionViews;

internal sealed class ArmorySetCell : EndlessScrollCellDynamic
{
	[SerializeField]
	private ItemListUI _itemListUi; //Field offset: 0x48
	[SerializeField]
	private WidgetLayoutConstrained widgetLayoutConstrained; //Field offset: 0x50
	[SerializeField]
	private UILabel setNameLabel; //Field offset: 0x58
	[SerializeField]
	private UISprite setIcon; //Field offset: 0x60
	[SerializeField]
	private List<WidgetLayout> layouts; //Field offset: 0x68
	[SerializeField]
	private List<GameObject> enableIfSelected; //Field offset: 0x70
	[SerializeField]
	private List<GameObject> disableIfSelected; //Field offset: 0x78
	private 丌丗丝丏上下下与丕 丄丙丕丌一丐东不丁; //Field offset: 0x80

	public ArmorySetCell() { }

	public virtual void OnSelectStateUpdate() { }

	private void 丒丁万丄与丕一专丆() { }

	internal void 世丅专与且万丌丗七(丌丗丝丏上下下与丕 与东且丛丕与丁一丛) { }

}
