//Type is in global namespace

internal sealed class BankBannersHolderInfluencer : PGBehaviour
{
	public BankBannersHolder bannersHolder; //Field offset: 0x50
	public List<String> doNotDisableSelfWithBanners; //Field offset: 0x58

	public BankBannersHolderInfluencer() { }

	public bool CanDisableSelf() { }

}
