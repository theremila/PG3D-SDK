namespace Org.BouncyCastle.Asn1.CryptoPro;

public class Gost3410PublicKeyAlgParameters : Asn1Encodable
{
	private DerObjectIdentifier publicKeyParamSet; //Field offset: 0x10
	private DerObjectIdentifier digestParamSet; //Field offset: 0x18
	private DerObjectIdentifier encryptionParamSet; //Field offset: 0x20

	public DerObjectIdentifier DigestParamSet
	{
		 get { } //Length: 5
	}

	public DerObjectIdentifier EncryptionParamSet
	{
		 get { } //Length: 5
	}

	public DerObjectIdentifier PublicKeyParamSet
	{
		 get { } //Length: 5
	}

	public Gost3410PublicKeyAlgParameters(DerObjectIdentifier publicKeyParamSet, DerObjectIdentifier digestParamSet) { }

	public Gost3410PublicKeyAlgParameters(DerObjectIdentifier publicKeyParamSet, DerObjectIdentifier digestParamSet, DerObjectIdentifier encryptionParamSet) { }

	public Gost3410PublicKeyAlgParameters(Asn1Sequence seq) { }

	public DerObjectIdentifier get_DigestParamSet() { }

	public DerObjectIdentifier get_EncryptionParamSet() { }

	public DerObjectIdentifier get_PublicKeyParamSet() { }

	public static Gost3410PublicKeyAlgParameters GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static Gost3410PublicKeyAlgParameters GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

}
