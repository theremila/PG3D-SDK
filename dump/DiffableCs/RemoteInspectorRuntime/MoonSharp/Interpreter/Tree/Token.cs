namespace MoonSharp.Interpreter.Tree;

internal class Token
{
	public readonly int SourceId; //Field offset: 0x10
	public readonly int FromCol; //Field offset: 0x14
	public readonly int ToCol; //Field offset: 0x18
	public readonly int FromLine; //Field offset: 0x1C
	public readonly int ToLine; //Field offset: 0x20
	public readonly int PrevCol; //Field offset: 0x24
	public readonly int PrevLine; //Field offset: 0x28
	public readonly TokenType Type; //Field offset: 0x2C
	[CompilerGenerated]
	private string <Text>k__BackingField; //Field offset: 0x30

	public string Text
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Token(TokenType type, int sourceId, int fromLine, int fromCol, int toLine, int toCol, int prevLine, int prevCol) { }

	[CompilerGenerated]
	public string get_Text() { }

	public double GetNumberValue() { }

	public static Nullable<TokenType> GetReservedTokenType(string reservedWord) { }

	internal SourceRef GetSourceRef(bool isStepStop = true) { }

	internal SourceRef GetSourceRef(Token to, bool isStepStop = true) { }

	internal SourceRef GetSourceRefUpTo(Token to, bool isStepStop = true) { }

	public bool IsBinaryOperator() { }

	public bool IsEndOfBlock() { }

	public bool IsUnaryOperator() { }

	[CompilerGenerated]
	public void set_Text(string value) { }

	public virtual string ToString() { }

}
