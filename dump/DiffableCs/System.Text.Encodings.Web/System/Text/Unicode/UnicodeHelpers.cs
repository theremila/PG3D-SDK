namespace System.Text.Unicode;

internal static class UnicodeHelpers
{
	private static UInt32[] _definedCharacterBitmapBigEndian; //Field offset: 0x0

	private static ReadOnlySpan<Byte> DefinedCharsBitmapSpan
	{
		private get { } //Length: 76
	}

	private static UnicodeHelpers() { }

	private static UInt32[] CreateDefinedCharacterBitmapMachineEndian() { }

	public static OperationStatus DecodeScalarValueFromUtf8(ReadOnlySpan<Byte> source, out uint result, out int bytesConsumed) { }

	private static ReadOnlySpan<Byte> get_DefinedCharsBitmapSpan() { }

}
