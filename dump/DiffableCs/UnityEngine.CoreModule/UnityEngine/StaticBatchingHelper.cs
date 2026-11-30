namespace UnityEngine;

[NativeHeader("Runtime/Graphics/Mesh/StaticBatching.h")]
internal struct StaticBatchingHelper
{

	[FreeFunction("StaticBatching::CombineMeshesForStaticBatching")]
	internal static void CombineMeshes(GameObject[] gos, GameObject staticBatchRoot) { }

	private static void CombineMeshes_Injected(GameObject[] gos, IntPtr staticBatchRoot) { }

}
