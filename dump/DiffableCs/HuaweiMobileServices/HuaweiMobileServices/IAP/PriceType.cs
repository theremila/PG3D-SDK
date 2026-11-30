namespace HuaweiMobileServices.IAP;

public sealed class PriceType
{
	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0
	public static readonly PriceType IN_APP_CONSUMABLE; //Field offset: 0x8
	public static readonly PriceType IN_APP_NONCONSUMABLE; //Field offset: 0x10
	public static readonly PriceType IN_APP_SUBSCRIPTION; //Field offset: 0x18
	private int value; //Field offset: 0x10

	public int Value
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static PriceType() { }

	public PriceType(int value) { }

	public int get_Value() { }

	public void set_Value(int value) { }

}
