namespace ZeroFormatter;

internal struct KeyTuple : IKeyTuple
{
	private T1 item1; //Field offset: 0x0
	private T2 item2; //Field offset: 0x0
	private T3 item3; //Field offset: 0x0
	private T4 item4; //Field offset: 0x0
	private T5 item5; //Field offset: 0x0
	private T6 item6; //Field offset: 0x0
	private T7 item7; //Field offset: 0x0
	private TRest rest; //Field offset: 0x0

	public T1 Item1
	{
		 get { } //Length: 205
	}

	public T2 Item2
	{
		 get { } //Length: 210
	}

	public T3 Item3
	{
		 get { } //Length: 210
	}

	public T4 Item4
	{
		 get { } //Length: 210
	}

	public T5 Item5
	{
		 get { } //Length: 210
	}

	public T6 Item6
	{
		 get { } //Length: 213
	}

	public T7 Item7
	{
		 get { } //Length: 213
	}

	public TRest Rest
	{
		 get { } //Length: 213
	}

	public KeyTuple`8(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7, TRest rest) { }

	public T1 get_Item1() { }

	public T2 get_Item2() { }

	public T3 get_Item3() { }

	public T4 get_Item4() { }

	public T5 get_Item5() { }

	public T6 get_Item6() { }

	public T7 get_Item7() { }

	public TRest get_Rest() { }

	public virtual string ToString() { }

	private override string ZeroFormatter.IKeyTuple.ToString() { }

}
