namespace MoonSharp.Interpreter.Interop.LuaStateInterop;

internal class LuaBase
{
	protected const int LUA_TNONE; //Field offset: 0x0
	protected const int LUA_TNIL; //Field offset: 0x0
	protected const int LUA_TBOOLEAN; //Field offset: 0x0
	protected const int LUA_TLIGHTUSERDATA; //Field offset: 0x0
	protected const int LUA_TNUMBER; //Field offset: 0x0
	protected const int LUA_TSTRING; //Field offset: 0x0
	protected const int LUA_TTABLE; //Field offset: 0x0
	protected const int LUA_TFUNCTION; //Field offset: 0x0
	protected const int LUA_TUSERDATA; //Field offset: 0x0
	protected const int LUA_TTHREAD; //Field offset: 0x0
	protected const int LUA_MULTRET; //Field offset: 0x0
	protected const string LUA_INTFRMLEN; //Field offset: 0x0

	public LuaBase() { }

	protected static DynValue ArgAsType(LuaState L, int pos, DataType type, bool allowNil = false) { }

	protected static DynValue GetArgument(LuaState L, int pos) { }

	protected static bool isalnum(int c) { }

	protected static bool isalnum(char c) { }

	protected static bool isalpha(char c) { }

	protected static bool isalpha(int c) { }

	protected static bool iscntrl(int c) { }

	protected static bool iscntrl(char c) { }

	protected static bool isdigit(char c) { }

	protected static bool isdigit(int c) { }

	protected static bool isgraph(int c) { }

	protected static bool isgraph(char c) { }

	protected static bool islower(char c) { }

	protected static bool islower(int c) { }

	protected static bool ispunct(int c) { }

	protected static bool ispunct(char c) { }

	protected static bool isspace(char c) { }

	protected static bool isspace(int c) { }

	protected static bool isupper(char c) { }

	protected static bool isupper(int c) { }

	protected static bool isxdigit(char c) { }

	protected static string LUA_QL(string p) { }

	protected static void LuaAssert(bool p) { }

	protected static void LuaCall(LuaState L, int nargs, int nresults = -1) { }

	protected static void LuaGetTable(LuaState L, int p) { }

	protected static int LuaGetTop(LuaState L) { }

	protected static int LuaIsString(LuaState L, int p) { }

	protected static void LuaLAddChar(LuaLBuffer b, char p) { }

	protected static void LuaLAddLString(LuaLBuffer b, CharPtr s, uint p) { }

	protected static void LuaLAddString(LuaLBuffer b, string s) { }

	protected static void LuaLAddValue(LuaLBuffer b) { }

	protected static void LuaLArgCheck(LuaState L, bool condition, int argNum, string message) { }

	protected static void LuaLArgError(LuaState L, int arg, string p) { }

	protected static void LuaLBuffInit(LuaState L, LuaLBuffer b) { }

	protected static int LuaLCheckInt(LuaState L, int argNum) { }

	protected static int LuaLCheckInteger(LuaState L, int pos) { }

	protected static string LuaLCheckLString(LuaState L, int argNum, out uint l) { }

	protected static double LuaLCheckNumber(LuaState L, int pos) { }

	protected static void LuaLCheckStack(LuaState L, int n, string message) { }

	protected static CharPtr LuaLCheckString(LuaState L, int p) { }

	protected static string LuaLCheckStringStr(LuaState L, int p) { }

	protected static int LuaLError(LuaState luaState, string message, Object[] args) { }

	protected static int LuaLOptInt(LuaState L, int pos, int def) { }

	protected static int LuaLOptInteger(LuaState L, int pos, int def) { }

	protected static void LuaLPushResult(LuaLBuffer b) { }

	protected static string LuaLTypeName(LuaState L, int p) { }

	protected static void LuaPop(LuaState L, int p) { }

	protected static void LuaPushInteger(LuaState L, int val) { }

	protected static void LuaPushLiteral(LuaState L, string literalString) { }

	protected static void LuaPushLString(LuaState L, CharPtr s, uint len) { }

	protected static void LuaPushNil(LuaState L) { }

	protected static void LuaPushValue(LuaState L, int arg) { }

	protected static int LuaToBoolean(LuaState L, int p) { }

	protected static string LuaToLString(LuaState luaState, int p, out uint l) { }

	protected static string LuaToString(LuaState luaState, int p) { }

	protected static int LuaType(LuaState L, int p) { }

	protected static CharPtr memchr(CharPtr ptr, char c, uint count) { }

	protected static int memcmp(CharPtr ptr1, CharPtr ptr2, int size) { }

	protected static int memcmp(CharPtr ptr1, CharPtr ptr2, uint size) { }

	public static void sprintf(CharPtr buffer, CharPtr str, Object[] argv) { }

	protected static CharPtr strchr(CharPtr str, char c) { }

	protected static CharPtr strcpy(CharPtr dst, CharPtr src) { }

	protected static int strlen(CharPtr str) { }

	protected static CharPtr strncpy(CharPtr dst, CharPtr src, int length) { }

	protected static CharPtr strpbrk(CharPtr str, CharPtr charset) { }

	protected static char tolower(char c) { }

	protected static char tolower(int c) { }

	protected static char toupper(char c) { }

	protected static char toupper(int c) { }

}
