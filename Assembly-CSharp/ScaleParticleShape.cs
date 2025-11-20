using System;
using UnityEngine;

// Token: 0x0200002B RID: 43
public class ScaleParticleShape : MonoBehaviour
{
	// Token: 0x0600013C RID: 316 RVA: 0x0000E2A5 File Offset: 0x0000C4A5
	private void Awake()
	{
		this.particle = base.GetComponent<ParticleSystem>();
	}

	// Token: 0x0600013D RID: 317 RVA: 0x0000E2B4 File Offset: 0x0000C4B4
	private void Update()
	{
		this.particle.shape.scale = base.transform.lossyScale * this.ScalingSpeed;
	}

	// Token: 0x04000200 RID: 512
	public float ScalingSpeed = 1f;

	// Token: 0x04000201 RID: 513
	private ParticleSystem particle;
}
