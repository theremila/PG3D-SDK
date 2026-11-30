namespace Rilisoft;

internal class GroundPetEngine : PetEngine
{
	private class PetMoveToOwnerState : 丌丛丌丆丂丂丕不丁<丞丅世且丐丞丁丆且, 丞丅世且丐丞丁丆且>
	{
		private GroundPetEngine ctx; //Field offset: 0x20

		internal PetMoveToOwnerState(PetEngine context) { }

		public virtual void Out(丞丅世且丐丞丁丆且 toState) { }

		public virtual void Update() { }

	}

	private class PetMoveToTargetState : 丌丛丌丆丂丂丕不丁<丞丅世且丐丞丁丆且, 丞丅世且丐丞丁丆且>
	{
		private GroundPetEngine ctx; //Field offset: 0x20

		internal PetMoveToTargetState(PetEngine context) { }

		public virtual void In(丞丅世且丐丞丁丆且 fromState) { }

		public virtual void Out(丞丅世且丐丞丁丆且 toState) { }

		public virtual void Update() { }

	}

	[七世与丄专丌丁七东]
	private NavMeshAgent Nma; //Field offset: 0x238
	public NavMeshPath Path; //Field offset: 0x240

	internal virtual bool CanMoveToPlayer
	{
		internal get { } //Length: 820
	}

	private bool CanTeleportToTarget
	{
		private get { } //Length: 1191
	}

	internal virtual Vector3 MovePosition
	{
		internal get { } //Length: 198
	}

	protected virtual 丌丛丌丆丂丂丕不丁<丞丅世且丐丞丁丆且, 丞丅世且丐丞丁丆且> MoveToOwnerState
	{
		 get { } //Length: 277
	}

	protected virtual 丌丛丌丆丂丂丕不丁<丞丅世且丐丞丁丆且, 丞丅世且丐丞丁丆且> MoveToTargetState
	{
		 get { } //Length: 277
	}

	public GroundPetEngine() { }

	protected virtual void Awake() { }

	internal virtual bool get_CanMoveToPlayer() { }

	private bool get_CanTeleportToTarget() { }

	internal virtual Vector3 get_MovePosition() { }

	protected virtual 丌丛丌丆丂丂丕不丁<丞丅世且丐丞丁丆且, 丞丅世且丐丞丁丆且> get_MoveToOwnerState() { }

	protected virtual 丌丛丌丆丂丂丕不丁<丞丅世且丐丞丁丆且, 丞丅世且丐丞丁丆且> get_MoveToTargetState() { }

	public virtual void StopEngine() { }

	protected virtual void WarpToOwner() { }

}
