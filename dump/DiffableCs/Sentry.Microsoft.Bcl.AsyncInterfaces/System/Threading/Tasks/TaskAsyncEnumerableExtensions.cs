namespace System.Threading.Tasks;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class TaskAsyncEnumerableExtensions
{

	[Extension]
	public static ConfiguredAsyncDisposable ConfigureAwait(IAsyncDisposable source, bool continueOnCapturedContext) { }

}
