namespace ExitGames.Client.Photon;

internal class EnetChannel
{
	internal byte ChannelNumber; //Field offset: 0x10
	internal Dictionary<Int32, NCommand> incomingReliableCommandsList; //Field offset: 0x18
	internal Dictionary<Int32, NCommand> incomingUnreliableCommandsList; //Field offset: 0x20
	internal Queue<NCommand> outgoingReliableCommandsList; //Field offset: 0x28
	internal Queue<NCommand> outgoingUnreliableCommandsList; //Field offset: 0x30
	internal int incomingReliableSequenceNumber; //Field offset: 0x38
	internal int incomingUnreliableSequenceNumber; //Field offset: 0x3C
	internal int outgoingReliableSequenceNumber; //Field offset: 0x40
	internal int outgoingUnreliableSequenceNumber; //Field offset: 0x44

	public EnetChannel(byte channelNumber, int commandBufferSize) { }

	public void clearAll() { }

	public bool ContainsReliableSequenceNumber(int reliableSequenceNumber) { }

	public bool ContainsUnreliableSequenceNumber(int unreliableSequenceNumber) { }

	public NCommand FetchReliableSequenceNumber(int reliableSequenceNumber) { }

}
