//Type is in global namespace

public class RPG_Animation : MonoBehaviour
{
	internal enum 丁世东丌丑丌丒丅丕 : int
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

	internal enum 且丌丄丌丆上丛丘丑 : int
	{
		Idle = 0,
		Walk = 1,
		WalkBack = 2,
		StrafeLeft = 3,
		StrafeRight = 4,
		Jump = 5,
	}

	public static RPG_Animation instance; //Field offset: 0x0
	public 丁世东丌丑丌丒丅丕 currentMoveDir; //Field offset: 0x20
	public 且丌丄丌丆上丛丘丑 currentState; //Field offset: 0x24

	public RPG_Animation() { }

	private void Awake() { }

	public void Jump() { }

	public void SetCurrentMoveDir(Vector3 与丟丏丌丏丙一专丕) { }

	public void SetCurrentState() { }

	public void StartAnimation() { }

	private void Update() { }

	private void Walk() { }

	private void 丂万丕丗丏上东一丄() { }

	private void 丂万东丐下丑业丘一() { }

	private void 七丝专丆一下丄且且() { }

	private void 丄丂丞丑且与丑丌业() { }

	private void 丆丟丐丄丅专丄丑丂() { }

	private void 丈东东东与丟三丅丙() { }

	private void 且东丐业丝与三丅世() { }

	private void 丛丄上业与丙与丙丑() { }

}
