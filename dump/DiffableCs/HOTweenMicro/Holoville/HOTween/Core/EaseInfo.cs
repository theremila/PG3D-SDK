namespace Holoville.HOTween.Core;

public class EaseInfo
{
	private static EaseInfo easeInSineInfo; //Field offset: 0x0
	private static EaseInfo easeOutSineInfo; //Field offset: 0x8
	private static EaseInfo easeInOutSineInfo; //Field offset: 0x10
	private static EaseInfo easeInQuadInfo; //Field offset: 0x18
	private static EaseInfo easeOutQuadInfo; //Field offset: 0x20
	private static EaseInfo easeInOutQuadInfo; //Field offset: 0x28
	private static EaseInfo easeInCubicInfo; //Field offset: 0x30
	private static EaseInfo easeOutCubicInfo; //Field offset: 0x38
	private static EaseInfo easeInOutCubicInfo; //Field offset: 0x40
	private static EaseInfo easeInQuartInfo; //Field offset: 0x48
	private static EaseInfo easeOutQuartInfo; //Field offset: 0x50
	private static EaseInfo easeInOutQuartInfo; //Field offset: 0x58
	private static EaseInfo easeInQuintInfo; //Field offset: 0x60
	private static EaseInfo easeOutQuintInfo; //Field offset: 0x68
	private static EaseInfo easeInOutQuintInfo; //Field offset: 0x70
	private static EaseInfo easeInExpoInfo; //Field offset: 0x78
	private static EaseInfo easeOutExpoInfo; //Field offset: 0x80
	private static EaseInfo easeInOutExpoInfo; //Field offset: 0x88
	private static EaseInfo easeInCircInfo; //Field offset: 0x90
	private static EaseInfo easeOutCircInfo; //Field offset: 0x98
	private static EaseInfo easeInOutCircInfo; //Field offset: 0xA0
	private static EaseInfo easeInElasticInfo; //Field offset: 0xA8
	private static EaseInfo easeOutElasticInfo; //Field offset: 0xB0
	private static EaseInfo easeInOutElasticInfo; //Field offset: 0xB8
	private static EaseInfo easeInBackInfo; //Field offset: 0xC0
	private static EaseInfo easeOutBackInfo; //Field offset: 0xC8
	private static EaseInfo easeInOutBackInfo; //Field offset: 0xD0
	private static EaseInfo easeInBounceInfo; //Field offset: 0xD8
	private static EaseInfo easeOutBounceInfo; //Field offset: 0xE0
	private static EaseInfo easeInOutBounceInfo; //Field offset: 0xE8
	private static EaseInfo easeInStrongInfo; //Field offset: 0xF0
	private static EaseInfo easeOutStrongInfo; //Field offset: 0xF8
	private static EaseInfo easeInOutStrongInfo; //Field offset: 0x100
	private static EaseInfo defaultEaseInfo; //Field offset: 0x108
	public EaseFunc ease; //Field offset: 0x10
	public EaseFunc inverseEase; //Field offset: 0x18

	private static EaseInfo() { }

	private EaseInfo(EaseFunc p_ease, EaseFunc p_inverseEase) { }

	internal static EaseInfo GetEaseInfo(EaseType p_easeType) { }

}
