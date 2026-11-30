namespace Org.BouncyCastle.Math.EC;

public class ScaleXPointMap : ECPointMap
{
	protected readonly ECFieldElement scale; //Field offset: 0x10

	public ScaleXPointMap(ECFieldElement scale) { }

	public override ECPoint Map(ECPoint p) { }

}
