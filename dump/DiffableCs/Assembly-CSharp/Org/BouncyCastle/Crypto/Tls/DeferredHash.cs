namespace Org.BouncyCastle.Crypto.Tls;

internal class DeferredHash : TlsHandshakeHash, IDigest
{
	protected const int BUFFERING_HASH_LIMIT; //Field offset: 0x0
	protected TlsContext mContext; //Field offset: 0x10
	private DigestInputBuffer mBuf; //Field offset: 0x18
	private IDictionary mHashes; //Field offset: 0x20
	private int mPrfHashAlgorithm; //Field offset: 0x28

	public override string AlgorithmName
	{
		 get { } //Length: 78
	}

	internal DeferredHash() { }

	private DeferredHash(byte prfHashAlgorithm, IDigest prfHash) { }

	public override void BlockUpdate(Byte[] input, int inOff, int len) { }

	protected override void CheckStopBuffering() { }

	protected override void CheckTrackingHash(byte hashAlgorithm) { }

	public override int DoFinal(Byte[] output, int outOff) { }

	public override IDigest ForkPrfHash() { }

	public override string get_AlgorithmName() { }

	public override int GetByteLength() { }

	public override int GetDigestSize() { }

	public override Byte[] GetFinalHash(byte hashAlgorithm) { }

	public override void Init(TlsContext context) { }

	public override TlsHandshakeHash NotifyPrfDetermined() { }

	public override void Reset() { }

	public override void SealHashAlgorithms() { }

	public override TlsHandshakeHash StopTracking() { }

	public override void TrackHashAlgorithm(byte hashAlgorithm) { }

	public override void Update(byte input) { }

}
