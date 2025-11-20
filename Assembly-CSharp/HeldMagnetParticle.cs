using System;
using UnityEngine;

// Token: 0x02000014 RID: 20
public class HeldMagnetParticle : MonoBehaviour
{
	// Token: 0x06000081 RID: 129 RVA: 0x00007F03 File Offset: 0x00006103
	private void Awake()
	{
		this.particle = base.GetComponent<ParticleSystem>();
		this.particle_child = base.transform.GetChild(0).GetComponent<ParticleSystem>();
		base.enabled = false;
		this.isUpdating = false;
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00007F38 File Offset: 0x00006138
	public void SetRenderer(SpriteRenderer spriteRen)
	{
		this.particle.shape.spriteRenderer = spriteRen;
		this.particle_child.shape.spriteRenderer = spriteRen;
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00007F6D File Offset: 0x0000616D
	public void DelayedStop()
	{
		if (base.enabled || !this.particle.isPlaying || this.particle.isStopped)
		{
			return;
		}
		this.timer = this.particleStopDelay;
		base.enabled = true;
		this.isUpdating = true;
	}

	// Token: 0x06000084 RID: 132 RVA: 0x00007FAC File Offset: 0x000061AC
	public void reset()
	{
		this.timer = -1f;
		base.enabled = false;
		this.isUpdating = false;
		this.particle.shape.enabled = true;
		this.particle_child.shape.enabled = true;
		this.particle.Stop();
		this.particle_child.Stop();
	}

	// Token: 0x06000085 RID: 133 RVA: 0x00008010 File Offset: 0x00006210
	public void SetScale(float invScale, float shapeScaleMultiplier)
	{
		this.particle.shape.scale = Vector3.one * invScale * shapeScaleMultiplier;
		this.particle_child.shape.scale = Vector3.one * invScale * shapeScaleMultiplier;
		ParticleSystem.MainModule main = this.particle.main;
		main.startSizeX = 2.15f * invScale;
		main.startSizeY = 2.5f * invScale;
		this.particle_child.main.startSize = 2.5f * invScale;
	}

	// Token: 0x06000086 RID: 134 RVA: 0x000080B8 File Offset: 0x000062B8
	public void Update()
	{
		if (this.particle.shape.spriteRenderer == null)
		{
			this.particle.shape.enabled = false;
			this.particle_child.shape.enabled = false;
			this.particle.Stop();
			this.particle_child.Stop();
			base.enabled = false;
			this.isUpdating = false;
			this.timer = -1f;
		}
		if (this.isUpdating)
		{
			bool flag = this.timer > 0f;
			this.timer -= Time.deltaTime;
			bool flag2 = this.timer > 0f;
			if (flag && !flag2)
			{
				this.particle.Stop();
				this.particle_child.Stop();
				this.isUpdating = false;
			}
		}
	}

	// Token: 0x040000F1 RID: 241
	[NonSerialized]
	public ParticleSystem particle;

	// Token: 0x040000F2 RID: 242
	[NonSerialized]
	public ParticleSystem particle_child;

	// Token: 0x040000F3 RID: 243
	public float particleStopDelay;

	// Token: 0x040000F4 RID: 244
	private float timer = -1f;

	// Token: 0x040000F5 RID: 245
	private bool isUpdating;
}
