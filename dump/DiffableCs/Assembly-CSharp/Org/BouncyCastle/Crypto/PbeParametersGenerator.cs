namespace Org.BouncyCastle.Crypto;

public abstract class PbeParametersGenerator
{
	protected Byte[] mPassword; //Field offset: 0x10
	protected Byte[] mSalt; //Field offset: 0x18
	protected int mIterationCount; //Field offset: 0x20

	public override int IterationCount
	{
		 get { } //Length: 4
	}

	public override Byte[] Password
	{
		 get { } //Length: 11
	}

	public override Byte[] Salt
	{
		 get { } //Length: 11
	}

	protected PbeParametersGenerator() { }

	public abstract ICipherParameters GenerateDerivedMacParameters(int keySize) { }

	public abstract ICipherParameters GenerateDerivedParameters(string algorithm, int keySize, int ivSize) { }

	[Obsolete("Use version with 'algorithm' parameter")]
	public abstract ICipherParameters GenerateDerivedParameters(int keySize, int ivSize) { }

	[Obsolete("Use version with 'algorithm' parameter")]
	public abstract ICipherParameters GenerateDerivedParameters(int keySize) { }

	public abstract ICipherParameters GenerateDerivedParameters(string algorithm, int keySize) { }

	public override int get_IterationCount() { }

	public override Byte[] get_Password() { }

	public override Byte[] get_Salt() { }

	[Obsolete("Use 'Password' property")]
	public Byte[] GetPassword() { }

	[Obsolete("Use 'Salt' property")]
	public Byte[] GetSalt() { }

	public override void Init(Byte[] password, Byte[] salt, int iterationCount) { }

	public static Byte[] Pkcs12PasswordToBytes(Char[] password) { }

	public static Byte[] Pkcs12PasswordToBytes(Char[] password, bool wrongPkcs12Zero) { }

	public static Byte[] Pkcs5PasswordToBytes(Char[] password) { }

	[Obsolete("Use version taking 'char[]' instead")]
	public static Byte[] Pkcs5PasswordToBytes(string password) { }

	public static Byte[] Pkcs5PasswordToUtf8Bytes(Char[] password) { }

	[Obsolete("Use version taking 'char[]' instead")]
	public static Byte[] Pkcs5PasswordToUtf8Bytes(string password) { }

}
