namespace Org.BouncyCastle.Crypto.Tls;

internal class DigestInputBuffer : MemoryStream
{
	private class DigStream : BaseOutputStream
	{
		private readonly IDigest d; //Field offset: 0x30

		internal DigStream(IDigest d) { }

		public virtual void Write(Byte[] buf, int off, int len) { }

		public virtual void WriteByte(byte b) { }

	}


	public DigestInputBuffer() { }

	internal void UpdateDigest(IDigest d) { }

}
