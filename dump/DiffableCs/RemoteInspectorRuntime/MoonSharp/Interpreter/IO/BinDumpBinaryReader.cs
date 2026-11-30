namespace MoonSharp.Interpreter.IO;

internal class BinDumpBinaryReader : BinaryReader
{
	private List<String> m_Strings; //Field offset: 0x48

	public BinDumpBinaryReader(Stream s) { }

	public BinDumpBinaryReader(Stream s, Encoding e) { }

	public virtual int ReadInt32() { }

	public virtual string ReadString() { }

	public virtual uint ReadUInt32() { }

}
