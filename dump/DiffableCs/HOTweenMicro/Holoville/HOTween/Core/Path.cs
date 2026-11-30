namespace Holoville.HOTween.Core;

internal class Path
{
	public float pathLength; //Field offset: 0x10
	public Single[] waypointsLength; //Field offset: 0x18
	public Single[] timesTable; //Field offset: 0x20
	private Single[] lengthsTable; //Field offset: 0x28
	internal Vector3[] path; //Field offset: 0x30
	internal bool changed; //Field offset: 0x38
	private Vector3[] drawPs; //Field offset: 0x40
	private PathType pathType; //Field offset: 0x48

	public Path(PathType p_type, Vector3[] p_path) { }

	private float GetConstPathPercFromTimePerc(float t) { }

	internal Vector3 GetConstPoint(float t) { }

	internal Vector3 GetConstPoint(float t, out float out_pathPerc, out int out_waypointIndex) { }

	public Vector3 GetPoint(float t) { }

	internal Vector3 GetPoint(float t, out int out_waypointIndex) { }

	public void GizmoDraw(float t, bool p_drawTrig) { }

	internal void StoreTimeToLenTables(int p_subdivisions) { }

}
