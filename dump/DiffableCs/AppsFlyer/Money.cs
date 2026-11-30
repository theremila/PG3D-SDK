//Type is in global namespace

public class Money
{
	[Nullable(2)]
	public string currencyCode; //Field offset: 0x10
	public long nanos; //Field offset: 0x18
	public long units; //Field offset: 0x20

	public Money() { }

}
