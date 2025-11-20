using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000171 RID: 369
public class TutorialArrow : MonoUpdatable, ICollisionCallback
{
	// Token: 0x06000C89 RID: 3209 RVA: 0x000758A0 File Offset: 0x00073AA0
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.hitbox = base.GetComponent<DPhysicsBox>();
		this.hitbox.RegisterCollisionCallback(this);
		this.arrowTrans = base.transform.GetChild(0);
		this.startPos = this.arrowTrans.localPosition;
	}

	// Token: 0x06000C8A RID: 3210 RVA: 0x000758F0 File Offset: 0x00073AF0
	private void Update()
	{
		float d = this.arrowAnim.Evaluate(Time.timeSinceLevelLoad);
		this.arrowTrans.localPosition = this.startPos + Vector3.up * d;
	}

	// Token: 0x06000C8B RID: 3211 RVA: 0x0007592F File Offset: 0x00073B2F
	public override void Init()
	{
	}

	// Token: 0x06000C8C RID: 3212 RVA: 0x00075931 File Offset: 0x00073B31
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x06000C8D RID: 3213 RVA: 0x00075933 File Offset: 0x00073B33
	public void OnCollide(CollisionInformation collision)
	{
		TutorialGameHandler.OnMovementArrowAbsorbed();
		Updater.DestroyFix(base.gameObject);
		AudioManager.Get().Play(this.soundPlayedOnPickup);
	}

	// Token: 0x04000F14 RID: 3860
	private Transform arrowTrans;

	// Token: 0x04000F15 RID: 3861
	public AnimationCurve arrowAnim;

	// Token: 0x04000F16 RID: 3862
	private DPhysicsBox hitbox;

	// Token: 0x04000F17 RID: 3863
	private Vector3 startPos;

	// Token: 0x04000F18 RID: 3864
	public string soundPlayedOnPickup;
}
