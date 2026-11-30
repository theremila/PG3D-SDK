namespace Org.BouncyCastle.Crypto.Tls;

public class NewSessionTicket
{
	protected readonly long mTicketLifetimeHint; //Field offset: 0x10
	protected readonly Byte[] mTicket; //Field offset: 0x18

	public override Byte[] Ticket
	{
		 get { } //Length: 5
	}

	public override long TicketLifetimeHint
	{
		 get { } //Length: 5
	}

	public NewSessionTicket(long ticketLifetimeHint, Byte[] ticket) { }

	public override void Encode(Stream output) { }

	public override Byte[] get_Ticket() { }

	public override long get_TicketLifetimeHint() { }

	public static NewSessionTicket Parse(Stream input) { }

}
