namespace PGCompany;

internal class ItemsPurchase
{
	[SerializeField]
	internal int Date; //Field offset: 0x10
	[SerializeField]
	internal int Real; //Field offset: 0x14
	[SerializeField]
	internal List<CuttedOfferItem> Items; //Field offset: 0x18

	public ItemsPurchase() { }

}
