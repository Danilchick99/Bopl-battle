using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000057 RID: 87
public static class PhysTools
{
	// Token: 0x06000319 RID: 793 RVA: 0x00020554 File Offset: 0x0001E754
	public static bool LineToLineIntersection(Vec2 posA, Vec2 dirA, Fix lengthA, Vec2 posB, Vec2 dirB, Fix lengthB, out Vec2 distAlongAB)
	{
		posB -= posA;
		Vec2 vec = Vec2.MulByI(dirB);
		Vec2 vec2 = Vec2.Dot(posB, vec) * vec;
		Fix fix = Vec2.Dot(vec2, dirA);
		if (fix == 0L)
		{
			distAlongAB = Vec2.zero;
			return false;
		}
		Fix fix2 = Vec2.Dot(vec2, vec2) / fix;
		Fix fix3 = Vec2.Dot(dirA * fix2 - posB, dirB);
		distAlongAB = new Vec2(fix2, fix3);
		return fix2 > 0L && fix2 < lengthA && fix3 > 0L && fix3 < lengthB;
	}

	// Token: 0x0600031A RID: 794 RVA: 0x000205FC File Offset: 0x0001E7FC
	public static bool CollisionTest(Circle c1, Circle c2)
	{
		Fix fix = c1.radius + c2.radius;
		fix *= fix;
		return Vec2.SqrMagnitude(c2.center - c1.center) < fix;
	}

	// Token: 0x0600031B RID: 795 RVA: 0x00020640 File Offset: 0x0001E840
	public static bool CollisionTest(Circle c1, Circle c2, ref CollisionManifold collisionInfo)
	{
		Fix fix = c1.radius + c2.radius;
		fix *= fix;
		Vec2 v = c2.center - c1.center;
		Fix x = Vec2.SqrMagnitude(v);
		if (x > fix)
		{
			return false;
		}
		Fix fix2 = Fix.Sqrt(x);
		if (fix2 != Fix.Zero)
		{
			collisionInfo.normal = v / fix2;
			collisionInfo.penetration = c1.radius + c2.radius - fix2;
			collisionInfo.contactPoint = c1.center + collisionInfo.normal * c1.radius;
			return true;
		}
		collisionInfo.normal = Vec2.right;
		collisionInfo.penetration = c1.radius + c2.radius;
		collisionInfo.contactPoint = c1.center;
		return true;
	}

	// Token: 0x0600031C RID: 796 RVA: 0x0002071C File Offset: 0x0001E91C
	public static bool CollisionTest(AABB r1, AABB r2)
	{
		return r1.max.x > r2.min.x && r1.min.x < r2.max.x && r1.max.y > r2.min.y && r1.min.y < r2.max.y;
	}

	// Token: 0x0600031D RID: 797 RVA: 0x000207A0 File Offset: 0x0001E9A0
	public static bool CollisionTest(AABB r1, AABB r2, ref CollisionManifold collisionInfo)
	{
		if (!PhysTools.CollisionTest(r1, r2))
		{
			return false;
		}
		Vec2 vec = (r1.max - r1.min) * (Fix)0.5f;
		Vec2 vec2 = (r2.max - r2.min) * (Fix)0.5f;
		Vec2 vec3 = r1.min + vec;
		Vec2 vec4 = r2.min + vec2 - vec3;
		Fix fix = vec.x + vec2.x - Fix.Abs(vec4.x);
		Fix fix2 = vec.y + vec2.y - Fix.Abs(vec4.y);
		if (fix < fix2)
		{
			collisionInfo.normal = new Vec2((vec4.x > Fix.Zero) ? Fix.One : (-Fix.One), Fix.Zero);
			collisionInfo.penetration = fix;
		}
		else
		{
			collisionInfo.normal = new Vec2(Fix.Zero, (vec4.y > Fix.Zero) ? Fix.One : (-Fix.One));
			collisionInfo.penetration = fix2;
		}
		vec.x *= (Fix)((long)Fix.Sign(vec4.x));
		vec.y *= (Fix)((long)Fix.Sign(vec4.y));
		collisionInfo.contactPoint = vec3 + vec;
		return true;
	}

	// Token: 0x0600031E RID: 798 RVA: 0x00020944 File Offset: 0x0001EB44
	public static bool CollisionTest(Box b1, RoundedRect r2, ref CollisionManifold collisionManifold)
	{
		return PhysTools.CollisionTest(new RoundedRect
		{
			box = b1,
			radius = Fix.Zero
		}, r2, ref collisionManifold);
	}

	// Token: 0x0600031F RID: 799 RVA: 0x00020978 File Offset: 0x0001EB78
	public static bool CollisionTest(Box b1, RoundedRect r2)
	{
		return PhysTools.CollisionTest(new RoundedRect
		{
			box = b1,
			radius = Fix.Zero
		}, r2);
	}

	// Token: 0x06000320 RID: 800 RVA: 0x000209A8 File Offset: 0x0001EBA8
	public static bool CollisionTest(AABB r, Box r2)
	{
		Vec2 vec = (r.max - r.min) * (Fix)0.5;
		Vec2 center = r.min + vec;
		Vec2 inverseExtents = new Vec2(Fix.One / vec.x, Fix.One / vec.y);
		return PhysTools.CollisionTest(new Box
		{
			center = center,
			right = Vec2.right * vec.x,
			up = Vec2.up * vec.y,
			inverseExtents = inverseExtents
		}, r2);
	}

	// Token: 0x06000321 RID: 801 RVA: 0x00020A5C File Offset: 0x0001EC5C
	public static bool CollisionTest(AABB r, RoundedRect r2, ref CollisionManifold collisionManifold)
	{
		Vec2 vec = (r.max - r.min) * (Fix)0.5;
		Vec2 center = r.min + vec;
		Vec2 inverseExtents = new Vec2(Fix.One / vec.x, Fix.One / vec.y);
		return PhysTools.CollisionTest(new RoundedRect
		{
			box = new Box
			{
				center = center,
				right = Vec2.right * vec.x,
				up = Vec2.up * vec.y,
				inverseExtents = inverseExtents
			},
			radius = Fix.Zero
		}, r2, ref collisionManifold);
	}

	// Token: 0x06000322 RID: 802 RVA: 0x00020B30 File Offset: 0x0001ED30
	public static bool CollisionTest(RoundedRect r1, RoundedRect r2, ref CollisionManifold collisionManifold)
	{
		Vec2 vec = r1.box.center + r1.box.right + r1.box.up;
		Vec2 vec2 = r1.box.center + r1.box.right - r1.box.up;
		Vec2 vec3 = r1.box.center - r1.box.right + r1.box.up;
		Vec2 bl = r1.box.center - r1.box.right - r1.box.up;
		Vec2 vec4 = r2.box.center + r2.box.right + r2.box.up;
		Vec2 vec5 = r2.box.center + r2.box.right - r2.box.up;
		Vec2 vec6 = r2.box.center - r2.box.right + r2.box.up;
		Vec2 bl2 = r2.box.center - r2.box.right - r2.box.up;
		Vec2 vec7 = r1.box.right * r1.box.inverseExtents.x;
		Fix maxValue = Fix.MaxValue;
		Vec2 vec8 = vec7;
		Vec2 minMax = PhysTools.MinMaxProjection(vec, vec3, vec7);
		Vec2 minMax2 = PhysTools.MinMaxProjection(vec4, vec5, vec6, bl2, vec7);
		minMax.x -= r1.radius;
		minMax.y += r1.radius;
		minMax2.x -= r2.radius;
		minMax2.y += r2.radius;
		if (PhysTools.SATRR(minMax, minMax2, vec7, ref maxValue, ref vec8))
		{
			return false;
		}
		Vec2 vec9 = r1.box.up * r1.box.inverseExtents.y;
		Vec2 minMax3 = PhysTools.MinMaxProjection(vec, vec2, vec9);
		Vec2 minMax4 = PhysTools.MinMaxProjection(vec4, vec5, vec6, bl2, vec9);
		minMax3.x -= r1.radius;
		minMax3.y += r1.radius;
		minMax4.x -= r2.radius;
		minMax4.y += r2.radius;
		if (PhysTools.SATRR(minMax3, minMax4, vec9, ref maxValue, ref vec8))
		{
			return false;
		}
		Vec2 vec10 = r2.box.right * r2.box.inverseExtents.x;
		Vec2 minMax5 = PhysTools.MinMaxProjection(vec, vec2, vec3, bl, vec10);
		Vec2 minMax6 = PhysTools.MinMaxProjection(vec4, vec6, vec10);
		minMax5.x -= r1.radius;
		minMax5.y += r1.radius;
		minMax6.x -= r2.radius;
		minMax6.y += r2.radius;
		if (PhysTools.SATRR(minMax5, minMax6, vec10, ref maxValue, ref vec8))
		{
			return false;
		}
		Vec2 vec11 = r2.box.up * r2.box.inverseExtents.y;
		Vec2 minMax7 = PhysTools.MinMaxProjection(vec, vec2, vec3, bl, vec11);
		Vec2 minMax8 = PhysTools.MinMaxProjection(vec4, vec5, vec11);
		minMax7.x -= r1.radius;
		minMax7.y += r1.radius;
		minMax8.x -= r2.radius;
		minMax8.y += r2.radius;
		if (PhysTools.SATRR(minMax7, minMax8, vec11, ref maxValue, ref vec8))
		{
			return false;
		}
		Fix fix = Fix.MaxValue;
		Vec2 v = default(Vec2);
		Vec2 vec12;
		Vec2Pair vec2Pair = PhysTools.CollisionFace(vec, vec2, vec3, bl, vec8, r1.box.inverseExtents, out vec12);
		Vec2 vec13;
		Vec2Pair vec2Pair2 = PhysTools.CollisionFace(vec4, vec5, vec6, bl2, -vec8, r2.box.inverseExtents, out vec13);
		Vec2 vec14 = vec2Pair.a - vec2Pair2.a;
		Fix fix2 = Vec2.SqrMagnitude(vec14);
		if (fix2 < fix)
		{
			v = vec14;
			fix = fix2;
		}
		vec14 = vec2Pair.a - vec2Pair2.b;
		fix2 = Vec2.SqrMagnitude(vec14);
		if (fix2 < fix)
		{
			v = vec14;
			fix = fix2;
		}
		vec14 = vec2Pair.b - vec2Pair2.b;
		fix2 = Vec2.SqrMagnitude(vec14);
		if (fix2 < fix)
		{
			v = vec14;
			fix = fix2;
		}
		vec14 = vec2Pair.b - vec2Pair2.a;
		fix2 = Vec2.SqrMagnitude(vec14);
		if (fix2 < fix)
		{
			v = vec14;
			fix = fix2;
		}
		Vec2 vec15 = v / Fix.Sqrt(fix);
		Vec2 minMax9 = PhysTools.MinMaxProjection(vec, vec2, vec3, bl, vec15);
		Vec2 minMax10 = PhysTools.MinMaxProjection(vec4, vec5, vec6, bl2, vec15);
		minMax9.x -= r1.radius;
		minMax9.y += r1.radius;
		minMax10.x -= r2.radius;
		minMax10.y += r2.radius;
		if (PhysTools.SATRR(minMax9, minMax10, vec15, ref maxValue, ref vec8))
		{
			return false;
		}
		collisionManifold.penetration = maxValue;
		collisionManifold.normal = vec8;
		vec2Pair.a += vec8 * r1.radius;
		vec2Pair.b += vec8 * r1.radius;
		vec2Pair2.a -= vec8 * r2.radius;
		vec2Pair2.b -= vec8 * r2.radius;
		if (Fix.Abs(Vec2.Dot(vec12, vec8)) > Fix.Abs(Vec2.Dot(vec13, vec8)))
		{
			collisionManifold.contactPoint = PhysTools.ClipIncidentFace(vec2Pair, vec2Pair2, vec12, -vec8);
		}
		else
		{
			collisionManifold.contactPoint = PhysTools.ClipIncidentFace(vec2Pair2, vec2Pair, vec13, vec8);
		}
		return true;
	}

	// Token: 0x06000323 RID: 803 RVA: 0x00021274 File Offset: 0x0001F474
	public static bool CollisionTest(RoundedRect r1, RoundedRect r2)
	{
		Vec2 vec = r1.box.center + r1.box.right + r1.box.up;
		Vec2 vec2 = r1.box.center + r1.box.right - r1.box.up;
		Vec2 vec3 = r1.box.center - r1.box.right + r1.box.up;
		Vec2 bl = r1.box.center - r1.box.right - r1.box.up;
		Vec2 vec4 = r2.box.center + r2.box.right + r2.box.up;
		Vec2 vec5 = r2.box.center + r2.box.right - r2.box.up;
		Vec2 vec6 = r2.box.center - r2.box.right + r2.box.up;
		Vec2 bl2 = r2.box.center - r2.box.right - r2.box.up;
		Vec2 vec7 = r1.box.right * r1.box.inverseExtents.x;
		Fix maxValue = Fix.MaxValue;
		Vec2 vec8 = vec7;
		Vec2 minMax = PhysTools.MinMaxProjection(vec, vec3, vec7);
		Vec2 minMax2 = PhysTools.MinMaxProjection(vec4, vec5, vec6, bl2, vec7);
		minMax.x -= r1.radius;
		minMax.y += r1.radius;
		minMax2.x -= r2.radius;
		minMax2.y += r2.radius;
		if (PhysTools.SATRR(minMax, minMax2, vec7, ref maxValue, ref vec8))
		{
			return false;
		}
		Vec2 vec9 = r1.box.up * r1.box.inverseExtents.y;
		Vec2 minMax3 = PhysTools.MinMaxProjection(vec, vec2, vec9);
		Vec2 minMax4 = PhysTools.MinMaxProjection(vec4, vec5, vec6, bl2, vec9);
		minMax3.x -= r1.radius;
		minMax3.y += r1.radius;
		minMax4.x -= r2.radius;
		minMax4.y += r2.radius;
		if (PhysTools.SATRR(minMax3, minMax4, vec9, ref maxValue, ref vec8))
		{
			return false;
		}
		Vec2 vec10 = r2.box.right * r2.box.inverseExtents.x;
		Vec2 minMax5 = PhysTools.MinMaxProjection(vec, vec2, vec3, bl, vec10);
		Vec2 minMax6 = PhysTools.MinMaxProjection(vec4, vec6, vec10);
		minMax5.x -= r1.radius;
		minMax5.y += r1.radius;
		minMax6.x -= r2.radius;
		minMax6.y += r2.radius;
		if (PhysTools.SATRR(minMax5, minMax6, vec10, ref maxValue, ref vec8))
		{
			return false;
		}
		Vec2 vec11 = r2.box.up * r2.box.inverseExtents.y;
		Vec2 minMax7 = PhysTools.MinMaxProjection(vec, vec2, vec3, bl, vec11);
		Vec2 minMax8 = PhysTools.MinMaxProjection(vec4, vec5, vec11);
		minMax7.x -= r1.radius;
		minMax7.y += r1.radius;
		minMax8.x -= r2.radius;
		minMax8.y += r2.radius;
		if (PhysTools.SATRR(minMax7, minMax8, vec11, ref maxValue, ref vec8))
		{
			return false;
		}
		Fix fix = Fix.MaxValue;
		Vec2 v = default(Vec2);
		Vec2 vec12;
		Vec2Pair vec2Pair = PhysTools.CollisionFace(vec, vec2, vec3, bl, vec8, r1.box.inverseExtents, out vec12);
		Vec2 vec13;
		Vec2Pair vec2Pair2 = PhysTools.CollisionFace(vec4, vec5, vec6, bl2, -vec8, r2.box.inverseExtents, out vec13);
		Vec2 vec14 = vec2Pair.a - vec2Pair2.a;
		Fix fix2 = Vec2.SqrMagnitude(vec14);
		if (fix2 < fix)
		{
			v = vec14;
			fix = fix2;
		}
		vec14 = vec2Pair.a - vec2Pair2.b;
		fix2 = Vec2.SqrMagnitude(vec14);
		if (fix2 < fix)
		{
			v = vec14;
			fix = fix2;
		}
		vec14 = vec2Pair.b - vec2Pair2.b;
		fix2 = Vec2.SqrMagnitude(vec14);
		if (fix2 < fix)
		{
			v = vec14;
			fix = fix2;
		}
		vec14 = vec2Pair.b - vec2Pair2.a;
		fix2 = Vec2.SqrMagnitude(vec14);
		if (fix2 < fix)
		{
			v = vec14;
			fix = fix2;
		}
		Vec2 vec15 = v / Fix.Sqrt(fix);
		Vec2 minMax9 = PhysTools.MinMaxProjection(vec, vec2, vec3, bl, vec15);
		Vec2 minMax10 = PhysTools.MinMaxProjection(vec4, vec5, vec6, bl2, vec15);
		minMax9.x -= r1.radius;
		minMax9.y += r1.radius;
		minMax10.x -= r2.radius;
		minMax10.y += r2.radius;
		return !PhysTools.SATRR(minMax9, minMax10, vec15, ref maxValue, ref vec8);
	}

	// Token: 0x06000324 RID: 804 RVA: 0x000218C0 File Offset: 0x0001FAC0
	private static bool SATRR(Vec2 minMax1, Vec2 minMax2, Vec2 newDir, ref Fix minPen, ref Vec2 minDir)
	{
		Fix fix = minMax1.y - minMax2.x;
		Fix fix2 = minMax2.y - minMax1.x;
		if (fix < Fix.Zero || fix2 < Fix.Zero)
		{
			return true;
		}
		if (fix < minPen && fix < fix2)
		{
			minPen = fix;
			minDir = newDir;
		}
		if (fix2 < minPen)
		{
			minPen = fix2;
			minDir = -newDir;
		}
		return false;
	}

	// Token: 0x06000325 RID: 805 RVA: 0x00021958 File Offset: 0x0001FB58
	public static AABB ComputeBoundingBox(Circle c, int id)
	{
		AABB result = new AABB
		{
			id = id,
			shape = Shape.Circle,
			layer = c.layer
		};
		result.min = c.center;
		result.max = c.center;
		result.min.x = result.min.x - c.radius;
		result.min.y = result.min.y - c.radius;
		result.max.x = result.max.x + c.radius;
		result.max.y = result.max.y + c.radius;
		return result;
	}

	// Token: 0x06000326 RID: 806 RVA: 0x00021A30 File Offset: 0x0001FC30
	public static AABB ComputeBoundingBox(Box b, int id)
	{
		AABB result = new AABB
		{
			id = id,
			shape = Shape.Box,
			layer = b.layer
		};
		Fix y = Fix.Abs(b.up.x);
		Fix x = Fix.Abs(b.right.x);
		Fix y2 = Fix.Abs(b.up.y);
		Fix x2 = Fix.Abs(b.right.y);
		Vec2 u = new Vec2(x + y, x2 + y2);
		result.min = b.center - u;
		result.max = b.center + u;
		return result;
	}

	// Token: 0x06000327 RID: 807 RVA: 0x00021AEC File Offset: 0x0001FCEC
	public static AABB ComputeBoundingBox(RoundedRect b, int id)
	{
		AABB result = new AABB
		{
			id = id,
			shape = Shape.RoundedRect,
			layer = b.layer
		};
		Fix y = Fix.Abs(b.box.up.x);
		Fix x = Fix.Abs(b.box.right.x);
		Fix y2 = Fix.Abs(b.box.up.y);
		Fix x2 = Fix.Abs(b.box.right.y);
		Vec2 u = new Vec2(x + y + b.radius, x2 + y2 + b.radius);
		result.min = b.box.center - u;
		result.max = b.box.center + u;
		return result;
	}

	// Token: 0x06000328 RID: 808 RVA: 0x00021BDC File Offset: 0x0001FDDC
	public static AABB ComputeBoundingBox(RopeBody ropeBody, int layer)
	{
		AABB result = new AABB
		{
			id = ropeBody.indexInArray,
			shape = Shape.Rope,
			layer = layer
		};
		Fix fix = ropeBody.segment[1].x;
		Fix fix2 = ropeBody.segment[1].x;
		Fix fix3 = ropeBody.segment[1].y;
		Fix fix4 = ropeBody.segment[1].y;
		for (int i = 2; i < ropeBody.segmentCount - 1; i++)
		{
			Vec2 vec = ropeBody.segment[i];
			fix = ((vec.x > fix) ? vec.x : fix);
			fix3 = ((vec.y > fix3) ? vec.y : fix3);
			fix2 = ((vec.x < fix2) ? vec.x : fix2);
			fix4 = ((vec.y < fix4) ? vec.y : fix4);
		}
		result.max = new Vec2(fix, fix3);
		result.min = new Vec2(fix2, fix4);
		return result;
	}

	// Token: 0x06000329 RID: 809 RVA: 0x00021D10 File Offset: 0x0001FF10
	public static bool CollisionTest(Box b1, Box b2)
	{
		Vec2 vec = b1.center + b1.right + b1.up;
		Vec2 vec2 = b1.center + b1.right - b1.up;
		Vec2 vec3 = b1.center - b1.right + b1.up;
		Vec2 bl = b1.center - b1.right - b1.up;
		Vec2 vec4 = b2.center + b2.right + b2.up;
		Vec2 vec5 = b2.center + b2.right - b2.up;
		Vec2 vec6 = b2.center - b2.right + b2.up;
		Vec2 bl2 = b2.center - b2.right - b2.up;
		Vec2 right = b1.right;
		Vec2 vec7 = PhysTools.MinMaxProjection(vec, vec3, right);
		Vec2 vec8 = PhysTools.MinMaxProjection(vec4, vec5, vec6, bl2, right);
		if (vec8.x > vec7.y || vec7.x > vec8.y)
		{
			return false;
		}
		Vec2 up = b1.up;
		Vec2 vec9 = PhysTools.MinMaxProjection(vec, vec2, up);
		Vec2 vec10 = PhysTools.MinMaxProjection(vec4, vec5, vec6, bl2, up);
		if (vec10.x > vec9.y || vec9.x > vec10.y)
		{
			return false;
		}
		Vec2 right2 = b2.right;
		Vec2 vec11 = PhysTools.MinMaxProjection(vec, vec2, vec3, bl, right2);
		Vec2 vec12 = PhysTools.MinMaxProjection(vec4, vec6, right2);
		if (vec12.x > vec11.y || vec11.x > vec12.y)
		{
			return false;
		}
		Vec2 up2 = b2.up;
		Vec2 vec13 = PhysTools.MinMaxProjection(vec, vec2, vec3, bl, up2);
		Vec2 vec14 = PhysTools.MinMaxProjection(vec4, vec5, up2);
		return !(vec14.x > vec13.y) && !(vec13.x > vec14.y);
	}

	// Token: 0x0600032A RID: 810 RVA: 0x00021F48 File Offset: 0x00020148
	public static bool CollisionTest(Box b1, Box b2, ref CollisionManifold collisionInfo)
	{
		Vec2 vec = b1.center + b1.right + b1.up;
		Vec2 vec2 = b1.center + b1.right - b1.up;
		Vec2 vec3 = b1.center - b1.right + b1.up;
		Vec2 bl = b1.center - b1.right - b1.up;
		Vec2 vec4 = b2.center + b2.right + b2.up;
		Vec2 vec5 = b2.center + b2.right - b2.up;
		Vec2 vec6 = b2.center - b2.right + b2.up;
		Vec2 bl2 = b2.center - b2.right - b2.up;
		Vec2 right = b1.right;
		Fix maxValue = Fix.MaxValue;
		Vec2 vec7 = right;
		Vec2 minMax = PhysTools.MinMaxProjection(vec, vec3, right);
		Vec2 minMax2 = PhysTools.MinMaxProjection(vec4, vec5, vec6, bl2, right);
		if (PhysTools.SATobb(minMax, minMax2, right, ref maxValue, ref vec7, b1.inverseExtents.x))
		{
			return false;
		}
		Vec2 up = b1.up;
		Vec2 minMax3 = PhysTools.MinMaxProjection(vec, vec2, up);
		Vec2 minMax4 = PhysTools.MinMaxProjection(vec4, vec5, vec6, bl2, up);
		if (PhysTools.SATobb(minMax3, minMax4, up, ref maxValue, ref vec7, b1.inverseExtents.y))
		{
			return false;
		}
		Vec2 right2 = b2.right;
		Vec2 minMax5 = PhysTools.MinMaxProjection(vec, vec2, vec3, bl, right2);
		Vec2 minMax6 = PhysTools.MinMaxProjection(vec4, vec6, right2);
		if (PhysTools.SATobb(minMax5, minMax6, right2, ref maxValue, ref vec7, b2.inverseExtents.x))
		{
			return false;
		}
		Vec2 up2 = b2.up;
		Vec2 minMax7 = PhysTools.MinMaxProjection(vec, vec2, vec3, bl, up2);
		Vec2 minMax8 = PhysTools.MinMaxProjection(vec4, vec5, up2);
		if (PhysTools.SATobb(minMax7, minMax8, up2, ref maxValue, ref vec7, b2.inverseExtents.y))
		{
			return false;
		}
		collisionInfo.normal = vec7;
		collisionInfo.penetration = Fix.Abs(maxValue);
		Vec2 vec8;
		Vec2Pair vec2Pair = PhysTools.CollisionFace(vec, vec2, vec3, bl, vec7, b1.inverseExtents, out vec8);
		Vec2 vec9;
		Vec2Pair vec2Pair2 = PhysTools.CollisionFace(vec4, vec5, vec6, bl2, -vec7, b2.inverseExtents, out vec9);
		if (Fix.Abs(Vec2.Dot(vec8, vec7)) > Fix.Abs(Vec2.Dot(vec9, vec7)))
		{
			collisionInfo.contactPoint = PhysTools.ClipIncidentFace(vec2Pair, vec2Pair2, vec8, -vec7);
		}
		else
		{
			collisionInfo.contactPoint = PhysTools.ClipIncidentFace(vec2Pair2, vec2Pair, vec9, vec7);
		}
		return true;
	}

	// Token: 0x0600032B RID: 811 RVA: 0x000221DC File Offset: 0x000203DC
	private static Vec2 ClipIncidentFace(Vec2Pair referenceFace, Vec2Pair incidentFace, Vec2 referenceNormal, Vec2 penetrationNormal)
	{
		Vec2 v = Vec2.MulByNegI(referenceNormal);
		Fix fix = Vec2.Dot(v, incidentFace.a);
		Fix fix2 = Vec2.Dot(v, incidentFace.b);
		Fix fix3 = Vec2.Dot(v, referenceFace.a);
		Fix y = Vec2.Dot(v, referenceFace.b);
		if (fix < fix3)
		{
			Fix s = fix3 - fix;
			incidentFace.a += s * v;
		}
		else if (fix > y)
		{
			Fix s2 = fix - y;
			incidentFace.a -= s2 * v;
		}
		if (fix2 < fix3)
		{
			Fix s3 = fix3 - fix2;
			incidentFace.b += s3 * v;
		}
		else if (fix2 > y)
		{
			Fix s4 = fix2 - y;
			incidentFace.b -= s4 * v;
		}
		Fix x = Vec2.Dot(penetrationNormal, incidentFace.a);
		Fix y2 = Vec2.Dot(penetrationNormal, incidentFace.b);
		if (!(x > y2))
		{
			return incidentFace.b;
		}
		return incidentFace.a;
	}

	// Token: 0x0600032C RID: 812 RVA: 0x00022324 File Offset: 0x00020524
	private static Vec2Pair CollisionFace(Vec2 tr, Vec2 br, Vec2 tl, Vec2 bl, Vec2 p, Vec2 inverseExtents, out Vec2 bestFaceNormal)
	{
		inverseExtents *= (Fix)0.5f;
		Vec4 vec = new Vec4
		{
			x = Vec2.Dot(p, tr),
			y = Vec2.Dot(p, br),
			z = Vec2.Dot(p, tl),
			w = Vec2.Dot(p, bl)
		};
		if (vec.x >= vec.y && vec.x >= vec.z && vec.x >= vec.w)
		{
			Vec2 vec2 = Vec2.MulByI(br - tr) * inverseExtents.y;
			Vec2 vec3 = Vec2.MulByI(tr - tl) * inverseExtents.x;
			if (Fix.Abs(Vec2.Dot(vec2, p)) > Fix.Abs(Vec2.Dot(vec3, p)))
			{
				bestFaceNormal = vec2;
				return new Vec2Pair(tr, br);
			}
			bestFaceNormal = vec3;
			return new Vec2Pair(tl, tr);
		}
		else if (vec.y >= vec.x && vec.y >= vec.z && vec.y >= vec.w)
		{
			Vec2 vec4 = Vec2.MulByI(br - tr) * inverseExtents.y;
			Vec2 vec5 = Vec2.MulByI(bl - br) * inverseExtents.x;
			if (Fix.Abs(Vec2.Dot(vec4, p)) > Fix.Abs(Vec2.Dot(vec5, p)))
			{
				bestFaceNormal = vec4;
				return new Vec2Pair(tr, br);
			}
			bestFaceNormal = vec5;
			return new Vec2Pair(br, bl);
		}
		else if (vec.z >= vec.x && vec.z >= vec.y && vec.z >= vec.w)
		{
			Vec2 vec6 = Vec2.MulByI(tl - bl) * inverseExtents.y;
			Vec2 vec7 = Vec2.MulByI(tr - tl) * inverseExtents.x;
			if (Fix.Abs(Vec2.Dot(vec6, p)) > Fix.Abs(Vec2.Dot(vec7, p)))
			{
				bestFaceNormal = vec6;
				return new Vec2Pair(bl, tl);
			}
			bestFaceNormal = vec7;
			return new Vec2Pair(tl, tr);
		}
		else
		{
			Vec2 vec8 = Vec2.MulByI(tl - bl) * inverseExtents.y;
			Vec2 vec9 = Vec2.MulByI(bl - br) * inverseExtents.x;
			if (Fix.Abs(Vec2.Dot(vec8, p)) > Fix.Abs(Vec2.Dot(vec9, p)))
			{
				bestFaceNormal = vec8;
				return new Vec2Pair(bl, tl);
			}
			bestFaceNormal = vec9;
			return new Vec2Pair(br, bl);
		}
	}

	// Token: 0x0600032D RID: 813 RVA: 0x00022624 File Offset: 0x00020824
	private static bool SATobb(Vec2 minMax1, Vec2 minMax2, Vec2 newDir, ref Fix minPen, ref Vec2 minDir, Fix invDirMag)
	{
		Fix fix = minMax1.y - minMax2.x;
		Fix fix2 = minMax2.y - minMax1.x;
		if (fix < Fix.Zero || fix2 < Fix.Zero)
		{
			return true;
		}
		fix *= invDirMag;
		fix2 *= invDirMag;
		if (fix < minPen)
		{
			minPen = fix;
			minDir = newDir * invDirMag;
		}
		if (fix2 < minPen)
		{
			minPen = fix2;
			minDir = -newDir * invDirMag;
		}
		return false;
	}

	// Token: 0x0600032E RID: 814 RVA: 0x000226D4 File Offset: 0x000208D4
	public static bool CollisionTest(Circle c, RoundedRect rb, ref CollisionManifold collisionManifold)
	{
		Box box = rb.box;
		c.radius += rb.radius;
		Vec2 vec = box.center + box.right + box.up;
		Vec2 vec2 = box.center + box.right - box.up;
		Vec2 vec3 = box.center - box.right + box.up;
		box.center - box.right - box.up;
		Vec2 v = PhysTools.ClosestPointOnLine(vec2, vec, c.center, (Fix)0.5 * box.inverseExtents.y);
		Vec2 v2 = PhysTools.ClosestPointOnLine(vec3, vec, c.center, (Fix)0.5 * box.inverseExtents.x);
		Vec2 v3 = v - box.right - box.right;
		Vec2 v4 = v2 - box.up - box.up;
		Vec2 vec4 = v - c.center;
		Vec2 vec5 = v3 - c.center;
		Vec2 vec6 = v2 - c.center;
		Vec2 vec7 = v4 - c.center;
		Fix fix = Vec2.SqrMagnitude(vec4);
		Fix fix2 = Vec2.SqrMagnitude(vec5);
		Fix fix3 = Vec2.SqrMagnitude(vec6);
		Fix fix4 = Vec2.SqrMagnitude(vec7);
		Vec2 v5 = vec4;
		Fix fix5 = fix;
		if (fix2 < fix5)
		{
			fix5 = fix2;
			v5 = vec5;
		}
		if (fix3 < fix5)
		{
			fix5 = fix3;
			v5 = vec6;
		}
		if (fix4 < fix5)
		{
			fix5 = fix4;
			v5 = vec7;
		}
		Fix y = c.radius * c.radius;
		if (v != vec && v != vec2 && v2 != vec3 && v2 != vec)
		{
			if (fix5 == Fix.Zero)
			{
				collisionManifold.penetration = c.radius;
				collisionManifold.normal = -Vec2.Normalized(rb.box.center - c.center);
				collisionManifold.contactPoint = c.center + collisionManifold.normal * (c.radius - rb.radius);
				return true;
			}
			fix5 = Fix.Sqrt(fix5);
			collisionManifold.penetration = fix5 + c.radius;
			collisionManifold.normal = -v5 / fix5;
			collisionManifold.contactPoint = c.center + collisionManifold.normal * (c.radius - rb.radius);
			return true;
		}
		else
		{
			if (fix5 > y)
			{
				return false;
			}
			if (fix5 == Fix.Zero)
			{
				collisionManifold.penetration = c.radius;
				collisionManifold.normal = Vec2.Normalized(rb.box.center - c.center);
				collisionManifold.contactPoint = c.center + collisionManifold.normal * (c.radius - rb.radius);
				return true;
			}
			fix5 = Fix.Sqrt(fix5);
			collisionManifold.penetration = c.radius - fix5;
			collisionManifold.normal = v5 / fix5;
			collisionManifold.contactPoint = c.center + collisionManifold.normal * (c.radius - rb.radius);
			return true;
		}
	}

	// Token: 0x0600032F RID: 815 RVA: 0x00022A8C File Offset: 0x00020C8C
	public static bool CollisionTest(Circle c, RoundedRect rb)
	{
		Box box = rb.box;
		c.radius += rb.radius;
		return PhysTools.CollisionTest(c, box);
	}

	// Token: 0x06000330 RID: 816 RVA: 0x00022AC4 File Offset: 0x00020CC4
	public static bool CollisionTest(Circle c, Box b, ref CollisionManifold collisionManifold)
	{
		Vec2 vec = b.center + b.right + b.up;
		Vec2 vec2 = b.center + b.right - b.up;
		Vec2 vec3 = b.center - b.right + b.up;
		b.center - b.right - b.up;
		Vec2 v = PhysTools.ClosestPointOnLine(vec2, vec, c.center, (Fix)0.5 * b.inverseExtents.y);
		Vec2 v2 = PhysTools.ClosestPointOnLine(vec3, vec, c.center, (Fix)0.5 * b.inverseExtents.x);
		Vec2 v3 = v - b.right - b.right;
		Vec2 v4 = v2 - b.up - b.up;
		Vec2 v5 = v - c.center;
		Vec2 v6 = v3 - c.center;
		Vec2 v7 = v2 - c.center;
		Vec2 v8 = v4 - c.center;
		Fix fix = Vec2.SqrMagnitude(v5);
		Fix fix2 = Vec2.SqrMagnitude(v6);
		Fix fix3 = Vec2.SqrMagnitude(v7);
		Fix fix4 = Vec2.SqrMagnitude(v8);
		Vec2 v9 = b.right * b.inverseExtents.x;
		Fix fix5 = fix;
		if (fix2 < fix5)
		{
			fix5 = fix2;
			v9 = -v9;
		}
		if (fix3 < fix5)
		{
			fix5 = fix3;
			v9 = b.up * b.inverseExtents.y;
		}
		if (fix4 < fix5)
		{
			fix5 = fix4;
			v9 = -b.up * b.inverseExtents.y;
		}
		Fix y = c.radius * c.radius;
		if (v != vec && v != vec2 && v2 != vec3 && v2 != vec)
		{
			fix5 = Fix.Sqrt(fix5);
			collisionManifold.penetration = fix5 + c.radius;
			collisionManifold.normal = -v9;
			collisionManifold.contactPoint = c.center + collisionManifold.normal * c.radius;
			return true;
		}
		if (fix5 > y)
		{
			return false;
		}
		fix5 = Fix.Sqrt(fix5);
		collisionManifold.penetration = c.radius - fix5;
		collisionManifold.normal = -v9;
		collisionManifold.contactPoint = c.center + collisionManifold.normal * c.radius;
		return true;
	}

	// Token: 0x06000331 RID: 817 RVA: 0x00022D90 File Offset: 0x00020F90
	public static bool CollisionTest(Circle c, Box b)
	{
		Vec2 vec = b.center + b.right + b.up;
		Vec2 vec2 = b.center + b.right - b.up;
		Vec2 vec3 = b.center - b.right + b.up;
		b.center - b.right - b.up;
		Vec2 v = PhysTools.ClosestPointOnLine(vec2, vec, c.center, (Fix)0.5 * b.inverseExtents.y);
		Vec2 v2 = v - b.right - b.right;
		Vec2 v3 = PhysTools.ClosestPointOnLine(vec3, vec, c.center, (Fix)0.5 * b.inverseExtents.x);
		Vec2 v4 = v3 - b.up - b.up;
		Vec4 vec4 = new Vec4
		{
			x = Vec2.SqrMagnitude(v - c.center),
			y = Vec2.SqrMagnitude(v2 - c.center),
			z = Vec2.SqrMagnitude(v3 - c.center),
			w = Vec2.SqrMagnitude(v4 - c.center)
		};
		Fix fix = vec4.x;
		fix = ((vec4.y < fix) ? vec4.y : fix);
		fix = ((vec4.z < fix) ? vec4.z : fix);
		fix = ((vec4.w < fix) ? vec4.w : fix);
		return fix < c.radius * c.radius || (v != vec && v != vec2 && v3 != vec3 && v3 != vec);
	}

	// Token: 0x06000332 RID: 818 RVA: 0x00022FAC File Offset: 0x000211AC
	public static Vec2 ClosestPointOnLine(Vec2 a, Vec2 b, Vec2 x, Fix inverseLength)
	{
		Vec2 vec = b - a;
		Fix y = Vec2.Dot(a, vec);
		Fix y2 = Vec2.Dot(b, vec);
		Fix x2 = Vec2.Dot(x, vec);
		Vec2 result;
		if (x2 > y2)
		{
			result = b;
		}
		else if (x2 < y)
		{
			result = a;
		}
		else
		{
			vec *= inverseLength;
			result = a + vec * (x2 - y) * inverseLength;
		}
		return result;
	}

	// Token: 0x06000333 RID: 819 RVA: 0x0002301C File Offset: 0x0002121C
	public static Vec2 ClosestPointOnLineToOrigin(Vec2 a, Vec2 b, Fix inverseSqrdDist)
	{
		Vec2 vec = b - a;
		Fix fix = Vec2.Dot(a, vec);
		Fix y = Vec2.Dot(b, vec);
		Vec2 result;
		if (Fix.Zero > y)
		{
			result = b;
		}
		else if (Fix.Zero < fix)
		{
			result = a;
		}
		else
		{
			result = a + vec * -fix * inverseSqrdDist;
		}
		return result;
	}

	// Token: 0x06000334 RID: 820 RVA: 0x00023080 File Offset: 0x00021280
	private static Vec2 MinMaxProjection(Vec2 v, Vec2 u, Vec2 p)
	{
		Fix fix = Vec2.Dot(p, v);
		Fix fix2 = Vec2.Dot(p, u);
		if (!(fix2 < fix))
		{
			return new Vec2(fix, fix2);
		}
		return new Vec2(fix2, fix);
	}

	// Token: 0x06000335 RID: 821 RVA: 0x000230B8 File Offset: 0x000212B8
	public static Vec2 MinMaxProjection(Vec2 tr, Vec2 br, Vec2 tl, Vec2 bl, Vec2 p)
	{
		Vec4 vec = new Vec4
		{
			x = Vec2.Dot(p, tr),
			y = Vec2.Dot(p, br),
			z = Vec2.Dot(p, tl),
			w = Vec2.Dot(p, bl)
		};
		if (vec.x > vec.y)
		{
			Fix x = vec.x;
			vec.x = vec.y;
			vec.y = x;
		}
		if (vec.z > vec.w)
		{
			Fix z = vec.z;
			vec.z = vec.w;
			vec.w = z;
		}
		if (vec.x > vec.z)
		{
			Fix x2 = vec.x;
			vec.x = vec.z;
			vec.z = x2;
		}
		if (vec.y > vec.w)
		{
			Fix y = vec.y;
			vec.y = vec.w;
			vec.w = y;
		}
		return new Vec2(vec.x, vec.w);
	}

	// Token: 0x06000336 RID: 822 RVA: 0x000231DC File Offset: 0x000213DC
	public static bool CollisionTest(Circle c, AABB r)
	{
		Vec2 vec = (r.max - r.min) * (Fix)0.5;
		Vec2 vec2;
		Vec2 v = vec2 = r.min + vec - c.center;
		vec2.x = ((vec2.x > vec.x) ? vec.x : vec2.x);
		vec2.x = ((vec2.x < -vec.x) ? (-vec.x) : vec2.x);
		vec2.y = ((vec2.y > vec.y) ? vec.y : vec2.y);
		vec2.y = ((vec2.y < -vec.y) ? (-vec.y) : vec2.y);
		Fix x = Vec2.SqrMagnitude(v - vec2);
		return v == vec2 || x < c.radius * c.radius;
	}

	// Token: 0x06000337 RID: 823 RVA: 0x0002330C File Offset: 0x0002150C
	public static bool CollisionTest(Circle c, AABB r, ref CollisionManifold collisionInfo)
	{
		Vec2 vec = (r.max - r.min) * (Fix)0.5;
		Vec2 u = r.min + vec;
		Vec2 vec2 = c.center - u;
		Vec2 vec3 = vec2;
		vec3.x = ((vec3.x > vec.x) ? vec.x : vec3.x);
		vec3.x = ((vec3.x < -vec.x) ? (-vec.x) : vec3.x);
		vec3.y = ((vec3.y > vec.y) ? vec.y : vec3.y);
		vec3.y = ((vec3.y < -vec.y) ? (-vec.y) : vec3.y);
		if (vec3 == vec2)
		{
			Fix fix = vec.y - Fix.Abs(vec2.y);
			Fix x = vec.x - Fix.Abs(vec2.x);
			if (x < fix)
			{
				collisionInfo.normal = ((vec2.x > Fix.Zero) ? Vec2.right : Vec2.left);
				collisionInfo.penetration = x + c.radius;
			}
			else
			{
				collisionInfo.normal = ((vec2.y > Fix.Zero) ? Vec2.up : Vec2.down);
				collisionInfo.penetration = fix + c.radius;
			}
			return true;
		}
		Vec2 vec4 = vec3 - vec2;
		Fix radius = c.radius;
		Fix x2 = Vec2.SqrMagnitude(vec4);
		if (x2 > radius * radius)
		{
			return false;
		}
		Fix fix2 = Fix.Sqrt(x2);
		vec4 /= fix2;
		collisionInfo.normal = vec4;
		collisionInfo.penetration = radius - fix2;
		return true;
	}

	// Token: 0x06000338 RID: 824 RVA: 0x00023524 File Offset: 0x00021724
	public static void ApplyImpulseToBody(Vec2 Impulse, Vec2 contactVector, ref PhysicsBody body)
	{
		if (body.IsComposite())
		{
			CompositeBody compositeParent = body.compositeParent;
			compositeParent.combinedBody.velocity = compositeParent.combinedBody.velocity + body.compositeParent.combinedBody.inverseMass * Impulse;
			CompositeBody compositeParent2 = body.compositeParent;
			compositeParent2.combinedBody.angularVelocity = compositeParent2.combinedBody.angularVelocity + body.compositeParent.combinedBody.inverseMomentOfInertia * Vec2.Cross(contactVector, Impulse);
			return;
		}
		body.velocity += body.inverseMass * Impulse;
		body.angularVelocity += body.inverseMomentOfInertia * Vec2.Cross(contactVector, Impulse);
	}

	// Token: 0x06000339 RID: 825 RVA: 0x000235F8 File Offset: 0x000217F8
	public static void ResolveCollision(CollisionManifold collisionInfo, ref PhysicsBody bodyA, ref PhysicsBody bodyB, Vec2 posA, Vec2 posB)
	{
		PhysicsBody physicsBody = bodyA;
		if (bodyA.IsComposite())
		{
			physicsBody = bodyA.compositeParent.combinedBody;
			posA = bodyA.compositeParent.position;
		}
		PhysicsBody physicsBody2 = bodyB;
		if (bodyB.IsComposite())
		{
			physicsBody2 = bodyB.compositeParent.combinedBody;
			posB = bodyB.compositeParent.position;
		}
		Debug.DrawRay((Vector3)posA, -(Vector3)(collisionInfo.normal * collisionInfo.penetration), Color.yellow);
		Debug.DrawRay((Vector3)posB, (Vector3)(collisionInfo.normal * collisionInfo.penetration), Color.red);
		Vec2 vec = Vec2.NormalizedSafe(collisionInfo.contactPoint - posA);
		Vec2 vec2 = Vec2.NormalizedSafe(collisionInfo.contactPoint - posB);
		Vec2 vec3 = physicsBody2.velocity + Vec2.CrossProduct2(physicsBody2.angularVelocity, vec2) - physicsBody.velocity - Vec2.CrossProduct2(physicsBody.angularVelocity, vec);
		Fix fix = Vec2.Dot(vec3, collisionInfo.normal);
		if (fix > Fix.Zero)
		{
			return;
		}
		Fix x = Fix.One + ((physicsBody.bounciness > physicsBody2.bounciness) ? physicsBody.bounciness : physicsBody2.bounciness);
		Fix fix2 = Vec2.Cross(vec, collisionInfo.normal);
		fix2 = fix2 * fix2 * physicsBody.inverseMomentOfInertia;
		Fix fix3 = Vec2.Cross(vec2, collisionInfo.normal);
		fix3 = fix3 * fix3 * physicsBody2.inverseMomentOfInertia;
		Fix y = Fix.One / (physicsBody.inverseMass + physicsBody2.inverseMass + fix2 + fix3);
		Fix fix4 = -x * fix * y;
		Vec2 vec4 = fix4 * collisionInfo.normal;
		Debug.DrawRay((Vector3)posA, -(Vector3)vec4 * 2f, Color.cyan);
		Debug.DrawRay((Vector3)posB, (Vector3)vec4 * 2f, Color.cyan);
		PhysTools.ApplyImpulseToBody(-vec4, vec, ref bodyA);
		PhysTools.ApplyImpulseToBody(vec4, vec2, ref bodyB);
		vec3 = physicsBody2.velocity + Vec2.CrossProduct2(physicsBody2.angularVelocity, vec2) - physicsBody.velocity - Vec2.CrossProduct2(physicsBody.angularVelocity, vec);
		Vec2 v = new Vec2(-collisionInfo.normal.y, collisionInfo.normal.x);
		v = (Fix)((long)Fix.Sign(Vec2.Dot(v, vec3))) * v;
		fix = -Vec2.Dot(v, vec3);
		Fix fix5 = fix * y;
		Fix fix6 = Fix.Max(physicsBody.staticFriction, physicsBody2.staticFriction);
		Vec2 vec5;
		if (Fix.Abs(fix5) < fix4 * fix6)
		{
			vec5 = fix5 * v;
		}
		else
		{
			fix6 = Fix.Max(physicsBody.dynamicFriction, physicsBody2.dynamicFriction);
			vec5 = -fix4 * v * fix6;
		}
		Debug.DrawRay((Vector3)posA, -(Vector3)vec5 * 2f, Color.blue);
		Debug.DrawRay((Vector3)posB, (Vector3)vec5 * 2f, Color.blue);
		PhysTools.ApplyImpulseToBody(-vec5, vec, ref bodyA);
		PhysTools.ApplyImpulseToBody(vec5, vec2, ref bodyB);
	}

	// Token: 0x0600033A RID: 826 RVA: 0x00023990 File Offset: 0x00021B90
	public static Vec2Pair PositionalCorrection(CollisionManifold collisionInfo, Fix invMassA, Fix invMassB)
	{
		Fix fix = collisionInfo.penetration - PhysTools.slop;
		fix = ((fix < Fix.Zero) ? Fix.Zero : fix);
		Vec2 v = fix / (invMassA + invMassB) * PhysTools.posCorrectionStr * collisionInfo.normal;
		Vec2 a = -invMassA * v;
		Vec2 b = invMassB * v;
		return new Vec2Pair(a, b);
	}

	// Token: 0x0600033B RID: 827 RVA: 0x00023A04 File Offset: 0x00021C04
	public static Vec2Pair FullPositionalCorrection(CollisionManifold collisionInfo, Fix invMassA, Fix invMassB)
	{
		Fix fix = collisionInfo.penetration - PhysTools.slop;
		fix = ((fix < Fix.Zero) ? Fix.Zero : fix);
		Vec2 v = fix / (invMassA + invMassB) * Fix.One * collisionInfo.normal;
		Vec2 a = -invMassA * v;
		Vec2 b = invMassB * v;
		return new Vec2Pair(a, b);
	}

	// Token: 0x0600033C RID: 828 RVA: 0x00023A75 File Offset: 0x00021C75
	public static bool OverlapPoint(Circle c, Vec2 point)
	{
		return Vec2.SqrMagnitude(c.center - point) < c.radius * c.radius;
	}

	// Token: 0x0600033D RID: 829 RVA: 0x00023AA0 File Offset: 0x00021CA0
	public static bool OverlapPoint(Box b, Vec2 point)
	{
		Vec2 center = b.center;
		Vec2 u = b.up * b.inverseExtents.y;
		Vec2 u2 = b.right * b.inverseExtents.x;
		Fix value = Vec2.Dot(center - point, u2) * b.inverseExtents.x;
		Fix value2 = Vec2.Dot(center - point, u) * b.inverseExtents.y;
		return Fix.Abs(value) <= 1L && Fix.Abs(value2) <= 1L;
	}

	// Token: 0x0600033E RID: 830 RVA: 0x00023B3C File Offset: 0x00021D3C
	public static bool OverlapPoint(RoundedRect rr, Vec2 point)
	{
		Vec2 center = rr.box.center;
		Vec2 u = rr.box.up * rr.box.inverseExtents.y;
		Vec2 u2 = rr.box.right * rr.box.inverseExtents.x;
		Fix y = Fix.One + rr.radius * rr.box.inverseExtents.y;
		Fix y2 = Fix.One + rr.radius * rr.box.inverseExtents.x;
		Fix x = Fix.Abs(Vec2.Dot(center - point, u2) * rr.box.inverseExtents.x);
		Fix x2 = Fix.Abs(Vec2.Dot(center - point, u) * rr.box.inverseExtents.y);
		bool flag = x <= y2 && x2 <= 1L;
		bool flag2 = x <= 1L && x2 <= y;
		if (!(x <= y2) || !(x2 <= y))
		{
			return false;
		}
		if (flag2 || flag)
		{
			return true;
		}
		Vec2 v = center + rr.box.right + rr.box.up;
		Vec2 v2 = center + rr.box.right - rr.box.up;
		Vec2 v3 = center - rr.box.right + rr.box.up;
		Vec2 v4 = center - rr.box.right - rr.box.up;
		Fix y3 = rr.radius * rr.radius;
		return Vec2.SqrMagnitude(v - point) < y3 || Vec2.SqrMagnitude(v2 - point) < y3 || Vec2.SqrMagnitude(v3 - point) < y3 || Vec2.SqrMagnitude(v4 - point) < y3;
	}

	// Token: 0x0600033F RID: 831 RVA: 0x00023D81 File Offset: 0x00021F81
	public static Vec2 NormalAtPoint(Vec2 pos, Circle c)
	{
		return Vec2.NormalizedSafe(pos - c.center);
	}

	// Token: 0x06000340 RID: 832 RVA: 0x00023D94 File Offset: 0x00021F94
	public static Vec2 NormalAtPoint(this IPhysicsCollider icollider, Vec2 pos)
	{
		switch (icollider.shape)
		{
		case Shape.Circle:
			return PhysTools.NormalAtPoint(pos, DetPhysics.Get().circles.colliders[DetPhysics.Get().circles.ColliderIndex(icollider.GetPhysicsParent().instanceId)]);
		case Shape.Box:
			return PhysTools.NormalAtPoint(pos, DetPhysics.Get().boxes.colliders[DetPhysics.Get().boxes.ColliderIndex(icollider.GetPhysicsParent().instanceId)]);
		case Shape.RoundedRect:
			return PhysTools.NormalAtPoint(pos, DetPhysics.Get().roundedRects.colliders[DetPhysics.Get().roundedRects.ColliderIndex(icollider.GetPhysicsParent().instanceId)]);
		default:
			return Vec2.up;
		}
	}

	// Token: 0x06000341 RID: 833 RVA: 0x00023E64 File Offset: 0x00022064
	public static Vec2 NormalAtPoint(Vec2 pos, Box b)
	{
		Vec2 center = b.center;
		Vec2 vec = b.up * b.inverseExtents.y;
		Vec2 vec2 = b.right * b.inverseExtents.x;
		Fix fix = -Vec2.Dot(center - pos, vec2) * b.inverseExtents.x;
		Fix fix2 = -Vec2.Dot(center - pos, vec) * b.inverseExtents.y;
		Fix y = Fix.Max(Fix.Abs(fix), (Fix)0.001f);
		Fix y2 = Fix.Max(Fix.Abs(fix2), (Fix)0.001f);
		bool flag = fix / y2 >= 1L;
		bool flag2 = fix / y2 <= -1L;
		bool flag3 = fix2 / y <= -1L;
		if (fix2 / y >= 1L)
		{
			return vec;
		}
		if (flag)
		{
			return vec2;
		}
		if (flag2)
		{
			return -vec2;
		}
		if (flag3)
		{
			return -vec;
		}
		return Vec2.up;
	}

	// Token: 0x06000342 RID: 834 RVA: 0x00023F7C File Offset: 0x0002217C
	public static Vec2 NormalAtPoint(Vec2 pos, RoundedRect rr)
	{
		Vec2 center = rr.box.center;
		Vec2 u = rr.box.up * rr.box.inverseExtents.y;
		Vec2 u2 = rr.box.right * rr.box.inverseExtents.x;
		Fix.One + rr.radius * rr.box.inverseExtents.y;
		Fix.One + rr.radius * rr.box.inverseExtents.x;
		Fix fix = -Vec2.Dot(center - pos, u2) * rr.box.inverseExtents.x;
		Fix fix2 = -Vec2.Dot(center - pos, u) * rr.box.inverseExtents.y;
		Fix x = Fix.Abs(fix);
		bool flag = Fix.Abs(fix2) <= 1L;
		bool flag2 = x <= 1L;
		bool flag3 = fix >= 1L && fix2 >= 1L;
		bool flag4 = fix >= 1L && fix2 <= -1L;
		bool flag5 = fix <= -1L && fix2 >= 1L;
		bool flag6 = fix <= -1L && fix2 <= -1L;
		if (flag)
		{
			return rr.box.right * (Fix)((long)Fix.Sign2(fix));
		}
		if (flag2)
		{
			return rr.box.up * (Fix)((long)Fix.Sign2(fix2));
		}
		if (flag3)
		{
			Vec2 u3 = center + rr.box.right + rr.box.up;
			return Vec2.NormalizedSafe(pos - u3);
		}
		if (flag4)
		{
			Vec2 u4 = center + rr.box.right - rr.box.up;
			return Vec2.NormalizedSafe(pos - u4);
		}
		if (flag5)
		{
			Vec2 u5 = center - rr.box.right + rr.box.up;
			return Vec2.NormalizedSafe(pos - u5);
		}
		if (flag6)
		{
			Vec2 u6 = center - rr.box.right - rr.box.up;
			return Vec2.NormalizedSafe(pos - u6);
		}
		return Vec2.up;
	}

	// Token: 0x06000343 RID: 835 RVA: 0x00024210 File Offset: 0x00022410
	public static Vec2 SupportFun_box(Box b, Vec2 dir)
	{
		Fix x = Vec2.Dot(b.right, dir);
		Fix x2 = Vec2.Dot(b.up, dir);
		bool flag = x < Fix.Zero;
		bool flag2 = x2 < Fix.Zero;
		if (!flag && !flag2)
		{
			return b.center + b.right + b.up;
		}
		if (flag && !flag2)
		{
			return b.center - b.right + b.up;
		}
		if (flag2 && !flag)
		{
			return b.center + b.right - b.up;
		}
		return b.center - b.right - b.up;
	}

	// Token: 0x06000344 RID: 836 RVA: 0x000242D2 File Offset: 0x000224D2
	public static bool IsApproximatelyZero(Fix x)
	{
		return x < Fix.FromRaw(6L) && x > Fix.FromRaw(-6L);
	}

	// Token: 0x06000345 RID: 837 RVA: 0x000242F4 File Offset: 0x000224F4
	public static Vec2 SupportFun_RoundedRect_slow(RoundedRect rb1, Vec2 dir_normalized)
	{
		Fix x = Vec2.Dot(rb1.box.right, dir_normalized);
		Fix x2 = Vec2.Dot(rb1.box.up, dir_normalized);
		bool flag = x < Fix.Zero;
		bool flag2 = x2 < Fix.Zero;
		Fix y = Fix.FromRaw(6L);
		Fix y2 = Fix.FromRaw(-6L);
		bool flag3 = x < y && x > y2;
		bool flag4 = x2 < y && x2 > y2;
		if (flag3 || flag4)
		{
			if (flag3 && flag2)
			{
				Debug.Log("bl");
				return rb1.box.center - rb1.box.right - rb1.box.up + dir_normalized * rb1.radius;
			}
			if (flag3 && !flag2)
			{
				Debug.Log("tr");
				return rb1.box.center + rb1.box.right + rb1.box.up + dir_normalized * rb1.radius;
			}
			if (flag4 && flag)
			{
				Debug.Log("tl");
				return rb1.box.center - rb1.box.right + rb1.box.up + dir_normalized * rb1.radius;
			}
			Debug.Log("br");
			return rb1.box.center + rb1.box.right - rb1.box.up + dir_normalized * rb1.radius;
		}
		else
		{
			if (!flag && !flag2)
			{
				return rb1.box.center + rb1.box.right + rb1.box.up + dir_normalized * rb1.radius;
			}
			if (flag && !flag2)
			{
				return rb1.box.center - rb1.box.right + rb1.box.up + dir_normalized * rb1.radius;
			}
			if (flag2 && !flag)
			{
				return rb1.box.center + rb1.box.right - rb1.box.up + dir_normalized * rb1.radius;
			}
			return rb1.box.center - rb1.box.right - rb1.box.up + dir_normalized * rb1.radius;
		}
	}

	// Token: 0x06000346 RID: 838 RVA: 0x000245BC File Offset: 0x000227BC
	public static Vec2 SupportFun_RoundedRect(RoundedRect rb1, Vec2 dir_normalized)
	{
		Fix x = Vec2.Dot(rb1.box.right, dir_normalized);
		Fix x2 = Vec2.Dot(rb1.box.up, dir_normalized);
		bool flag = x < Fix.Zero;
		bool flag2 = x2 < Fix.Zero;
		if (!flag && !flag2)
		{
			return rb1.box.center + rb1.box.right + rb1.box.up + dir_normalized * rb1.radius;
		}
		if (flag && !flag2)
		{
			return rb1.box.center - rb1.box.right + rb1.box.up + dir_normalized * rb1.radius;
		}
		if (flag2 && !flag)
		{
			return rb1.box.center + rb1.box.right - rb1.box.up + dir_normalized * rb1.radius;
		}
		return rb1.box.center - rb1.box.right - rb1.box.up + dir_normalized * rb1.radius;
	}

	// Token: 0x06000347 RID: 839 RVA: 0x00024708 File Offset: 0x00022908
	public static Vec2 TripleProduct(Vec2 a, Vec2 b, Vec2 c)
	{
		return new Vec2(a.y * (b.x * c.y - b.y * c.x), a.x * (b.y * c.x - b.x * c.y));
	}

	// Token: 0x06000348 RID: 840 RVA: 0x00024780 File Offset: 0x00022980
	public static Vec2 SupportFun_box(Vec2 right, Vec2 up, Vec2 tr, Vec2 tl, Vec2 br, Vec2 bl, Vec2 dir)
	{
		bool flag = Vec2.Dot(right, dir) < Fix.Zero;
		bool flag2 = Vec2.Dot(up, dir) < Fix.Zero;
		if (!flag && !flag2)
		{
			return tr;
		}
		if (flag && !flag2)
		{
			return tl;
		}
		if (flag2 && !flag)
		{
			return br;
		}
		return bl;
	}

	// Token: 0x06000349 RID: 841 RVA: 0x000247CE File Offset: 0x000229CE
	public static Vec2 SupportFun_line(Vec2 a, Vec2 b, Vec2 dir)
	{
		if (!(Vec2.Dot(b - a, dir) < Fix.Zero))
		{
			return b;
		}
		return a;
	}

	// Token: 0x04000349 RID: 841
	private static readonly Fix posCorrectionStr = (Fix)0.3f;

	// Token: 0x0400034A RID: 842
	private static readonly Fix slop = (Fix)0.01f;

	// Token: 0x0400034B RID: 843
	public const float RadiansToDegrees = 57.295776f;

	// Token: 0x0400034C RID: 844
	public const float DegreesToRadians = 0.017453292f;
}
