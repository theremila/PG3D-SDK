namespace UnityEngine;

[NativeHeader("Modules/Vehicles/WheelCollider.h")]
public struct WheelHit
{
	[NativeName("point")]
	private Vector3 m_Point; //Field offset: 0x0
	[NativeName("normal")]
	private Vector3 m_Normal; //Field offset: 0xC
	[NativeName("forwardDir")]
	private Vector3 m_ForwardDir; //Field offset: 0x18
	[NativeName("sidewaysDir")]
	private Vector3 m_SidewaysDir; //Field offset: 0x24
	[NativeName("force")]
	private float m_Force; //Field offset: 0x30
	[NativeName("forwardSlip")]
	private float m_ForwardSlip; //Field offset: 0x34
	[NativeName("sidewaysSlip")]
	private float m_SidewaysSlip; //Field offset: 0x38
	[NativeName("collider")]
	private Collider m_Collider; //Field offset: 0x40

}
