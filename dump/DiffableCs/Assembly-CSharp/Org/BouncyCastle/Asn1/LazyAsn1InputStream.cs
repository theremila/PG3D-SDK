namespace Org.BouncyCastle.Asn1;

public class LazyAsn1InputStream : Asn1InputStream
{

	public LazyAsn1InputStream(Byte[] input) { }

	public LazyAsn1InputStream(Stream inputStream) { }

	internal virtual DerSequence CreateDerSequence(DefiniteLengthInputStream dIn) { }

	internal virtual DerSet CreateDerSet(DefiniteLengthInputStream dIn) { }

}
