using System;
using UnityEngine;

// Token: 0x02000007 RID: 7
public class beamAfterEffect : MonoBehaviour
{
	// Token: 0x0600002C RID: 44 RVA: 0x00004640 File Offset: 0x00002840
	private void Awake()
	{
		this.spriteRen = base.GetComponent<SpriteRenderer>();
	}

	// Token: 0x0600002D RID: 45 RVA: 0x0000464E File Offset: 0x0000284E
	public void SetColors(Color orange, Color red)
	{
		this.red = red;
		this.orange = orange;
		this.Update();
	}

	// Token: 0x0600002E RID: 46 RVA: 0x00004664 File Offset: 0x00002864
	private void Update()
	{
		float value = this.anim.Evaluate(this.timePassed);
		this.spriteRen.material.SetFloat("_NoiseFreq", value);
		this.timePassed += (float)GameTime.PlayerTimeScale * Time.deltaTime;
		float num = this.timePassed / this.anim.Duration();
		this.spriteRen.color = Color.Lerp(this.orange, this.red, num);
		if (num >= 1f)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04000056 RID: 86
	public AnimationCurve anim;

	// Token: 0x04000057 RID: 87
	[NonSerialized]
	public SpriteRenderer spriteRen;

	// Token: 0x04000058 RID: 88
	private float timePassed;

	// Token: 0x04000059 RID: 89
	private Color red;

	// Token: 0x0400005A RID: 90
	private Color orange;
}
