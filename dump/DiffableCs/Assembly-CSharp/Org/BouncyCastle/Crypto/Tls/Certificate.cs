namespace Org.BouncyCastle.Crypto.Tls;

public class Certificate
{
	public static readonly Certificate EmptyChain; //Field offset: 0x0
	protected readonly X509CertificateStructure[] mCertificateList; //Field offset: 0x10

	public override bool IsEmpty
	{
		 get { } //Length: 30
	}

	public override int Length
	{
		 get { } //Length: 26
	}

	private static Certificate() { }

	public Certificate(X509CertificateStructure[] certificateList) { }

	protected override X509CertificateStructure[] CloneCertificateList() { }

	public override void Encode(Stream output) { }

	public override bool get_IsEmpty() { }

	public override int get_Length() { }

	public override X509CertificateStructure GetCertificateAt(int index) { }

	public override X509CertificateStructure[] GetCertificateList() { }

	public static Certificate Parse(Stream input) { }

}
