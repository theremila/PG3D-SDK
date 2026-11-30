namespace Unity.Mathematics;

[Il2CppEagerStaticClassConstruction]
public static class math
{
	public struct LongDoubleUnion
	{
		public long longValue; //Field offset: 0x0
		public double doubleValue; //Field offset: 0x0

	}


	public static float asfloat(uint x) { }

	public static uint3 asuint(float3 x) { }

	public static uint4 asuint(float4 x) { }

	public static long ceilpow2(long x) { }

	public static uint ceilpow2(uint x) { }

	public static uint csum(uint4 x) { }

	public static uint csum(uint3 x) { }

	public static float3x3 float3x3(float3 c0, float3 c1, float3 c2) { }

	public static float3x3 float3x3(float m00, float m01, float m02, float m10, float m11, float m12, float m20, float m21, float m22) { }

	public static uint hash(float3 v) { }

	public static uint hash(uint3 v) { }

	public static uint hash(uint4 v) { }

	public static uint hash(float4 v) { }

	public static uint hash(float3x3 v) { }

	public static float log2(float x) { }

	public static int lzcnt(int x) { }

	public static int lzcnt(uint x) { }

	public static int max(int x, int y) { }

	public static long max(long x, long y) { }

	public static long min(long x, long y) { }

	public static int min(int x, int y) { }

	public static float3x3 mul(float3x3 a, float3x3 b) { }

	public static uint3 uint3(uint x, uint y, uint z) { }

	public static uint4 uint4(uint x, uint y, uint z, uint w) { }

}
