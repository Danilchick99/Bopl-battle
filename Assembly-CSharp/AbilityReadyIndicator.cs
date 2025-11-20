using System;
using UnityEngine;

// Token: 0x02000088 RID: 136
public class AbilityReadyIndicator : MonoBehaviour
{
	// Token: 0x0600055E RID: 1374 RVA: 0x0003E6A8 File Offset: 0x0003C8A8
	public void SetCooldownProgress(float pDone)
	{
		if (this.spriteRen != null)
		{
			this.spriteRen.material.SetFloat("_PercentDone", Mathf.Clamp01(pDone));
		}
	}

	// Token: 0x0600055F RID: 1375 RVA: 0x0003E6D4 File Offset: 0x0003C8D4
	public void SetSprite(Sprite sprite, bool isPrimarySprite = true)
	{
		if (isPrimarySprite)
		{
			this.overiddenSprite = sprite;
		}
		if (isPrimarySprite && !this.overidden)
		{
			this.spriteRen.sprite = sprite;
		}
		else if (!isPrimarySprite)
		{
			this.spriteRen.sprite = sprite;
		}
		Vector2 center = sprite.textureRect.center;
		center.x /= (float)sprite.texture.width;
		center.y /= (float)sprite.texture.height;
		this.spriteRen.material.SetVector("_SpriteCenter", center);
	}

	// Token: 0x06000560 RID: 1376 RVA: 0x0003E76C File Offset: 0x0003C96C
	public void UpdateOverriden(Sprite overrideSprite, bool shouldOverride)
	{
		if (shouldOverride && this.overidden && this.spriteRen.sprite != overrideSprite)
		{
			this.OverrideSprite(overrideSprite);
			return;
		}
		if (shouldOverride && !this.overidden)
		{
			this.OverrideSprite(overrideSprite);
			return;
		}
		if (!shouldOverride && this.overidden)
		{
			this.CancelOverridenSprite();
			return;
		}
		if (!shouldOverride)
		{
			bool flag = this.overidden;
		}
	}

	// Token: 0x06000561 RID: 1377 RVA: 0x0003E7CE File Offset: 0x0003C9CE
	public void OverrideSprite(Sprite sprite)
	{
		if (!this.overidden)
		{
			this.ResetAnimation();
			this.overidden = true;
			this.overiddenSprite = this.spriteRen.sprite;
		}
		this.SetSprite(sprite, false);
	}

	// Token: 0x06000562 RID: 1378 RVA: 0x0003E7FE File Offset: 0x0003C9FE
	public void CancelOverridenSprite()
	{
		this.overidden = false;
		if (this.overiddenSprite != null)
		{
			this.SetSprite(this.overiddenSprite, false);
		}
	}

	// Token: 0x06000563 RID: 1379 RVA: 0x0003E822 File Offset: 0x0003CA22
	public void ResetAnimation()
	{
		this.SecondsSinceReset = 0f;
	}

	// Token: 0x06000564 RID: 1380 RVA: 0x0003E830 File Offset: 0x0003CA30
	private void Awake()
	{
		if (this.spriteRen == null)
		{
			this.spriteRen = base.GetComponent<SpriteRenderer>();
		}
		base.transform.localScale = new Vector3(0.7f + this.extraScale, 0.7f + this.extraScale, 1f);
	}

	// Token: 0x06000565 RID: 1381 RVA: 0x0003E884 File Offset: 0x0003CA84
	public void Init()
	{
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.followTrans = base.GetComponent<FollowTransform>();
		this.followTrans.Init();
		if (this.spriteRen != null && this.spriteRen.sprite != null)
		{
			this.SetSprite(this.spriteRen.sprite, true);
		}
	}

	// Token: 0x06000566 RID: 1382 RVA: 0x0003E8E7 File Offset: 0x0003CAE7
	public void SetColor(Color c)
	{
		this.spriteRen.material.SetColor("_CircleColor", c);
	}

	// Token: 0x06000567 RID: 1383 RVA: 0x0003E900 File Offset: 0x0003CB00
	public void Update()
	{
		Color color = this.spriteRen.color;
		if (this.SecondsSinceReset < 10f)
		{
			float num = this.ResetSizeAnimation.Evaluate(this.SecondsSinceReset) + this.extraScale;
			base.transform.localScale = new Vector3(num, num, 1f);
			Color color2 = Color.Lerp(Color.white, this.ResetColor, this.ResetColorAnimation.Evaluate(this.SecondsSinceReset));
			color.r = color2.r;
			color.g = color2.g;
			color.b = color2.b;
			this.spriteRen.color = color;
		}
		else
		{
			base.transform.localScale = new Vector3(0.7f + this.extraScale, 0.7f + this.extraScale, 1f);
			color.r = 1f;
			color.g = 1f;
			color.b = 1f;
			this.spriteRen.color = color;
		}
		this.SecondsSinceReset += Time.deltaTime;
	}

	// Token: 0x06000568 RID: 1384 RVA: 0x0003EA21 File Offset: 0x0003CC21
	public void InstantlySyncTransform()
	{
		this.followTrans.AlignPositionInstantly();
	}

	// Token: 0x06000569 RID: 1385 RVA: 0x0003EA2E File Offset: 0x0003CC2E
	public SpriteRenderer GetSpriteRen()
	{
		return this.spriteRen;
	}

	// Token: 0x0600056A RID: 1386 RVA: 0x0003EA36 File Offset: 0x0003CC36
	public Sprite GetPrimarySprite()
	{
		if (this.overiddenSprite)
		{
			return this.overiddenSprite;
		}
		return this.spriteRen.sprite;
	}

	// Token: 0x0600056B RID: 1387 RVA: 0x0003EA57 File Offset: 0x0003CC57
	private void OnEnable()
	{
		if (this.followTrans != null)
		{
			this.followTrans.AlignPositionInstantly();
		}
		if (this.SecondsSinceReset > 0f)
		{
			this.SecondsSinceReset = 11f;
		}
	}

	// Token: 0x040006D9 RID: 1753
	public AnimationCurve ResetColorAnimation;

	// Token: 0x040006DA RID: 1754
	public Color ResetColor;

	// Token: 0x040006DB RID: 1755
	public AnimationCurve ResetSizeAnimation;

	// Token: 0x040006DC RID: 1756
	private float SecondsSinceReset = 10000f;

	// Token: 0x040006DD RID: 1757
	private Sprite overiddenSprite;

	// Token: 0x040006DE RID: 1758
	private bool overidden;

	// Token: 0x040006DF RID: 1759
	public float extraScale = 0.2f;

	// Token: 0x040006E0 RID: 1760
	private SpriteRenderer spriteRen;

	// Token: 0x040006E1 RID: 1761
	private FollowTransform followTrans;
}
