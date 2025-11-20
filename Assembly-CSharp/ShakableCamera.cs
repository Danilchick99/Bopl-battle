using System;
using UnityEngine;

// Token: 0x0200015C RID: 348
public class ShakableCamera : MonoBehaviour
{
	// Token: 0x06000C02 RID: 3074 RVA: 0x0006EA2D File Offset: 0x0006CC2D
	private void Start()
	{
		this.trauma = 0f;
	}

	// Token: 0x06000C03 RID: 3075 RVA: 0x0006EA3A File Offset: 0x0006CC3A
	public float GetTrauma()
	{
		return this.trauma;
	}

	// Token: 0x06000C04 RID: 3076 RVA: 0x0006EA42 File Offset: 0x0006CC42
	public void AddTrauma(float deltaTrauma)
	{
		this.trauma = Mathf.Min(this.maxTrauma, this.trauma + deltaTrauma);
	}

	// Token: 0x06000C05 RID: 3077 RVA: 0x0006EA5D File Offset: 0x0006CC5D
	public void AddMinTrauma(float minTrauma)
	{
		this.trauma = Mathf.Min(Mathf.Max(this.trauma, minTrauma), this.maxTrauma);
	}

	// Token: 0x06000C06 RID: 3078 RVA: 0x0006EA7C File Offset: 0x0006CC7C
	private void Update()
	{
		if (!this.settings.AllowScreenShake)
		{
			return;
		}
		this.trauma -= this.traumaDecayRate * Time.deltaTime;
		this.trauma = ((this.trauma < 0f) ? 0f : this.trauma);
		if (this.trauma == 0f)
		{
			base.transform.position = Vector3.zero;
			return;
		}
		this.shake = this.trauma * this.trauma;
		float x = 0f;
		float y = 0f;
		if (this.shakeX)
		{
			x = this.maxOffset * this.shake * (Mathf.PerlinNoise(Time.time * this.perlinSpeed, this.seed) - 0.5f) * 2f;
		}
		if (this.shakeY)
		{
			y = this.maxOffset * this.shake * (Mathf.PerlinNoise(Time.time * this.perlinSpeed, this.seed + 0.5f) - 0.5f) * 2f;
		}
		Vector3 position = new Vector3(x, y, 0f);
		base.transform.position = position;
	}

	// Token: 0x04000E73 RID: 3699
	private float trauma;

	// Token: 0x04000E74 RID: 3700
	public float traumaDecayRate = 0.6f;

	// Token: 0x04000E75 RID: 3701
	public float maxOffset = 1.5f;

	// Token: 0x04000E76 RID: 3702
	public float perlinSpeed = 16f;

	// Token: 0x04000E77 RID: 3703
	public float maxTrauma = 1f;

	// Token: 0x04000E78 RID: 3704
	public bool shakeX = true;

	// Token: 0x04000E79 RID: 3705
	public bool shakeY = true;

	// Token: 0x04000E7A RID: 3706
	public Settings settings;

	// Token: 0x04000E7B RID: 3707
	private float seed = 0.23f;

	// Token: 0x04000E7C RID: 3708
	private float shake;
}
