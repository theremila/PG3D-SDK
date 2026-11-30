namespace Microsoft.Extensions.Logging;

public interface ISupportExternalScope
{

	public void SetScopeProvider(IExternalScopeProvider scopeProvider) { }

}
