namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct MethodDebugInformation
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	public DocumentHandle Document
	{
		 get { } //Length: 57
	}

	private MethodDebugInformationHandle Handle
	{
		private get { } //Length: 4
	}

	public BlobHandle SequencePointsBlob
	{
		 get { } //Length: 64
	}

	[NullableContext(1)]
	internal MethodDebugInformation(MetadataReader reader, MethodDebugInformationHandle handle) { }

	public DocumentHandle get_Document() { }

	private MethodDebugInformationHandle get_Handle() { }

	public BlobHandle get_SequencePointsBlob() { }

	public SequencePointCollection GetSequencePoints() { }

}
