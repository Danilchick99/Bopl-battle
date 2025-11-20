using System;
using UnityEngine;

// Token: 0x020000F4 RID: 244
public class AlphaFade : MonoBehaviour
{
	// Token: 0x060008FB RID: 2299 RVA: 0x0005A9C0 File Offset: 0x00058BC0
	private void Awake()
	{
		this.spriteRen = base.GetComponent<SpriteRenderer>();
	}

	// Token: 0x060008FC RID: 2300 RVA: 0x0005A9CE File Offset: 0x00058BCE
	private void Start()
	{
		this.timePassed = 0f;
	}

	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x060008FD RID: 2301 RVA: 0x0005A9DB File Offset: 0x00058BDB
	public bool IsDone
	{
		get
		{
			return this.isDone;
		}
	}

	// Token: 0x060008FE RID: 2302 RVA: 0x0005A9E4 File Offset: 0x00058BE4
	public void RestartAnimation()
	{
		this.timePassed = 0f;
		this.spriteRen.color = new Color(this.spriteRen.color.r, this.spriteRen.color.g, this.spriteRen.color.b, this.fadeAnimation.Evaluate(this.timePassed));
		this.isDone = false;
		base.enabled = true;
	}

	// Token: 0x060008FF RID: 2303 RVA: 0x0005AA5C File Offset: 0x00058C5C
	private void Update()
	{
		this.timePassed += Time.deltaTime;
		this.spriteRen.color = new Color(this.spriteRen.color.r, this.spriteRen.color.g, this.spriteRen.color.b, this.fadeAnimation.Evaluate(this.timePassed));
		if (this.timePassed >= this.fadeAnimation.keys[this.fadeAnimation.keys.Length - 1].time)
		{
			this.isDone = true;
			base.enabled = false;
			if (this.destroyWhenDone)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x04000B41 RID: 2881
	public AnimationCurve fadeAnimation;

	// Token: 0x04000B42 RID: 2882
	public bool destroyWhenDone;

	// Token: 0x04000B43 RID: 2883
	private SpriteRenderer spriteRen;

	// Token: 0x04000B44 RID: 2884
	private float timePassed;

	// Token: 0x04000B45 RID: 2885
	private bool isDone;
}
