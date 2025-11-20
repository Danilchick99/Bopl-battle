using System;
using UnityEngine;

// Token: 0x02000063 RID: 99
public class DarknessAura : MonoBehaviour
{
	// Token: 0x060003DE RID: 990 RVA: 0x0002AF39 File Offset: 0x00029139
	private void Start()
	{
		this.localTime = 0f;
		this.AnimateEffects();
		base.transform.localScale = new Vector3(1f, 1f, 1f);
	}

	// Token: 0x060003DF RID: 991 RVA: 0x0002AF6B File Offset: 0x0002916B
	private void Update()
	{
		this.localTime += Time.deltaTime;
		this.AnimateEffects();
	}

	// Token: 0x060003E0 RID: 992 RVA: 0x0002AF85 File Offset: 0x00029185
	public void RestartEffects()
	{
		this.localTime = 0f;
		this.AnimateEffects();
		this.TimeSetUnstable = float.MaxValue;
		base.transform.localScale = new Vector3(1f, 1f, 1f);
	}

	// Token: 0x060003E1 RID: 993 RVA: 0x0002AFC4 File Offset: 0x000291C4
	private void AnimateEffects()
	{
		this.redGlow.material.SetFloat("_AffectRadius", this.RedGlowAnimation.Evaluate(this.localTime));
		this.blackGlow.material.SetFloat("_AffectRadius", this.BlackGlowAnimation.Evaluate(this.localTime));
		this.blackStreams.material.SetFloat("_AffectRadius", this.BlackStreamsAnimation.Evaluate(this.localTime));
		float num = 1f;
		if (this.RedGlowAnimation != null && this.RedGlowAnimation.keys.Length >= 1)
		{
			num = this.RedGlowAnimation.keys[this.RedGlowAnimation.keys.Length - 1].time;
		}
		Color color = this.OrangeFlare.color;
		color.a = this.OrangeFlareAnimation.Evaluate(this.localTime);
		this.OrangeFlare.color = color;
		this.character.color = Color.Lerp(Color.white, this.TargetColor, this.localTime / num);
		Color color2 = this.BlackFade.color;
		color2.a = Mathf.Lerp(this.BlackFadeAlphaFrom, this.BlackFadeAlphaTo, this.localTime / this.BlackFadeAnimTime);
		this.BlackFade.color = color2;
		if (this.TimeSetUnstable < this.localTime)
		{
			float num2 = this.UnstableScale.Evaluate(this.localTime - this.TimeSetUnstable);
			base.transform.localScale = new Vector3(num2, num2, base.transform.localScale.z);
		}
	}

	// Token: 0x060003E2 RID: 994 RVA: 0x0002B15F File Offset: 0x0002935F
	public void StartUnstableAnimation(bool isUnstable)
	{
		if (isUnstable)
		{
			this.TimeSetUnstable = this.localTime;
			return;
		}
		this.TimeSetUnstable = float.MaxValue;
	}

	// Token: 0x060003E3 RID: 995 RVA: 0x0002B17C File Offset: 0x0002937C
	public void ExitEffect()
	{
		this.character.color = Color.white;
		Vector3 position = base.transform.position + this.BlackSpherePrefab.transform.position;
		UnityEngine.Object.Instantiate<SpriteRenderer>(this.BlackBorderPrefab, position, Quaternion.identity);
		UnityEngine.Object.Instantiate<SpriteRenderer>(this.BlackSpherePrefab, position, Quaternion.identity);
	}

	// Token: 0x060003E4 RID: 996 RVA: 0x0002B1E0 File Offset: 0x000293E0
	public void CancelEffect()
	{
		this.character.color = Color.white;
		Vector3 position = base.transform.position + this.BlackSpherePrefab.transform.position;
		UnityEngine.Object.Instantiate<SpriteRenderer>(this.ExitEffectPrefab, position, Quaternion.identity);
	}

	// Token: 0x04000416 RID: 1046
	public SpriteRenderer redGlow;

	// Token: 0x04000417 RID: 1047
	public SpriteRenderer blackGlow;

	// Token: 0x04000418 RID: 1048
	public SpriteRenderer blackStreams;

	// Token: 0x04000419 RID: 1049
	public SpriteRenderer BlackFade;

	// Token: 0x0400041A RID: 1050
	public SpriteRenderer OrangeFlare;

	// Token: 0x0400041B RID: 1051
	public Color TargetColor;

	// Token: 0x0400041C RID: 1052
	public SpriteRenderer character;

	// Token: 0x0400041D RID: 1053
	public SpriteRenderer BlackBorderPrefab;

	// Token: 0x0400041E RID: 1054
	public SpriteRenderer BlackSpherePrefab;

	// Token: 0x0400041F RID: 1055
	public SpriteRenderer ExitEffectPrefab;

	// Token: 0x04000420 RID: 1056
	public AnimationCurve RedGlowAnimation;

	// Token: 0x04000421 RID: 1057
	public AnimationCurve BlackGlowAnimation;

	// Token: 0x04000422 RID: 1058
	public AnimationCurve BlackStreamsAnimation;

	// Token: 0x04000423 RID: 1059
	public AnimationCurve OrangeFlareAnimation;

	// Token: 0x04000424 RID: 1060
	public AnimationCurve UnstableScale;

	// Token: 0x04000425 RID: 1061
	public float BlackFadeAlphaFrom;

	// Token: 0x04000426 RID: 1062
	public float BlackFadeAlphaTo;

	// Token: 0x04000427 RID: 1063
	public float BlackFadeAnimTime = 3f;

	// Token: 0x04000428 RID: 1064
	private float TimeSetUnstable;

	// Token: 0x04000429 RID: 1065
	private float localTime;

	// Token: 0x0400042A RID: 1066
	private const string property = "_AffectRadius";

	// Token: 0x0400042B RID: 1067
	public float maxAffectRadius = 1f;
}
