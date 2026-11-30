namespace MoonSharp.Interpreter.Tree;

internal class Lexer
{
	private Token m_Current; //Field offset: 0x10
	private string m_Code; //Field offset: 0x18
	private int m_PrevLineTo; //Field offset: 0x20
	private int m_PrevColTo; //Field offset: 0x24
	private int m_Cursor; //Field offset: 0x28
	private int m_Line; //Field offset: 0x2C
	private int m_Col; //Field offset: 0x30
	private int m_SourceId; //Field offset: 0x34
	private bool m_AutoSkipComments; //Field offset: 0x38

	public Token Current
	{
		 get { } //Length: 80
	}

	public Lexer(int sourceID, string scriptContent, bool autoSkipComments) { }

	private Token CreateNameToken(string name, int fromLine, int fromCol) { }

	private Token CreateSingleCharToken(TokenType tokenType, int fromLine, int fromCol) { }

	private Token CreateToken(TokenType tokenType, int fromLine, int fromCol, string text = null) { }

	private char CursorChar() { }

	private char CursorCharNext() { }

	private bool CursorMatches(string pattern) { }

	private void CursorNext() { }

	private bool CursorNotEof() { }

	private Token FetchNewToken() { }

	public Token get_Current() { }

	private bool IsWhiteSpace(char c) { }

	public void Next() { }

	public Token PeekNext() { }

	private Token PotentiallyDoubleCharOperator(char expectedSecondChar, TokenType singleCharToken, TokenType doubleCharToken, int fromLine, int fromCol) { }

	private Token ReadComment(int fromLine, int fromCol) { }

	private Token ReadHashBang(int fromLine, int fromCol) { }

	private string ReadLongString(int fromLine, int fromCol, string startpattern, string subtypeforerrors) { }

	private string ReadNameToken() { }

	private Token ReadNumberToken(int fromLine, int fromCol, bool leadingDot) { }

	private Token ReadSimpleStringToken(int fromLine, int fromCol) { }

	private Token ReadToken() { }

	private void SkipWhiteSpace() { }

}
