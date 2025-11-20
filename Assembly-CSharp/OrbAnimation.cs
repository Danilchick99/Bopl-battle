using System;
using UnityEngine;

// Token: 0x02000023 RID: 35
public class OrbAnimation : MonoBehaviour
{
	// Token: 0x06000108 RID: 264 RVA: 0x0000C530 File Offset: 0x0000A730
	private void Awake()
	{
		this.hitbox = base.GetComponent<DPhysicsCircle>();
		this.explosion = base.GetComponent<Explosion>();
		this.particleStartRadius = this.particleOrange.shape.radius;
		this.particleStartSize = this.particleOrange.main.startSize.constant;
	}

	// Token: 0x06000109 RID: 265 RVA: 0x0000C590 File Offset: 0x0000A790
	public void SetColors(DetPhysics.BeamColors colors)
	{
		this.white.color = colors.white;
		this.orange.color = colors.orange;
		this.yellow.color = colors.yellow;
		this.red.color = colors.red;
		this.particleOrange.main.startColor = colors.orange;
		this.particleWhite.main.startColor = colors.white;
		if ((double)colors.white.r < 0.5 && (double)colors.white.g < 0.5 && (double)colors.white.b < 0.5)
		{
			this.white.sortingOrder = 10;
			return;
		}
		this.white.sortingOrder = 4;
	}

	// Token: 0x0600010A RID: 266 RVA: 0x0000C67C File Offset: 0x0000A87C
	public void SetOwnerId(int id)
	{
		this.explosion.PlayerOwnerId = id;
	}

	// Token: 0x0600010B RID: 267 RVA: 0x0000C68C File Offset: 0x0000A88C
	public void SetScale(float scale)
	{
		if (this.particleOrange == null)
		{
			return;
		}
		this.particleOrange.shape.radius = this.particleStartRadius * scale;
		this.particleWhite.shape.radius = this.particleStartRadius * scale;
		this.particleOrange.main.startSize = this.particleStartSize * scale;
		this.particleWhite.main.startSize = this.particleStartSize * scale;
	}

	// Token: 0x040001AA RID: 426
	public SpriteRenderer white;

	// Token: 0x040001AB RID: 427
	public SpriteRenderer orange;

	// Token: 0x040001AC RID: 428
	public SpriteRenderer yellow;

	// Token: 0x040001AD RID: 429
	public SpriteRenderer red;

	// Token: 0x040001AE RID: 430
	public ParticleSystem particleOrange;

	// Token: 0x040001AF RID: 431
	public ParticleSystem particleWhite;

	// Token: 0x040001B0 RID: 432
	[NonSerialized]
	public DPhysicsCircle hitbox;

	// Token: 0x040001B1 RID: 433
	private Explosion explosion;

	// Token: 0x040001B2 RID: 434
	private float particleStartRadius;

	// Token: 0x040001B3 RID: 435
	private float particleStartSize;
}
