using System;

// Token: 0x02000050 RID: 80
public struct PhysicsParent
{
	// Token: 0x0400032C RID: 812
	public int instanceId;

	// Token: 0x0400032D RID: 813
	public FixTransform fixTrans;

	// Token: 0x0400032E RID: 814
	public IPhysicsCollider monobehaviourCollider;

	// Token: 0x0400032F RID: 815
	public ICollisionCallback collisionCallback;

	// Token: 0x04000330 RID: 816
	public int hierarchyNumber;
}
