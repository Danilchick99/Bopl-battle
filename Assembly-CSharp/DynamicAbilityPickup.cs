using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200009A RID: 154
public class DynamicAbilityPickup : MonoUpdatable, ICollisionCallback
{
	// Token: 0x060005DB RID: 1499 RVA: 0x000417D0 File Offset: 0x0003F9D0
	public override void Init()
	{
		if (this.initSelf)
		{
			for (int i = 0; i < this.abilityIcons.sprites.Count; i++)
			{
				if (this.abilityIcons.sprites[i].sprite == this.spriteRen.sprite)
				{
					this.InitPickup(this.abilityIcons.sprites[i].associatedGameObject, this.abilityIcons.sprites[i].sprite, Vec2.up);
					break;
				}
			}
		}
		this.timeSinceAbilitySwap = Fix.Zero;
		this.prevVibrationPos = Vec2.zero;
	}

	// Token: 0x060005DC RID: 1500 RVA: 0x00041877 File Offset: 0x0003FA77
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.hitbox = base.GetComponent<DPhysicsCircle>();
		this.hitbox.RegisterCollisionCallback(this);
		this.body = base.GetComponent<BoplBody>();
	}

	// Token: 0x060005DD RID: 1501 RVA: 0x000418B0 File Offset: 0x0003FAB0
	private void Update()
	{
		Fix value = (this.timeSinceAbilitySwap + this.SwapAbilityPeriod - this.animTimingOffset) % this.SwapAbilityPeriod;
		Debug.DrawLine(Vector3.zero, Vector3.right * (float)this.timeSinceAbilitySwap, Color.red);
		Debug.DrawLine(Vector3.up, Vector3.up + Vector3.right * (float)value, Color.magenta);
	}

	// Token: 0x060005DE RID: 1502 RVA: 0x00041934 File Offset: 0x0003FB34
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (GameTime.IsTimeStopped())
		{
			this.body.velocity = Vec2.zero;
		}
		else
		{
			this.timePassed += simDeltaTime;
			this.timeSinceAbilitySwap += simDeltaTime;
		}
		if (this.timePassed >= this.disabledSeconds && !this.hitbox.enabled)
		{
			this.hitbox.enabled = true;
			Color color = this.spriteRen.color;
			color.a = 1f;
			this.spriteRen.color = color;
		}
		if (this.timeSinceAbilitySwap > this.SwapAbilityPeriod)
		{
			this.timeSinceAbilitySwap = Fix.Zero;
			this.SwapToRandomAbility();
		}
		Fix t = (this.timeSinceAbilitySwap + this.SwapAbilityPeriod - this.animTimingOffset) % this.SwapAbilityPeriod;
		Fix value = this.scaleAnimOnAbilitySwap.Evaluate(t);
		float num = (float)this.body.Scale + (float)value;
		base.transform.localScale = new Vector3(num, num, 1f);
		if ((this.timeSinceAbilitySwap + this.SwapAbilityPeriod - this.vibrateTimingOffset) % this.SwapAbilityPeriod > this.SwapAbilityPeriod - this.vibrationDuration)
		{
			this.body.position -= this.prevVibrationPos;
			this.prevVibrationPos = Updater.RandomInsideUnitCircle() * this.vibrationStr;
			this.body.position += this.prevVibrationPos;
		}
		Fix fix = this.body.position.y - (Constants.isSpaceLevel ? ((Fix)(-1000L)) : Constants.WATER_HEIGHT);
		RaycastInformation raycastInformation = DetPhysics.Get().RaycastToClosestRoundedRect(this.hitbox.position, Vec2.down, (Fix)10000000L);
		if (raycastInformation)
		{
			fix = raycastInformation.nearDist;
		}
		if (fix < (Fix)0.5)
		{
			this.body.velocity *= (Fix)0.95;
		}
		Fix y = Fix.Max(fix, Fix.One);
		Fix s = Fix.Sin(Updater.SimTimeSinceLevelLoaded * this.wobbleSpeed) * this.wobbleAmount;
		this.body.velocity += Vec2.down * this.gravity * simDeltaTime;
		this.body.AddForce(s * Vec2.up + Vec2.up * (this.UpForce / y), ForceMode2D.Force);
	}

	// Token: 0x060005DF RID: 1503 RVA: 0x00041C18 File Offset: 0x0003FE18
	public void SwapToRandomAbility()
	{
		NamedSprite randomAbilityPrefab = RandomAbility.GetRandomAbilityPrefab(this.abilityIcons, this.abilityIcons_demo, this.spriteRen.sprite);
		this.spriteRen.sprite = randomAbilityPrefab.sprite;
		this.abilityPrefab = randomAbilityPrefab.associatedGameObject;
	}

	// Token: 0x060005E0 RID: 1504 RVA: 0x00041C60 File Offset: 0x0003FE60
	public void InitPickup(GameObject abilityPrefab, Sprite playerIcon, Vec2 launchDirection)
	{
		this.abilityPrefab = abilityPrefab;
		this.spriteRen.sprite = playerIcon;
		if (this.hitbox.manuallyCallInit)
		{
			this.hitbox.ManualInit();
		}
		this.hitbox.enabled = false;
		Color color = this.spriteRen.color;
		color.a = 0.75f;
		this.spriteRen.color = color;
		this.body.AddForce(launchDirection * this.launchForce, ForceMode2D.Impulse);
	}

	// Token: 0x060005E1 RID: 1505 RVA: 0x00041CE0 File Offset: 0x0003FEE0
	public void OnCollide(CollisionInformation collision)
	{
		if (collision.layer != LayerMask.NameToLayer("weapon"))
		{
			SlimeController component = collision.colliderPP.fixTrans.GetComponent<SlimeController>();
			if (component)
			{
				AbilityMonoBehaviour component2 = FixTransform.InstantiateFixed(this.abilityPrefab, Vec2.zero, Fix.Zero).GetComponent<AbilityMonoBehaviour>();
				component.AddAdditionalAbility(component2, this.spriteRen.sprite, this.abilityPrefab);
				Updater.DestroyFix(base.gameObject);
			}
		}
	}

	// Token: 0x04000775 RID: 1909
	public Fix UpForce = Fix.One;

	// Token: 0x04000776 RID: 1910
	private SpriteRenderer spriteRen;

	// Token: 0x04000777 RID: 1911
	private DPhysicsCircle hitbox;

	// Token: 0x04000778 RID: 1912
	private BoplBody body;

	// Token: 0x04000779 RID: 1913
	private GameObject abilityPrefab;

	// Token: 0x0400077A RID: 1914
	public NamedSpriteList abilityIcons;

	// Token: 0x0400077B RID: 1915
	public NamedSpriteList abilityIcons_demo;

	// Token: 0x0400077C RID: 1916
	public Fix wobbleSpeed = (Fix)10L;

	// Token: 0x0400077D RID: 1917
	public Fix hoverHeight = (Fix)0.1f;

	// Token: 0x0400077E RID: 1918
	public Fix wobbleAmount = (Fix)3L;

	// Token: 0x0400077F RID: 1919
	public Fix launchForce = (Fix)1000f;

	// Token: 0x04000780 RID: 1920
	public Fix disabledSeconds = (Fix)1f;

	// Token: 0x04000781 RID: 1921
	private Fix timePassed;

	// Token: 0x04000782 RID: 1922
	public Fix SwapAbilityPeriod = (Fix)10L;

	// Token: 0x04000783 RID: 1923
	private Fix timeSinceAbilitySwap;

	// Token: 0x04000784 RID: 1924
	public bool initSelf;

	// Token: 0x04000785 RID: 1925
	public AnimationCurveFixed scaleAnimOnAbilitySwap;

	// Token: 0x04000786 RID: 1926
	public Fix vibrationStr;

	// Token: 0x04000787 RID: 1927
	public Fix vibrationDuration;

	// Token: 0x04000788 RID: 1928
	public Fix animTimingOffset;

	// Token: 0x04000789 RID: 1929
	public Fix vibrateTimingOffset;

	// Token: 0x0400078A RID: 1930
	private Vec2 prevVibrationPos;

	// Token: 0x0400078B RID: 1931
	public Fix gravity = (Fix)40L;

	// Token: 0x0400078C RID: 1932
	public Fix pushAwayFromOtherWeaponsStr;
}
