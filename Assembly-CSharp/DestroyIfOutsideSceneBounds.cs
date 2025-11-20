using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000097 RID: 151
public class DestroyIfOutsideSceneBounds : MonoUpdatable
{
	// Token: 0x060005CB RID: 1483 RVA: 0x00040F8D File Offset: 0x0003F18D
	public override void Init()
	{
	}

	// Token: 0x060005CC RID: 1484 RVA: 0x00040F8F File Offset: 0x0003F18F
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x060005CD RID: 1485 RVA: 0x00040FA4 File Offset: 0x0003F1A4
	private void ColorIfPlayerObject(bool UsePlayerMaterialForXEffect, ref GameObject inst)
	{
		if (UsePlayerMaterialForXEffect)
		{
			IPlayerIdHolder component = base.GetComponent<IPlayerIdHolder>();
			if (component != null)
			{
				SpriteRenderer component2 = inst.GetComponent<SpriteRenderer>();
				if (component2 != null)
				{
					component2.material = component.GetPlayerMaterial();
				}
			}
		}
	}

	// Token: 0x060005CE RID: 1486 RVA: 0x00040FDC File Offset: 0x0003F1DC
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (!Constants.isSpaceLevel && this.DestroyIfTooFarY && this.fixTrans.position.y < SceneBounds.WaterHeight)
		{
			if (this.DownEffect != null)
			{
				Vec2 pos = this.fixTrans.position + this.DownEffect.GetComponent<FixTransform>().position;
				pos.y = SceneBounds.WaterHeight - (Fix)1.47f * this.fixTrans.Scale;
				GameObject gameObject = FixTransform.InstantiateFixed(this.DownEffect, pos);
				gameObject.transform.localScale *= (float)this.fixTrans.Scale;
				this.ColorIfPlayerObject(this.UsePlayerMaterialForDownEffect, ref gameObject);
			}
			this.selfDestruct();
			return;
		}
		if (Constants.isSpaceLevel && this.DestroyIfTooFarY && this.fixTrans.position.y < SceneBounds.Camera_YMin)
		{
			if (this.UpEffect != null)
			{
				Vec2 pos2 = this.fixTrans.position + this.UpEffect.GetComponent<FixTransform>().position;
				pos2.y = SceneBounds.Camera_YMin;
				GameObject gameObject2 = FixTransform.InstantiateFixed(this.UpEffect, pos2);
				this.ColorIfPlayerObject(this.UsePlayerMaterialForUpEffect, ref gameObject2);
			}
			this.selfDestruct();
			return;
		}
		if (!this.DoNotDestroyUp && this.DestroyIfTooFarY && this.fixTrans.position.y > SceneBounds.BlastZone_YMax)
		{
			if (this.UpEffect != null)
			{
				Vec2 pos3 = this.fixTrans.position + this.UpEffect.GetComponent<FixTransform>().position;
				pos3.y = SceneBounds.BlastZone_YMax;
				GameObject gameObject3 = FixTransform.InstantiateFixed(this.UpEffect, pos3);
				this.ColorIfPlayerObject(this.UsePlayerMaterialForUpEffect, ref gameObject3);
			}
			this.selfDestruct();
			return;
		}
		if (this.DestroyIfTooFarX && (this.fixTrans.position.x < SceneBounds.BlastZone_XMin || this.fixTrans.position.x > SceneBounds.BlastZone_XMax))
		{
			if (this.XEffect != null)
			{
				Vec2 vec = this.fixTrans.position;
				if (this.fixTrans.position.x < SceneBounds.BlastZone_XMin)
				{
					vec.x = SceneBounds.BlastZone_XMin;
				}
				else
				{
					vec.x = SceneBounds.BlastZone_XMax;
				}
				vec += this.XEffect.GetComponent<FixTransform>().position;
				GameObject gameObject4 = FixTransform.InstantiateFixed(this.XEffect, vec);
				this.ColorIfPlayerObject(this.UsePlayerMaterialForXEffect, ref gameObject4);
			}
			this.selfDestruct();
			return;
		}
	}

	// Token: 0x060005CF RID: 1487 RVA: 0x000412B4 File Offset: 0x0003F4B4
	private void selfDestruct()
	{
		if (LayerMask.NameToLayer("Projectile") == base.gameObject.layer || LayerMask.NameToLayer("item") == base.gameObject.layer)
		{
			Updater.DestroyFix(base.gameObject);
			return;
		}
		IPlayerIdHolder component = base.GetComponent<IPlayerIdHolder>();
		if (component != null)
		{
			IAbilityComponent component2 = base.GetComponent<IAbilityComponent>();
			if (component2 != null)
			{
				component2.ExitAbility(new AbilityExitInfo
				{
					position = this.fixTrans.position,
					isDead = true,
					killerId = Constants.ENVIRONMENTAL_PLAYER_ID
				});
				return;
			}
			int playerId = component.GetPlayerId();
			Player player = PlayerHandler.Get().GetPlayer(playerId);
			PlayerCollision component3 = base.GetComponent<PlayerCollision>();
			if (component3 != null)
			{
				component3.killPlayer(Constants.ENVIRONMENTAL_PLAYER_ID, false, true, CauseOfDeath.Accident);
				return;
			}
			if (player != null)
			{
				player.Kill(Constants.ENVIRONMENTAL_PLAYER_ID, (long)Updater.SimulationTicks, CauseOfDeath.Accident);
			}
		}
		Updater.DestroyFix(base.gameObject);
	}

	// Token: 0x060005D0 RID: 1488 RVA: 0x000413A0 File Offset: 0x0003F5A0
	private void OnDrawGizmosSelected()
	{
		Vector3 vector = new Vector2((float)SceneBounds.BlastZone_XMin, (float)SceneBounds.BlastZone_YMax);
		Vector3 vector2 = new Vector2((float)SceneBounds.BlastZone_XMax, (float)SceneBounds.BlastZone_YMax);
		Vector3 vector3 = new Vector2((float)SceneBounds.BlastZone_XMin, (float)SceneBounds.WaterHeight);
		Vector3 vector4 = new Vector2((float)SceneBounds.BlastZone_XMax, (float)SceneBounds.WaterHeight);
		Gizmos.DrawLine(vector, vector3);
		Gizmos.DrawLine(vector3, vector4);
		Gizmos.DrawLine(vector4, vector2);
		Gizmos.DrawLine(vector2, vector);
	}

	// Token: 0x04000763 RID: 1891
	public bool DestroyIfTooFarX;

	// Token: 0x04000764 RID: 1892
	public bool DestroyIfTooFarY = true;

	// Token: 0x04000765 RID: 1893
	public bool DoNotDestroyUp;

	// Token: 0x04000766 RID: 1894
	public GameObject XEffect;

	// Token: 0x04000767 RID: 1895
	public GameObject UpEffect;

	// Token: 0x04000768 RID: 1896
	public GameObject DownEffect;

	// Token: 0x04000769 RID: 1897
	public bool UsePlayerMaterialForXEffect;

	// Token: 0x0400076A RID: 1898
	public bool UsePlayerMaterialForUpEffect;

	// Token: 0x0400076B RID: 1899
	public bool UsePlayerMaterialForDownEffect;

	// Token: 0x0400076C RID: 1900
	private FixTransform fixTrans;
}
