namespace CubicId.Sdk.UI;

public sealed class UserView : MonoBehaviour
{
	public TMP_Text userName; //Field offset: 0x20
	public TMP_Text userLevel; //Field offset: 0x28
	public TMP_Text email; //Field offset: 0x30
	public TMP_Text cubicId; //Field offset: 0x38
	public Image avatar; //Field offset: 0x40

	public UserView() { }

	public void SetView(UserData userData) { }

}
