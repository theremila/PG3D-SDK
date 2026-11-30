namespace Org.BouncyCastle.Crypto.Parameters;

public class Gost3410ValidationParameters
{
	private int x0; //Field offset: 0x10
	private int c; //Field offset: 0x14
	private long x0L; //Field offset: 0x18
	private long cL; //Field offset: 0x20

	public int C
	{
		 get { } //Length: 4
	}

	public long CL
	{
		 get { } //Length: 5
	}

	public int X0
	{
		 get { } //Length: 4
	}

	public long X0L
	{
		 get { } //Length: 5
	}

	public Gost3410ValidationParameters(int x0, int c) { }

	public Gost3410ValidationParameters(long x0L, long cL) { }

	public virtual bool Equals(object obj) { }

	public int get_C() { }

	public long get_CL() { }

	public int get_X0() { }

	public long get_X0L() { }

	public virtual int GetHashCode() { }

}
