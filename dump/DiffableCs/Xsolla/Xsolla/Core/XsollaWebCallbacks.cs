namespace Xsolla.Core;

internal class XsollaWebCallbacks : MonoBehaviour
{
	private static XsollaWebCallbacks _instance; //Field offset: 0x0
	[CompilerGenerated]
	private Action OnPaymentStatusUpdate; //Field offset: 0x20
	[CompilerGenerated]
	private Action OnPaymentCancel; //Field offset: 0x28

	private event Action OnPaymentCancel
	{
		[CompilerGenerated]
		private add { } //Length: 158
		[CompilerGenerated]
		private remove { } //Length: 158
	}

	private event Action OnPaymentStatusUpdate
	{
		[CompilerGenerated]
		private add { } //Length: 158
		[CompilerGenerated]
		private remove { } //Length: 158
	}

	private static XsollaWebCallbacks Instance
	{
		private get { } //Length: 254
	}

	public XsollaWebCallbacks() { }

	[CompilerGenerated]
	private void add_OnPaymentCancel(Action value) { }

	[CompilerGenerated]
	private void add_OnPaymentStatusUpdate(Action value) { }

	public static void AddPaymentCancelHandler(Action action) { }

	public static void AddPaymentStatusUpdateHandler(Action action) { }

	private void Awake() { }

	private static XsollaWebCallbacks get_Instance() { }

	public void PublishPaymentCancel() { }

	public void PublishPaymentStatusUpdate() { }

	[CompilerGenerated]
	private void remove_OnPaymentCancel(Action value) { }

	[CompilerGenerated]
	private void remove_OnPaymentStatusUpdate(Action value) { }

	public static void RemovePaymentCancelHandler(Action action) { }

	public static void RemovePaymentStatusUpdateHandler(Action action) { }

}
