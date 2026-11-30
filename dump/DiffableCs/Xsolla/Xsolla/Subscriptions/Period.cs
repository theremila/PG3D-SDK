namespace Xsolla.Subscriptions;

public class Period
{
	public int value; //Field offset: 0x10
	public string unit; //Field offset: 0x18

	public PeriodUnit Unit
	{
		 get { } //Length: 162
	}

	public Period() { }

	public PeriodUnit get_Unit() { }

}
