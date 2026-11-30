namespace System.Text.Encodings.Web;

public abstract class TextEncoder
{
	private static readonly Byte[] s_noEscape; //Field offset: 0x0
	private Byte[][] _asciiEscape; //Field offset: 0x10

	private static TextEncoder() { }

	public override OperationStatus EncodeUtf8(ReadOnlySpan<Byte> utf8Source, Span<Byte> utf8Destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock = true) { }

	internal static OperationStatus EncodeUtf8Shim(TextEncoder encoder, ReadOnlySpan<Byte> utf8Source, Span<Byte> utf8Destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override int FindFirstCharacterToEncodeUtf8(ReadOnlySpan<Byte> utf8Text) { }

	internal static int FindFirstCharacterToEncodeUtf8Shim(TextEncoder encoder, ReadOnlySpan<Byte> utf8Text) { }

	private Byte[] GetAsciiEncoding(byte value) { }

	[CLSCompliant(False)]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public abstract bool TryEncodeUnicodeScalar(int unicodeScalar, Char* buffer, int bufferLength, out int numberOfCharactersWritten) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public abstract bool WillEncode(int unicodeScalar) { }

}
