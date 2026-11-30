namespace PGCompany;

internal sealed class ItemsDataStorage : ScriptableObject
{
	public struct ItemData
	{
		[SerializeField]
		internal int index; //Field offset: 0x0
		[SerializeField]
		internal OfferItemType type; //Field offset: 0x4
		[SerializeField]
		internal string id; //Field offset: 0x8

	}

	internal const string RESOURCE_PATH; //Field offset: 0x0
	private static ItemsDataStorage _instance; //Field offset: 0x0
	[SerializeField]
	internal List<ItemData> itemDatas; //Field offset: 0x18
	[SerializeField]
	internal List<ItemRecord> itemRecords; //Field offset: 0x20
	internal Dictionary<OfferItemType, Dictionary`2<String, Int32>> ItemDatasGroupByType; //Field offset: 0x28

	internal static ItemsDataStorage Instance
	{
		internal get { } //Length: 332
	}

	public ItemsDataStorage() { }

	internal static ItemsDataStorage get_Instance() { }

	private void 东不丞东丂不丄不丕() { }

}
