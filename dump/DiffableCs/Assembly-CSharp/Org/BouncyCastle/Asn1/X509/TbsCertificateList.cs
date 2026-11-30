namespace Org.BouncyCastle.Asn1.X509;

public class TbsCertificateList : Asn1Encodable
{
	private class RevokedCertificatesEnumeration : IEnumerable
	{
		private class RevokedCertificatesEnumerator : IEnumerator
		{
			private readonly IEnumerator e; //Field offset: 0x10

			public override object Current
			{
				 get { } //Length: 141
			}

			internal RevokedCertificatesEnumerator(IEnumerator e) { }

			public override object get_Current() { }

			public override bool MoveNext() { }

			public override void Reset() { }

		}

		private readonly IEnumerable en; //Field offset: 0x10

		internal RevokedCertificatesEnumeration(IEnumerable en) { }

		public override IEnumerator GetEnumerator() { }

	}

	internal Asn1Sequence seq; //Field offset: 0x10
	internal DerInteger version; //Field offset: 0x18
	internal AlgorithmIdentifier signature; //Field offset: 0x20
	internal X509Name issuer; //Field offset: 0x28
	internal Time thisUpdate; //Field offset: 0x30
	internal Time nextUpdate; //Field offset: 0x38
	internal Asn1Sequence revokedCertificates; //Field offset: 0x40
	internal X509Extensions crlExtensions; //Field offset: 0x48

	public X509Extensions Extensions
	{
		 get { } //Length: 5
	}

	public X509Name Issuer
	{
		 get { } //Length: 5
	}

	public Time NextUpdate
	{
		 get { } //Length: 5
	}

	public AlgorithmIdentifier Signature
	{
		 get { } //Length: 5
	}

	public Time ThisUpdate
	{
		 get { } //Length: 5
	}

	public int Version
	{
		 get { } //Length: 113
	}

	public DerInteger VersionNumber
	{
		 get { } //Length: 5
	}

	internal TbsCertificateList(Asn1Sequence seq) { }

	public X509Extensions get_Extensions() { }

	public X509Name get_Issuer() { }

	public Time get_NextUpdate() { }

	public AlgorithmIdentifier get_Signature() { }

	public Time get_ThisUpdate() { }

	public int get_Version() { }

	public DerInteger get_VersionNumber() { }

	public static TbsCertificateList GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static TbsCertificateList GetInstance(object obj) { }

	public IEnumerable GetRevokedCertificateEnumeration() { }

	public CrlEntry[] GetRevokedCertificates() { }

	public virtual Asn1Object ToAsn1Object() { }

}
