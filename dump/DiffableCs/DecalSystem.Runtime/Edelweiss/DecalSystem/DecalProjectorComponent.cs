namespace Edelweiss.DecalSystem;

public class DecalProjectorComponent : GenericDecalProjectorComponent<Decals, DecalProjectorBase, DecalsMesh>
{
	public bool affectMeshes; //Field offset: 0x40
	public bool affectTerrains; //Field offset: 0x41

	public DecalProjectorComponent() { }

}
