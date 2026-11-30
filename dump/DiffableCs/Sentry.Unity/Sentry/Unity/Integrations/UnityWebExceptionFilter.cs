namespace Sentry.Unity.Integrations;

internal class UnityWebExceptionFilter : IExceptionFilter
{
	[Nullable(1)]
	internal const string Message; //Field offset: 0x0

	public UnityWebExceptionFilter() { }

	[NullableContext(1)]
	public override bool Filter(Exception ex) { }

}
