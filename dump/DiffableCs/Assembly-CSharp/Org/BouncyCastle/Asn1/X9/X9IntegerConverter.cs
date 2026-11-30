namespace Org.BouncyCastle.Asn1.X9;

public abstract class X9IntegerConverter
{

	protected X9IntegerConverter() { }

	public static int GetByteLength(ECFieldElement fe) { }

	public static int GetByteLength(ECCurve c) { }

	public static Byte[] IntegerToBytes(BigInteger s, int qLength) { }

}
