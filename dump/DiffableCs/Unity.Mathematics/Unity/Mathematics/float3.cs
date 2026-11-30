namespace Unity.Mathematics;

[DebuggerTypeProxy(typeof(DebuggerProxy))]
[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
public struct float3 : IEquatable<float3>, IFormattable
{
	public sealed class DebuggerProxy
	{

	}

	public float x; //Field offset: 0x0
	public float y; //Field offset: 0x4
	public float z; //Field offset: 0x8

	public float3(float x, float y, float z) { }

	public override bool Equals(float3 rhs) { }

	public virtual bool Equals(object o) { }

	public virtual int GetHashCode() { }

	public static float3 op_Addition(float3 lhs, float3 rhs) { }

	public static float3 op_Multiply(float3 lhs, float rhs) { }

	public virtual string ToString() { }

	public override string ToString(string format, IFormatProvider formatProvider) { }

}
