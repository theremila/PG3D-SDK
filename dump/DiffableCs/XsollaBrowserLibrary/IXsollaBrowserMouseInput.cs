//Type is in global namespace

public interface IXsollaBrowserMouseInput
{

	public void Click(Vector2 coordinates, Action<Vector2> callback = null) { }

	public void MoveTo(Vector2 coordinates, Action<Vector2> callback = null) { }

}
