namespace Org.BouncyCastle.Math.EC.Multiplier;

public class FixedPointPreCompInfo : PreCompInfo
{
	protected ECPoint[] m_preComp; //Field offset: 0x10
	protected int m_width; //Field offset: 0x18

	public override ECPoint[] PreComp
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public override int Width
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public FixedPointPreCompInfo() { }

	public override ECPoint[] get_PreComp() { }

	public override int get_Width() { }

	public override void set_PreComp(ECPoint[] value) { }

	public override void set_Width(int value) { }

}
