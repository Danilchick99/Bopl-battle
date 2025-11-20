using System;
using UnityEngine;

// Token: 0x0200008D RID: 141
public class AnimateWaveRing : MonoBehaviour
{
	// Token: 0x06000582 RID: 1410 RVA: 0x0003F180 File Offset: 0x0003D380
	private void Awake()
	{
		this.mat = base.GetComponent<SpriteRenderer>().material;
	}

	// Token: 0x06000583 RID: 1411 RVA: 0x0003F193 File Offset: 0x0003D393
	private void Start()
	{
		this.timePassed = 0f;
	}

	// Token: 0x06000584 RID: 1412 RVA: 0x0003F1A0 File Offset: 0x0003D3A0
	private void Update()
	{
		if (GameTime.IsTimeStopped())
		{
			return;
		}
		this.timePassed += Time.deltaTime;
		float value = this.animation.Evaluate(this.timePassed);
		this.mat.SetFloat("_Progress", value);
		if (this.selfDestruct && this.timePassed >= this.animation.Duration())
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x040006FA RID: 1786
	public AnimationCurve animation;

	// Token: 0x040006FB RID: 1787
	private Material mat;

	// Token: 0x040006FC RID: 1788
	private float timePassed;

	// Token: 0x040006FD RID: 1789
	public bool selfDestruct;
}
