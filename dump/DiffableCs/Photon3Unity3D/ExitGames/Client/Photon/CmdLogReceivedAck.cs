namespace ExitGames.Client.Photon;

internal class CmdLogReceivedAck : CmdLogItem
{
	public int ReceivedSentTime; //Field offset: 0x28

	public CmdLogReceivedAck(NCommand command, int timeInt, int rtt, int variance) { }

	public virtual string ToString() { }

}
