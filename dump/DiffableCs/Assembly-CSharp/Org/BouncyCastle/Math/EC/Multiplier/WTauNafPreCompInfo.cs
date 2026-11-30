namespace Org.BouncyCastle.Math.EC.Multiplier;

public class WTauNafPreCompInfo : PreCompInfo
{
	protected AbstractF2mPoint[] m_preComp; //Field offset: 0x10

	public override AbstractF2mPoint[] PreComp
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public WTauNafPreCompInfo() { }

	public override AbstractF2mPoint[] get_PreComp() { }

	public override void set_PreComp(AbstractF2mPoint[] value) { }

}
