namespace ExitGames.Client.Photon;

internal class CmdLogReceivedReliable : CmdLogItem
{
	public int TimeSinceLastSend; //Field offset: 0x28
	public int TimeSinceLastSendAck; //Field offset: 0x2C

	public CmdLogReceivedReliable(NCommand command, int timeInt, int rtt, int variance, int timeSinceLastSend, int timeSinceLastSendAck) { }

	public virtual string ToString() { }

}
