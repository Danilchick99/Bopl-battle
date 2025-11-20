using System;
using System.Collections.Generic;

// Token: 0x02000052 RID: 82
public class PhysicsBodyList<T>
{
	// Token: 0x1700005A RID: 90
	// (get) Token: 0x0600030A RID: 778 RVA: 0x00020252 File Offset: 0x0001E452
	public int Length
	{
		get
		{
			return this.nrOfColliders;
		}
	}

	// Token: 0x0600030B RID: 779 RVA: 0x0002025A File Offset: 0x0001E45A
	public int ColliderIndex(int id)
	{
		return this.instanceIdToColliderIndex[id];
	}

	// Token: 0x0600030C RID: 780 RVA: 0x00020268 File Offset: 0x0001E468
	public PhysicsBodyList()
	{
		this.colliders = new T[1024];
		this.physicsParents = new PhysicsParent[1024];
		this.instanceIdToColliderIndex = new Dictionary<int, int>(1024);
		this.physicsBodies = new PhysicsBody[1024];
	}

	// Token: 0x0600030D RID: 781 RVA: 0x000202BB File Offset: 0x0001E4BB
	public PhysicsBodyList(int capacity)
	{
		this.colliders = new T[capacity];
		this.physicsParents = new PhysicsParent[capacity];
		this.instanceIdToColliderIndex = new Dictionary<int, int>(capacity);
		this.physicsBodies = new PhysicsBody[capacity];
	}

	// Token: 0x0600030E RID: 782 RVA: 0x000202F4 File Offset: 0x0001E4F4
	public void AddCollider(PhysicsParent obj, T collider)
	{
		this.colliders[this.nrOfColliders] = collider;
		this.physicsParents[this.nrOfColliders] = obj;
		this.instanceIdToColliderIndex.Add(obj.instanceId, this.nrOfColliders);
		this.nrOfColliders++;
	}

	// Token: 0x0600030F RID: 783 RVA: 0x0002034A File Offset: 0x0001E54A
	public void UpdateCollider(PhysicsParent obj, T collider)
	{
		this.colliders[this.instanceIdToColliderIndex[obj.instanceId]] = collider;
	}

	// Token: 0x06000310 RID: 784 RVA: 0x0002036C File Offset: 0x0001E56C
	public void RemoveCollider(PhysicsParent obj)
	{
		int num = this.instanceIdToColliderIndex[obj.instanceId];
		this.instanceIdToColliderIndex.Remove(obj.instanceId);
		if (this.nrOfColliders - num - 1 < 0)
		{
			return;
		}
		for (int i = num + 1; i < this.nrOfColliders; i++)
		{
			Dictionary<int, int> dictionary = this.instanceIdToColliderIndex;
			int instanceId = this.physicsParents[i].instanceId;
			dictionary[instanceId]--;
		}
		Array.Copy(this.colliders, num + 1, this.colliders, num, this.nrOfColliders - num - 1);
		Array.Copy(this.physicsParents, num + 1, this.physicsParents, num, this.nrOfColliders - num - 1);
		Array.Copy(this.physicsBodies, num + 1, this.physicsBodies, num, this.nrOfColliders - num - 1);
		this.nrOfColliders--;
	}

	// Token: 0x06000311 RID: 785 RVA: 0x00020452 File Offset: 0x0001E652
	public void AddBody(PhysicsParent obj, T collider, PhysicsBody body)
	{
		this.physicsBodies[this.nrOfColliders] = body;
		this.AddCollider(obj, collider);
	}

	// Token: 0x06000312 RID: 786 RVA: 0x00020470 File Offset: 0x0001E670
	public void UpdateBody(PhysicsParent obj, T collider, PhysicsBody body)
	{
		int num = this.instanceIdToColliderIndex[obj.instanceId];
		this.colliders[num] = collider;
		this.physicsBodies[num] = body;
	}

	// Token: 0x06000313 RID: 787 RVA: 0x000204A9 File Offset: 0x0001E6A9
	public bool ContainsParent(int instanceId)
	{
		return this.instanceIdToColliderIndex.ContainsKey(instanceId);
	}

	// Token: 0x04000331 RID: 817
	private int nrOfColliders;

	// Token: 0x04000332 RID: 818
	public T[] colliders;

	// Token: 0x04000333 RID: 819
	public PhysicsBody[] physicsBodies;

	// Token: 0x04000334 RID: 820
	public PhysicsParent[] physicsParents;

	// Token: 0x04000335 RID: 821
	private Dictionary<int, int> instanceIdToColliderIndex;
}
