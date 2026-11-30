namespace System.IO.Compression;

public sealed class BrotliStream : Stream
{
	[CompilerGenerated]
	private struct <FinishReadAsyncMemory>d__41 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		public BrotliStream <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		public Memory<Byte> buffer; //Field offset: 0x38
		private int <totalWritten>5__2; //Field offset: 0x48
		private ConfiguredValueTaskAwaiter<Int32> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FlushAsyncCore>d__55 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public BrotliStream <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private OperationStatus <lastResult>5__2; //Field offset: 0x30
		private ConfiguredValueTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteAsyncMemoryCore>d__52 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public BrotliStream <>4__this; //Field offset: 0x20
		public ReadOnlyMemory<Byte> buffer; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x38
		private OperationStatus <lastResult>5__2; //Field offset: 0x40
		private ConfiguredValueTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int DefaultInternalBufferSize; //Field offset: 0x0
	private Stream _stream; //Field offset: 0x28
	private readonly Byte[] _buffer; //Field offset: 0x30
	private readonly bool _leaveOpen; //Field offset: 0x38
	private readonly CompressionMode _mode; //Field offset: 0x3C
	private int _activeAsyncOperation; //Field offset: 0x40
	private BrotliDecoder _decoder; //Field offset: 0x48
	private int _bufferOffset; //Field offset: 0x58
	private int _bufferCount; //Field offset: 0x5C
	private BrotliEncoder _encoder; //Field offset: 0x60

	private bool AsyncOperationIsActive
	{
		private get { } //Length: 8
	}

	public Stream BaseStream
	{
		 get { } //Length: 5
	}

	public virtual bool CanRead
	{
		 get { } //Length: 40
	}

	public virtual bool CanSeek
	{
		 get { } //Length: 3
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 40
	}

	public virtual long Length
	{
		 get { } //Length: 62
	}

	public virtual long Position
	{
		 get { } //Length: 62
		 set { } //Length: 62
	}

	public BrotliStream(Stream stream, CompressionMode mode) { }

	public BrotliStream(Stream stream, CompressionMode mode, bool leaveOpen) { }

	public BrotliStream(Stream stream, CompressionLevel compressionLevel, bool leaveOpen) { }

	public BrotliStream(Stream stream, CompressionLevel compressionLevel) { }

	private void AsyncOperationCompleting() { }

	private void AsyncOperationStarting() { }

	public virtual IAsyncResult BeginRead(Byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	public virtual IAsyncResult BeginWrite(Byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	protected virtual void Dispose(bool disposing) { }

	public virtual int EndRead(IAsyncResult asyncResult) { }

	public virtual void EndWrite(IAsyncResult asyncResult) { }

	private void EnsureNoActiveAsyncOperation() { }

	private void EnsureNotDisposed() { }

	[AsyncStateMachine(typeof(<FinishReadAsyncMemory>d__41))]
	private ValueTask<Int32> FinishReadAsyncMemory(Memory<Byte> buffer, CancellationToken cancellationToken) { }

	public virtual void Flush() { }

	public virtual Task FlushAsync(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<FlushAsyncCore>d__55))]
	private Task FlushAsyncCore(CancellationToken cancellationToken) { }

	private bool get_AsyncOperationIsActive() { }

	public Stream get_BaseStream() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual int Read(Span<Byte> buffer) { }

	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public virtual ValueTask<Int32> ReadAsync(Memory<Byte> buffer, CancellationToken cancellationToken = null) { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	private static void ThrowInvalidBeginCall() { }

	private static void ValidateParameters(Byte[] array, int offset, int count) { }

	public virtual void Write(Byte[] buffer, int offset, int count) { }

	public virtual void Write(ReadOnlySpan<Byte> buffer) { }

	public virtual Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public virtual ValueTask WriteAsync(ReadOnlyMemory<Byte> buffer, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<WriteAsyncMemoryCore>d__52))]
	private Task WriteAsyncMemoryCore(ReadOnlyMemory<Byte> buffer, CancellationToken cancellationToken) { }

	internal void WriteCore(ReadOnlySpan<Byte> buffer, bool isFinalBlock = false) { }

}
