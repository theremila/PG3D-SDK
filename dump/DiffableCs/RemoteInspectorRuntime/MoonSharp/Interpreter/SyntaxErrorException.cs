namespace MoonSharp.Interpreter;

internal class SyntaxErrorException : InterpreterException
{
	[CompilerGenerated]
	private Token <Token>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private bool <IsPrematureStreamTermination>k__BackingField; //Field offset: 0xB8

	public bool IsPrematureStreamTermination
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal Token Token
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal SyntaxErrorException(Token t, string format, Object[] args) { }

	internal SyntaxErrorException(Token t, string message) { }

	internal SyntaxErrorException(Script script, SourceRef sref, string format, Object[] args) { }

	internal SyntaxErrorException(Script script, SourceRef sref, string message) { }

	private SyntaxErrorException(SyntaxErrorException syntaxErrorException) { }

	internal void DecorateMessage(Script script) { }

	[CompilerGenerated]
	public bool get_IsPrematureStreamTermination() { }

	[CompilerGenerated]
	internal Token get_Token() { }

	public virtual void Rethrow() { }

	[CompilerGenerated]
	public void set_IsPrematureStreamTermination(bool value) { }

	[CompilerGenerated]
	private void set_Token(Token value) { }

}
