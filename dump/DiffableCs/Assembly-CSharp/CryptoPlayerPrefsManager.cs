//Type is in global namespace

public class CryptoPlayerPrefsManager : MonoBehaviour
{
	public int salt; //Field offset: 0x20
	public bool useRijndael; //Field offset: 0x24
	public bool useXor; //Field offset: 0x25

	public CryptoPlayerPrefsManager() { }

	private void Awake() { }

}
