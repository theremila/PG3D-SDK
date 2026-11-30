namespace Org.BouncyCastle.Crypto.Tls;

internal class CombinedHash : TlsHandshakeHash, IDigest
{
	protected TlsContext mContext; //Field offset: 0x10
	protected IDigest mMd5; //Field offset: 0x18
	protected IDigest mSha1; //Field offset: 0x20

	public override string AlgorithmName
	{
		 get { } //Length: 139
	}

	internal CombinedHash() { }

	internal CombinedHash(CombinedHash t) { }

	public override void BlockUpdate(Byte[] input, int inOff, int len) { }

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

	protected override void Ssl3Complete(IDigest d, Byte[] ipad, Byte[] opad, int padLength) { }

	public override TlsHandshakeHash StopTracking() { }

	public override void TrackHashAlgorithm(byte hashAlgorithm) { }

	public override void Update(byte input) { }

}
