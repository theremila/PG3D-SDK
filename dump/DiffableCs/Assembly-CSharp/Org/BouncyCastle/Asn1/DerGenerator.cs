namespace Org.BouncyCastle.Asn1;

public abstract class DerGenerator : Asn1Generator
{
	private bool _tagged; //Field offset: 0x18
	private bool _isExplicit; //Field offset: 0x19
	private int _tagNo; //Field offset: 0x1C

	protected DerGenerator(Stream outStream) { }

	protected DerGenerator(Stream outStream, int tagNo, bool isExplicit) { }

	internal static void WriteDerEncoded(Stream outStream, int tag, Byte[] bytes) { }

	internal void WriteDerEncoded(int tag, Byte[] bytes) { }

	internal static void WriteDerEncoded(Stream outStr, int tag, Stream inStr) { }

	private static void WriteLength(Stream outStr, int length) { }

}
