namespace System.Text.RegularExpressions;

internal sealed class RegexCode
{
	public const int Onerep; //Field offset: 0x0
	public const int Nullcount; //Field offset: 0x0
	public const int Setcount; //Field offset: 0x0
	public const int Lazybranchcount; //Field offset: 0x0
	public const int Nullmark; //Field offset: 0x0
	public const int Setmark; //Field offset: 0x0
	public const int Capturemark; //Field offset: 0x0
	public const int Getmark; //Field offset: 0x0
	public const int Setjump; //Field offset: 0x0
	public const int Backjump; //Field offset: 0x0
	public const int Forejump; //Field offset: 0x0
	public const int Testref; //Field offset: 0x0
	public const int Goto; //Field offset: 0x0
	public const int Prune; //Field offset: 0x0
	public const int Stop; //Field offset: 0x0
	public const int ECMABoundary; //Field offset: 0x0
	public const int NonECMABoundary; //Field offset: 0x0
	public const int Mask; //Field offset: 0x0
	public const int Rtl; //Field offset: 0x0
	public const int Back; //Field offset: 0x0
	public const int Back2; //Field offset: 0x0
	public const int Ci; //Field offset: 0x0
	public const int Lazybranchmark; //Field offset: 0x0
	public const int Branchmark; //Field offset: 0x0
	public const int Branchcount; //Field offset: 0x0
	public const int Nothing; //Field offset: 0x0
	public const int Notonerep; //Field offset: 0x0
	public const int Setrep; //Field offset: 0x0
	public const int Oneloop; //Field offset: 0x0
	public const int Notoneloop; //Field offset: 0x0
	public const int Setloop; //Field offset: 0x0
	public const int Onelazy; //Field offset: 0x0
	public const int Notonelazy; //Field offset: 0x0
	public const int Lazybranch; //Field offset: 0x0
	public const int One; //Field offset: 0x0
	public const int Notone; //Field offset: 0x0
	public const int Set; //Field offset: 0x0
	public const int Setlazy; //Field offset: 0x0
	public const int Ref; //Field offset: 0x0
	public const int Multi; //Field offset: 0x0
	public const int EndZ; //Field offset: 0x0
	public const int Start; //Field offset: 0x0
	public const int Beginning; //Field offset: 0x0
	public const int End; //Field offset: 0x0
	public const int Boundary; //Field offset: 0x0
	public const int Eol; //Field offset: 0x0
	public const int Bol; //Field offset: 0x0
	public const int Nonboundary; //Field offset: 0x0
	public readonly Int32[] Codes; //Field offset: 0x10
	public readonly String[] Strings; //Field offset: 0x18
	public readonly int TrackCount; //Field offset: 0x20
	public readonly Hashtable Caps; //Field offset: 0x28
	public readonly int CapSize; //Field offset: 0x30
	public readonly Nullable<RegexPrefix> FCPrefix; //Field offset: 0x38
	public readonly RegexBoyerMoore BMPrefix; //Field offset: 0x50
	public readonly int Anchors; //Field offset: 0x58
	public readonly bool RightToLeft; //Field offset: 0x5C

	public RegexCode(Int32[] codes, List<String> stringlist, int trackcount, Hashtable caps, int capsize, RegexBoyerMoore bmPrefix, Nullable<RegexPrefix> fcPrefix, int anchors, bool rightToLeft) { }

	public static bool OpcodeBacktracks(int Op) { }

}
