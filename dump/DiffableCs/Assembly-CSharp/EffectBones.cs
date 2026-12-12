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

	public EffectBones(Transform 下丑丆丘专丙丌与丆, Transform 七不与丅丛丌下东三, bool 丛丒丗丈七丙不三丙, bool 丆丂三丐一丝一丝丑 = false) { }

}
