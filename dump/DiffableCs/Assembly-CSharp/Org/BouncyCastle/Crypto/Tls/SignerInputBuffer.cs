namespace Org.BouncyCastle.Crypto.Tls;

internal class SignerInputBuffer : MemoryStream
{
	private class SigStream : BaseOutputStream
	{
		private readonly ISigner s; //Field offset: 0x30

		internal SigStream(ISigner s) { }

		public virtual void Write(Byte[] buf, int off, int len) { }

		public virtual void WriteByte(byte b) { }

	}


	public SignerInputBuffer() { }

	internal void UpdateSigner(ISigner s) { }

}
