using System;

// Token: 0x02000051 RID: 81
public interface ICollisionCallback
{
	// Token: 0x06000304 RID: 772
	void OnCollide(CollisionInformation collision);

	// Token: 0x06000305 RID: 773
	bool IsEnabled();

	// Token: 0x17000058 RID: 88
	// (get) Token: 0x06000306 RID: 774
	// (set) Token: 0x06000307 RID: 775
	bool IsDestroyed { get; set; }

	// Token: 0x17000059 RID: 89
	// (get) Token: 0x06000308 RID: 776
	// (set) Token: 0x06000309 RID: 777
	int HierarchyNumber { get; set; }
}
