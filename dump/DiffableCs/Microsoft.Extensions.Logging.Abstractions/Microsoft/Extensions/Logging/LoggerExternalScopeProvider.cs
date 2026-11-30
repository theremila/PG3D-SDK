namespace Microsoft.Extensions.Logging;

public class LoggerExternalScopeProvider : IExternalScopeProvider
{
	private class Scope : IDisposable
	{
		private readonly LoggerExternalScopeProvider _provider; //Field offset: 0x10
		private bool _isDisposed; //Field offset: 0x18
		[CompilerGenerated]
		private readonly Scope <Parent>k__BackingField; //Field offset: 0x20

		public Scope Parent
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public override void Dispose() { }

		[CompilerGenerated]
		public Scope get_Parent() { }

	}

	private readonly AsyncLocal<Scope> _currentScope; //Field offset: 0x10

	public LoggerExternalScopeProvider() { }

}
