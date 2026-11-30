namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
internal sealed class DeepLinkService : IDeepLinkService, IDisposable
{
	[Nullable(1)]
	private readonly IDeepLinkSource m_Source; //Field offset: 0x10
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<String> m_Handlers; //Field offset: 0x18
	private string m_Pending; //Field offset: 0x20
	private bool m_Disposed; //Field offset: 0x28

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public override event Action<String> OnDeepLinkActivated
	{
		 add { } //Length: 238
		 remove { } //Length: 175
	}

	internal DeepLinkService(IDeepLinkSource source = null) { }

	public override void add_OnDeepLinkActivated(Action<String> value) { }

	public override void Dispose() { }

	[NullableContext(1)]
	private void HandleUrl(string url) { }

	public override void remove_OnDeepLinkActivated(Action<String> value) { }

}
