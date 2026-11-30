namespace System.IO.Compression;

[IsReadOnly]
internal struct ZipLocalFileHeader
{
	public const uint DataDescriptorSignature; //Field offset: 0x0
	public const uint SignatureConstant; //Field offset: 0x0
	public const int OffsetToCrcFromHeaderStart; //Field offset: 0x0
	public const int OffsetToBitFlagFromHeaderStart; //Field offset: 0x0
	public const int SizeOfLocalHeader; //Field offset: 0x0

	public static List<ZipGenericExtraField> GetExtraFields(BinaryReader reader) { }

	public static bool TrySkipBlock(BinaryReader reader) { }

}
