//Type is in global namespace

internal sealed class ShowItemViewerOnClickMainStore : PGBehaviour
{
	[SerializeField]
	private InventoryItemView _itemView; //Field offset: 0x50
	[SerializeField]
	private bool _consideringTierOnlyForEventWeapons; //Field offset: 0x58
	[SerializeField]
	private bool _forceCurrentEfficiency; //Field offset: 0x59
	[SerializeField]
	private bool _possibleStackViewers; //Field offset: 0x5A

	public ShowItemViewerOnClickMainStore() { }

	private void OnClick() { }

}
