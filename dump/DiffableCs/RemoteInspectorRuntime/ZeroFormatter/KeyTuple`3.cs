namespace ZeroFormatter;

internal struct KeyTuple : IKeyTuple
{
	private T1 item1; //Field offset: 0x0
	private T2 item2; //Field offset: 0x0
	private T3 item3; //Field offset: 0x0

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

	public KeyTuple`3(T1 item1, T2 item2, T3 item3) { }

	public T1 get_Item1() { }

	public T2 get_Item2() { }

	public T3 get_Item3() { }

	public virtual string ToString() { }

	private override string ZeroFormatter.IKeyTuple.ToString() { }

}
