using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000058 RID: 88
public class Raycast
{
	// Token: 0x0600034B RID: 843 RVA: 0x0002480C File Offset: 0x00022A0C
	public static bool RayCastCircle(Vec2 origin, Vec2 dir, Circle c)
	{
		Fix fix = c.radius * c.radius;
		Vec2 vec = c.center - origin;
		Fix fix2 = Vec2.Dot(vec, dir);
		return fix > Vec2.SqrMagnitude(vec) || (fix2 > Fix.Zero && Vec2.SqrMagnitude(dir * fix2 - vec) < fix);
	}

	// Token: 0x0600034C RID: 844 RVA: 0x00024878 File Offset: 0x00022A78
	public static bool RayCastCircle(Vec2 origin, Vec2 dir, Circle c, ref Fix shortDist, ref Fix longDist)
	{
		Vec2 vec = c.center - origin;
		Fix fix = Vec2.Dot(vec, dir);
		Fix x = c.radius * c.radius;
		Fix fix2 = x - Vec2.SqrMagnitude(dir * fix - vec);
		if (fix2 < Fix.Zero)
		{
			return false;
		}
		fix2 = Fix.Sqrt(fix2);
		if (x > Vec2.SqrMagnitude(vec))
		{
			shortDist = Fix.Zero;
			longDist = fix + fix2;
		}
		else
		{
			if (fix < Fix.Zero)
			{
				return false;
			}
			shortDist = fix - fix2;
			longDist = fix + fix2;
		}
		return true;
	}

	// Token: 0x0600034D RID: 845 RVA: 0x00024930 File Offset: 0x00022B30
	public static bool RayCastAABB(Vec2 origin, Vec2 dir, AABB b)
	{
		b.max -= origin;
		b.min -= origin;
		int num = Fix.Sign(Vec2.Cross(b.max, dir));
		int num2 = Fix.Sign(Vec2.Cross(b.min, dir));
		int num3 = Fix.Sign(Vec2.Cross(new Vec2(b.min.x, b.max.y), dir));
		int num4 = Fix.Sign(Vec2.Cross(new Vec2(b.max.x, b.min.y), dir));
		return num != num2 || num != num3 || num != num4;
	}

	// Token: 0x0600034E RID: 846 RVA: 0x000249F0 File Offset: 0x00022BF0
	public static bool RayCastBox(Vec2 origin, Vec2 dir, Box b, ref Fix distNear, ref Fix distFar)
	{
		b.center -= origin;
		Vec2 v = b.center - b.right + b.up;
		Vec2 v2 = b.center + b.right + b.up;
		Vec2 v3 = b.center + b.right - b.up;
		Vec2 v4 = b.center - b.right - b.up;
		Tools.Debug_DrawLine(v + origin, v2 + origin, Color.cyan, 10f);
		Tools.Debug_DrawLine(v2 + origin, v3 + origin, Color.cyan, 10f);
		Tools.Debug_DrawLine(v3 + origin, v4 + origin, Color.cyan, 10f);
		Tools.Debug_DrawLine(v4 + origin, v + origin, Color.cyan, 10f);
		Vec2 vec = b.right * b.inverseExtents.x;
		Vec2 vec2 = Vec2.MulByNegI(vec);
		Fix fix = Vec2.Cross(vec, dir);
		Fix fix2 = Vec2.Cross(vec2, dir);
		bool flag = false;
		if (fix != Fix.Zero)
		{
			Fix fix3 = -Vec2.Dot(v2, vec2) / fix;
			Fix x = Vec2.Dot(dir * fix3, vec);
			Fix y = Vec2.Dot(v, vec);
			Fix y2 = Vec2.Dot(v2, vec);
			if (fix3 > Fix.Zero && x > y && x < y2)
			{
				flag = true;
				distNear = fix3;
				distFar = fix3;
			}
		}
		if (fix2 != Fix.Zero)
		{
			Fix fix4 = Vec2.Dot(v2, vec) / fix2;
			Fix x2 = Vec2.Dot(dir * fix4, vec2);
			Fix y3 = Vec2.Dot(v2, vec2);
			Fix y4 = Vec2.Dot(v3, vec2);
			if (fix4 > Fix.Zero && x2 > y3 && x2 < y4)
			{
				if (flag)
				{
					distFar = ((fix4 > distFar) ? fix4 : distFar);
					distNear = ((fix4 < distNear) ? fix4 : distNear);
					return true;
				}
				distNear = fix4;
				distFar = fix4;
				flag = true;
			}
		}
		if (fix != Fix.Zero)
		{
			Fix fix5 = -Vec2.Dot(v3, vec2) / fix;
			Fix x3 = Vec2.Dot(dir * fix5, -vec);
			Fix y5 = Vec2.Dot(v3, -vec);
			Fix y6 = Vec2.Dot(v4, -vec);
			if (fix5 > Fix.Zero && x3 > y5 && x3 < y6)
			{
				if (flag)
				{
					distFar = ((fix5 > distFar) ? fix5 : distFar);
					distNear = ((fix5 < distNear) ? fix5 : distNear);
					return true;
				}
				distNear = fix5;
				distFar = fix5;
				flag = true;
			}
		}
		if (fix2 != Fix.Zero)
		{
			Fix fix6 = Vec2.Dot(v, vec) / fix2;
			Fix x4 = Vec2.Dot(dir * fix6, -vec2);
			Fix y7 = Vec2.Dot(v4, -vec2);
			Fix y8 = Vec2.Dot(v, -vec2);
			if (fix6 > Fix.Zero && x4 > y7 && x4 < y8)
			{
				if (flag)
				{
					distFar = ((fix6 > distFar) ? fix6 : distFar);
					distNear = ((fix6 < distNear) ? fix6 : distNear);
					return true;
				}
				distNear = fix6;
				distFar = fix6;
				flag = true;
			}
		}
		if (flag)
		{
			distNear = Fix.Zero;
			return true;
		}
		return false;
	}

	// Token: 0x0600034F RID: 847 RVA: 0x00024E40 File Offset: 0x00023040
	public static bool RayCastBox(Vec2 origin, Vec2 dir, Box b)
	{
		b.center -= origin;
		Vec2 v = b.center - b.right + b.up;
		Vec2 v2 = b.center + b.right + b.up;
		Vec2 v3 = b.center + b.right - b.up;
		Vec2 v4 = b.center - b.right - b.up;
		Vec2 vec = b.right * b.inverseExtents.x;
		Vec2 vec2 = Vec2.MulByNegI(vec);
		Fix fix = Vec2.Cross(vec, dir);
		Fix fix2 = Vec2.Cross(vec2, dir);
		if (fix == Fix.Zero)
		{
			Fix fix3 = -Vec2.Dot(v2, vec2) / fix;
			Fix x = Vec2.Dot(dir * fix3, vec);
			Fix y = Vec2.Dot(v, vec);
			Fix y2 = Vec2.Dot(v2, vec);
			if (fix3 > Fix.Zero && x > y && x < y2)
			{
				return true;
			}
		}
		if (fix2 == Fix.Zero)
		{
			Fix fix4 = Vec2.Dot(v2, vec) / fix2;
			Fix x2 = Vec2.Dot(dir * fix4, vec2);
			Fix y3 = Vec2.Dot(v2, vec2);
			Fix y4 = Vec2.Dot(v3, vec2);
			if (fix4 > Fix.Zero && x2 > y3 && x2 < y4)
			{
				return true;
			}
		}
		if (fix == Fix.Zero)
		{
			Fix fix5 = -Vec2.Dot(v3, vec2) / fix;
			Fix x3 = Vec2.Dot(dir * fix5, -vec);
			Fix y5 = Vec2.Dot(v3, -vec);
			Fix y6 = Vec2.Dot(v4, -vec);
			if (fix5 > Fix.Zero && x3 > y5 && x3 < y6)
			{
				return true;
			}
		}
		if (fix2 == Fix.Zero)
		{
			Fix fix6 = Vec2.Dot(v, vec) / fix2;
			Fix x4 = Vec2.Dot(dir * fix6, -vec2);
			Fix y7 = Vec2.Dot(v4, -vec2);
			Fix y8 = Vec2.Dot(v, -vec2);
			if (fix6 > Fix.Zero && x4 > y7 && x4 < y8)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000350 RID: 848 RVA: 0x000250E0 File Offset: 0x000232E0
	public static bool RayCastRoundedRect(Vec2 origin, Vec2 dir, RoundedRect r)
	{
		Vec2 vec = r.box.right * r.box.inverseExtents.x;
		Vec2 vec2 = Vec2.MulByNegI(vec);
		r.box.center = r.box.center - origin;
		Fix fix = Vec2.Cross(vec, dir);
		Fix fix2 = Vec2.Cross(vec2, dir);
		if (fix != Fix.Zero)
		{
			Vec2 v = r.box.center - r.box.right + r.box.up - vec2 * r.radius;
			Vec2 v2 = r.box.center + r.box.right + r.box.up - vec2 * r.radius;
			Debug.DrawLine((Vector3)v, (Vector3)v2, Color.cyan);
			Fix fix3 = -Vec2.Dot(v2, vec2) / fix;
			Fix x = Vec2.Dot(dir * fix3, vec);
			Fix y = Vec2.Dot(v, vec);
			Fix y2 = Vec2.Dot(v2, vec);
			if (fix3 > Fix.Zero && x > y && x < y2)
			{
				return true;
			}
		}
		if (fix2 != Fix.Zero)
		{
			Vec2 v3 = r.box.center + r.box.right + r.box.up + vec * r.radius;
			Vec2 v4 = r.box.center + r.box.right - r.box.up + vec * r.radius;
			Debug.DrawLine((Vector3)v3, (Vector3)v4, Color.cyan);
			Fix fix4 = Vec2.Dot(v3, vec) / fix2;
			Fix x2 = Vec2.Dot(dir * fix4, vec2);
			Fix y3 = Vec2.Dot(v3, vec2);
			Fix y4 = Vec2.Dot(v4, vec2);
			if (fix4 > Fix.Zero && x2 > y3 && x2 < y4)
			{
				return true;
			}
		}
		if (fix != Fix.Zero)
		{
			Vec2 v5 = r.box.center + r.box.right - r.box.up + vec2 * r.radius;
			Vec2 v6 = r.box.center - r.box.right - r.box.up + vec2 * r.radius;
			Debug.DrawLine((Vector3)v5, (Vector3)v6, Color.cyan);
			Fix fix5 = -Vec2.Dot(v5, vec2) / fix;
			Fix x3 = Vec2.Dot(dir * fix5, -vec);
			Fix y5 = Vec2.Dot(v5, -vec);
			Fix y6 = Vec2.Dot(v6, -vec);
			if (fix5 > Fix.Zero && x3 > y5 && x3 < y6)
			{
				return true;
			}
		}
		if (fix2 != Fix.Zero)
		{
			Vec2 v7 = r.box.center - r.box.right - r.box.up - vec * r.radius;
			Vec2 v8 = r.box.center - r.box.right + r.box.up - vec * r.radius;
			Debug.DrawLine((Vector3)v7, (Vector3)v8, Color.cyan);
			Fix fix6 = Vec2.Dot(v8, vec) / fix2;
			Fix x4 = Vec2.Dot(dir * fix6, -vec2);
			Fix y7 = Vec2.Dot(v7, -vec2);
			Fix y8 = Vec2.Dot(v8, -vec2);
			if (fix6 > Fix.Zero && x4 > y7 && x4 < y8)
			{
				return true;
			}
		}
		Fix radSqrd = r.radius * r.radius;
		return Raycast.RaycastCircleSub(r.box.center + r.box.right + r.box.up, dir, radSqrd) || Raycast.RaycastCircleSub(r.box.center + r.box.right - r.box.up, dir, radSqrd) || Raycast.RaycastCircleSub(r.box.center - r.box.right + r.box.up, dir, radSqrd) || Raycast.RaycastCircleSub(r.box.center - r.box.right - r.box.up, dir, radSqrd);
	}

	// Token: 0x06000351 RID: 849 RVA: 0x0002563C File Offset: 0x0002383C
	private static bool RaycastCircleSub(Vec2 localCenter, Vec2 dir, Fix radSqrd)
	{
		Fix fix = Vec2.Dot(localCenter, dir);
		return radSqrd > Vec2.SqrMagnitude(localCenter) || (fix > Fix.Zero && Vec2.SqrMagnitude(dir * fix - localCenter) < radSqrd);
	}

	// Token: 0x06000352 RID: 850 RVA: 0x00025688 File Offset: 0x00023888
	private static bool RaycastCircleSub(Vec2 localCenter, Vec2 dir, Fix radSqrd, out Fix SqrdDistance)
	{
		Fix fix = Vec2.Dot(localCenter, dir);
		SqrdDistance = Vec2.SqrMagnitude(dir * fix - localCenter);
		return radSqrd > Vec2.SqrMagnitude(localCenter) || (fix > Fix.Zero && SqrdDistance < radSqrd);
	}

	// Token: 0x06000353 RID: 851 RVA: 0x000256E0 File Offset: 0x000238E0
	public static bool RayCastRoundedRect(Vec2 origin, Vec2 dir, RoundedRect r, out Fix distNear, out Fix distFar)
	{
		distNear = Fix.MaxValue;
		distFar = Fix.minValue;
		Vec2 vec = r.box.right * r.box.inverseExtents.x;
		Vec2 vec2 = Vec2.MulByNegI(vec);
		r.box.center = r.box.center - origin;
		Fix fix = Vec2.Cross(vec, dir);
		Fix fix2 = Vec2.Cross(vec2, dir);
		bool flag = false;
		if (fix != Fix.Zero)
		{
			Vec2 v = r.box.center - r.box.right + r.box.up - vec2 * r.radius;
			Vec2 v2 = r.box.center + r.box.right + r.box.up - vec2 * r.radius;
			Fix fix3 = -Vec2.Dot(v2, vec2) / fix;
			Fix x = Vec2.Dot(dir * fix3, vec);
			Fix y = Vec2.Dot(v, vec);
			Fix y2 = Vec2.Dot(v2, vec);
			if (fix3 > Fix.Zero && x > y && x < y2)
			{
				flag = true;
				distNear = fix3;
				distFar = fix3;
			}
		}
		if (fix2 != Fix.Zero)
		{
			Vec2 v3 = r.box.center + r.box.right + r.box.up + vec * r.radius;
			Vec2 v4 = r.box.center + r.box.right - r.box.up + vec * r.radius;
			Fix fix4 = Vec2.Dot(v3, vec) / fix2;
			Fix x2 = Vec2.Dot(dir * fix4, vec2);
			Fix y3 = Vec2.Dot(v3, vec2);
			Fix y4 = Vec2.Dot(v4, vec2);
			if (fix4 > Fix.Zero && x2 > y3 && x2 < y4)
			{
				if (flag)
				{
					distFar = ((fix4 > distFar) ? fix4 : distFar);
					distNear = ((fix4 < distNear) ? fix4 : distNear);
					return true;
				}
				distNear = fix4;
				distFar = fix4;
				flag = true;
			}
		}
		if (fix != Fix.Zero)
		{
			Vec2 v5 = r.box.center + r.box.right - r.box.up + vec2 * r.radius;
			Vec2 v6 = r.box.center - r.box.right - r.box.up + vec2 * r.radius;
			Fix fix5 = -Vec2.Dot(v5, vec2) / fix;
			Fix x3 = Vec2.Dot(dir * fix5, -vec);
			Fix y5 = Vec2.Dot(v5, -vec);
			Fix y6 = Vec2.Dot(v6, -vec);
			if (fix5 > Fix.Zero && x3 > y5 && x3 < y6)
			{
				if (flag)
				{
					distFar = ((fix5 > distFar) ? fix5 : distFar);
					distNear = ((fix5 < distNear) ? fix5 : distNear);
					return true;
				}
				distNear = fix5;
				distFar = fix5;
				flag = true;
			}
		}
		if (fix2 != Fix.Zero)
		{
			Vec2 v7 = r.box.center - r.box.right - r.box.up - vec * r.radius;
			Vec2 v8 = r.box.center - r.box.right + r.box.up - vec * r.radius;
			Fix fix6 = Vec2.Dot(v8, vec) / fix2;
			Fix x4 = Vec2.Dot(dir * fix6, -vec2);
			Fix y7 = Vec2.Dot(v7, -vec2);
			Fix y8 = Vec2.Dot(v8, -vec2);
			if (fix6 > Fix.Zero && x4 > y7 && x4 < y8)
			{
				if (flag)
				{
					distFar = ((fix6 > distFar) ? fix6 : distFar);
					distNear = ((fix6 < distNear) ? fix6 : distNear);
					return true;
				}
				distNear = fix6;
				distFar = fix6;
				flag = true;
			}
		}
		Vec2 center = r.box.center - r.box.right + r.box.up;
		Vec2 center2 = r.box.center + r.box.right + r.box.up;
		Vec2 center3 = r.box.center - r.box.right - r.box.up;
		Vec2 center4 = r.box.center + r.box.right - r.box.up;
		bool flag2 = false;
		Fix zero = Fix.Zero;
		Fix zero2 = Fix.Zero;
		if (Raycast.RayCastCircle(Vec2.zero, dir, new Circle
		{
			center = center,
			radius = r.radius
		}, ref zero, ref zero2))
		{
			distFar = Fix.Max(distFar, zero2);
			distNear = Fix.Min(distNear, zero);
			flag2 = true;
		}
		if (Raycast.RayCastCircle(Vec2.zero, dir, new Circle
		{
			center = center2,
			radius = r.radius
		}, ref zero, ref zero2))
		{
			distFar = Fix.Max(distFar, zero2);
			distNear = Fix.Min(distNear, zero);
			flag2 = true;
		}
		if (Raycast.RayCastCircle(Vec2.zero, dir, new Circle
		{
			center = center3,
			radius = r.radius
		}, ref zero, ref zero2))
		{
			distFar = Fix.Max(distFar, zero2);
			distNear = Fix.Min(distNear, zero);
			flag2 = true;
		}
		if (Raycast.RayCastCircle(Vec2.zero, dir, new Circle
		{
			center = center4,
			radius = r.radius
		}, ref zero, ref zero2))
		{
			distFar = Fix.Max(distFar, zero2);
			distNear = Fix.Min(distNear, zero);
			flag2 = true;
		}
		if (r.OverlapPoint(Vec2.zero))
		{
			distNear = Fix.Zero;
			return true;
		}
		return flag2 || flag;
	}
}
