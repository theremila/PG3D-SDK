namespace UnityEngine.Rendering;

[IsReadOnly]
[NativeHeader("Runtime/Shaders/Keywords/KeywordSpaceScriptBindings.h")]
public struct LocalKeywordSpace : IEquatable<LocalKeywordSpace>
{
	private readonly IntPtr m_KeywordSpace; //Field offset: 0x0

	public uint keywordCount
	{
		 get { } //Length: 51
	}

	public virtual bool Equals(object o) { }

	public override bool Equals(LocalKeywordSpace rhs) { }

	public uint get_keywordCount() { }

	public virtual int GetHashCode() { }

	[FreeFunction("keywords::GetKeywordCount", HasExplicitThis = True)]
	private uint GetKeywordCount() { }

	public static bool op_Equality(LocalKeywordSpace lhs, LocalKeywordSpace rhs) { }

}
