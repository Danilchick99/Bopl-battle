using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000C8 RID: 200
public abstract class MonoUpdatable : MonoBehaviour
{
	// Token: 0x060006EF RID: 1775
	public abstract void Init();

	// Token: 0x060006F0 RID: 1776
	public abstract void UpdateSim(Fix SimDeltaTime);

	// Token: 0x060006F1 RID: 1777 RVA: 0x0004D84E File Offset: 0x0004BA4E
	public virtual bool IsEnabled()
	{
		return base.isActiveAndEnabled;
	}

	// Token: 0x060006F2 RID: 1778 RVA: 0x0004D856 File Offset: 0x0004BA56
	public virtual void LateUpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x060006F3 RID: 1779 RVA: 0x0004D858 File Offset: 0x0004BA58
	public virtual void OnDestroyUpdatable()
	{
	}

	// Token: 0x1700007F RID: 127
	// (get) Token: 0x060006F4 RID: 1780 RVA: 0x0004D85A File Offset: 0x0004BA5A
	// (set) Token: 0x060006F5 RID: 1781 RVA: 0x0004D862 File Offset: 0x0004BA62
	public bool IsDestroyed { get; set; }

	// Token: 0x17000080 RID: 128
	// (get) Token: 0x060006F6 RID: 1782 RVA: 0x0004D86B File Offset: 0x0004BA6B
	// (set) Token: 0x060006F7 RID: 1783 RVA: 0x0004D873 File Offset: 0x0004BA73
	public int HierarchyNumber
	{
		get
		{
			return this.hierarchyNumber;
		}
		set
		{
			this.hierarchyNumber = value;
		}
	}

	// Token: 0x04000940 RID: 2368
	[SerializeField]
	private int hierarchyNumber;
}
