using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000034 RID: 52
[RequireComponent(typeof(SpriteAnimator))]
public class PlayAnimation : MonoUpdatable
{
	// Token: 0x0600015B RID: 347 RVA: 0x0000F0CD File Offset: 0x0000D2CD
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
	}

	// Token: 0x0600015C RID: 348 RVA: 0x0000F0D5 File Offset: 0x0000D2D5
	private void SelfDestruct()
	{
		Updater.DestroyFix(base.gameObject);
	}

	// Token: 0x0600015D RID: 349 RVA: 0x0000F0E4 File Offset: 0x0000D2E4
	public override void Init()
	{
		SpriteAnimator component = base.GetComponent<SpriteAnimator>();
		if (this.SelfDestructOnAnimationEnd)
		{
			component.beginAnimThenDoAction(this.data.GetAnimation(this.animationToPlay), new Action(this.SelfDestruct));
		}
		else if (this.SelfDeactivateOnAnimationEnd)
		{
			component.beginAnimThenDoAction(this.data.GetAnimation(this.animationToPlay), delegate
			{
				base.gameObject.SetActive(false);
			});
		}
		else if (!string.IsNullOrEmpty(this.animationOnEnd))
		{
			component.beginAnimThenPlayAnim(this.data.GetAnimation(this.animationToPlay), this.data.GetAnimation(this.animationOnEnd));
		}
		else
		{
			component.beginAnimation(this.data.GetAnimation(this.animationToPlay));
		}
		component.childAnimationSuffix = string.Empty;
	}

	// Token: 0x0600015E RID: 350 RVA: 0x0000F1AB File Offset: 0x0000D3AB
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x0600015F RID: 351 RVA: 0x0000F1AD File Offset: 0x0000D3AD
	public override bool IsEnabled()
	{
		return false;
	}

	// Token: 0x04000228 RID: 552
	public string animationToPlay;

	// Token: 0x04000229 RID: 553
	public string animationOnEnd;

	// Token: 0x0400022A RID: 554
	public AnimationData data;

	// Token: 0x0400022B RID: 555
	public bool SelfDestructOnAnimationEnd;

	// Token: 0x0400022C RID: 556
	public bool SelfDeactivateOnAnimationEnd;
}
