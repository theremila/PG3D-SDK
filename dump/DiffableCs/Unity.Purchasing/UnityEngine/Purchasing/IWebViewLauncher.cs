namespace UnityEngine.Purchasing;

[NullableContext(1)]
public interface IWebViewLauncher
{

	public Task<CheckoutResult> LaunchAsync(string url, CancellationToken ct) { }

}
