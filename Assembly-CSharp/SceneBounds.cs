using System;
using BoplFixedMath;

// Token: 0x0200015B RID: 347
public static class SceneBounds
{
	// Token: 0x170000EC RID: 236
	// (get) Token: 0x06000BFE RID: 3070 RVA: 0x0006E8BA File Offset: 0x0006CABA
	public static Fix WaterHeight
	{
		get
		{
			if (!Constants.isSpaceLevel)
			{
				return SceneBounds.waterHeight;
			}
			return SceneBounds.spaceWaterHeight;
		}
	}

	// Token: 0x06000BFF RID: 3071 RVA: 0x0006E8D0 File Offset: 0x0006CAD0
	public static Vec2 ClampInsideCameraMaxBounds(Vec2 pos, Vec2 offset)
	{
		pos.x = Fix.Clamp(pos.x, SceneBounds.Camera_XMin + offset.x, SceneBounds.Camera_XMax - offset.x);
		pos.y = Fix.Clamp(pos.y, SceneBounds.Camera_YMin + offset.y, SceneBounds.Camera_YMax - offset.y);
		return pos;
	}

	// Token: 0x06000C00 RID: 3072 RVA: 0x0006E944 File Offset: 0x0006CB44
	public static bool IsInSceneBounds(Vec2 pos)
	{
		return pos.x >= SceneBounds.Camera_XMin && pos.x <= SceneBounds.Camera_XMax && pos.y >= SceneBounds.Camera_YMin && pos.y <= SceneBounds.Camera_YMax;
	}

	// Token: 0x04000E6A RID: 3690
	public static readonly Fix Camera_XMin = (Fix)(-97.27f);

	// Token: 0x04000E6B RID: 3691
	public static readonly Fix Camera_XMax = (Fix)97.6f;

	// Token: 0x04000E6C RID: 3692
	public static readonly Fix Camera_YMax = (Fix)40f;

	// Token: 0x04000E6D RID: 3693
	private static readonly Fix waterHeight = (Fix)(-11.3f);

	// Token: 0x04000E6E RID: 3694
	private static readonly Fix spaceWaterHeight = (Fix)(-50f);

	// Token: 0x04000E6F RID: 3695
	public static readonly Fix Camera_YMin = -(Fix)26L;

	// Token: 0x04000E70 RID: 3696
	public static readonly Fix BlastZone_XMin = (Fix)(-105L);

	// Token: 0x04000E71 RID: 3697
	public static readonly Fix BlastZone_XMax = (Fix)105L;

	// Token: 0x04000E72 RID: 3698
	public static readonly Fix BlastZone_YMax = (Fix)58L;
}
