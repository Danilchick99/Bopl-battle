using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000096 RID: 150
public class DeathEffect2 : MonoUpdatable
{
	// Token: 0x060005C2 RID: 1474 RVA: 0x00040CC4 File Offset: 0x0003EEC4
	public void SpawnRandomSplash(Vector3 pos, Material mat)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.groundSplashEffect, pos, Quaternion.Euler(0f, 0f, 360f * UnityEngine.Random.value));
		gameObject.transform.localScale = new Vector3(UnityEngine.Random.value / 2f + 0.5f, UnityEngine.Random.value / 2f + 0.5f, 1f) * base.transform.localScale.x;
		gameObject.GetComponent<SpriteRenderer>().material = mat;
		AudioManager.Get().PlayRandomWithPrefix("slimeSplash", gameObject.transform.localScale.x * 0.2f);
	}

	// Token: 0x060005C3 RID: 1475 RVA: 0x00040D75 File Offset: 0x0003EF75
	private void SelfDestruct()
	{
		Updater.DestroyFix(base.gameObject);
	}

	// Token: 0x060005C4 RID: 1476 RVA: 0x00040D82 File Offset: 0x0003EF82
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.fixTrans = base.GetComponent<FixTransform>();
		this.spriteAnim = base.GetComponent<SpriteAnimator>();
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x00040DB0 File Offset: 0x0003EFB0
	public override void Init()
	{
		AudioManager.Get().Play("slimeDeath");
		this.spriteAnim.beginAnimThenDoAction(this.animData.GetAnimation("anticipation"), new Action(this.startExplode));
		this.vibrate = true;
		Updater.HitStop(this.hitStopFrames);
	}

	// Token: 0x060005C6 RID: 1478 RVA: 0x00040E05 File Offset: 0x0003F005
	private void startExplode()
	{
		this.spriteAnim.beginAnimThenDoAction(this.animData.GetAnimation("start"), new Action(this.OnExplode));
		this.vibrate = false;
	}

	// Token: 0x060005C7 RID: 1479 RVA: 0x00040E38 File Offset: 0x0003F038
	private void LateUpdate()
	{
		if (Updater.InHitstop() || (this.vibrate && !GameTime.IsTimeStopped()))
		{
			base.transform.position -= this.prevDisp;
			this.prevDisp = UnityEngine.Random.insideUnitCircle * this.shakeStr;
			base.transform.position += this.prevDisp;
		}
	}

	// Token: 0x060005C8 RID: 1480 RVA: 0x00040EB0 File Offset: 0x0003F0B0
	public void OnExplode()
	{
		for (int i = 0; i < this.numberGibbs; i++)
		{
			Fix x = (Fix)((long)i) * Fix.One / (Fix)((long)this.numberGibbs) * Fix.PiTimes2;
			Vec2 dir = new Vec2(Fix.Cos(x), Fix.Sin(x));
			RaycastInformation raycastInformation = DetPhysics.Get().RaycastToClosestRoundedRect(this.fixTrans.position, dir, this.gibbMaxDistance);
			if (raycastInformation)
			{
				this.SpawnRandomSplash((Vector3)raycastInformation.nearPos, this.spriteRen.material);
			}
		}
		this.spriteAnim.beginAnimThenDoAction(this.animData.GetAnimation("end"), new Action(this.SelfDestruct));
	}

	// Token: 0x060005C9 RID: 1481 RVA: 0x00040F7C File Offset: 0x0003F17C
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x04000758 RID: 1880
	private SpriteRenderer spriteRen;

	// Token: 0x04000759 RID: 1881
	private FixTransform fixTrans;

	// Token: 0x0400075A RID: 1882
	private SpriteAnimator spriteAnim;

	// Token: 0x0400075B RID: 1883
	public Fix gibbMaxDistance;

	// Token: 0x0400075C RID: 1884
	public GameObject groundSplashEffect;

	// Token: 0x0400075D RID: 1885
	public int numberGibbs;

	// Token: 0x0400075E RID: 1886
	public AnimationData animData;

	// Token: 0x0400075F RID: 1887
	private bool vibrate;

	// Token: 0x04000760 RID: 1888
	public int hitStopFrames = 5;

	// Token: 0x04000761 RID: 1889
	private Vector3 prevDisp;

	// Token: 0x04000762 RID: 1890
	public float shakeStr;
}
