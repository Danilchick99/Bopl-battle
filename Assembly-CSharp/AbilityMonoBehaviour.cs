using System;
using BoplFixedMath;

// Token: 0x020000A8 RID: 168
public abstract class AbilityMonoBehaviour : MonoUpdatable
{
	// Token: 0x06000647 RID: 1607
	public abstract void EnterAbility(PlayerInfo playerInfo, Action<AbilityExitInfo> onExitAbility);

	// Token: 0x06000648 RID: 1608
	public abstract void ExitAbility(AbilityExitInfo info);

	// Token: 0x06000649 RID: 1609
	public abstract Fix GetCooldown();

	// Token: 0x0600064A RID: 1610
	public abstract bool IsInstant();

	// Token: 0x0600064B RID: 1611
	public abstract bool IsCastable(Player player);

	// Token: 0x17000071 RID: 113
	// (get) Token: 0x0600064C RID: 1612
	public abstract bool IsRope { get; }

	// Token: 0x17000072 RID: 114
	// (get) Token: 0x0600064D RID: 1613
	public abstract bool CooldownStoppedDuringTimeStop { get; }

	// Token: 0x17000073 RID: 115
	// (get) Token: 0x0600064E RID: 1614
	public abstract bool IgnoreNextCooldown { get; }

	// Token: 0x0600064F RID: 1615
	public abstract void UpdateCooldowns(PlayerBody playerBody);

	// Token: 0x06000650 RID: 1616
	public abstract PlayerCollision GetPlayerCollision();

	// Token: 0x06000651 RID: 1617
	public abstract SlimeController GetSlimeController();

	// Token: 0x040007FD RID: 2045
	public bool OnlyCastableOnGround;
}
