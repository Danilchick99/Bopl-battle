using System;
using BoplFixedMath;

// Token: 0x02000045 RID: 69
public struct RoundedRect : IShape
{
	// Token: 0x060001C9 RID: 457 RVA: 0x00010DB8 File Offset: 0x0000EFB8
	public void Translate(Vec2 pos)
	{
		this.box.center = this.box.center + pos;
	}

	// Token: 0x060001CA RID: 458 RVA: 0x00010DD6 File Offset: 0x0000EFD6
	public Vec2 Pos()
	{
		return this.box.center;
	}

	// Token: 0x060001CB RID: 459 RVA: 0x00010DE4 File Offset: 0x0000EFE4
	public void SetRotation(Fix radians)
	{
		Vec2 u = new Vec2(radians);
		this.box.right = Vec2.ComplexMul(Vec2.right / this.box.inverseExtents.x, u);
		this.box.up = Vec2.ComplexMul(Vec2.up / this.box.inverseExtents.y, u);
	}

	// Token: 0x060001CC RID: 460 RVA: 0x00010E4F File Offset: 0x0000F04F
	public int Layer()
	{
		return this.layer;
	}

	// Token: 0x060001CD RID: 461 RVA: 0x00010E57 File Offset: 0x0000F057
	public bool OverlapPoint(Vec2 point)
	{
		return PhysTools.OverlapPoint(this, point);
	}

	// Token: 0x060001CE RID: 462 RVA: 0x00010E68 File Offset: 0x0000F068
	public Vec2 GetClosestPoint(Vec2 p)
	{
		Vec2 center = this.box.center;
		Vec2 vec = this.box.up * this.box.inverseExtents.y;
		Vec2 vec2 = this.box.right * this.box.inverseExtents.x;
		Vec2 up = this.box.up;
		Vec2 right = this.box.right;
		Fix fix = Vec2.Dot(right, right);
		Fix fix2 = Vec2.Dot(up, up);
		Fix fix3 = Vec2.Dot(p - center, vec2);
		Fix fix4 = Vec2.Dot(p - center, vec);
		Fix x = (Fix)((long)Fix.Sign2(fix3)) * fix3 * fix3;
		Fix x2 = (Fix)((long)Fix.Sign2(fix4)) * fix4 * fix4;
		if (x <= -fix)
		{
			if (x2 >= fix2)
			{
				Vec2 vec3 = center - right + up;
				return vec3 + Vec2.Normalized(p - vec3) * this.radius;
			}
			if (x2 <= -fix2)
			{
				Vec2 vec4 = center - right - up;
				return vec4 + Vec2.Normalized(p - vec4) * this.radius;
			}
			return center - right - vec2 * this.radius + vec * fix4;
		}
		else if (x >= fix)
		{
			if (x2 >= fix2)
			{
				Vec2 vec5 = center + right + up;
				return vec5 + Vec2.Normalized(p - vec5) * this.radius;
			}
			if (x2 <= -fix2)
			{
				Vec2 vec6 = center + right - up;
				return vec6 + Vec2.Normalized(p - vec6) * this.radius;
			}
			return center + right + vec2 * this.radius + vec * fix4;
		}
		else
		{
			if (fix4 >= 0L)
			{
				return center + up + vec * this.radius + vec2 * fix3;
			}
			return center - up - vec * this.radius + vec2 * fix3;
		}
	}

	// Token: 0x0400027C RID: 636
	public Box box;

	// Token: 0x0400027D RID: 637
	public Fix radius;

	// Token: 0x0400027E RID: 638
	public int layer;
}
