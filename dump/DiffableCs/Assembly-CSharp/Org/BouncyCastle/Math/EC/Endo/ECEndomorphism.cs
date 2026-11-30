namespace Org.BouncyCastle.Math.EC.Endo;

public interface ECEndomorphism
{

	public bool HasEfficientPointMap
	{
		 get { } //Length: 0
	}

	public ECPointMap PointMap
	{
		 get { } //Length: 0
	}

	public bool get_HasEfficientPointMap() { }

	public ECPointMap get_PointMap() { }

}
