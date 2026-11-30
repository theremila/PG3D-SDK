namespace ZeroFormatter.Segments;

internal static class ObjectSegmentHelper
{

	public static Byte[] CreateExtraFixedBytes(int binaryLastIndex, int schemaLastIndex, Int32[] elementSizes) { }

	public static T DeserializeSegment(ArraySegment<Byte> originalBytes, int index, int lastIndex, DirtyTracker tracker) { }

	public static int DirectCopyAll(ArraySegment<Byte> originalBytes, ref Byte[] targetBytes, int targetOffset) { }

	public static int GetByteSize(ArraySegment<Byte> originalBytes) { }

	public static Exception GetException1(string msgFormat, object o) { }

	private static int GetExtraBytesOffset(Byte[] extraBytes, int binaryLastIndex, int index) { }

	public static T GetFixedProperty(ArraySegment<Byte> bytes, int index, int lastIndex, Byte[] extraBytes, DirtyTracker tracker) { }

	public static int GetOffset(ArraySegment<Byte> originalBytes, int index, int lastIndex, DirtyTracker tracker) { }

	public static ArraySegment<Byte> GetSegment(ArraySegment<Byte> originalBytes, int index, int lastIndex, DirtyTracker tracker) { }

	public static int SerializeCacheSegment(ref Byte[] targetBytes, int startOffset, int offset, int index, ref CacheSegment<TTypeResolver, T>& segment) { }

	public static int SerializeFixedLength(ref Byte[] targetBytes, int startOffset, int offset, int index, int lastIndex, ArraySegment<Byte> originalBytes, Byte[] extraBytes, DirtyTracker tracker) { }

	public static int SerializeFromFormatter(ref Byte[] bytes, int startOffset, int offset, int index, T value) { }

	public static int SerializeSegment(ref Byte[] targetBytes, int startOffset, int offset, int index, T segment) { }

	public static void SetFixedProperty(ArraySegment<Byte> bytes, int index, int lastIndex, Byte[] extraBytes, T value, DirtyTracker tracker) { }

	public static int WriteSize(ref Byte[] targetBytes, int startOffset, int lastOffset, int lastIndex) { }

}
