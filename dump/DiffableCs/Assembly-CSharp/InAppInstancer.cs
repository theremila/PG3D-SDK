//Type is in global namespace

internal sealed class InAppInstancer : MonoBehaviour
{
	public GameObject inAppGameObjectPrefab; //Field offset: 0x20
	private bool _amazonGamecircleManagerInitialized; //Field offset: 0x28
	private bool _amazonIapManagerInitialized; //Field offset: 0x29
	private string _leaderboardId; //Field offset: 0x30

	public InAppInstancer() { }

}
