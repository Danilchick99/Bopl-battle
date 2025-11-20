using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200016B RID: 363
public class TeleportedObjectEffect : MonoUpdatable
{
	// Token: 0x06000C67 RID: 3175 RVA: 0x00074915 File Offset: 0x00072B15
	public override void Init()
	{
	}

	// Token: 0x06000C68 RID: 3176 RVA: 0x00074918 File Offset: 0x00072B18
	public override void UpdateSim(Fix SimDeltaTime)
	{
		this.timePassed += SimDeltaTime * GameTime.PlayerTimeScale;
		if (this.timePassed > this.duration)
		{
			if (this.objectToReActivate != null && !this.objectToReActivate.IsDestroyed)
			{
				this.objectToReActivate.gameObject.SetActive(true);
				UnityEngine.Object.Instantiate<ParticleSystem>(this.spawnParticlePrefab, this.objectToReActivate.transform.position, Quaternion.identity);
			}
			Updater.DestroyFix(base.gameObject);
		}
		if (GameTime.IsTimeStopped())
		{
			return;
		}
		Vec2 u = Updater.RandomInsideUnitCircle() * this.strength;
		this.fixTrans.position -= this.prevShake;
		this.fixTrans.position += u;
		this.prevShake = u;
	}

	// Token: 0x06000C69 RID: 3177 RVA: 0x000749FF File Offset: 0x00072BFF
	public void Initialize(FixTransform alreadyTeleportedObject, SpriteRenderer objectRen)
	{
		this.objectToReActivate = alreadyTeleportedObject;
		base.transform.localScale = objectRen.transform.lossyScale;
	}

	// Token: 0x06000C6A RID: 3178 RVA: 0x00074A1E File Offset: 0x00072C1E
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x04000EE6 RID: 3814
	public Fix strength = Fix.One;

	// Token: 0x04000EE7 RID: 3815
	private Vec2 prevShake;

	// Token: 0x04000EE8 RID: 3816
	public ParticleSystem spawnParticlePrefab;

	// Token: 0x04000EE9 RID: 3817
	private Fix timePassed;

	// Token: 0x04000EEA RID: 3818
	public Fix duration;

	// Token: 0x04000EEB RID: 3819
	private FixTransform objectToReActivate;

	// Token: 0x04000EEC RID: 3820
	private FixTransform fixTrans;
}
