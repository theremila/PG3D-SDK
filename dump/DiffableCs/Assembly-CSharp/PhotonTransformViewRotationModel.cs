//Type is in global namespace

public class PhotonTransformViewRotationModel
{
	internal enum 三一专不且丁与丈专 : int
	{
		Disabled = 0,
		RotateTowards = 1,
		Lerp = 2,
	}

	public bool SynchronizeEnabled; //Field offset: 0x10
	public 三一专不且丁与丈专 InterpolateOption; //Field offset: 0x14
	public float InterpolateRotateTowardsSpeed; //Field offset: 0x18
	public float InterpolateLerpSpeed; //Field offset: 0x1C

	public PhotonTransformViewRotationModel() { }

}
