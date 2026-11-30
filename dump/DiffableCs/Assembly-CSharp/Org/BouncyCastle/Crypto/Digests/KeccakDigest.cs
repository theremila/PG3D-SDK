namespace Org.BouncyCastle.Crypto.Digests;

public class KeccakDigest : IDigest, IMemoable
{
	private static readonly UInt64[] KeccakRoundConstants; //Field offset: 0x0
	private static readonly Int32[] KeccakRhoOffsets; //Field offset: 0x8
	protected Byte[] state; //Field offset: 0x10
	protected Byte[] dataQueue; //Field offset: 0x18
	protected int rate; //Field offset: 0x20
	protected int bitsInQueue; //Field offset: 0x24
	protected int fixedOutputLength; //Field offset: 0x28
	protected bool squeezing; //Field offset: 0x2C
	protected int bitsAvailableForSqueezing; //Field offset: 0x30
	protected Byte[] chunk; //Field offset: 0x38
	protected Byte[] oneByte; //Field offset: 0x40
	private UInt64[] C; //Field offset: 0x48
	private UInt64[] tempA; //Field offset: 0x50
	private UInt64[] chiC; //Field offset: 0x58

	public override string AlgorithmName
	{
		 get { } //Length: 71
	}

	private static KeccakDigest() { }

	public KeccakDigest(KeccakDigest source) { }

	public KeccakDigest(int bitLength) { }

	public KeccakDigest() { }

	protected override void Absorb(Byte[] data, int off, long databitlen) { }

	private void AbsorbQueue() { }

	public override void BlockUpdate(Byte[] input, int inOff, int len) { }

	private void Chi(UInt64[] A) { }

	private void ClearDataQueueSection(int off, int len) { }

	public override IMemoable Copy() { }

	private void CopyIn(KeccakDigest source) { }

	public override int DoFinal(Byte[] output, int outOff) { }

	protected override int DoFinal(Byte[] output, int outOff, byte partialByte, int partialBits) { }

	private static void FromBytesToWords(UInt64[] stateAsWords, Byte[] state) { }

	private static void FromWordsToBytes(Byte[] state, UInt64[] stateAsWords) { }

	public override string get_AlgorithmName() { }

	public override int GetByteLength() { }

	public override int GetDigestSize() { }

	private void Init(int bitLength) { }

	private void InitSponge(int rate, int capacity) { }

	private static void Iota(UInt64[] A, int indexRound) { }

	private void KeccakAbsorb(Byte[] byteState, Byte[] data, int dataInBytes) { }

	private void KeccakExtract(Byte[] byteState, Byte[] data, int laneCount) { }

	private void KeccakExtract1024bits(Byte[] byteState, Byte[] data) { }

	private static Int32[] KeccakInitializeRhoOffsets() { }

	private static UInt64[] KeccakInitializeRoundConstants() { }

	private void KeccakPermutation(Byte[] state) { }

	private void KeccakPermutationAfterXor(Byte[] state, Byte[] data, int dataLengthInBytes) { }

	private void KeccakPermutationOnWords(UInt64[] state) { }

	private void PadAndSwitchToSqueezingPhase() { }

	private void Pi(UInt64[] A) { }

	public override void Reset(IMemoable other) { }

	public override void Reset() { }

	private void Rho(UInt64[] A) { }

	protected override void Squeeze(Byte[] output, int offset, long outputLength) { }

	private void Theta(UInt64[] A) { }

	public override void Update(byte input) { }

}
