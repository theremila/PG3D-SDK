namespace Org.BouncyCastle.Asn1;

internal abstract class LimitedInputStream : BaseInputStream
{
	protected readonly Stream _in; //Field offset: 0x30
	private int _limit; //Field offset: 0x38

	internal LimitedInputStream(Stream inStream, int limit) { }

	internal override int GetRemaining() { }

	protected override void SetParentEofDetect(bool on) { }

}
