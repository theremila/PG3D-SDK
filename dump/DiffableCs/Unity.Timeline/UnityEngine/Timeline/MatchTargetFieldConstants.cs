namespace UnityEngine.Timeline;

[Extension]
internal static class MatchTargetFieldConstants
{
	public const MatchTargetFields All; //Field offset: 0x0
	public const MatchTargetFields None; //Field offset: 0x0
	public const MatchTargetFields Position; //Field offset: 0x0
	public const MatchTargetFields Rotation; //Field offset: 0x0

	[Extension]
	public static bool HasAny(MatchTargetFields me, MatchTargetFields fields) { }

	[Extension]
	public static MatchTargetFields Toggle(MatchTargetFields me, MatchTargetFields flag) { }

}
