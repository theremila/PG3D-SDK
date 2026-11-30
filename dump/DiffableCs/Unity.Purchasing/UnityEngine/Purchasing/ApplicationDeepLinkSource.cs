namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ApplicationDeepLinkSource : IDeepLinkSource
{

	public override event Action<String> DeepLinkActivated
	{
		 add { } //Length: 73
		 remove { } //Length: 73
	}

	[Nullable(2)]
	public override string LaunchUrl
	{
		[NullableContext(2)]
		 get { } //Length: 113
	}

	public ApplicationDeepLinkSource() { }

	public override void add_DeepLinkActivated(Action<String> value) { }

	[NullableContext(2)]
	public override string get_LaunchUrl() { }

	public override void remove_DeepLinkActivated(Action<String> value) { }

}
