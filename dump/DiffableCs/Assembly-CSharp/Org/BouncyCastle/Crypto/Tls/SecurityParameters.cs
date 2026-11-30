namespace Org.BouncyCastle.Crypto.Tls;

public class SecurityParameters
{
	internal int entity; //Field offset: 0x10
	internal int cipherSuite; //Field offset: 0x14
	internal byte compressionAlgorithm; //Field offset: 0x18
	internal int prfAlgorithm; //Field offset: 0x1C
	internal int verifyDataLength; //Field offset: 0x20
	internal Byte[] masterSecret; //Field offset: 0x28
	internal Byte[] clientRandom; //Field offset: 0x30
	internal Byte[] serverRandom; //Field offset: 0x38
	internal Byte[] sessionHash; //Field offset: 0x40
	internal Byte[] pskIdentity; //Field offset: 0x48
	internal Byte[] srpIdentity; //Field offset: 0x50
	internal short maxFragmentLength; //Field offset: 0x58
	internal bool truncatedHMac; //Field offset: 0x5A
	internal bool encryptThenMac; //Field offset: 0x5B
	internal bool extendedMasterSecret; //Field offset: 0x5C

	public override int CipherSuite
	{
		 get { } //Length: 4
	}

	public override Byte[] ClientRandom
	{
		 get { } //Length: 5
	}

	public byte CompressionAlgorithm
	{
		 get { } //Length: 5
	}

	public override int Entity
	{
		 get { } //Length: 4
	}

	public override Byte[] MasterSecret
	{
		 get { } //Length: 5
	}

	public override int PrfAlgorithm
	{
		 get { } //Length: 4
	}

	public override Byte[] PskIdentity
	{
		 get { } //Length: 5
	}

	public override Byte[] ServerRandom
	{
		 get { } //Length: 5
	}

	public override Byte[] SessionHash
	{
		 get { } //Length: 5
	}

	public override Byte[] SrpIdentity
	{
		 get { } //Length: 5
	}

	public override int VerifyDataLength
	{
		 get { } //Length: 4
	}

	public SecurityParameters() { }

	internal override void Clear() { }

	public override int get_CipherSuite() { }

	public override Byte[] get_ClientRandom() { }

	public byte get_CompressionAlgorithm() { }

	public override int get_Entity() { }

	public override Byte[] get_MasterSecret() { }

	public override int get_PrfAlgorithm() { }

	public override Byte[] get_PskIdentity() { }

	public override Byte[] get_ServerRandom() { }

	public override Byte[] get_SessionHash() { }

	public override Byte[] get_SrpIdentity() { }

	public override int get_VerifyDataLength() { }

}
