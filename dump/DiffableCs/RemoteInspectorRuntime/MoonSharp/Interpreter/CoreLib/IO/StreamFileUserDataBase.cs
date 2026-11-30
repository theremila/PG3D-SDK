namespace MoonSharp.Interpreter.CoreLib.IO;

internal abstract class StreamFileUserDataBase : FileUserDataBase
{
	protected Stream m_Stream; //Field offset: 0x18
	protected StreamReader m_Reader; //Field offset: 0x20
	protected StreamWriter m_Writer; //Field offset: 0x28
	protected bool m_Closed; //Field offset: 0x30

	protected StreamFileUserDataBase() { }

	private void CheckFileIsNotClosed() { }

	protected virtual string Close() { }

	protected virtual bool Eof() { }

	public virtual bool flush() { }

	protected void Initialize(Stream stream, StreamReader reader, StreamWriter writer) { }

	protected private virtual bool isopen() { }

	protected virtual char Peek() { }

	protected virtual string ReadBuffer(int p) { }

	protected virtual string ReadLine() { }

	protected virtual string ReadToEnd() { }

	public virtual long seek(string whence, long offset) { }

	public virtual bool setvbuf(string mode) { }

	protected virtual void Write(string value) { }

}
