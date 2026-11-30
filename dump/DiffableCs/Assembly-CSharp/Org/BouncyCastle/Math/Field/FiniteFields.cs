namespace Org.BouncyCastle.Math.Field;

public abstract class FiniteFields
{
	internal static readonly IFiniteField GF_2; //Field offset: 0x0
	internal static readonly IFiniteField GF_3; //Field offset: 0x8

	private static FiniteFields() { }

	protected FiniteFields() { }

	public static IPolynomialExtensionField GetBinaryExtensionField(Int32[] exponents) { }

	public static IFiniteField GetPrimeField(BigInteger characteristic) { }

}
