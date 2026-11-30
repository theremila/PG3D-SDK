namespace Org.BouncyCastle.Utilities;

public abstract class Arrays
{

	protected Arrays() { }

	public static Int32[] Append(Int32[] a, int b) { }

	public static Int16[] Append(Int16[] a, short b) { }

	public static Byte[] Append(Byte[] a, byte b) { }

	public static bool AreEqual(UInt32[] a, UInt32[] b) { }

	public static bool AreEqual(Boolean[] a, Boolean[] b) { }

	public static bool AreEqual(Char[] a, Char[] b) { }

	public static bool AreEqual(Byte[] a, Byte[] b) { }

	public static bool AreEqual(Int32[] a, Int32[] b) { }

	[Obsolete("Use 'AreEqual' method instead")]
	public static bool AreSame(Byte[] a, Byte[] b) { }

	public static UInt64[] Clone(UInt64[] data) { }

	public static UInt64[] Clone(UInt64[] data, UInt64[] existing) { }

	public static Int64[] Clone(Int64[] data) { }

	internal static UInt32[] Clone(UInt32[] data) { }

	public static Int32[] Clone(Int32[] data) { }

	public static Byte[] Clone(Byte[] data, Byte[] existing) { }

	public static Byte[] Clone(Byte[] data) { }

	public static Int32[] Concatenate(Int32[] a, Int32[] b) { }

	public static Byte[] Concatenate(Byte[] a, Byte[] b) { }

	public static Byte[] ConcatenateAll(Byte[][] vs) { }

	public static bool ConstantTimeAreEqual(Byte[] a, Byte[] b) { }

	public static bool Contains(Int16[] a, short n) { }

	public static bool Contains(Byte[] a, byte n) { }

	public static bool Contains(Int32[] a, int n) { }

	public static BigInteger[] CopyOf(BigInteger[] data, int newLength) { }

	public static Int64[] CopyOf(Int64[] data, int newLength) { }

	public static Int32[] CopyOf(Int32[] data, int newLength) { }

	public static Char[] CopyOf(Char[] data, int newLength) { }

	public static Byte[] CopyOf(Byte[] data, int newLength) { }

	public static BigInteger[] CopyOfRange(BigInteger[] data, int from, int to) { }

	public static Int64[] CopyOfRange(Int64[] data, int from, int to) { }

	public static Int32[] CopyOfRange(Int32[] data, int from, int to) { }

	public static Byte[] CopyOfRange(Byte[] data, int from, int to) { }

	public static void Fill(Byte[] buf, byte b) { }

	public static int GetHashCode(Byte[] data) { }

	public static int GetHashCode(UInt32[] data, int off, int len) { }

	public static int GetHashCode(UInt32[] data) { }

	public static int GetHashCode(Int32[] data, int off, int len) { }

	public static int GetHashCode(UInt64[] data) { }

	public static int GetHashCode(Int32[] data) { }

	public static int GetHashCode(Byte[] data, int off, int len) { }

	public static int GetHashCode(UInt64[] data, int off, int len) { }

	private static int GetLength(int from, int to) { }

	private static bool HaveSameContents(Int32[] a, Int32[] b) { }

	private static bool HaveSameContents(Byte[] a, Byte[] b) { }

	private static bool HaveSameContents(Char[] a, Char[] b) { }

	private static bool HaveSameContents(Boolean[] a, Boolean[] b) { }

	private static bool HaveSameContents(UInt32[] a, UInt32[] b) { }

	public static Byte[] Prepend(Byte[] a, byte b) { }

	public static Int16[] Prepend(Int16[] a, short b) { }

	public static Int32[] Prepend(Int32[] a, int b) { }

	public static Int32[] Reverse(Int32[] a) { }

	public static Byte[] Reverse(Byte[] a) { }

	public static string ToString(Object[] a) { }

}
