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

	internal virtual float 丑丂万丆丁丛丑丅丘
	{
		internal get { } //Length: 13
	}

	public CaterpillarEngine() { }

	public void CalculateMotorForce(WheelCollider 一东上上丐与丘丐东, float 上与丌且丄丘丆世丝, float 一东丙东丝丛万丏丟, float 丌七下丁专丛丆与丗) { }

	protected virtual void 丄且丝专专丞丛世丘() { }

	protected virtual void 丄丕丛与丅上丝与丌() { }

	protected virtual void 万丙一且丟世丐上丏() { }

	internal virtual float 下与七丄丈七下丄丅() { }

	private void 且丆三丅与丌与万且() { }

}
