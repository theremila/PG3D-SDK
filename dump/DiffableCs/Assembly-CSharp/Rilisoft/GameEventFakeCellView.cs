namespace Rilisoft;

public abstract class GameEventFakeCellView : MonoBehaviour
{
	internal enum 丌三丞世丂丈不丌专 : int
	{
		Normal = 0,
		Selected = 1,
	}

	private Nullable<丌三丞世丂丈不丌专> 丈不专丝专丈丕丅三; //Field offset: 0x20

	public Nullable<丌三丞世丂丈不丌专> 丛丅丏万丁丌世丒世
	{
		 get { } //Length: 5
		 set { } //Length: 134
	}

	protected GameEventFakeCellView() { }

	public Nullable<丌三丞世丂丈不丌专> get_CurrentState() { }

	public void set_CurrentState(Nullable<丌三丞世丂丈不丌专> 丞丟丟上七丗不下丐) { }

	protected abstract void 业丕丗世与世专与丞() { }

}
