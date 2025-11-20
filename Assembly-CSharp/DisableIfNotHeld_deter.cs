using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200000D RID: 13
[RequireComponent(typeof(FixTransform))]
public class DisableIfNotHeld_deter : MonoUpdatable
{
	// Token: 0x0600004A RID: 74 RVA: 0x00004FED File Offset: 0x000031ED
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00004FF5 File Offset: 0x000031F5
	public override void Init()
	{
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00004FF7 File Offset: 0x000031F7
	public void HoldThisFrame(MonoUpdatable holder)
	{
		this.holder = holder;
		this.isHeld = true;
		this.isInited = true;
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(true);
		}
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00005027 File Offset: 0x00003227
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (!this.isInited)
		{
			return;
		}
		if (this.holder == null)
		{
			Updater.DestroyFix(base.gameObject);
		}
		if (!this.isHeld)
		{
			base.gameObject.SetActive(false);
		}
		this.isHeld = false;
	}

	// Token: 0x04000082 RID: 130
	private bool isHeld;

	// Token: 0x04000083 RID: 131
	private MonoUpdatable holder;

	// Token: 0x04000084 RID: 132
	private bool isInited;
}
