namespace UnityEngine.Rendering;

public static class SweepLineRectUtils
{
	private struct ActiveComparer : IComparer<Vector2>
	{

		public override int Compare(Vector2 a, Vector2 b) { }

	}

	private struct EventComparer : IComparer<Vector4>
	{

		public override int Compare(Vector4 a, Vector4 b) { }

	}


	public static float CalculateRectUnionArea(List<Rect> rects) { }

	private static float CalculateRectUnionArea(Vector4[] eventsBuffer, Vector2[] activeBuffer, int eventCount) { }

	private static void InsertEvents(in Rect rect, Vector4[] eventsBuffer, ref int eventCount) { }

	private static float MergeLengthY(Vector2[] activeBuffer, int count) { }

}
