using System;
using BoplFixedMath;

// Token: 0x020000A9 RID: 169
public interface IAbilityComponent
{
	// Token: 0x06000653 RID: 1619
	void OnEnterAbility();

	// Token: 0x06000654 RID: 1620
	void ExitAbility(AbilityExitInfo info);

	// Token: 0x06000655 RID: 1621
	void OnScaleChanged(Fix scaleMultiplier);
}
