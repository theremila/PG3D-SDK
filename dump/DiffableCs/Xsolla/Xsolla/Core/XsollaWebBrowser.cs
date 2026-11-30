namespace Xsolla.Core;

public class XsollaWebBrowser : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <UpdateBrowserSize>b__6_0() { }

	}

	private static IInAppBrowser _inAppBrowser; //Field offset: 0x0

	public static IInAppBrowser InAppBrowser
	{
		 get { } //Length: 413
	}

	public XsollaWebBrowser() { }

	public static void Close(float delay = 0) { }

	public static IInAppBrowser get_InAppBrowser() { }

	private static Vector2 GetBrowserSize(PaystationSize paystationSize) { }

	public static void Open(string url, bool forcePlatformBrowser = false) { }

	public static void OpenPurchaseUI(string paymentToken, bool forcePlatformBrowser = false, Action<BrowserCloseInfo> onBrowserClosed = null) { }

	private static void UpdateBrowserSize() { }

}
