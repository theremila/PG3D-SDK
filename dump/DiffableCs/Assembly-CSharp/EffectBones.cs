//Type is in global namespace

public struct EffectBones
{
	public Transform rootBone; //Field offset: 0x0
	public Transform effectTransform; //Field offset: 0x8
	public bool isArm; //Field offset: 0x10
	public bool showOnLowDevices; //Field offset: 0x11
	[Tooltip("Shows the effect regardless of RootBone. Used when disabling the body effect, when you need to show the effect on the lower body.")]
	public bool alwaysShowSkipBones; //Field offset: 0x12
	public bool disableThisWithGlider; //Field offset: 0x13

	public EffectBones(Transform 世丆七丆丐丝丗七丁, Transform 丘丄且丌丁丐丝丂丅, bool 丐万一丗丄与丘三丌, bool 下丑下丌丝丆丂丆丈 = false) { }

}
