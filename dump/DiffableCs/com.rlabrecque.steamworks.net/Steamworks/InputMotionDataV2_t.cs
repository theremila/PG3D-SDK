namespace Steamworks;

public struct InputMotionDataV2_t
{
	public float driftCorrectedQuatX; //Field offset: 0x0
	public float driftCorrectedQuatY; //Field offset: 0x4
	public float driftCorrectedQuatZ; //Field offset: 0x8
	public float driftCorrectedQuatW; //Field offset: 0xC
	public float sensorFusionQuatX; //Field offset: 0x10
	public float sensorFusionQuatY; //Field offset: 0x14
	public float sensorFusionQuatZ; //Field offset: 0x18
	public float sensorFusionQuatW; //Field offset: 0x1C
	public float deferredSensorFusionQuatX; //Field offset: 0x20
	public float deferredSensorFusionQuatY; //Field offset: 0x24
	public float deferredSensorFusionQuatZ; //Field offset: 0x28
	public float deferredSensorFusionQuatW; //Field offset: 0x2C
	public float gravityX; //Field offset: 0x30
	public float gravityY; //Field offset: 0x34
	public float gravityZ; //Field offset: 0x38
	public float degreesPerSecondX; //Field offset: 0x3C
	public float degreesPerSecondY; //Field offset: 0x40
	public float degreesPerSecondZ; //Field offset: 0x44

}
