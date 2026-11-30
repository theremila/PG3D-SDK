namespace UnityEngine;

public struct JointDrive
{
	private float m_PositionSpring; //Field offset: 0x0
	private float m_PositionDamper; //Field offset: 0x4
	private float m_MaximumForce; //Field offset: 0x8
	private int m_UseAcceleration; //Field offset: 0xC

	public float maximumForce
	{
		 set { } //Length: 6
	}

	public float positionDamper
	{
		 set { } //Length: 6
	}

	public float positionSpring
	{
		 set { } //Length: 5
	}

	public void set_maximumForce(float value) { }

	public void set_positionDamper(float value) { }

	public void set_positionSpring(float value) { }

}
