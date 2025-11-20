using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200009C RID: 156
public class Explosion : MonoUpdatable
{
	// Token: 0x1700006D RID: 109
	// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00041E05 File Offset: 0x00040005
	// (set) Token: 0x060005E8 RID: 1512 RVA: 0x00041E0D File Offset: 0x0004000D
	public int PlayerOwnerId { get; set; }

	// Token: 0x060005E9 RID: 1513 RVA: 0x00041E16 File Offset: 0x00040016
	private void ActivateHitBox()
	{
		this.hitbox.enabled = true;
		this.cam.AddTrauma(this.cameraShakeTrauma);
	}

	// Token: 0x060005EA RID: 1514 RVA: 0x00041E35 File Offset: 0x00040035
	private void DeactivateHitBox()
	{
		this.hitbox.enabled = false;
	}

	// Token: 0x060005EB RID: 1515 RVA: 0x00041E44 File Offset: 0x00040044
	public override void Init()
	{
		this.isOnFirstFrame = true;
		if (this.hitbox == null)
		{
			this.hitbox = base.GetComponent<IPhysicsCollider>();
		}
		if (this.cam == null)
		{
			this.cam = Camera.main.transform.parent.GetComponent<ShakableCamera>();
		}
		if (this.hitBoxActiveOnlyFirstFrame)
		{
			this.ActivateHitBox();
		}
		if (this.explosionAnimation != null)
		{
			this.spriteAnim.beginAnimThenDoAction(this.explosionAnimation.animations[0].animation, new Action(this.SelfDestruct));
		}
	}

	// Token: 0x060005EC RID: 1516 RVA: 0x00041EDD File Offset: 0x000400DD
	private void SelfDestruct()
	{
		Updater.DestroyFix(base.gameObject);
	}

	// Token: 0x060005ED RID: 1517 RVA: 0x00041EEA File Offset: 0x000400EA
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (this.hitBoxActiveOnlyFirstFrame && !this.isOnFirstFrame)
		{
			this.DeactivateHitBox();
		}
		this.isOnFirstFrame = false;
	}

	// Token: 0x060005EE RID: 1518 RVA: 0x00041F09 File Offset: 0x00040109
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.hitbox = base.GetComponent<IPhysicsCollider>();
		this.cam = Camera.main.transform.parent.GetComponent<ShakableCamera>();
		this.spriteAnim = base.GetComponent<SpriteAnimator>();
	}

	// Token: 0x0400078F RID: 1935
	public float cameraShakeTrauma;

	// Token: 0x04000790 RID: 1936
	public bool canHurtOwner = true;

	// Token: 0x04000791 RID: 1937
	public bool hitBoxActiveOnlyFirstFrame = true;

	// Token: 0x04000793 RID: 1939
	public bool igniteFlammables = true;

	// Token: 0x04000794 RID: 1940
	public AnimationData explosionAnimation;

	// Token: 0x04000795 RID: 1941
	private IPhysicsCollider hitbox;

	// Token: 0x04000796 RID: 1942
	private ShakableCamera cam;

	// Token: 0x04000797 RID: 1943
	private SpriteAnimator spriteAnim;

	// Token: 0x04000798 RID: 1944
	private bool isOnFirstFrame = true;
}
