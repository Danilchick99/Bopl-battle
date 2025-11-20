using System;
using System.Collections;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000084 RID: 132
[RequireComponent(typeof(Ability))]
public class ThrowItem : MonoUpdatable, IAbilityComponent
{
	// Token: 0x0600051F RID: 1311 RVA: 0x0003C4E0 File Offset: 0x0003A6E0
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x06000520 RID: 1312 RVA: 0x0003C4E2 File Offset: 0x0003A6E2
	public override void Init()
	{
	}

	// Token: 0x06000521 RID: 1313 RVA: 0x0003C4E4 File Offset: 0x0003A6E4
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.hurtbox = base.GetComponent<DPhysicsBox>();
	}

	// Token: 0x06000522 RID: 1314 RVA: 0x0003C540 File Offset: 0x0003A740
	public void OnEnterAbility()
	{
		this.isInAnticipation = false;
		this.firedFromTheGround = false;
		this.abilityButtonUp = false;
		this.exitVelocity = Vec2.zero;
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.hurtbox.UpdatePhysicsPositions();
		this.body.rotation = this.playerInfo.rotation;
		this.dummy = UnityEngine.Object.Instantiate<GameObject>(this.GrenadeDummy, base.transform);
		if (this.ItemPositionPickup.Length >= 1)
		{
			this.dummy.transform.localPosition = this.ItemPositionPickup[0];
		}
		if (!this.playerInfo.isGrounded)
		{
			this.physics.gravity_modifier = (Fix)1f;
		}
		else
		{
			this.physics.gravity_modifier = (Fix)0L;
		}
		this.UpdateInputVector(this.player.InputVector());
		float num = (float)(this.playerInfo.isFacingRight ? -1 : 1);
		base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x) * num, base.transform.localScale.y, base.transform.localScale.z);
		this.direction = ThrowItem.Direction.UP;
		this.hasFired = false;
		if (this.playerInfo.isGrounded)
		{
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("gEnter"), new Action(this.OnGroundedPickupDone));
			return;
		}
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("aEnter"), new Action(this.Fire));
	}

	// Token: 0x06000523 RID: 1315 RVA: 0x0003C72F File Offset: 0x0003A92F
	private void OnGroundedPickupDone()
	{
		this.isInAnticipation = true;
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("gLoop"), new Action(this.Fire));
	}

	// Token: 0x06000524 RID: 1316 RVA: 0x0003C75F File Offset: 0x0003A95F
	private void OnAirealPickupDone()
	{
		this.Fire();
	}

	// Token: 0x06000525 RID: 1317 RVA: 0x0003C768 File Offset: 0x0003A968
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		if (this.dummy != null)
		{
			Updater.DestroyFix(this.dummy.gameObject);
		}
		exitInfo.isFacingRight = (base.transform.localScale.x < 0f);
		exitInfo.position = this.body.position;
		exitInfo.groundedSpeed = this.physics.groundedSpeed;
		exitInfo.isGrounded = this.physics.IsGrounded();
		exitInfo.justlanded = exitInfo.isGrounded;
		exitInfo.currentlyAttachedGround = this.physics.getAttachedGround();
		exitInfo.lastSprite = this.spriteRen.sprite;
		exitInfo.groundedLocalPosition = this.physics.LocalPlatformPos;
		exitInfo.radius = this.physics.radius;
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x06000526 RID: 1318 RVA: 0x0003C848 File Offset: 0x0003AA48
	private void enableColliders(Collider2D[] colliders, int nrCols, bool toEnabled)
	{
		for (int i = 0; i < nrCols; i++)
		{
			colliders[i].enabled = toEnabled;
		}
	}

	// Token: 0x06000527 RID: 1319 RVA: 0x0003C86A File Offset: 0x0003AA6A
	private IEnumerator delayedColliderEnable(GameObject grenade)
	{
		yield return new WaitForSeconds(this.DisableGrenadeHitBoxTime);
		grenade.gameObject.layer = Constants.effectLayer;
		yield break;
	}

	// Token: 0x06000528 RID: 1320 RVA: 0x0003C880 File Offset: 0x0003AA80
	private void ExitAbility()
	{
		this.ExitAbility(new AbilityExitInfo
		{
			selfImposedVelocity = (this.firedFromTheGround ? this.exitVelocity : this.body.selfImposedVelocity),
			externalVelocity = this.body.externalVelocity
		});
	}

	// Token: 0x06000529 RID: 1321 RVA: 0x0003C8D0 File Offset: 0x0003AAD0
	private void Fire()
	{
		this.isInAnticipation = false;
		this.dummy.gameObject.SetActive(false);
		Updater.DestroyFix(this.dummy.gameObject);
		this.hasFired = true;
		if (this.physics.IsGrounded())
		{
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("gExit"), new Action(this.ExitAbility));
		}
		else
		{
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("aExit"), new Action(this.ExitAbility));
		}
		Vec2 vec = this.throwPosition * this.body.fixtrans.Scale;
		Vec2 vec2 = this.LocalUp();
		Vec2 v = new Vec2(vec2.y, -vec2.x) * (Fix)((base.transform.localScale.x < 0f) ? -1L : 1L);
		Vec2 pos = this.body.position + vec.y * vec2 + vec.x * v;
		if (this.physics.IsGrounded())
		{
			this.exitVelocity = -this.physics.getAttachedGround().currentNormal(this.body) * this.KnockBack;
			this.body.selfImposedVelocity = Vec2.zero;
			Quaternion rotation = base.transform.rotation;
			base.transform.rotation = rotation;
			this.firedFromTheGround = true;
		}
		else
		{
			this.physics.gravity_modifier = (Fix)1L;
			this.firedFromTheGround = false;
		}
		BoplBody boplBody = FixTransform.InstantiateFixed<BoplBody>(this.GrenadePrefab, pos);
		Item component = boplBody.gameObject.GetComponent<Item>();
		if (component != null)
		{
			Mine component2 = component.GetComponent<Mine>();
			if (component2 != null)
			{
				component2.SetMaterial(this.playerInfo.playerMaterial);
			}
		}
		boplBody.Scale = this.body.fixtrans.Scale;
		if (!this.firedFromTheGround)
		{
			boplBody.StartVelocity = Vec2.up * this.airealThrowStrength;
		}
		else
		{
			Fix s = (this.direction == ThrowItem.Direction.DOWN) ? this.minThrowStrength : this.throwStrength;
			Vec2 v2 = this.ThrowingVector();
			if (Vec2.Magnitude(this.player.InputVector()) <= Constants.DEADZONE || this.onlyThrowUp)
			{
				boplBody.StartVelocity = vec2 * s;
			}
			else
			{
				boplBody.StartVelocity = v2 * s;
			}
		}
		component.OwnerId = this.playerInfo.playerId;
		Grenade component3 = component.GetComponent<Grenade>();
		if (component3 != null)
		{
			component3.DetonatesOnOwner = false;
		}
		AudioManager.Get().Play("throwSmallItem");
	}

	// Token: 0x0600052A RID: 1322 RVA: 0x0003CB9C File Offset: 0x0003AD9C
	private Vec2 ThrowingVector()
	{
		Vec2 vec = this.LocalUp();
		Vec2 vec2 = this.player.InputVector();
		Vec2 result;
		if (Vec2.Dot(Vec2.NormalizedSafe(vec2), vec) <= this.throwingRange01)
		{
			Vec2 v = new Vec2(-vec.y, vec.x);
			if (Vec2.Dot(v, vec2) >= 0L)
			{
				result = Vec2.Normalized(this.throwingRange01 * v + (Fix.One - this.throwingRange01) * vec);
			}
			else
			{
				result = Vec2.Normalized(this.throwingRange01 * -v + (Fix.One - this.throwingRange01) * vec);
			}
		}
		else
		{
			result = Vec2.Normalized(vec2);
		}
		if (!(Vec2.Magnitude(vec2) > Constants.DEADZONE))
		{
			return vec;
		}
		return result;
	}

	// Token: 0x0600052B RID: 1323 RVA: 0x0003CC7F File Offset: 0x0003AE7F
	private Vec2 LocalUp()
	{
		if (!this.physics.IsGrounded())
		{
			return Vec2.up;
		}
		return this.physics.getAttachedGround().currentNormal(this.body);
	}

	// Token: 0x0600052C RID: 1324 RVA: 0x0003CCAC File Offset: 0x0003AEAC
	private void UpdateInputVector(Vec2 newInputVector)
	{
		Vec2 vec = this.LocalUp();
		if (!(Vec2.Magnitude(newInputVector) > Constants.DEADZONE))
		{
			this.direction = ThrowItem.Direction.UP;
			this.inputVector = vec;
			return;
		}
		new Vec2(vec.y, -vec.x);
		Fix x = Vec2.Dot(vec, Vec2.Normalized(newInputVector));
		if (x > (Fix)0.8)
		{
			this.direction = ThrowItem.Direction.UP;
			this.inputVector = vec;
			return;
		}
		if (x > (Fix)(-0.3))
		{
			this.direction = ThrowItem.Direction.UP;
			this.inputVector = vec;
			return;
		}
		this.direction = ThrowItem.Direction.DOWN;
		this.inputVector = vec;
	}

	// Token: 0x0600052D RID: 1325 RVA: 0x0003CD60 File Offset: 0x0003AF60
	private void UpdateLocalScale()
	{
		Vec2 vec = this.LocalUp();
		Vec2 u = new Vec2(vec.y, -vec.x);
		Vec2 v = this.player.InputVector();
		if (Vec2.Magnitude(v) < Constants.DEADZONE)
		{
			return;
		}
		Fix x = Vec2.Dot(v, u);
		if (!this.physics.IsGrounded())
		{
			return;
		}
		if (x < 0L)
		{
			base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x), base.transform.localScale.y, base.transform.localScale.z);
			return;
		}
		base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x) * -1f, base.transform.localScale.y, base.transform.localScale.z);
	}

	// Token: 0x0600052E RID: 1326 RVA: 0x0003CE5C File Offset: 0x0003B05C
	private void OldUpdate()
	{
		if (this.hasFired)
		{
			return;
		}
		if (!this.abilityButtonUp)
		{
			this.UpdateInputVector(this.player.InputVector());
		}
		if (this.AimIndicator != null)
		{
			if (this.physics.IsGrounded())
			{
				this.AimIndicator.SetActive(true);
				this.AimIndicator.GetComponent<FixTransform>().up = this.ThrowingVector();
			}
			else
			{
				this.AimIndicator.SetActive(false);
			}
		}
		if (!this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012))
		{
			this.abilityButtonUp = true;
			Vec2 vec = this.LocalUp();
			if (this.abilityButtonUp)
			{
				this.UpdateInputVector(-vec);
			}
			else
			{
				this.UpdateInputVector(vec);
			}
		}
		if (this.isInAnticipation && this.abilityButtonUp)
		{
			this.Fire();
		}
		Vector2[] array = this.isInAnticipation ? this.ItemPositionAnticipation : this.ItemPositionPickup;
		int num = this.animator.getNumberOfPassedSprites() - 1;
		if (this.dummy.gameObject != null && num < array.Length)
		{
			this.dummy.transform.localPosition = array[num];
		}
	}

	// Token: 0x0600052F RID: 1327 RVA: 0x0003CF8C File Offset: 0x0003B18C
	public override void UpdateSim(Fix simDeltaTime)
	{
		this.OldUpdate();
		if (!this.physics.IsGrounded())
		{
			this.physics.AddGravityFactor();
			if (!this.firedFromTheGround)
			{
				Fix inputHorz = this.player.HorizontalAxis();
				this.physics.AirealMovement(inputHorz, simDeltaTime);
			}
			if (this.physics.VelocityBasedRaycasts(true, simDeltaTime))
			{
				if (this.hasFired)
				{
					this.ExitAbility();
					return;
				}
				this.direction = ThrowItem.Direction.DOWN;
				this.Fire();
				return;
			}
		}
		else
		{
			this.physics.Move(Vec2.zero, simDeltaTime, true);
		}
	}

	// Token: 0x06000530 RID: 1328 RVA: 0x0003D018 File Offset: 0x0003B218
	private void OnDrawGizmosSelected()
	{
		for (int i = 0; i < this.ItemPositionPickup.Length; i++)
		{
			Gizmos.DrawWireSphere(this.ItemPositionPickup[i], 1.5f);
		}
		for (int j = 0; j < this.ItemPositionAnticipation.Length; j++)
		{
			Gizmos.DrawWireSphere(this.ItemPositionAnticipation[j], 1f);
		}
		Gizmos.DrawWireSphere((Vector3)this.throwPosition, 0.5f);
	}

	// Token: 0x04000677 RID: 1655
	public Fix airealControlBlend = (Fix)0.5f;

	// Token: 0x04000678 RID: 1656
	public AnimationData animData;

	// Token: 0x04000679 RID: 1657
	public Fix KnockBack;

	// Token: 0x0400067A RID: 1658
	public Fix angularVelocity;

	// Token: 0x0400067B RID: 1659
	public BoplBody GrenadePrefab;

	// Token: 0x0400067C RID: 1660
	public GameObject GrenadeDummy;

	// Token: 0x0400067D RID: 1661
	public Fix throwStrength;

	// Token: 0x0400067E RID: 1662
	public Fix airealThrowStrength;

	// Token: 0x0400067F RID: 1663
	public GameObject AimIndicator;

	// Token: 0x04000680 RID: 1664
	public Vector2[] ItemPositionPickup;

	// Token: 0x04000681 RID: 1665
	public Vector2[] ItemPositionAnticipation;

	// Token: 0x04000682 RID: 1666
	public Vec2 throwPosition;

	// Token: 0x04000683 RID: 1667
	[SerializeField]
	private bool onlyThrowUp;

	// Token: 0x04000684 RID: 1668
	private Vec2 inputVector = new Vec2((Fix)0L, (Fix)1L);

	// Token: 0x04000685 RID: 1669
	private PlayerInfo playerInfo;

	// Token: 0x04000686 RID: 1670
	private Player player;

	// Token: 0x04000687 RID: 1671
	private bool hasFired;

	// Token: 0x04000688 RID: 1672
	private Fix OnExitKnockBack;

	// Token: 0x04000689 RID: 1673
	private ThrowItem.Direction direction;

	// Token: 0x0400068A RID: 1674
	private bool firedFromTheGround;

	// Token: 0x0400068B RID: 1675
	private GameObject dummy;

	// Token: 0x0400068C RID: 1676
	private SpriteAnimator animator;

	// Token: 0x0400068D RID: 1677
	private SpriteRenderer spriteRen;

	// Token: 0x0400068E RID: 1678
	private PlayerBody body;

	// Token: 0x0400068F RID: 1679
	private Ability ability;

	// Token: 0x04000690 RID: 1680
	private PlayerPhysics physics;

	// Token: 0x04000691 RID: 1681
	private DPhysicsBox hurtbox;

	// Token: 0x04000692 RID: 1682
	public int ThrowLoopItemPositionIndex;

	// Token: 0x04000693 RID: 1683
	private bool isInAnticipation;

	// Token: 0x04000694 RID: 1684
	private Vec2 exitVelocity;

	// Token: 0x04000695 RID: 1685
	public float DisableGrenadeHitBoxTime = 0.1f;

	// Token: 0x04000696 RID: 1686
	public Fix AirealKnockBack = (Fix)0L;

	// Token: 0x04000697 RID: 1687
	public Fix throwingRange01;

	// Token: 0x04000698 RID: 1688
	[SerializeField]
	private Fix minThrowStrength = (Fix)2.1f;

	// Token: 0x04000699 RID: 1689
	private bool abilityButtonUp = true;

	// Token: 0x02000191 RID: 401
	private enum Direction
	{
		// Token: 0x04000FFB RID: 4091
		UP,
		// Token: 0x04000FFC RID: 4092
		DOWN,
		// Token: 0x04000FFD RID: 4093
		RIGHT,
		// Token: 0x04000FFE RID: 4094
		LEFT
	}
}
