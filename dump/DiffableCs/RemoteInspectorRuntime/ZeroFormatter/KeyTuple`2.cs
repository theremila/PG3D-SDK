namespace ZeroFormatter;

internal struct KeyTuple : IKeyTuple
{
	private T1 item1; //Field offset: 0x0
	private T2 item2; //Field offset: 0x0

	public T1 Item1
	{
		 get { } //Length: 4
	}

	public T2 Item2
	{
		 get { } //Length: 5
	}

	public KeyTuple`2(T1 item1, T2 item2) { }

	public T1 get_Item1() { }

	public T2 get_Item2() { }

	public virtual string ToString() { }

	private override string ZeroFormatter.IKeyTuple.ToString() { }

}
