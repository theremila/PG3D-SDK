namespace Org.BouncyCastle.Asn1.Utilities;

public sealed class Asn1Dump
{
	private static readonly string NewLine; //Field offset: 0x0
	private const string Tab; //Field offset: 0x0
	private const int SampleSize; //Field offset: 0x0

	private static Asn1Dump() { }

	private Asn1Dump() { }

	private static void AsString(string indent, bool verbose, Asn1Object obj, StringBuilder buf) { }

	private static string calculateAscString(Byte[] bytes, int off, int len) { }

	[Obsolete("Use version accepting Asn1Encodable")]
	public static string DumpAsString(object obj) { }

	public static string DumpAsString(Asn1Encodable obj) { }

	public static string DumpAsString(Asn1Encodable obj, bool verbose) { }

	private static string dumpBinaryDataAsString(string indent, Byte[] bytes) { }

	private static string outputApplicationSpecific(string type, string indent, bool verbose, DerApplicationSpecific app) { }

}
