//Type is in global namespace

internal sealed class HelicopterEngineParameters : MonoBehaviour
{
	public float healtInit; //Field offset: 0x20
	[Header("Настройки вертикального перемещения")]
	public float maxUpSpeed; //Field offset: 0x24
	public float maxDownSpeed; //Field offset: 0x28
	public float maxVerticalSpeedTime; //Field offset: 0x2C
	public float verticalSpeedLossTime; //Field offset: 0x30
	[Header("Настройки вращения")]
	public float maxRotationSpeed; //Field offset: 0x34
	public float maxRotationSpeedTime; //Field offset: 0x38
	public float rotationSpeedLossTime; //Field offset: 0x3C
	[Header("Настройки горизонтального перемещения")]
	public float maxForwardSpeed; //Field offset: 0x40
	public float maxBackwardSpeed; //Field offset: 0x44
	public float maxHorizontalSpeedTime; //Field offset: 0x48
	public float horizontalSpeedLossTime; //Field offset: 0x4C

	public HelicopterEngineParameters() { }

}
