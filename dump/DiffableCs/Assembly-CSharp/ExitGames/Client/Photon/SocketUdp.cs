namespace ExitGames.Client.Photon;

internal class SocketUdp : IPhotonSocket, IDisposable
{
	private Socket sock; //Field offset: 0x40
	private readonly object syncer; //Field offset: 0x48

	public SocketUdp(PeerBase npeer) { }

	public virtual bool Connect() { }

	public virtual bool Disconnect() { }

	public override void Dispose() { }

	internal void DnsAndConnect() { }

	public virtual PhotonSocketError Receive(out Byte[] data) { }

	public void ReceiveLoop() { }

	public virtual PhotonSocketError Send(Byte[] data, int length) { }

}
