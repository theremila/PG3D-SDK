namespace Org.BouncyCastle.Crypto.Tls;

public abstract class ECBasisType
{
	public const byte ec_basis_trinomial; //Field offset: 0x0
	public const byte ec_basis_pentanomial; //Field offset: 0x0

	protected ECBasisType() { }

	public static bool IsValid(byte ecBasisType) { }

}
