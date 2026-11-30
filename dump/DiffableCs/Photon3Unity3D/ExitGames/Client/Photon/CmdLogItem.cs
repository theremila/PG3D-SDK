namespace ExitGames.Client.Photon;

internal class CmdLogItem
{
	public int TimeInt; //Field offset: 0x10
	public int Channel; //Field offset: 0x14
	public int SequenceNumber; //Field offset: 0x18
	public int Rtt; //Field offset: 0x1C
	public int Variance; //Field offset: 0x20

	public CmdLogItem() { }

	public CmdLogItem(NCommand command, int timeInt, int rtt, int variance) { }

	public virtual string ToString() { }

}
