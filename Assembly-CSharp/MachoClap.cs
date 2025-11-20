using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200001F RID: 31
public class MachoClap : MonoUpdatable, IAbilityComponent
{
	// Token: 0x060000D2 RID: 210 RVA: 0x000096B4 File Offset: 0x000078B4
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.hurtbox = base.GetComponent<DPhysicsBox>();
		this.shakeyCam = Camera.main.transform.parent.gameObject.GetComponent<ShakableCamera>();
		this.playerCol = base.GetComponent<PlayerCollision>();
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x0000973A File Offset: 0x0000793A
	public override void Init()
	{
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x0000973C File Offset: 0x0000793C
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (this.state == MachoAttack.loadingClap && this.readyToClap && !this.player.AbilityButtonIsDown(this.abilityButtonIndex))
		{
			this.state = MachoAttack.clapping;
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("clap"), delegate
			{
				this.state = MachoAttack.idle;
				this.animator.beginAnimThenPlayAnim(this.animData.GetAnimation("clapExit"), this.animData.GetAnimation("idle"));
			});
		}
		this.physics.Move(Vec2.zero, SimDeltaTime, true);
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x000097B0 File Offset: 0x000079B0
	public void OnEnterAbility()
	{
		this.state = MachoAttack.entering;
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.abilityButtonIndex = this.playerInfo.AbilityButtonUsedIndex012;
		this.readyToClap = false;
		this.spriteRen.material = this.playerInfo.playerMaterial;
		Vec2 selfImposedVelocity = this.playerInfo.selfImposedVelocity;
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.hurtbox.UpdatePhysicsPositions();
		this.body.selfImposedVelocity = selfImposedVelocity;
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("enterClap"), delegate
		{
			this.readyToClap = true;
		});
		this.facingRight = this.playerInfo.isFacingRight;
		float num = (float)(this.facingRight ? 1 : -1);
		base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x) * num, base.transform.localScale.y, base.transform.localScale.z);
		this.body.rotation = Fix.Zero;
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x000098F0 File Offset: 0x00007AF0
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		this.body.rotation = Fix.Zero;
		exitInfo.groundedSpeed = this.physics.groundedSpeed;
		exitInfo.isGrounded = this.physics.IsGrounded();
		exitInfo.position = this.body.position;
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.currentlyAttachedGround = this.physics.getAttachedGround();
		exitInfo.lastSprite = this.spriteRen.sprite;
		exitInfo.groundedLocalPosition = this.physics.LocalPlatformPos;
		exitInfo.radius = this.physics.radius;
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x000099A9 File Offset: 0x00007BA9
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x04000138 RID: 312
	public AnimationData animData;

	// Token: 0x04000139 RID: 313
	private PlayerInfo playerInfo;

	// Token: 0x0400013A RID: 314
	private Player player;

	// Token: 0x0400013B RID: 315
	private DPhysicsBox hurtbox;

	// Token: 0x0400013C RID: 316
	private PlayerCollision playerCol;

	// Token: 0x0400013D RID: 317
	private SpriteAnimator animator;

	// Token: 0x0400013E RID: 318
	private SpriteRenderer spriteRen;

	// Token: 0x0400013F RID: 319
	private PlayerBody body;

	// Token: 0x04000140 RID: 320
	private Ability ability;

	// Token: 0x04000141 RID: 321
	private PlayerPhysics physics;

	// Token: 0x04000142 RID: 322
	private MachoAttack state;

	// Token: 0x04000143 RID: 323
	private ShakableCamera shakeyCam;

	// Token: 0x04000144 RID: 324
	private int abilityButtonIndex;

	// Token: 0x04000145 RID: 325
	private bool facingRight;

	// Token: 0x04000146 RID: 326
	private bool readyToClap;
}
