//Type is in global namespace

public class RPG_Animation : MonoBehaviour
{
	internal enum 丅丘上东丙丗丘丂万 : int
	{
		None = 0,
		Forward = 1,
		Backward = 2,
		StrafeLeft = 3,
		StrafeRight = 4,
		StrafeForwardLeft = 5,
		StrafeForwardRight = 6,
		StrafeBackLeft = 7,
		StrafeBackRight = 8,
	}

	internal enum 丗东丙丏丂且丟万业 : int
	{
		Idle = 0,
		Walk = 1,
		WalkBack = 2,
		StrafeLeft = 3,
		StrafeRight = 4,
		Jump = 5,
	}

	public static RPG_Animation instance; //Field offset: 0x0
	public 丅丘上东丙丗丘丂万 currentMoveDir; //Field offset: 0x20
	public 丗东丙丏丂且丟万业 currentState; //Field offset: 0x24

	public RPG_Animation() { }

	private void Awake() { }

	public void Jump() { }

	public void SetCurrentMoveDir(Vector3 与丞丘丙丈东一七万) { }

	public void SetCurrentState() { }

	public void StartAnimation() { }

	private void Update() { }

	private void Walk() { }

	private void 一东三七业丕丐丌丏() { }

	private void 丁三丐丐丕丏上三丆() { }

	private void 不下丒世专丒东世丟() { }

	private void 丒七东丏丈上与丞丗() { }

	private void 丒丆七丄丗万业丕丆() { }

	private void 世丂丌且下丁七上不() { }

	private void 世丆七丅七丈丅丌下() { }

	private void 业丑丝三丕丕丗七丈() { }

}
