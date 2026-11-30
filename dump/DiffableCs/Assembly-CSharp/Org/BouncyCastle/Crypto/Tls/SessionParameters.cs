namespace Org.BouncyCastle.Crypto.Tls;

public sealed class SessionParameters
{
	internal sealed class Builder
	{
		private int mCipherSuite; //Field offset: 0x10
		private short mCompressionAlgorithm; //Field offset: 0x14
		private Byte[] mMasterSecret; //Field offset: 0x18
		private Certificate mPeerCertificate; //Field offset: 0x20
		private Byte[] mPskIdentity; //Field offset: 0x28
		private Byte[] mSrpIdentity; //Field offset: 0x30
		private Byte[] mEncodedServerExtensions; //Field offset: 0x38

		public Builder() { }

		public SessionParameters Build() { }

		public Builder SetCipherSuite(int cipherSuite) { }

		public Builder SetCompressionAlgorithm(byte compressionAlgorithm) { }

		public Builder SetMasterSecret(Byte[] masterSecret) { }

		public Builder SetPeerCertificate(Certificate peerCertificate) { }

		public Builder SetPskIdentity(Byte[] pskIdentity) { }

		public Builder SetServerExtensions(IDictionary serverExtensions) { }

		public Builder SetSrpIdentity(Byte[] srpIdentity) { }

		private void Validate(bool condition, string parameter) { }

	}

	private int mCipherSuite; //Field offset: 0x10
	private byte mCompressionAlgorithm; //Field offset: 0x14
	private Byte[] mMasterSecret; //Field offset: 0x18
	private Certificate mPeerCertificate; //Field offset: 0x20
	private Byte[] mPskIdentity; //Field offset: 0x28
	private Byte[] mSrpIdentity; //Field offset: 0x30
	private Byte[] mEncodedServerExtensions; //Field offset: 0x38

	public int CipherSuite
	{
		 get { } //Length: 4
	}

	public byte CompressionAlgorithm
	{
		 get { } //Length: 5
	}

	public Byte[] MasterSecret
	{
		 get { } //Length: 5
	}

	public Certificate PeerCertificate
	{
		 get { } //Length: 5
	}

	public Byte[] PskIdentity
	{
		 get { } //Length: 5
	}

	public Byte[] SrpIdentity
	{
		 get { } //Length: 5
	}

	private SessionParameters(int cipherSuite, byte compressionAlgorithm, Byte[] masterSecret, Certificate peerCertificate, Byte[] pskIdentity, Byte[] srpIdentity, Byte[] encodedServerExtensions) { }

	public void Clear() { }

	public SessionParameters Copy() { }

	public int get_CipherSuite() { }

	public byte get_CompressionAlgorithm() { }

	public Byte[] get_MasterSecret() { }

	public Certificate get_PeerCertificate() { }

	public Byte[] get_PskIdentity() { }

	public Byte[] get_SrpIdentity() { }

	public IDictionary ReadServerExtensions() { }

}
