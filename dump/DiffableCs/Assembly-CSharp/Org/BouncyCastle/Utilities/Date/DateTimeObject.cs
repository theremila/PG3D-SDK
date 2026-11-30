namespace Org.BouncyCastle.Utilities.Date;

public sealed class DateTimeObject
{
	private readonly DateTime dt; //Field offset: 0x10

	public DateTime Value
	{
		 get { } //Length: 5
	}

	public DateTimeObject(DateTime dt) { }

	public DateTime get_Value() { }

	public virtual string ToString() { }

}
