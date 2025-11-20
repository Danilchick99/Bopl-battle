using System;

// Token: 0x02000067 RID: 103
public interface IGun
{
	// Token: 0x060003FE RID: 1022
	void Shoot(Vec2 firepoint, Vec2 direction, ref bool hasFired, int playerId, bool alreadyHitWater);
}
