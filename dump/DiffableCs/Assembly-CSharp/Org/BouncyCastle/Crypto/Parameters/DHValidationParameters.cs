namespace Org.BouncyCastle.Crypto.Parameters;

public class DHValidationParameters
{
	private readonly Byte[] seed; //Field offset: 0x10
	private readonly int counter; //Field offset: 0x18

	public int Counter
	{
		 get { } //Length: 4
	}

	public DHValidationParameters(Byte[] seed, int counter) { }

	public virtual bool Equals(object obj) { }

	protected bool Equals(DHValidationParameters other) { }

	public int get_Counter() { }

	public virtual int GetHashCode() { }

	public Byte[] GetSeed() { }

}
