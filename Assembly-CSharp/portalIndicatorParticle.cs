using System;
using UnityEngine;

// Token: 0x02000024 RID: 36
public class portalIndicatorParticle : MonoBehaviour
{
	// Token: 0x0600010D RID: 269 RVA: 0x0000C726 File Offset: 0x0000A926
	private void Awake()
	{
		this.particle = base.GetComponent<ParticleSystem>();
		this.scale = 1f;
	}

	// Token: 0x0600010E RID: 270 RVA: 0x0000C740 File Offset: 0x0000A940
	private void Update()
	{
		this.particle.shape.radius = this.animCurve.Evaluate(this.particle.time / this.particle.main.duration) * this.scale;
	}

	// Token: 0x0600010F RID: 271 RVA: 0x0000C791 File Offset: 0x0000A991
	public void SetScale(float s)
	{
		this.scale = s;
	}

	// Token: 0x040001B4 RID: 436
	private ParticleSystem particle;

	// Token: 0x040001B5 RID: 437
	private float scale;

	// Token: 0x040001B6 RID: 438
	public AnimationCurve animCurve;
}
