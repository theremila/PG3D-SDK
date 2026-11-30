namespace HuaweiMobileServices.IAP;

public class StartIapActivityReq : JavaObjectWrapper
{
	public static int TYPE_SUBSCRIBE_MANAGER_ACTIVITY; //Field offset: 0x0
	public static int TYPE_SUBSCRIBE_EDIT_ACTIVITY; //Field offset: 0x4

	public override string SubscribeProductId
	{
		 get { } //Length: 87
		 set { } //Length: 242
	}

	public override int Type
	{
		 get { } //Length: 103
		 set { } //Length: 220
	}

	private static StartIapActivityReq() { }

	public StartIapActivityReq() { }

	public override string get_SubscribeProductId() { }

	public override int get_Type() { }

	public override void set_SubscribeProductId(string value) { }

	public override void set_Type(int value) { }

}
