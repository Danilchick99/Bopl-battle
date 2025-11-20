using System;
using UnityEngine;

// Token: 0x02000004 RID: 4
public class AnimatorChild : MonoBehaviour
{
	// Token: 0x0600000B RID: 11 RVA: 0x0000237D File Offset: 0x0000057D
	private void Awake()
	{
		this.spriteAnim = base.transform.GetComponentInParent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
	}

	// Token: 0x0600000C RID: 12 RVA: 0x0000239C File Offset: 0x0000059C
	private void Update()
	{
		if (this.spriteAnim.childAnimationSuffix == null)
		{
			return;
		}
		string animationName = this.animationNamePrefix + this.spriteAnim.childAnimationSuffix;
		int num = this.spriteAnim.CurrentSpriteIndex();
		SpriteFrame[] animation = this.data.GetAnimation(animationName);
		this.spriteRen.sprite = animation[num].sprite;
	}

	// Token: 0x0400000D RID: 13
	public AnimationData data;

	// Token: 0x0400000E RID: 14
	public string animationNamePrefix;

	// Token: 0x0400000F RID: 15
	private SpriteAnimator spriteAnim;

	// Token: 0x04000010 RID: 16
	private SpriteRenderer spriteRen;
}
