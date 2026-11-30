namespace FluentValidation.Validators;

public class ScalePrecisionValidator : PropertyValidator
{
	[CompilerGenerated]
	private int <Scale>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <Precision>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private bool <IgnoreTrailingZeros>k__BackingField; //Field offset: 0x20

	public bool IgnoreTrailingZeros
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Precision
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int Scale
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[CompilerGenerated]
	public bool get_IgnoreTrailingZeros() { }

	[CompilerGenerated]
	public int get_Precision() { }

	[CompilerGenerated]
	public int get_Scale() { }

	private static UInt32[] GetBits(decimal Decimal) { }

	private static decimal GetMantissa(decimal Decimal) { }

	private int GetPrecision(decimal Decimal) { }

	private int GetScale(decimal Decimal) { }

	private static uint GetUnsignedScale(decimal Decimal) { }

	protected virtual bool IsValid(PropertyValidatorContext context) { }

	private static uint NumTrailingZeros(decimal Decimal) { }

}
