using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200016A RID: 362
public class Teleport : MonoUpdatable
{
	// Token: 0x06000C60 RID: 3168 RVA: 0x0007457E File Offset: 0x0007277E
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.fixTrans = base.GetComponent<FixTransform>();
		this.instantAbility = base.GetComponent<InstantAbility>();
	}

	// Token: 0x06000C61 RID: 3169 RVA: 0x000745A0 File Offset: 0x000727A0
	public void CastAbility()
	{
		Fix scale = PlayerHandler.Get().GetPlayer(this.instantAbility.GetPlayerId()).Scale;
		if (this.teleportIndicator == null || this.teleportIndicator.IsDestroyed)
		{
			AudioManager.Get().Play("swapIndicator");
			this.instantAbility.ignoreNextCooldown = true;
			this.teleportIndicator = FixTransform.InstantiateFixed<TeleportIndicator>(this.tpiPrefab, this.fixTrans.position + Vec2.up * this.upCastOffset);
			this.teleportIndicator.SetParticleColor(this.instantAbility.GetPlayerMaterial().GetColor("_ShadowColor"));
			this.teleportIndicator.SetScale(scale);
			this.teleportIndicator.ownerId = this.instantAbility.GetPlayerId();
			UnityEngine.Object.Instantiate<ParticleSystem>(this.onSpawnIndicatorParticlePrefab, (Vector3)this.fixTrans.position, Quaternion.identity).GetComponent<portalIndicatorParticle>().SetScale((float)scale);
			return;
		}
		this.instantAbility.ignoreNextCooldown = false;
		AudioManager.Get().Play("swap");
		this.teleportIndicator.TeleportEveryoneLaterThisFrame(this.fixTrans.position, this.radius);
		Teleport.UpdateParticleScale(UnityEngine.Object.Instantiate<ParticleSystem>(this.onCastParticlePrefabSmall, (Vector3)this.fixTrans.position, Quaternion.identity), scale, Fix.One);
		UnityEngine.Object.Instantiate<ParticleSystem>(this.onCastParticlePrefab, this.teleportIndicator.transform.position, Quaternion.identity).GetComponent<portalIndicatorParticle>().SetScale((float)scale);
		Vector3 vector = this.teleportIndicator.transform.position - (Vector3)this.fixTrans.position;
		if (vector.sqrMagnitude > this.minSqrDistanceForLineDrawing)
		{
			ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = UnityEngine.Object.Instantiate<ParticleSystem>(this.betweenPortalsParticlePrefab, (Vector3)this.fixTrans.position, Quaternion.identity).velocityOverLifetime;
			velocityOverLifetime.orbitalOffsetX = vector.x;
			velocityOverLifetime.orbitalOffsetY = vector.y;
			float num = 0.25f;
			velocityOverLifetime.radial = -vector.magnitude / num;
		}
		Vector3 vector2 = this.teleportIndicator.transform.position - (Vector3)this.fixTrans.position;
		if (vector2.sqrMagnitude > this.minSqrDistanceForLineDrawing)
		{
			ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime2 = UnityEngine.Object.Instantiate<ParticleSystem>(this.betweenPortalsParticlePrefab, this.teleportIndicator.transform.position, Quaternion.identity).velocityOverLifetime;
			velocityOverLifetime2.orbitalOffsetX = vector2.x;
			velocityOverLifetime2.orbitalOffsetY = vector2.y;
			float num2 = 0.25f;
			velocityOverLifetime2.radial = vector2.magnitude / num2;
		}
	}

	// Token: 0x06000C62 RID: 3170 RVA: 0x00074874 File Offset: 0x00072A74
	public static void UpdateParticleScale(ParticleSystem particle, Fix scale, Fix prevScale)
	{
		if (scale != prevScale)
		{
			Fix value = scale / prevScale;
			ParticleSystem particleSystem = particle;
			while (particleSystem != null)
			{
				ParticleSystem.ShapeModule shape = particleSystem.shape;
				shape.radius *= (float)value;
				if (particleSystem.transform.childCount > 0)
				{
					particleSystem = particleSystem.transform.GetChild(0).GetComponent<ParticleSystem>();
				}
				else
				{
					particleSystem = null;
				}
			}
		}
	}

	// Token: 0x06000C63 RID: 3171 RVA: 0x000748E0 File Offset: 0x00072AE0
	private void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere(base.transform.position, (float)this.radius);
	}

	// Token: 0x06000C64 RID: 3172 RVA: 0x000748FE File Offset: 0x00072AFE
	public override void Init()
	{
	}

	// Token: 0x06000C65 RID: 3173 RVA: 0x00074900 File Offset: 0x00072B00
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x04000EDB RID: 3803
	private InstantAbility instantAbility;

	// Token: 0x04000EDC RID: 3804
	private FixTransform fixTrans;

	// Token: 0x04000EDD RID: 3805
	public Fix upCastOffset;

	// Token: 0x04000EDE RID: 3806
	public float minSqrDistanceForLineDrawing = 10f;

	// Token: 0x04000EDF RID: 3807
	public Fix radius;

	// Token: 0x04000EE0 RID: 3808
	public TeleportIndicator tpiPrefab;

	// Token: 0x04000EE1 RID: 3809
	private TeleportIndicator teleportIndicator;

	// Token: 0x04000EE2 RID: 3810
	public ParticleSystem onCastParticlePrefab;

	// Token: 0x04000EE3 RID: 3811
	public ParticleSystem onSpawnIndicatorParticlePrefab;

	// Token: 0x04000EE4 RID: 3812
	public ParticleSystem onCastParticlePrefabSmall;

	// Token: 0x04000EE5 RID: 3813
	public ParticleSystem betweenPortalsParticlePrefab;
}
