namespace MoonSharp.Interpreter.Tree;

internal abstract class NodeBase
{
	[CompilerGenerated]
	private Script <Script>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ScriptLoadingContext <LoadingContext>k__BackingField; //Field offset: 0x18

	protected private ScriptLoadingContext LoadingContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Script Script
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public NodeBase(ScriptLoadingContext lcontext) { }

	protected static Token CheckMatch(ScriptLoadingContext lcontext, Token originalToken, TokenType expectedTokenType, string expectedTokenText) { }

	protected static Token CheckTokenType(ScriptLoadingContext lcontext, TokenType tokenType) { }

	protected static Token CheckTokenType(ScriptLoadingContext lcontext, TokenType tokenType1, TokenType tokenType2) { }

	protected static Token CheckTokenType(ScriptLoadingContext lcontext, TokenType tokenType1, TokenType tokenType2, TokenType tokenType3) { }

	protected static void CheckTokenTypeNotNext(ScriptLoadingContext lcontext, TokenType tokenType) { }

	public abstract void Compile(ByteCode bc) { }

	[CompilerGenerated]
	protected ScriptLoadingContext get_LoadingContext() { }

	[CompilerGenerated]
	public Script get_Script() { }

	[CompilerGenerated]
	private void set_LoadingContext(ScriptLoadingContext value) { }

	[CompilerGenerated]
	private void set_Script(Script value) { }

	protected static Token UnexpectedTokenType(Token t) { }

}
