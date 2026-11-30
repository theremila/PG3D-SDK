namespace MoonSharp.Interpreter.IO;

internal class BinDumpBinaryWriter : BinaryWriter
{
	private Dictionary<String, Int32> m_StringMap; //Field offset: 0x48

	public BinDumpBinaryWriter(Stream s) { }

	public BinDumpBinaryWriter(Stream s, Encoding e) { }

	public virtual void Write(uint value) { }

	public virtual void Write(int value) { }

	public virtual void Write(string value) { }

}
