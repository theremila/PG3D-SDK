//Type is in global namespace

public class PhotonTransformViewPositionModel
{
	internal enum 丏丐丕不七丈丐丏丌 : int
	{
		Disabled = 0,
		FixedSpeed = 1,
		EstimatedSpeed = 2,
		SynchronizeValues = 3,
		Lerp = 4,
	}

	internal enum 丛丘丏东业丗丕丐丒 : int
	{
		Disabled = 0,
		SynchronizeValues = 1,
		EstimateSpeedAndTurn = 2,
		FixedSpeed = 3,
	}

	public bool SynchronizeEnabled; //Field offset: 0x10
	public bool TeleportEnabled; //Field offset: 0x11
	public float TeleportIfDistanceGreaterThan; //Field offset: 0x14
	public 丏丐丕不七丈丐丏丌 InterpolateOption; //Field offset: 0x18
	public float InterpolateMoveTowardsSpeed; //Field offset: 0x1C
	public float InterpolateLerpSpeed; //Field offset: 0x20
	public float InterpolateMoveTowardsAcceleration; //Field offset: 0x24
	public float InterpolateMoveTowardsDeceleration; //Field offset: 0x28
	public AnimationCurve InterpolateSpeedCurve; //Field offset: 0x30
	public 丛丘丏东业丗丕丐丒 ExtrapolateOption; //Field offset: 0x38
	public float ExtrapolateSpeed; //Field offset: 0x3C
	public bool ExtrapolateIncludingRoundTripTime; //Field offset: 0x40
	public int ExtrapolateNumberOfStoredPositions; //Field offset: 0x44
	public bool DrawErrorGizmo; //Field offset: 0x48

	public PhotonTransformViewPositionModel() { }

}
