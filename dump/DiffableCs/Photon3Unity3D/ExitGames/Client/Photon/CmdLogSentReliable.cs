namespace ExitGames.Client.Photon;

internal class CmdLogSentReliable : CmdLogItem
{
	public int Resend; //Field offset: 0x28
	public int RoundtripTimeout; //Field offset: 0x2C
	public int Timeout; //Field offset: 0x30
	public bool TriggeredTimeout; //Field offset: 0x34

	public CmdLogSentReliable(NCommand command, int timeInt, int rtt, int variance, bool triggeredTimeout = false) { }

	public virtual string ToString() { }

}
