//Type is in global namespace

public class PunTeams : MonoBehaviour
{
	internal enum 丕丑丁万丝丁丛丒丐 : byte
	{
		none = 0,
		red = 1,
		blue = 2,
	}

	public static Dictionary<丕丑丁万丝丁丛丒丐, List`1<丆与丘万丌丒丒丌丁>> PlayersPerTeam; //Field offset: 0x0
	public const string TeamPlayerProp; //Field offset: 0x0

	public PunTeams() { }

	public void OnDisable() { }

	public void OnJoinedRoom() { }

	public void OnLeftRoom() { }

	public void OnPhotonPlayerConnected(丆与丘万丌丒丒丌丁 且三丄东丗丝丟丆丌) { }

	public void OnPhotonPlayerDisconnected(丆与丘万丌丒丒丌丁 下丅且丙丆丟丆丛七) { }

	public void OnPhotonPlayerPropertiesChanged(Object[] 且丗与不下丐专丕丝) { }

	public void Start() { }

	public void UpdateTeams() { }

}
