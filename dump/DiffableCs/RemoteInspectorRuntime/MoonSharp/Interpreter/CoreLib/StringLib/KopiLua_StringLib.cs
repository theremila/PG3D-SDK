namespace MoonSharp.Interpreter.CoreLib.StringLib;

internal class KopiLua_StringLib : LuaBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public ScriptExecutionContext executionContext; //Field offset: 0x10

		public <>c__DisplayClass29_0() { }

		internal int <gmatch_aux_2>b__0(LuaState L) { }

	}

	private class GMatchAuxData
	{
		public CharPtr S; //Field offset: 0x10
		public CharPtr P; //Field offset: 0x18
		public uint LS; //Field offset: 0x20
		public uint POS; //Field offset: 0x24

		public GMatchAuxData() { }

	}

	internal class MatchState
	{
		internal class capture_
		{
			public CharPtr init; //Field offset: 0x10
			public int len; //Field offset: 0x18

			public capture_() { }

		}

		public int matchdepth; //Field offset: 0x10
		public CharPtr src_init; //Field offset: 0x18
		public CharPtr src_end; //Field offset: 0x20
		public LuaState L; //Field offset: 0x28
		public int level; //Field offset: 0x30
		public capture_[] capture; //Field offset: 0x38

		public MatchState() { }

	}

	public const int LUA_MAXCAPTURES; //Field offset: 0x0
	public const int CAP_UNFINISHED; //Field offset: 0x0
	public const int CAP_POSITION; //Field offset: 0x0
	public const int MAXCCALLS; //Field offset: 0x0
	public const char L_ESC; //Field offset: 0x0
	public const string SPECIALS; //Field offset: 0x0
	public const int MAX_ITEM; //Field offset: 0x0
	public const string FLAGS; //Field offset: 0x0
	public static readonly int MAX_FORMAT; //Field offset: 0x0

	private static KopiLua_StringLib() { }

	public KopiLua_StringLib() { }

	private static void add_s(MatchState ms, LuaLBuffer b, CharPtr s, CharPtr e) { }

	private static void add_value(MatchState ms, LuaLBuffer b, CharPtr s, CharPtr e) { }

	private static void addintlen(CharPtr form) { }

	private static void addquoted(LuaState L, LuaLBuffer b, int arg) { }

	private static int capture_to_close(MatchState ms) { }

	private static int check_capture(MatchState ms, int l) { }

	private static CharPtr classend(MatchState ms, CharPtr p) { }

	private static CharPtr end_capture(MatchState ms, CharPtr s, CharPtr p) { }

	private static int gfind_nodef(LuaState L) { }

	private static int gmatch_aux(LuaState L, GMatchAuxData auxdata) { }

	private static DynValue gmatch_aux_2(ScriptExecutionContext executionContext, CallbackArguments args) { }

	private static CharPtr lmemfind(CharPtr s1, uint l1, CharPtr s2, uint l2) { }

	private static CharPtr match(MatchState ms, CharPtr s, CharPtr p) { }

	private static CharPtr match_capture(MatchState ms, CharPtr s, int l) { }

	private static int match_class(char c, char cl) { }

	private static CharPtr matchbalance(MatchState ms, CharPtr s, CharPtr p) { }

	private static int matchbracketclass(int c, CharPtr p, CharPtr ec) { }

	private static CharPtr max_expand(MatchState ms, CharPtr s, CharPtr p, CharPtr ep) { }

	private static CharPtr min_expand(MatchState ms, CharPtr s, CharPtr p, CharPtr ep) { }

	private static string PatchPattern(string charPtr) { }

	private static int posrelat(int pos, uint len) { }

	private static int push_captures(MatchState ms, CharPtr s, CharPtr e) { }

	private static void push_onecapture(MatchState ms, int i, CharPtr s, CharPtr e) { }

	private static CharPtr scanformat(LuaState L, CharPtr strfrmt, CharPtr form) { }

	private static int singlematch(int c, CharPtr p, CharPtr ep) { }

	private static CharPtr start_capture(MatchState ms, CharPtr s, CharPtr p, int what) { }

	public static int str_find(LuaState L) { }

	private static int str_find_aux(LuaState L, int find) { }

	public static int str_format(LuaState L) { }

	public static int str_gmatch(LuaState L) { }

	public static int str_gsub(LuaState L) { }

	public static int str_match(LuaState L) { }

}
