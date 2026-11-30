namespace UsingTheirs.RemoteInspector;

public static class ArrayUtil
{

	public static void ApplyChange(ref IList value, ArrayChangeType changeType, int length, int index, string newValue, Type listType, Type elementType) { }

	private static void InsertElementReadonlyImpl(ref IList value, int index, Type elementType, object newObject = null) { }

	private static void RemoveElementReadonlyImpl(ref IList value, int index, Type elementType) { }

	public static void ResizeArrayImpl(IList value, int newCount, Type elementType) { }

	public static void ResizeArrayReadonlyImpl(ref IList value, int newCount, Type elementType) { }

}
