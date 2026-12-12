//Type is in global namespace

public class CaterpillarEngine : VehicleEngine
{
	[SerializeField]
	private WheelAxis[] wheelAxis; //Field offset: 0x178
	public float rotateOnStandTorque; //Field offset: 0x180
	public float rotateOnStandBrakeTorque; //Field offset: 0x184
	public float maxBrakeTorque; //Field offset: 0x188
	public float rotateOnMoveBrakeTorque; //Field offset: 0x18C
	public float minBrakeTorque; //Field offset: 0x190
	public float minOnStayStiffness; //Field offset: 0x194
	public float minOnMoveStiffness; //Field offset: 0x198
	public float rotateOnMoveMultiply; //Field offset: 0x19C
	public float rotateForce; //Field offset: 0x1A0
	public float rotateForceStopSpeed; //Field offset: 0x1A4

	internal virtual float 丆丑不丝业东丈丄丏
	{
		internal get { } //Length: 13
	}

	public CaterpillarEngine() { }

	public void CalculateMotorForce(WheelCollider 丌丝丅丈丛丑下丕丐, float 丘丘丌丅丐丞丁丈一, float 丅丄丗与丗丟丑专丌, float 专丛丐与丙三丆丁丈) { }

	private void 一三不丘丛丁与丝三() { }

	protected virtual void 丄丞丂丝业丄丁专丛() { }

	protected virtual void 丌东丌与且丆丁不与() { }

	internal virtual float 丏丘东不丞丙丙丅七() { }

	protected virtual void 丏丝下丗不丂丒与且() { }

}
