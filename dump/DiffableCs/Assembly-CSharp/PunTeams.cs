//Type is in global namespace

public class PunTeams : MonoBehaviour
{
	internal enum 业丁丕下丁世丑丑丂 : byte
	{
		none = 0,
		red = 1,
		blue = 2,
	}

	public static Dictionary<业丁丕下丁世丑丑丂, List`1<丐下丏丘三丙上三三>> PlayersPerTeam; //Field offset: 0x0
	public const string TeamPlayerProp; //Field offset: 0x0

	public PunTeams() { }

	public void OnDisable() { }

	public void OnJoinedRoom() { }

	public void OnLeftRoom() { }

	public void OnPhotonPlayerConnected(丐下丏丘三丙上三三 业下丈且上丑丏丏上) { }

	public void OnPhotonPlayerDisconnected(丐下丏丘三丙上三三 丄与丒下丏与且万丟) { }

	public void OnPhotonPlayerPropertiesChanged(Object[] 丂且七丒丝丗万与丁) { }

	public void Start() { }

	public void UpdateTeams() { }

}
