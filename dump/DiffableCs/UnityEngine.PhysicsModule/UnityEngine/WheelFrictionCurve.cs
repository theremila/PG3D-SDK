namespace UnityEngine;

public struct WheelFrictionCurve
{
	private float m_ExtremumSlip; //Field offset: 0x0
	private float m_ExtremumValue; //Field offset: 0x4
	private float m_AsymptoteSlip; //Field offset: 0x8
	private float m_AsymptoteValue; //Field offset: 0xC
	private float m_Stiffness; //Field offset: 0x10

	public float stiffness
	{
		 set { } //Length: 6
	}

	public void set_stiffness(float value) { }

}
