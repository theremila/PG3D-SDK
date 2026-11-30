namespace Org.BouncyCastle.Math.EC.Multiplier;

public class WNafPreCompInfo : PreCompInfo
{
	protected ECPoint[] m_preComp; //Field offset: 0x10
	protected ECPoint[] m_preCompNeg; //Field offset: 0x18
	protected ECPoint m_twice; //Field offset: 0x20

	public override ECPoint[] PreComp
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public override ECPoint[] PreCompNeg
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public override ECPoint Twice
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public WNafPreCompInfo() { }

	public override ECPoint[] get_PreComp() { }

	public override ECPoint[] get_PreCompNeg() { }

	public override ECPoint get_Twice() { }

	public override void set_PreComp(ECPoint[] value) { }

	public override void set_PreCompNeg(ECPoint[] value) { }

	public override void set_Twice(ECPoint value) { }

}
