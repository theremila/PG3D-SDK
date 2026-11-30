//Type is in global namespace

public class OnJoinedInstantiate : MonoBehaviour
{
	public Transform SpawnPosition; //Field offset: 0x20
	public float PositionOffset; //Field offset: 0x28
	public GameObject[] PrefabsToInstantiate; //Field offset: 0x30

	public OnJoinedInstantiate() { }

	public void OnJoinedRoom() { }

}
