//Type is in global namespace

internal class SquareFieldCellData
{
	[JsonConverter(typeof(丝丒世丄丝上丄一丏))]
	[JsonProperty("p")]
	internal Vector3 Position; //Field offset: 0x10
	[JsonProperty("s")]
	internal SquareFieldCellSize CellSize; //Field offset: 0x1C
	[JsonProperty("r")]
	internal int Rotation; //Field offset: 0x20
	[JsonProperty("sl")]
	internal int ServerLevel; //Field offset: 0x24
	[JsonProperty("o")]
	internal string itemSettingsId; //Field offset: 0x28
	private PlaceableItemSettings _itemSettings; //Field offset: 0x30

	internal PlaceableItemSettings ItemSettings
	{
		internal get { } //Length: 115
	}

	public SquareFieldCellData() { }

	internal PlaceableItemSettings get_ItemSettings() { }

}
