namespace ExitGames.Client.Photon;

public enum StatusCode : int
{
	Connect = 1024,
	Disconnect = 1025,
	Exception = 1026,
	ExceptionOnConnect = 1023,
	SecurityExceptionOnConnect = 1022,
	QueueOutgoingReliableWarning = 1027,
	QueueOutgoingUnreliableWarning = 1029,
	SendError = 1030,
	QueueOutgoingAcksWarning = 1031,
	QueueIncomingReliableWarning = 1033,
	QueueIncomingUnreliableWarning = 1035,
	QueueSentWarning = 1037,
	ExceptionOnReceive = 1039,
	TimeoutDisconnect = 1040,
	DisconnectByServer = 1041,
	DisconnectByServerUserLimit = 1042,
	DisconnectByServerLogic = 1043,
	EncryptionEstablished = 1048,
	EncryptionFailedToEstablish = 1049,
}
