namespace Org.BouncyCastle.Crypto.Parameters;

public class DsaValidationParameters
{
	private readonly Byte[] seed; //Field offset: 0x10
	private readonly int counter; //Field offset: 0x18
	private readonly int usageIndex; //Field offset: 0x1C

	public override int Counter
	{
		 get { } //Length: 4
	}

	public override int UsageIndex
	{
		 get { } //Length: 4
	}

	public DsaValidationParameters(Byte[] seed, int counter) { }

	public DsaValidationParameters(Byte[] seed, int counter, int usageIndex) { }

	public virtual bool Equals(object obj) { }

	protected override bool Equals(DsaValidationParameters other) { }

	public override int get_Counter() { }

	public override int get_UsageIndex() { }

	public virtual int GetHashCode() { }

	public override Byte[] GetSeed() { }

}
