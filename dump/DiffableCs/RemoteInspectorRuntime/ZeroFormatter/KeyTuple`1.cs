namespace ZeroFormatter;

internal struct KeyTuple : IKeyTuple
{
	private T1 item1; //Field offset: 0x0

	public T1 Item1
	{
		 get { } //Length: 205
	}

	public KeyTuple`1(T1 item1) { }

	public T1 get_Item1() { }

	public virtual string ToString() { }

	private override string ZeroFormatter.IKeyTuple.ToString() { }

}
