//Type is in global namespace

public sealed class IDFAPermissionsPlugin
{
	[CompilerGenerated]
	private static Action<IdfaBannerResult> ClosedIdfaBanner; //Field offset: 0x0
	private static bool _initializedCallback; //Field offset: 0x8

	public static event Action<IdfaBannerResult> ClosedIdfaBanner
	{
		[CompilerGenerated]
		 add { } //Length: 215
		[CompilerGenerated]
		 remove { } //Length: 215
	}

	public IDFAPermissionsPlugin() { }

	[CompilerGenerated]
	public static void add_ClosedIdfaBanner(Action<IdfaBannerResult> value) { }

	public static bool CanShowIDFADialog() { }

	public static bool IsAuthorized() { }

	[CompilerGenerated]
	public static void remove_ClosedIdfaBanner(Action<IdfaBannerResult> value) { }

	public static void RequestPermissionForIDFA() { }

}
