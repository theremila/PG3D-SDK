namespace ExitGames.Client.Photon;

internal class NCommand : IComparable<NCommand>
{
	internal const int HEADER_UDP_PACK_LENGTH; //Field offset: 0x0
	internal const int CmdSizeUnreliableHeader; //Field offset: 0x0
	internal const int CmdSizeReliableHeader; //Field offset: 0x0
	internal const int CmdSizePing; //Field offset: 0x0
	internal const int CmdSizeDisconnect; //Field offset: 0x0
	internal const int CmdSizeVerifyConnect; //Field offset: 0x0
	internal const int CmdSizeConnect; //Field offset: 0x0
	internal const int CmdSizeMinimum; //Field offset: 0x0
	internal const byte CT_EG_SERVERTIME; //Field offset: 0x0
	internal const byte CT_SENDFRAGMENT; //Field offset: 0x0
	internal const byte CT_SENDUNRELIABLE; //Field offset: 0x0
	internal const byte CT_SENDRELIABLE; //Field offset: 0x0
	internal const byte CT_PING; //Field offset: 0x0
	internal const byte CT_DISCONNECT; //Field offset: 0x0
	internal const byte CT_VERIFYCONNECT; //Field offset: 0x0
	internal const byte CT_CONNECT; //Field offset: 0x0
	internal const byte CT_ACK; //Field offset: 0x0
	internal const byte CT_NONE; //Field offset: 0x0
	internal const int CmdSizeAck; //Field offset: 0x0
	internal const byte FV_UNRELIBALE_UNSEQUENCED; //Field offset: 0x0
	internal const byte FV_RELIABLE; //Field offset: 0x0
	internal const byte FV_UNRELIABLE; //Field offset: 0x0
	internal const int FLAG_UNSEQUENCED; //Field offset: 0x0
	internal const int FLAG_RELIABLE; //Field offset: 0x0
	internal const int CmdSizeMaxHeader; //Field offset: 0x0
	internal const int CmdSizeFragmentHeader; //Field offset: 0x0
	internal byte commandFlags; //Field offset: 0x10
	internal byte commandType; //Field offset: 0x11
	internal byte commandChannelID; //Field offset: 0x12
	internal int reliableSequenceNumber; //Field offset: 0x14
	internal int unreliableSequenceNumber; //Field offset: 0x18
	internal int unsequencedGroupNumber; //Field offset: 0x1C
	internal byte reservedByte; //Field offset: 0x20
	internal int startSequenceNumber; //Field offset: 0x24
	internal int fragmentCount; //Field offset: 0x28
	internal int fragmentNumber; //Field offset: 0x2C
	internal int totalLength; //Field offset: 0x30
	internal int fragmentOffset; //Field offset: 0x34
	internal int fragmentsRemaining; //Field offset: 0x38
	internal int commandSentTime; //Field offset: 0x3C
	internal byte commandSentCount; //Field offset: 0x40
	internal int roundTripTimeout; //Field offset: 0x44
	internal int timeoutTime; //Field offset: 0x48
	internal int ackReceivedReliableSequenceNumber; //Field offset: 0x4C
	internal int ackReceivedSentTime; //Field offset: 0x50
	internal int Size; //Field offset: 0x54
	private Byte[] commandHeader; //Field offset: 0x58
	internal int SizeOfHeader; //Field offset: 0x60
	internal Byte[] Payload; //Field offset: 0x68

	protected private int SizeOfPayload
	{
		private get { } //Length: 18
	}

	internal NCommand(EnetPeer peer, byte commandType, Byte[] payload, byte channel) { }

	internal NCommand(EnetPeer peer, Byte[] inBuff, ref int readingOffset) { }

	public override int CompareTo(NCommand other) { }

	internal static void CreateAck(Byte[] buffer, int offset, NCommand commandToAck, int sentTime) { }

	protected private int get_SizeOfPayload() { }

	internal Byte[] Serialize() { }

	internal void SerializeHeader(Byte[] buffer, ref int bufferIndex) { }

	public virtual string ToString() { }

}
