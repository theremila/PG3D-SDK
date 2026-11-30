namespace HuaweiMobileServices.Id;

public class PermissionInfo : JavaObjectWrapper
{
	private static readonly string CLASS_NAME; //Field offset: 0x0

	public override string AppID
	{
		 get { } //Length: 87
	}

	public override string PackageName
	{
		 get { } //Length: 87
	}

	public override string Permission
	{
		 get { } //Length: 87
	}

	private static PermissionInfo() { }

	public PermissionInfo() { }

	public PermissionInfo(string appID, string packageName, string permission) { }

	public override string get_AppID() { }

	public override string get_PackageName() { }

	public override string get_Permission() { }

	public override PermissionInfo SetPermissionUri(string uri) { }

}
