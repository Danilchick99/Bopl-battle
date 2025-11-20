using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000CB RID: 203
public class PSVInvisible : MonoUpdatable, IAbilityComponent
{
	// Token: 0x06000713 RID: 1811 RVA: 0x0004E7AF File Offset: 0x0004C9AF
	public override void Init()
	{
		this.physics.OnNoLongerGrounded += this.ExitAbility;
	}

	// Token: 0x06000714 RID: 1812 RVA: 0x0004E7C8 File Offset: 0x0004C9C8
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x06000715 RID: 1813 RVA: 0x0004E7CA File Offset: 0x0004C9CA
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.physics = base.GetComponent<PlayerPhysics>();
	}

	// Token: 0x06000716 RID: 1814 RVA: 0x0004E804 File Offset: 0x0004CA04
	public override void UpdateSim(Fix simDeltaTime)
	{
		this.physics.Move(Vec2.zero, simDeltaTime, true);
		this.physics.AlignToGround();
		Player player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.timePassed += GameTime.FixedDeltaTime(player.Id, simDeltaTime);
		this.InvisibleAnimation(this.isVisible);
		Vec2 vec = player.InputVector();
		if (player.jumpButton_PressedThisFrame())
		{
			this.ExitAbility(new AbilityExitInfo
			{
				enterJump = player.jumpButton_PressedThisFrame()
			});
			return;
		}
		if (player.AbilityButtonIsDown((this.playerInfo.AbilityButtonUsedIndex012 + 1) % 3) || player.AbilityButtonIsDown((this.playerInfo.AbilityButtonUsedIndex012 + 2) % 3))
		{
			this.ExitAbility(default(AbilityExitInfo));
			return;
		}
		if (this.timePassed >= 1L && (vec.x != 0L || vec.y != 0L))
		{
			this.ExitAbility(default(AbilityExitInfo));
		}
	}

	// Token: 0x06000717 RID: 1815 RVA: 0x0004E914 File Offset: 0x0004CB14
	public void InvisibleAnimation(bool visible)
	{
		Color color = this.spriteRen.color;
		color.a = this.alphaAnim.Evaluate((float)this.timePassed);
		this.spriteRen.color = color;
	}

	// Token: 0x06000718 RID: 1816 RVA: 0x0004E958 File Offset: 0x0004CB58
	public void OnEnterAbility()
	{
		AudioManager.Get().Play("invisibility");
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.spriteRen.sprite = this.playerInfo.EntrySprite;
		this.physics.SyncPhysicsTo(this.playerInfo);
		if (!this.playerInfo.isGrounded)
		{
			Vec2 selfImposedVelocity = this.body.selfImposedVelocity;
			selfImposedVelocity.x = Fix.Zero;
			this.body.selfImposedVelocity = selfImposedVelocity;
		}
		this.body.externalVelocity = this.playerInfo.externalVelocity;
		this.body.rotation = this.playerInfo.rotation;
		this.isVisible = true;
		this.timePassed = Fix.Zero;
		float x = (float)(this.playerInfo.isFacingRight ? 1 : -1);
		base.transform.localScale = new Vector3(x, base.transform.localScale.y, base.transform.localScale.z);
	}

	// Token: 0x06000719 RID: 1817 RVA: 0x0004EA90 File Offset: 0x0004CC90
	private void ExitAbility(Fix prevRot)
	{
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x0600071A RID: 1818 RVA: 0x0004EAAC File Offset: 0x0004CCAC
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		Color color = this.spriteRen.color;
		color.a = 1f;
		this.spriteRen.color = color;
		this.isVisible = true;
		this.body.rotation = Fix.Zero;
		exitInfo.groundedSpeed = Vec2.Magnitude(this.body.selfImposedVelocity);
		exitInfo.isGrounded = this.physics.IsGrounded();
		exitInfo.isFacingRight = this.playerInfo.isFacingRight;
		exitInfo.radius = this.physics.radius;
		if (this.physics.IsGrounded())
		{
			this.physics.getAttachedGround().currentNormal(this.body);
			exitInfo.position = this.body.position;
			exitInfo.currentlyAttachedGround = this.physics.getAttachedGround();
			exitInfo.groundedLocalPosition = this.physics.LocalPlatformPos;
		}
		else
		{
			exitInfo.position = this.body.position;
		}
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.externalVelocity = this.body.externalVelocity;
		exitInfo.lastSprite = this.spriteRen.sprite;
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x04000958 RID: 2392
	public AnimationCurve alphaAnim = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

	// Token: 0x04000959 RID: 2393
	private SpriteRenderer spriteRen;

	// Token: 0x0400095A RID: 2394
	private PlayerBody body;

	// Token: 0x0400095B RID: 2395
	private PlayerPhysics physics;

	// Token: 0x0400095C RID: 2396
	private PlayerInfo playerInfo;

	// Token: 0x0400095D RID: 2397
	private Player player;

	// Token: 0x0400095E RID: 2398
	private Ability ability;

	// Token: 0x0400095F RID: 2399
	private Fix timePassed;

	// Token: 0x04000960 RID: 2400
	private bool isVisible;
}
