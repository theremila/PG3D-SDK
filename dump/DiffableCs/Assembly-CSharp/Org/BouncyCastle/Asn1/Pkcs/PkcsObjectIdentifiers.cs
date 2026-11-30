namespace Org.BouncyCastle.Asn1.Pkcs;

public abstract class PkcsObjectIdentifiers
{
	public const string Pkcs1; //Field offset: 0x0
	public const string IdAA; //Field offset: 0x0
	public const string IdSpq; //Field offset: 0x0
	public const string Pkcs12; //Field offset: 0x0
	public const string BagTypes; //Field offset: 0x0
	public const string Pkcs12PbeIds; //Field offset: 0x0
	public const string CrlTypes; //Field offset: 0x0
	public const string CertTypes; //Field offset: 0x0
	public const string Pkcs9; //Field offset: 0x0
	public const string Pkcs7; //Field offset: 0x0
	public const string IdCti; //Field offset: 0x0
	public const string DigestAlgorithm; //Field offset: 0x0
	public const string EncryptionAlgorithm; //Field offset: 0x0
	public const string Pkcs5; //Field offset: 0x0
	public const string Pkcs3; //Field offset: 0x0
	public const string IdCT; //Field offset: 0x0
	public static readonly DerObjectIdentifier RsaEncryption; //Field offset: 0x0
	public static readonly DerObjectIdentifier MD2WithRsaEncryption; //Field offset: 0x8
	public static readonly DerObjectIdentifier MD4WithRsaEncryption; //Field offset: 0x10
	public static readonly DerObjectIdentifier MD5WithRsaEncryption; //Field offset: 0x18
	public static readonly DerObjectIdentifier Sha1WithRsaEncryption; //Field offset: 0x20
	public static readonly DerObjectIdentifier SrsaOaepEncryptionSet; //Field offset: 0x28
	public static readonly DerObjectIdentifier IdRsaesOaep; //Field offset: 0x30
	public static readonly DerObjectIdentifier IdMgf1; //Field offset: 0x38
	public static readonly DerObjectIdentifier IdPSpecified; //Field offset: 0x40
	public static readonly DerObjectIdentifier IdRsassaPss; //Field offset: 0x48
	public static readonly DerObjectIdentifier Sha256WithRsaEncryption; //Field offset: 0x50
	public static readonly DerObjectIdentifier Sha384WithRsaEncryption; //Field offset: 0x58
	public static readonly DerObjectIdentifier Sha512WithRsaEncryption; //Field offset: 0x60
	public static readonly DerObjectIdentifier Sha224WithRsaEncryption; //Field offset: 0x68
	public static readonly DerObjectIdentifier DhKeyAgreement; //Field offset: 0x70
	public static readonly DerObjectIdentifier PbeWithMD2AndDesCbc; //Field offset: 0x78
	public static readonly DerObjectIdentifier PbeWithMD2AndRC2Cbc; //Field offset: 0x80
	public static readonly DerObjectIdentifier PbeWithMD5AndDesCbc; //Field offset: 0x88
	public static readonly DerObjectIdentifier PbeWithMD5AndRC2Cbc; //Field offset: 0x90
	public static readonly DerObjectIdentifier PbeWithSha1AndDesCbc; //Field offset: 0x98
	public static readonly DerObjectIdentifier PbeWithSha1AndRC2Cbc; //Field offset: 0xA0
	public static readonly DerObjectIdentifier IdPbeS2; //Field offset: 0xA8
	public static readonly DerObjectIdentifier IdPbkdf2; //Field offset: 0xB0
	public static readonly DerObjectIdentifier DesEde3Cbc; //Field offset: 0xB8
	public static readonly DerObjectIdentifier RC2Cbc; //Field offset: 0xC0
	public static readonly DerObjectIdentifier MD2; //Field offset: 0xC8
	public static readonly DerObjectIdentifier MD4; //Field offset: 0xD0
	public static readonly DerObjectIdentifier MD5; //Field offset: 0xD8
	public static readonly DerObjectIdentifier IdHmacWithSha1; //Field offset: 0xE0
	public static readonly DerObjectIdentifier IdHmacWithSha224; //Field offset: 0xE8
	public static readonly DerObjectIdentifier IdHmacWithSha256; //Field offset: 0xF0
	public static readonly DerObjectIdentifier IdHmacWithSha384; //Field offset: 0xF8
	public static readonly DerObjectIdentifier IdHmacWithSha512; //Field offset: 0x100
	public static readonly DerObjectIdentifier Data; //Field offset: 0x108
	public static readonly DerObjectIdentifier SignedData; //Field offset: 0x110
	public static readonly DerObjectIdentifier EnvelopedData; //Field offset: 0x118
	public static readonly DerObjectIdentifier SignedAndEnvelopedData; //Field offset: 0x120
	public static readonly DerObjectIdentifier DigestedData; //Field offset: 0x128
	public static readonly DerObjectIdentifier EncryptedData; //Field offset: 0x130
	public static readonly DerObjectIdentifier Pkcs9AtEmailAddress; //Field offset: 0x138
	public static readonly DerObjectIdentifier Pkcs9AtUnstructuredName; //Field offset: 0x140
	public static readonly DerObjectIdentifier Pkcs9AtContentType; //Field offset: 0x148
	public static readonly DerObjectIdentifier Pkcs9AtMessageDigest; //Field offset: 0x150
	public static readonly DerObjectIdentifier Pkcs9AtSigningTime; //Field offset: 0x158
	public static readonly DerObjectIdentifier Pkcs9AtCounterSignature; //Field offset: 0x160
	public static readonly DerObjectIdentifier Pkcs9AtChallengePassword; //Field offset: 0x168
	public static readonly DerObjectIdentifier Pkcs9AtUnstructuredAddress; //Field offset: 0x170
	public static readonly DerObjectIdentifier Pkcs9AtExtendedCertificateAttributes; //Field offset: 0x178
	public static readonly DerObjectIdentifier Pkcs9AtSigningDescription; //Field offset: 0x180
	public static readonly DerObjectIdentifier Pkcs9AtExtensionRequest; //Field offset: 0x188
	public static readonly DerObjectIdentifier Pkcs9AtSmimeCapabilities; //Field offset: 0x190
	public static readonly DerObjectIdentifier IdSmime; //Field offset: 0x198
	public static readonly DerObjectIdentifier Pkcs9AtFriendlyName; //Field offset: 0x1A0
	public static readonly DerObjectIdentifier Pkcs9AtLocalKeyID; //Field offset: 0x1A8
	[Obsolete("Use X509Certificate instead")]
	public static readonly DerObjectIdentifier X509CertType; //Field offset: 0x1B0
	public static readonly DerObjectIdentifier X509Certificate; //Field offset: 0x1B8
	public static readonly DerObjectIdentifier SdsiCertificate; //Field offset: 0x1C0
	public static readonly DerObjectIdentifier X509Crl; //Field offset: 0x1C8
	public static readonly DerObjectIdentifier IdAlg; //Field offset: 0x1D0
	public static readonly DerObjectIdentifier IdAlgEsdh; //Field offset: 0x1D8
	public static readonly DerObjectIdentifier IdAlgCms3DesWrap; //Field offset: 0x1E0
	public static readonly DerObjectIdentifier IdAlgCmsRC2Wrap; //Field offset: 0x1E8
	public static readonly DerObjectIdentifier IdAlgPwriKek; //Field offset: 0x1F0
	public static readonly DerObjectIdentifier IdAlgSsdh; //Field offset: 0x1F8
	public static readonly DerObjectIdentifier IdRsaKem; //Field offset: 0x200
	public static readonly DerObjectIdentifier PreferSignedData; //Field offset: 0x208
	public static readonly DerObjectIdentifier CannotDecryptAny; //Field offset: 0x210
	public static readonly DerObjectIdentifier SmimeCapabilitiesVersions; //Field offset: 0x218
	public static readonly DerObjectIdentifier IdAAReceiptRequest; //Field offset: 0x220
	public static readonly DerObjectIdentifier IdCTAuthData; //Field offset: 0x228
	public static readonly DerObjectIdentifier IdCTTstInfo; //Field offset: 0x230
	public static readonly DerObjectIdentifier IdCTCompressedData; //Field offset: 0x238
	public static readonly DerObjectIdentifier IdCTAuthEnvelopedData; //Field offset: 0x240
	public static readonly DerObjectIdentifier IdCTTimestampedData; //Field offset: 0x248
	public static readonly DerObjectIdentifier IdCtiEtsProofOfOrigin; //Field offset: 0x250
	public static readonly DerObjectIdentifier IdCtiEtsProofOfReceipt; //Field offset: 0x258
	public static readonly DerObjectIdentifier IdCtiEtsProofOfDelivery; //Field offset: 0x260
	public static readonly DerObjectIdentifier IdCtiEtsProofOfSender; //Field offset: 0x268
	public static readonly DerObjectIdentifier IdCtiEtsProofOfApproval; //Field offset: 0x270
	public static readonly DerObjectIdentifier IdCtiEtsProofOfCreation; //Field offset: 0x278
	public static readonly DerObjectIdentifier IdAAContentHint; //Field offset: 0x280
	public static readonly DerObjectIdentifier IdAAMsgSigDigest; //Field offset: 0x288
	public static readonly DerObjectIdentifier IdAAContentReference; //Field offset: 0x290
	public static readonly DerObjectIdentifier IdAAEncrypKeyPref; //Field offset: 0x298
	public static readonly DerObjectIdentifier IdAASigningCertificate; //Field offset: 0x2A0
	public static readonly DerObjectIdentifier IdAASigningCertificateV2; //Field offset: 0x2A8
	public static readonly DerObjectIdentifier IdAAContentIdentifier; //Field offset: 0x2B0
	public static readonly DerObjectIdentifier IdAASignatureTimeStampToken; //Field offset: 0x2B8
	public static readonly DerObjectIdentifier IdAAEtsSigPolicyID; //Field offset: 0x2C0
	public static readonly DerObjectIdentifier IdAAEtsCommitmentType; //Field offset: 0x2C8
	public static readonly DerObjectIdentifier IdAAEtsSignerLocation; //Field offset: 0x2D0
	public static readonly DerObjectIdentifier IdAAEtsSignerAttr; //Field offset: 0x2D8
	public static readonly DerObjectIdentifier IdAAEtsOtherSigCert; //Field offset: 0x2E0
	public static readonly DerObjectIdentifier IdAAEtsContentTimestamp; //Field offset: 0x2E8
	public static readonly DerObjectIdentifier IdAAEtsCertificateRefs; //Field offset: 0x2F0
	public static readonly DerObjectIdentifier IdAAEtsRevocationRefs; //Field offset: 0x2F8
	public static readonly DerObjectIdentifier IdAAEtsCertValues; //Field offset: 0x300
	public static readonly DerObjectIdentifier IdAAEtsRevocationValues; //Field offset: 0x308
	public static readonly DerObjectIdentifier IdAAEtsEscTimeStamp; //Field offset: 0x310
	public static readonly DerObjectIdentifier IdAAEtsCertCrlTimestamp; //Field offset: 0x318
	public static readonly DerObjectIdentifier IdAAEtsArchiveTimestamp; //Field offset: 0x320
	[Obsolete("Use 'IdAAEtsSigPolicyID' instead")]
	public static readonly DerObjectIdentifier IdAASigPolicyID; //Field offset: 0x328
	[Obsolete("Use 'IdAAEtsCommitmentType' instead")]
	public static readonly DerObjectIdentifier IdAACommitmentType; //Field offset: 0x330
	[Obsolete("Use 'IdAAEtsSignerLocation' instead")]
	public static readonly DerObjectIdentifier IdAASignerLocation; //Field offset: 0x338
	[Obsolete("Use 'IdAAEtsOtherSigCert' instead")]
	public static readonly DerObjectIdentifier IdAAOtherSigCert; //Field offset: 0x340
	public static readonly DerObjectIdentifier IdSpqEtsUri; //Field offset: 0x348
	public static readonly DerObjectIdentifier IdSpqEtsUNotice; //Field offset: 0x350
	public static readonly DerObjectIdentifier KeyBag; //Field offset: 0x358
	public static readonly DerObjectIdentifier Pkcs8ShroudedKeyBag; //Field offset: 0x360
	public static readonly DerObjectIdentifier CertBag; //Field offset: 0x368
	public static readonly DerObjectIdentifier CrlBag; //Field offset: 0x370
	public static readonly DerObjectIdentifier SecretBag; //Field offset: 0x378
	public static readonly DerObjectIdentifier SafeContentsBag; //Field offset: 0x380
	public static readonly DerObjectIdentifier PbeWithShaAnd128BitRC4; //Field offset: 0x388
	public static readonly DerObjectIdentifier PbeWithShaAnd40BitRC4; //Field offset: 0x390
	public static readonly DerObjectIdentifier PbeWithShaAnd3KeyTripleDesCbc; //Field offset: 0x398
	public static readonly DerObjectIdentifier PbeWithShaAnd2KeyTripleDesCbc; //Field offset: 0x3A0
	public static readonly DerObjectIdentifier PbeWithShaAnd128BitRC2Cbc; //Field offset: 0x3A8
	public static readonly DerObjectIdentifier PbewithShaAnd40BitRC2Cbc; //Field offset: 0x3B0

	private static PkcsObjectIdentifiers() { }

	protected PkcsObjectIdentifiers() { }

}
