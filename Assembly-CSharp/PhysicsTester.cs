using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000162 RID: 354
public class PhysicsTester : MonoBehaviour
{
	// Token: 0x06000C2A RID: 3114 RVA: 0x0006F540 File Offset: 0x0006D740
	private void OnDrawGizmos()
	{
		if (DetPhysics.Get() == null)
		{
			return;
		}
		this.upVector2 = Vec2.NormalizedSafe(this.upVector2);
		Box box = new Box
		{
			center = this.pos1,
			layer = 1,
			right = new Vec2(this.rotation) * this.extents1.x,
			up = Vec2.MulByI(new Vec2(this.rotation)) * this.extents1.y,
			inverseExtents = new Vec2(Fix.One / this.extents1.x, Fix.One / this.extents1.y)
		};
		Box box2 = new Box
		{
			center = this.pos2,
			layer = 1,
			right = new Vec2(this.rotation2) * this.extents2.x,
			up = Vec2.MulByI(new Vec2(this.rotation2)) * this.extents2.y,
			inverseExtents = new Vec2(Fix.One / this.extents2.x, Fix.One / this.extents2.y)
		};
		RoundedRect roundedRect = new RoundedRect
		{
			box = box,
			radius = this.radius
		};
		RoundedRect roundedRect2 = new RoundedRect
		{
			box = box2,
			radius = this.radius2
		};
		Gizmos.color = Color.black;
		this.drawMinkowskiDifference(roundedRect, roundedRect2);
		Vec2 v = Vec2.zero;
		Vec2 v2 = Vec2.up;
		Fix s = Fix.MaxValue;
		CollisionManifold collisionManifold = default(CollisionManifold);
		bool flag;
		if (this.showA)
		{
			flag = PhysTools.CollisionTest(roundedRect, roundedRect2, ref collisionManifold);
			v = collisionManifold.contactPoint;
			v2 = collisionManifold.normal;
			s = collisionManifold.penetration;
		}
		else
		{
			flag = this.minkowski_rbox_rbox_looped(ref roundedRect, ref roundedRect2, ref collisionManifold);
			v = collisionManifold.contactPoint;
			v2 = collisionManifold.normal;
			s = collisionManifold.penetration;
		}
		Debug.DrawRay((Vector3)collisionManifold.contactPoint, -(Vector3)(collisionManifold.normal * collisionManifold.penetration), Color.red);
		Debug.DrawRay((Vector3)collisionManifold.contactPoint, (Vector3)(collisionManifold.normal * collisionManifold.penetration), Color.blue);
		Fix fix = roundedRect.radius;
		Gizmos.color = (flag ? Color.green : Color.white);
		Vector3 vector = (Vector3)(box.center + box.right + box.up);
		Vector3 vector2 = (Vector3)(box.center + box.right - box.up);
		Vector3 vector3 = (Vector3)(box.center - box.right + box.up);
		Vector3 vector4 = (Vector3)(box.center - box.right - box.up);
		Gizmos.DrawLine(vector, vector3);
		Gizmos.DrawLine(vector3, vector4);
		Gizmos.DrawLine(vector4, vector2);
		Gizmos.DrawLine(vector2, vector);
		Gizmos.DrawWireSphere(vector, (float)fix);
		Gizmos.DrawWireSphere(vector3, (float)fix);
		Gizmos.DrawWireSphere(vector4, (float)fix);
		Gizmos.DrawWireSphere(vector2, (float)fix);
		Vector3 b = (Vector3)(box.up * fix * box.inverseExtents.y);
		Gizmos.DrawLine(vector + b, vector3 + b);
		b = (Vector3)(-box.right * fix * box.inverseExtents.x);
		Gizmos.DrawLine(vector3 + b, vector4 + b);
		b = (Vector3)(-box.up * fix * box.inverseExtents.y);
		Gizmos.DrawLine(vector4 + b, vector2 + b);
		b = (Vector3)(box.right * fix * box.inverseExtents.x);
		Gizmos.DrawLine(vector2 + b, vector + b);
		Fix fix2 = roundedRect2.radius;
		Gizmos.color = (flag ? Color.yellow : Color.grey);
		Vector3 vector5 = (Vector3)(box2.center + box2.right + box2.up);
		Vector3 vector6 = (Vector3)(box2.center + box2.right - box2.up);
		Vector3 vector7 = (Vector3)(box2.center - box2.right + box2.up);
		Vector3 vector8 = (Vector3)(box2.center - box2.right - box2.up);
		Gizmos.DrawLine(vector5, vector7);
		Gizmos.DrawLine(vector7, vector8);
		Gizmos.DrawLine(vector8, vector6);
		Gizmos.DrawLine(vector6, vector5);
		Gizmos.DrawWireSphere(vector5, (float)fix2);
		Gizmos.DrawWireSphere(vector7, (float)fix2);
		Gizmos.DrawWireSphere(vector8, (float)fix2);
		Gizmos.DrawWireSphere(vector6, (float)fix2);
		Vector3 b2 = (Vector3)(box2.up * fix2 * box2.inverseExtents.y);
		Gizmos.DrawLine(vector5 + b2, vector7 + b2);
		b2 = (Vector3)(-box2.right * fix2 * box2.inverseExtents.x);
		Gizmos.DrawLine(vector7 + b2, vector8 + b2);
		b2 = (Vector3)(-box2.up * fix2 * box2.inverseExtents.y);
		Gizmos.DrawLine(vector8 + b2, vector6 + b2);
		b2 = (Vector3)(box2.right * fix2 * box2.inverseExtents.x);
		Gizmos.DrawLine(vector6 + b2, vector5 + b2);
		Gizmos.color = 0.5f * (Color.yellow + Color.red);
		if (flag)
		{
			Gizmos.DrawWireSphere((Vector3)v, 0.05f);
			Gizmos.DrawLine((Vector3)v, (Vector3)(v - v2 * s));
		}
	}

	// Token: 0x06000C2B RID: 3115 RVA: 0x0006FC28 File Offset: 0x0006DE28
	private bool GJK_box2box_distance(Box b1, Box b2, out Fix distance)
	{
		Gizmos.color = Color.yellow;
		distance = Fix.MaxValue;
		this.colorForSimplex = 0;
		PhysicsTester.Simplex simplex = default(PhysicsTester.Simplex);
		Vec2 vec = b1.center - b2.center;
		simplex.c = PhysTools.SupportFun_box(b1, vec) - PhysTools.SupportFun_box(b2, -vec);
		simplex.b = PhysTools.SupportFun_box(b1, -vec) - PhysTools.SupportFun_box(b2, vec);
		Gizmos.DrawWireSphere((Vector3)simplex.c, 0.2f);
		Gizmos.DrawWireSphere((Vector3)simplex.b, 0.2f);
		simplex.count = 2;
		vec = PhysTools.ClosestPointOnLineToOrigin(simplex.c, simplex.b, Fix.One);
		Gizmos.color = Color.cyan;
		Gizmos.DrawRay(0.5f * Vector3.zero, -(Vector3)vec);
		Gizmos.color = Color.green;
		int num = 0;
		if (num >= 1000)
		{
			return false;
		}
		vec = -vec;
		if (vec == Vec2.zero)
		{
			distance = Fix.Zero;
			return true;
		}
		simplex.a = PhysTools.SupportFun_box(b1, vec) - PhysTools.SupportFun_box(b2, -vec);
		Gizmos.DrawWireSphere((Vector3)simplex.a, 0.2f);
		Fix x = Vec2.Dot(simplex.a, vec);
		Fix y = Vec2.Dot(simplex.c, vec);
		Fix y2 = (Fix)0.001;
		if (x - y < y2)
		{
			distance = Vec2.SqrMagnitude(vec);
			if (distance != Fix.Zero)
			{
				distance = Fix.Sqrt(distance);
			}
			return true;
		}
		this.drawSimplex(simplex);
		PhysTools.ClosestPointOnLineToOrigin(simplex.c, simplex.a, Fix.One);
		PhysTools.ClosestPointOnLineToOrigin(simplex.a, simplex.b, Fix.One);
		return false;
	}

	// Token: 0x06000C2C RID: 3116 RVA: 0x0006FE30 File Offset: 0x0006E030
	private void gjk_helper(Box b1, Box b2, ref Vec2 nearPoint, ref Fix penDepth, ref Vec2 penNormal)
	{
		Vec2 v = b1.center + b1.right + b1.up;
		Vec2 v2 = b1.center + b1.right - b1.up;
		Vec2 v3 = b1.center - b1.right + b1.up;
		Vec2 v4 = b1.center - b1.right - b1.up;
		Vec2 u = PhysTools.SupportFun_box(b2, b1.up);
		Vec2 u2 = PhysTools.SupportFun_box(b2, -b1.up);
		Vec2 u3 = PhysTools.SupportFun_box(b2, b1.right);
		Vec2 u4 = PhysTools.SupportFun_box(b2, -b1.right);
		Vec2 vec = v2 - u;
		Vec2 vec2 = v4 - u;
		Vec2 vec3 = v4 - u3;
		Vec2 vec4 = v3 - u3;
		Vec2 vec5 = v3 - u2;
		Vec2 vec6 = v - u2;
		Vec2 vec7 = v - u4;
		Vec2 vec8 = v2 - u4;
		Gizmos.DrawLine((Vector3)vec, (Vector3)vec2);
		Gizmos.DrawLine((Vector3)vec2, (Vector3)vec3);
		Gizmos.DrawLine((Vector3)vec3, (Vector3)vec4);
		Gizmos.DrawLine((Vector3)vec4, (Vector3)vec5);
		Gizmos.DrawLine((Vector3)vec5, (Vector3)vec6);
		Gizmos.DrawLine((Vector3)vec6, (Vector3)vec7);
		Gizmos.DrawLine((Vector3)vec7, (Vector3)vec8);
		Gizmos.DrawLine((Vector3)vec8, (Vector3)vec);
		Fix x = (Fix)0.5;
		Fix s = x * b1.inverseExtents.x;
		Fix s2 = x * b1.inverseExtents.y;
		Fix s3 = x * b2.inverseExtents.x;
		Fix s4 = x * b2.inverseExtents.y;
		Vec2 vec9 = Vec2.MulByI(vec2 - vec) * s;
		Vec2 vec10 = Vec2.MulByI(vec4 - vec3) * s2;
		Vec2 vec11 = Vec2.MulByI(vec6 - vec5) * s;
		Vec2 vec12 = Vec2.MulByI(vec8 - vec7) * s2;
		Vec2 vec13 = Vec2.MulByI(vec3 - vec2);
		Vec2 vec14 = Vec2.MulByI(vec5 - vec4);
		Vec2 vec15 = Vec2.MulByI(vec7 - vec6);
		Vec2 vec16 = Vec2.MulByI(vec - vec8);
		if (Vec2.Dot(b1.up, b2.up) < 0L == Vec2.Cross(b1.up, b2.up) < 0L)
		{
			vec13 *= s4;
			vec14 *= s3;
			vec15 *= s4;
			vec16 *= s3;
		}
		else
		{
			vec13 *= s3;
			vec14 *= s4;
			vec15 *= s3;
			vec16 *= s4;
		}
		Fix fix = Vec2.Dot(vec, vec9);
		Fix fix2 = Vec2.Dot(vec2, vec13);
		Fix fix3 = Vec2.Dot(vec3, vec10);
		Fix fix4 = Vec2.Dot(vec4, vec14);
		Fix fix5 = Vec2.Dot(vec5, vec11);
		Fix fix6 = Vec2.Dot(vec6, vec15);
		Fix fix7 = Vec2.Dot(vec7, vec12);
		Fix fix8 = Vec2.Dot(vec8, vec16);
		Fix fix9 = fix;
		int num = 0;
		if (fix < fix9)
		{
			fix9 = fix;
		}
		if (fix2 < fix9)
		{
			fix9 = fix2;
			num = 1;
		}
		if (fix3 < fix9)
		{
			fix9 = fix3;
			num = 2;
		}
		if (fix4 < fix9)
		{
			fix9 = fix4;
			num = 3;
		}
		if (fix5 < fix9)
		{
			fix9 = fix5;
			num = 4;
		}
		if (fix6 < fix9)
		{
			fix9 = fix6;
			num = 5;
		}
		if (fix7 < fix9)
		{
			fix9 = fix7;
			num = 6;
		}
		if (fix8 < fix9)
		{
			fix9 = fix8;
			num = 7;
		}
		penDepth = fix9;
		switch (num)
		{
		case 0:
			penNormal = -vec9;
			nearPoint = PhysTools.SupportFun_box(b2, penNormal);
			return;
		case 1:
			penNormal = vec13;
			nearPoint = PhysTools.SupportFun_box(b1, penNormal);
			return;
		case 2:
			penNormal = -vec10;
			nearPoint = PhysTools.SupportFun_box(b2, penNormal);
			return;
		case 3:
			penNormal = vec14;
			nearPoint = PhysTools.SupportFun_box(b1, penNormal);
			return;
		case 4:
			penNormal = -vec11;
			nearPoint = PhysTools.SupportFun_box(b2, penNormal);
			return;
		case 5:
			penNormal = vec15;
			nearPoint = PhysTools.SupportFun_box(b1, penNormal);
			return;
		case 6:
			penNormal = -vec12;
			nearPoint = PhysTools.SupportFun_box(b2, penNormal);
			return;
		case 7:
			penNormal = vec16;
			nearPoint = PhysTools.SupportFun_box(b1, penNormal);
			return;
		default:
			return;
		}
	}

	// Token: 0x06000C2D RID: 3117 RVA: 0x00070368 File Offset: 0x0006E568
	private bool minkowski_box_box(Box b1, Box b2, ref Vec2 nearPoint, ref Fix penDepth, ref Vec2 penNormal)
	{
		Vec2 v = b1.center + b1.right + b1.up;
		Vec2 v2 = b1.center + b1.right - b1.up;
		Vec2 v3 = b1.center - b1.right + b1.up;
		Vec2 v4 = b1.center - b1.right - b1.up;
		Vec2 u = PhysTools.SupportFun_box(b2, b1.up);
		Vec2 u2 = PhysTools.SupportFun_box(b2, -b1.up);
		Vec2 u3 = PhysTools.SupportFun_box(b2, b1.right);
		Vec2 u4 = PhysTools.SupportFun_box(b2, -b1.right);
		Vec2 vec = v2 - u;
		Vec2 vec2 = v4 - u;
		Vec2 vec3 = v4 - u3;
		Vec2 vec4 = v3 - u3;
		Vec2 vec5 = v3 - u2;
		Vec2 vec6 = v - u2;
		Vec2 vec7 = v - u4;
		Vec2 vec8 = v2 - u4;
		if (Vec2.Cross(vec2 - vec, vec) < 0L || Vec2.Cross(vec3 - vec2, vec2) < 0L || Vec2.Cross(vec4 - vec3, vec3) < 0L || Vec2.Cross(vec5 - vec4, vec4) < 0L || Vec2.Cross(vec6 - vec5, vec5) < 0L || Vec2.Cross(vec7 - vec6, vec6) < 0L || Vec2.Cross(vec8 - vec7, vec7) < 0L || Vec2.Cross(vec - vec8, vec8) < 0L)
		{
			return false;
		}
		Gizmos.DrawLine((Vector3)vec, (Vector3)vec2);
		Gizmos.DrawLine((Vector3)vec2, (Vector3)vec3);
		Gizmos.DrawLine((Vector3)vec3, (Vector3)vec4);
		Gizmos.DrawLine((Vector3)vec4, (Vector3)vec5);
		Gizmos.DrawLine((Vector3)vec5, (Vector3)vec6);
		Gizmos.DrawLine((Vector3)vec6, (Vector3)vec7);
		Gizmos.DrawLine((Vector3)vec7, (Vector3)vec8);
		Gizmos.DrawLine((Vector3)vec8, (Vector3)vec);
		Fix x = (Fix)0.5;
		Fix s = x * b1.inverseExtents.x;
		Fix s2 = x * b1.inverseExtents.y;
		Fix s3 = x * b2.inverseExtents.x;
		Fix s4 = x * b2.inverseExtents.y;
		Vec2 vec9 = Vec2.MulByI(vec2 - vec) * s;
		Vec2 vec10 = Vec2.MulByI(vec4 - vec3) * s2;
		Vec2 vec11 = Vec2.MulByI(vec6 - vec5) * s;
		Vec2 vec12 = Vec2.MulByI(vec8 - vec7) * s2;
		Vec2 vec13 = Vec2.MulByI(vec3 - vec2);
		Vec2 vec14 = Vec2.MulByI(vec5 - vec4);
		Vec2 vec15 = Vec2.MulByI(vec7 - vec6);
		Vec2 vec16 = Vec2.MulByI(vec - vec8);
		if (Vec2.Dot(b1.up, b2.up) < 0L == Vec2.Cross(b1.up, b2.up) < 0L)
		{
			vec13 *= s4;
			vec14 *= s3;
			vec15 *= s4;
			vec16 *= s3;
		}
		else
		{
			vec13 *= s3;
			vec14 *= s4;
			vec15 *= s3;
			vec16 *= s4;
		}
		Fix fix = Vec2.Dot(vec, vec9);
		Fix fix2 = Vec2.Dot(vec2, vec13);
		Fix fix3 = Vec2.Dot(vec3, vec10);
		Fix fix4 = Vec2.Dot(vec4, vec14);
		Fix fix5 = Vec2.Dot(vec5, vec11);
		Fix fix6 = Vec2.Dot(vec6, vec15);
		Fix fix7 = Vec2.Dot(vec7, vec12);
		Fix fix8 = Vec2.Dot(vec8, vec16);
		Fix fix9 = fix;
		int num = 0;
		if (fix < fix9)
		{
			fix9 = fix;
		}
		if (fix2 < fix9)
		{
			fix9 = fix2;
			num = 1;
		}
		if (fix3 < fix9)
		{
			fix9 = fix3;
			num = 2;
		}
		if (fix4 < fix9)
		{
			fix9 = fix4;
			num = 3;
		}
		if (fix5 < fix9)
		{
			fix9 = fix5;
			num = 4;
		}
		if (fix6 < fix9)
		{
			fix9 = fix6;
			num = 5;
		}
		if (fix7 < fix9)
		{
			fix9 = fix7;
			num = 6;
		}
		if (fix8 < fix9)
		{
			fix9 = fix8;
			num = 7;
		}
		penDepth = fix9;
		switch (num)
		{
		case 0:
			penNormal = -vec9;
			nearPoint = PhysTools.SupportFun_box(b2, penNormal);
			return true;
		case 1:
			penNormal = vec13;
			nearPoint = PhysTools.SupportFun_box(b1, penNormal);
			return true;
		case 2:
			penNormal = -vec10;
			nearPoint = PhysTools.SupportFun_box(b2, penNormal);
			return true;
		case 3:
			penNormal = vec14;
			nearPoint = PhysTools.SupportFun_box(b1, penNormal);
			return true;
		case 4:
			penNormal = -vec11;
			nearPoint = PhysTools.SupportFun_box(b2, penNormal);
			return true;
		case 5:
			penNormal = vec15;
			nearPoint = PhysTools.SupportFun_box(b1, penNormal);
			return true;
		case 6:
			penNormal = -vec12;
			nearPoint = PhysTools.SupportFun_box(b2, penNormal);
			return true;
		case 7:
			penNormal = vec16;
			nearPoint = PhysTools.SupportFun_box(b1, penNormal);
			return true;
		default:
			return false;
		}
	}

	// Token: 0x06000C2E RID: 3118 RVA: 0x0007097C File Offset: 0x0006EB7C
	private void clipOverlappingFaces(Vec2 a1, Vec2 a2, Vec2 b1, Vec2 b2, Fix radiusA, Fix radiusB, ref CollisionManifold manifold)
	{
		Vec2 u = a2 - a1;
		bool flag = Vec2.Dot(b1 - a1, u) < 0L;
		bool flag2 = Vec2.Dot(b2 - a2, u) <= 0L;
		bool flag3 = Vec2.Dot(a1 - b2, u) < 0L;
		if (flag && flag2)
		{
			manifold.normal = -manifold.normal;
			manifold.contactPoint = a1 + manifold.normal * radiusA;
			return;
		}
		if (!flag && flag2 && flag3)
		{
			manifold.contactPoint = b2 - manifold.normal * (radiusB - manifold.penetration);
			return;
		}
		if (!flag && flag2 && !flag3)
		{
			manifold.contactPoint = a1 + manifold.normal * radiusA;
			return;
		}
		manifold.normal = -manifold.normal;
		manifold.contactPoint = a2 + manifold.normal * radiusA;
	}

	// Token: 0x06000C2F RID: 3119 RVA: 0x00070A90 File Offset: 0x0006EC90
	private bool minkowskiFindCircleStuff(Vec2 a, Vec2 b, Vec2 circleB, Vec2 circleA, Fix totalRadius, ref CollisionManifold manifold)
	{
		Vec2 u = b - a;
		Fix y = Vec2.Dot(a, u);
		Fix y2 = Vec2.Dot(b, u);
		if (Fix.Zero > y2)
		{
			Fix x = Vec2.SqrMagnitude(circleA);
			if (x > totalRadius * totalRadius)
			{
				manifold.penetration = -Fix.One;
				return true;
			}
			manifold.penetration = Fix.Sqrt(x);
			manifold.normal = circleA / manifold.penetration;
			manifold.penetration = totalRadius - manifold.penetration;
			return true;
		}
		else
		{
			if (!(Fix.Zero < y))
			{
				return false;
			}
			Fix x2 = Vec2.SqrMagnitude(circleB);
			if (x2 > totalRadius * totalRadius)
			{
				manifold.penetration = -Fix.One;
				return true;
			}
			manifold.penetration = Fix.Sqrt(x2);
			manifold.normal = circleB / manifold.penetration;
			manifold.penetration = totalRadius - manifold.penetration;
			return true;
		}
	}

	// Token: 0x06000C30 RID: 3120 RVA: 0x00070B9C File Offset: 0x0006ED9C
	private bool minkowski_rbox_rbox_looped_ParallellAngles(Fix alignment, Fix alignmentPerp, ref RoundedRect rb1, ref RoundedRect rb2, ref CollisionManifold manifold)
	{
		Fix fix = rb1.radius + rb2.radius;
		Vec2 vec = rb1.box.center + rb1.box.right + rb1.box.up;
		Vec2 vec2 = rb1.box.center + rb1.box.right - rb1.box.up;
		Vec2 vec3 = rb1.box.center - rb1.box.right + rb1.box.up;
		Vec2 vec4 = rb1.box.center - rb1.box.right - rb1.box.up;
		Vec2 u;
		Vec2 u2;
		if (alignment == Fix.Zero && alignmentPerp > Fix.Zero)
		{
			u = rb2.box.right;
			u2 = -rb2.box.up;
		}
		else if (alignment == Fix.Zero && alignmentPerp < Fix.Zero)
		{
			u = -rb2.box.right;
			u2 = rb2.box.up;
		}
		else if (alignmentPerp == Fix.Zero && alignment < Fix.Zero)
		{
			u = -rb2.box.up;
			u2 = -rb2.box.right;
		}
		else
		{
			u = rb2.box.up;
			u2 = rb2.box.right;
		}
		Vec2 vec5 = rb2.box.center + u2 + u;
		Vec2 vec6 = rb2.box.center + u2 - u;
		Vec2 vec7 = rb2.box.center - u2 + u;
		Vec2 vec8 = rb2.box.center - u2 - u;
		Gizmos.color = Color.blue;
		Vec2 vec9 = vec2 - vec7;
		Vec2 vec10 = vec - vec8;
		Vec2 vec11 = vec3 - vec6;
		Vec2 vec12 = vec4 - vec5;
		Vec2 vec13 = rb1.box.right * rb1.box.inverseExtents.x;
		Vec2 vec14 = rb1.box.up * rb1.box.inverseExtents.y;
		Vec2 vec15 = -vec13;
		Vec2 vec16 = -vec14;
		Vec2 vec17 = vec13 * fix;
		Vec2 vec18 = vec14 * fix;
		Vec2 u3 = -vec17;
		Vec2 u4 = -vec18;
		Vec2 vec19 = vec9 + vec17;
		Vec2 vec20 = vec10 + vec18;
		Vec2 vec21 = vec11 + u3;
		Vec2 vec22 = vec12 + u4;
		Vec2 u5 = vec10 + vec17;
		Vec2 u6 = vec11 + vec18;
		Vec2 u7 = vec12 + u3;
		Vec2 u8 = vec9 + u4;
		if (Vec2.Cross(vec19 - u5, u5) < 0L || Vec2.Cross(vec20 - u6, u6) < 0L || Vec2.Cross(vec21 - u7, u7) < 0L || Vec2.Cross(vec22 - u8, u8) < 0L)
		{
			return false;
		}
		Fix fix2 = Vec2.Dot(vec19, vec13);
		Fix fix3 = Vec2.Dot(vec20, vec14);
		Fix fix4 = Vec2.Dot(vec21, vec15);
		Fix fix5 = Vec2.Dot(vec22, vec16);
		Fix fix6 = fix2;
		int num = 0;
		if (fix2 < fix6)
		{
			fix6 = fix2;
		}
		if (fix3 < fix6)
		{
			fix6 = fix3;
			num = 1;
		}
		if (fix4 < fix6)
		{
			fix6 = fix4;
			num = 2;
		}
		if (fix5 < fix6)
		{
			fix6 = fix5;
			num = 3;
		}
		manifold.penetration = fix6;
		switch (num)
		{
		case 0:
		{
			Vec2 b = vec10 + vec17;
			manifold.normal = vec13;
			if (this.minkowskiFindCircleStuff(vec19, b, vec9, vec10, fix, ref manifold) && manifold.penetration < Fix.Zero)
			{
				return false;
			}
			this.clipOverlappingFaces(vec2, vec, vec7, vec8, rb1.radius, rb2.radius, ref manifold);
			return true;
		}
		case 1:
		{
			Vec2 b2 = vec11 + vec18;
			manifold.normal = vec14;
			if (this.minkowskiFindCircleStuff(vec20, b2, vec10, vec11, fix, ref manifold) && manifold.penetration < Fix.Zero)
			{
				return false;
			}
			this.clipOverlappingFaces(vec, vec3, vec8, vec6, rb1.radius, rb2.radius, ref manifold);
			return true;
		}
		case 2:
		{
			Vec2 b3 = vec12 + u3;
			manifold.normal = vec15;
			if (this.minkowskiFindCircleStuff(vec21, b3, vec11, vec12, fix, ref manifold) && manifold.penetration < Fix.Zero)
			{
				return false;
			}
			this.clipOverlappingFaces(vec3, vec4, vec6, vec5, rb1.radius, rb2.radius, ref manifold);
			return true;
		}
		case 3:
		{
			Vec2 b4 = vec9 + u4;
			manifold.normal = vec16;
			if (this.minkowskiFindCircleStuff(vec22, b4, vec12, vec9, fix, ref manifold) && manifold.penetration < Fix.Zero)
			{
				return false;
			}
			this.clipOverlappingFaces(vec4, vec2, vec5, vec7, rb1.radius, rb2.radius, ref manifold);
			return true;
		}
		default:
			return false;
		}
	}

	// Token: 0x06000C31 RID: 3121 RVA: 0x0007112C File Offset: 0x0006F32C
	private bool minkowski_rbox_rbox_looped(ref RoundedRect rb1, ref RoundedRect rb2, ref CollisionManifold manifold)
	{
		Fix fix = Vec2.Dot(rb2.box.up, rb1.box.up);
		Fix fix2 = Vec2.Dot(rb2.box.right, rb1.box.up);
		bool flag = fix2 < Fix.Zero;
		bool flag2 = fix < Fix.Zero;
		Vec2 u;
		if (!flag && !flag2)
		{
			u = rb2.box.center + rb2.box.right + rb2.box.up;
		}
		else if (flag && !flag2)
		{
			u = rb2.box.center - rb2.box.right + rb2.box.up;
		}
		else if (flag2 && !flag)
		{
			u = rb2.box.center + rb2.box.right - rb2.box.up;
		}
		else
		{
			u = rb2.box.center - rb2.box.right - rb2.box.up;
		}
		if (PhysTools.IsApproximatelyZero(fix))
		{
			return this.minkowski_rbox_rbox_looped_ParallellAngles(Fix.Zero, fix2, ref rb1, ref rb2, ref manifold);
		}
		if (PhysTools.IsApproximatelyZero(fix2))
		{
			return this.minkowski_rbox_rbox_looped_ParallellAngles(fix, Fix.Zero, ref rb1, ref rb2, ref manifold);
		}
		PhysicsTester.cornerBuffer[0] = rb1.box.center + rb1.box.right - rb1.box.up;
		PhysicsTester.cornerBuffer[2] = rb1.box.center - rb1.box.right - rb1.box.up;
		PhysicsTester.cornerBuffer[4] = rb1.box.center - rb1.box.right + rb1.box.up;
		PhysicsTester.cornerBuffer[6] = rb1.box.center + rb1.box.right + rb1.box.up;
		PhysicsTester.cornerBuffer[1] = PhysicsTester.cornerBuffer[2];
		PhysicsTester.cornerBuffer[3] = PhysicsTester.cornerBuffer[4];
		PhysicsTester.cornerBuffer[5] = PhysicsTester.cornerBuffer[6];
		PhysicsTester.cornerBuffer[7] = PhysicsTester.cornerBuffer[0];
		Fix fix3 = rb1.radius + rb2.radius;
		Fix x = (Fix)0.5;
		PhysicsTester.normalLengths[0] = x * rb1.box.inverseExtents.x;
		PhysicsTester.normalLengths[2] = x * rb1.box.inverseExtents.y;
		PhysicsTester.normalLengths[4] = PhysicsTester.normalLengths[0];
		PhysicsTester.normalLengths[6] = PhysicsTester.normalLengths[2];
		Fix fix4 = x * rb2.box.inverseExtents.x;
		Fix fix5 = x * rb2.box.inverseExtents.y;
		if (fix < 0L == fix2 < 0L)
		{
			PhysicsTester.normalLengths[1] = fix5;
			PhysicsTester.normalLengths[3] = fix4;
			PhysicsTester.normalLengths[5] = fix5;
			PhysicsTester.normalLengths[7] = fix4;
		}
		else
		{
			PhysicsTester.normalLengths[1] = fix4;
			PhysicsTester.normalLengths[3] = fix5;
			PhysicsTester.normalLengths[5] = fix4;
			PhysicsTester.normalLengths[7] = fix5;
		}
		Vec2 vec = rb1.box.up;
		PhysicsTester.cornerBuffer[0] -= u;
		PhysicsTester.cornerBuffer[1] -= u;
		if (this.checkMinkowskiPoint(0, 1, fix3))
		{
			return false;
		}
		Gizmos.color = Color.cyan;
		Gizmos.DrawLine((Vector3)PhysicsTester.cornerBuffer[0], (Vector3)PhysicsTester.cornerBuffer[1]);
		Gizmos.color = Color.black;
		for (int i = 2; i < 7; i += 2)
		{
			vec = Vec2.MulByNegI(vec);
			u = PhysTools.SupportFun_box(rb2.box, vec);
			PhysicsTester.cornerBuffer[i] -= u;
			PhysicsTester.cornerBuffer[i + 1] -= u;
			if (this.checkMinkowskiPoint(i - 1, i, fix3))
			{
				return false;
			}
			if (this.checkMinkowskiPoint(i, i + 1, fix3))
			{
				return false;
			}
		}
		if (this.checkMinkowskiPoint(7, 0, fix3))
		{
			return false;
		}
		Fix fix6 = Fix.MaxValue;
		int num = 0;
		for (int j = 0; j < PhysicsTester.outerCornerBuffer.Length; j++)
		{
			Fix fix7 = Vec2.Dot(PhysicsTester.outerCornerBuffer[j], PhysicsTester.normalBuffer[j]);
			if (fix7 < fix6)
			{
				fix6 = fix7;
				num = j;
			}
		}
		Gizmos.color = Color.red;
		manifold.penetration = fix6;
		int num2 = (num == 7) ? 0 : (num + 1);
		Vec2 b = PhysicsTester.cornerBuffer[num2] + PhysicsTester.normalBuffer[num] * fix3;
		if (num == 0 || num == 2 || num == 4 || num == 6)
		{
			manifold.normal = -PhysicsTester.normalBuffer[num];
			if (this.minkowskiFindCircleStuff(PhysicsTester.outerCornerBuffer[num], b, PhysicsTester.cornerBuffer[num], PhysicsTester.cornerBuffer[num2], fix3, ref manifold) && manifold.penetration < Fix.Zero)
			{
				return false;
			}
			manifold.contactPoint = PhysTools.SupportFun_box(rb2.box, manifold.normal) + manifold.normal * (rb2.radius - manifold.penetration);
			manifold.normal = -manifold.normal;
			return true;
		}
		else
		{
			manifold.normal = PhysicsTester.normalBuffer[num];
			if (!this.minkowskiFindCircleStuff(PhysicsTester.outerCornerBuffer[num], b, PhysicsTester.cornerBuffer[num], PhysicsTester.cornerBuffer[num2], fix3, ref manifold))
			{
				manifold.contactPoint = PhysTools.SupportFun_RoundedRect(rb1, manifold.normal);
				return true;
			}
			if (manifold.penetration < Fix.Zero)
			{
				return false;
			}
			manifold.contactPoint = PhysTools.SupportFun_RoundedRect(rb1, -manifold.normal);
			manifold.normal = -manifold.normal;
			return true;
		}
	}

	// Token: 0x06000C32 RID: 3122 RVA: 0x0007180C File Offset: 0x0006FA0C
	private bool checkMinkowskiPoint(int i, int i2, Fix totalRadius)
	{
		PhysicsTester.normalBuffer[i] = Vec2.MulByI(PhysicsTester.cornerBuffer[i2] - PhysicsTester.cornerBuffer[i]) * PhysicsTester.normalLengths[i];
		Vec2 u = PhysicsTester.normalBuffer[i] * totalRadius;
		Vec2 u2 = PhysicsTester.cornerBuffer[i2] + u;
		PhysicsTester.outerCornerBuffer[i] = PhysicsTester.cornerBuffer[i] + u;
		return Vec2.Cross(PhysicsTester.outerCornerBuffer[i] - u2, u2) > 0L;
	}

	// Token: 0x06000C33 RID: 3123 RVA: 0x000718B4 File Offset: 0x0006FAB4
	private bool minkowski_rbox_rbox(ref RoundedRect rb1, ref RoundedRect rb2, ref CollisionManifold manifold)
	{
		Fix fix = rb1.radius + rb2.radius;
		Vec2 v = rb1.box.center + rb1.box.right + rb1.box.up;
		Vec2 v2 = rb1.box.center + rb1.box.right - rb1.box.up;
		Vec2 v3 = rb1.box.center - rb1.box.right + rb1.box.up;
		Vec2 v4 = rb1.box.center - rb1.box.right - rb1.box.up;
		Vec2 u = PhysTools.SupportFun_box(rb2.box, rb1.box.up);
		Vec2 u2 = PhysTools.SupportFun_box(rb2.box, -rb1.box.up);
		Vec2 u3 = PhysTools.SupportFun_box(rb2.box, rb1.box.right);
		Vec2 u4 = PhysTools.SupportFun_box(rb2.box, -rb1.box.right);
		Vec2 vec = v2 - u;
		Vec2 vec2 = v4 - u;
		Vec2 vec3 = v4 - u3;
		Vec2 vec4 = v3 - u3;
		Vec2 vec5 = v3 - u2;
		Vec2 vec6 = v - u2;
		Vec2 vec7 = v - u4;
		Vec2 vec8 = v2 - u4;
		Fix x = (Fix)0.5;
		Fix s = x * rb1.box.inverseExtents.x;
		Fix s2 = x * rb1.box.inverseExtents.y;
		Fix s3 = x * rb2.box.inverseExtents.x;
		Fix s4 = x * rb2.box.inverseExtents.y;
		Vec2 vec9 = Vec2.MulByI(vec2 - vec) * s;
		Vec2 vec10 = Vec2.MulByI(vec4 - vec3) * s2;
		Vec2 vec11 = Vec2.MulByI(vec6 - vec5) * s;
		Vec2 vec12 = Vec2.MulByI(vec8 - vec7) * s2;
		Vec2 vec13 = Vec2.MulByI(vec3 - vec2);
		Vec2 vec14 = Vec2.MulByI(vec5 - vec4);
		Vec2 vec15 = Vec2.MulByI(vec7 - vec6);
		Vec2 vec16 = Vec2.MulByI(vec - vec8);
		if (Vec2.Dot(rb1.box.up, rb2.box.up) < 0L == Vec2.Cross(rb1.box.up, rb2.box.up) < 0L)
		{
			vec13 *= s4;
			vec14 *= s3;
			vec15 *= s4;
			vec16 *= s3;
		}
		else
		{
			vec13 *= s3;
			vec14 *= s4;
			vec15 *= s3;
			vec16 *= s4;
		}
		Vec2 u5 = vec9 * fix;
		Vec2 u6 = vec13 * fix;
		Vec2 u7 = vec10 * fix;
		Vec2 u8 = vec14 * fix;
		Vec2 u9 = vec11 * fix;
		Vec2 u10 = vec15 * fix;
		Vec2 u11 = vec12 * fix;
		Vec2 u12 = vec16 * fix;
		Vec2 vec17 = vec + u5;
		Vec2 vec18 = vec2 + u6;
		Vec2 vec19 = vec3 + u7;
		Vec2 vec20 = vec4 + u8;
		Vec2 vec21 = vec5 + u9;
		Vec2 vec22 = vec6 + u10;
		Vec2 vec23 = vec7 + u11;
		Vec2 vec24 = vec8 + u12;
		Vec2 u13 = vec2 + u5;
		Vec2 u14 = vec3 + u6;
		Vec2 u15 = vec4 + u7;
		Vec2 u16 = vec5 + u8;
		Vec2 u17 = vec6 + u9;
		Vec2 u18 = vec7 + u10;
		Vec2 u19 = vec8 + u11;
		Vec2 u20 = vec + u12;
		if (Vec2.Cross(vec17 - u13, u13) > 0L || Vec2.Cross(vec18 - u14, u14) > 0L || Vec2.Cross(vec19 - u15, u15) > 0L || Vec2.Cross(vec20 - u16, u16) > 0L || Vec2.Cross(vec21 - u17, u17) > 0L || Vec2.Cross(vec22 - u18, u18) > 0L || Vec2.Cross(vec23 - u19, u19) > 0L || Vec2.Cross(vec24 - u20, u20) > 0L)
		{
			return false;
		}
		Fix fix2 = Vec2.Dot(vec17, vec9);
		Fix fix3 = Vec2.Dot(vec18, vec13);
		Fix fix4 = Vec2.Dot(vec19, vec10);
		Fix fix5 = Vec2.Dot(vec20, vec14);
		Fix fix6 = Vec2.Dot(vec21, vec11);
		Fix fix7 = Vec2.Dot(vec22, vec15);
		Fix fix8 = Vec2.Dot(vec23, vec12);
		Fix fix9 = Vec2.Dot(vec24, vec16);
		Gizmos.color = Color.red;
		Fix fix10 = fix2;
		int num = 0;
		if (fix2 < fix10)
		{
			fix10 = fix2;
		}
		if (fix3 < fix10)
		{
			fix10 = fix3;
			num = 1;
		}
		if (fix4 < fix10)
		{
			fix10 = fix4;
			num = 2;
		}
		if (fix5 < fix10)
		{
			fix10 = fix5;
			num = 3;
		}
		if (fix6 < fix10)
		{
			fix10 = fix6;
			num = 4;
		}
		if (fix7 < fix10)
		{
			fix10 = fix7;
			num = 5;
		}
		if (fix8 < fix10)
		{
			fix10 = fix8;
			num = 6;
		}
		if (fix9 < fix10)
		{
			fix10 = fix9;
			num = 7;
		}
		manifold.penetration = fix10;
		switch (num)
		{
		case 0:
		{
			Vec2 b = vec2 + u5;
			manifold.normal = -vec9;
			if (this.minkowskiFindCircleStuff(vec17, b, vec, vec2, fix, ref manifold) && manifold.penetration < Fix.Zero)
			{
				return false;
			}
			manifold.contactPoint = PhysTools.SupportFun_RoundedRect(rb2, manifold.normal);
			return true;
		}
		case 1:
		{
			Vec2 b2 = vec3 + u6;
			manifold.normal = vec13;
			if (this.minkowskiFindCircleStuff(vec18, b2, vec2, vec3, fix, ref manifold))
			{
				if (manifold.penetration < Fix.Zero)
				{
					return false;
				}
				manifold.normal = -manifold.normal;
			}
			manifold.contactPoint = PhysTools.SupportFun_RoundedRect(rb1, manifold.normal);
			return true;
		}
		case 2:
		{
			Vec2 b3 = vec4 + u7;
			manifold.normal = -vec10;
			if (this.minkowskiFindCircleStuff(vec19, b3, vec3, vec4, fix, ref manifold) && manifold.penetration < Fix.Zero)
			{
				return false;
			}
			manifold.contactPoint = PhysTools.SupportFun_RoundedRect(rb2, manifold.normal);
			return true;
		}
		case 3:
		{
			Vec2 b4 = vec5 + u8;
			manifold.normal = vec14;
			if (this.minkowskiFindCircleStuff(vec20, b4, vec4, vec5, fix, ref manifold))
			{
				if (manifold.penetration < Fix.Zero)
				{
					return false;
				}
				manifold.normal = -manifold.normal;
			}
			manifold.contactPoint = PhysTools.SupportFun_RoundedRect(rb1, manifold.normal);
			return true;
		}
		case 4:
		{
			Vec2 b5 = vec6 + u9;
			manifold.normal = -vec11;
			if (this.minkowskiFindCircleStuff(vec21, b5, vec5, vec6, fix, ref manifold) && manifold.penetration < Fix.Zero)
			{
				return false;
			}
			manifold.contactPoint = PhysTools.SupportFun_RoundedRect(rb2, manifold.normal);
			return true;
		}
		case 5:
		{
			Vec2 b6 = vec7 + u10;
			manifold.normal = vec15;
			if (this.minkowskiFindCircleStuff(vec22, b6, vec6, vec7, fix, ref manifold))
			{
				if (manifold.penetration < Fix.Zero)
				{
					return false;
				}
				manifold.normal = -manifold.normal;
			}
			manifold.contactPoint = PhysTools.SupportFun_RoundedRect(rb1, manifold.normal);
			return true;
		}
		case 6:
		{
			Vec2 b7 = vec8 + u11;
			manifold.normal = -vec12;
			if (this.minkowskiFindCircleStuff(vec23, b7, vec7, vec8, fix, ref manifold) && manifold.penetration < Fix.Zero)
			{
				return false;
			}
			manifold.contactPoint = PhysTools.SupportFun_RoundedRect(rb2, manifold.normal);
			return true;
		}
		case 7:
		{
			Vec2 b8 = vec + u12;
			manifold.normal = vec16;
			if (this.minkowskiFindCircleStuff(vec24, b8, vec8, vec, fix, ref manifold))
			{
				if (manifold.penetration < Fix.Zero)
				{
					return false;
				}
				manifold.normal = -manifold.normal;
			}
			manifold.contactPoint = PhysTools.SupportFun_RoundedRect(rb1, manifold.normal);
			return true;
		}
		default:
			return false;
		}
	}

	// Token: 0x06000C34 RID: 3124 RVA: 0x000721C8 File Offset: 0x000703C8
	private bool GJK_box2box(Box b1, Box b2, out Vec2 nearPoint, out Fix penDepth, out Vec2 penNormal)
	{
		penNormal = Vec2.up;
		penDepth = Fix.Zero;
		nearPoint = Vec2.zero;
		this.colorForSimplex = 0;
		Vec2 vec = b1.center - b2.center;
		Vec2 vec2 = PhysTools.SupportFun_box(b1, vec) - PhysTools.SupportFun_box(b2, -vec);
		Gizmos.DrawWireSphere((Vector3)vec2, 0.2f);
		PhysicsTester.Simplex simplex = new PhysicsTester.Simplex
		{
			c = vec2,
			count = 1
		};
		vec = -simplex.c;
		for (int i = 0; i < 1000; i++)
		{
			switch (simplex.count)
			{
			case 1:
			{
				simplex.b = PhysTools.SupportFun_box(b1, vec) - PhysTools.SupportFun_box(b2, -vec);
				Gizmos.DrawWireSphere((Vector3)simplex.b, 0.2f);
				if (Vec2.Dot(simplex.b, vec) < Fix.Zero)
				{
					return false;
				}
				simplex.count++;
				Gizmos.color = Color.yellow;
				Vec2 vec3 = simplex.b - simplex.c;
				Vec2 vec4 = PhysTools.TripleProduct(vec3, -simplex.c, vec3);
				if (vec4 == Vec2.zero)
				{
					this.gjk_helper(b1, b2, ref nearPoint, ref penDepth, ref penNormal);
					return true;
				}
				Gizmos.DrawRay(0.5f * (Vector3)(simplex.c + simplex.b), ((Vector3)vec4).normalized);
				vec = vec4;
				break;
			}
			case 2:
				simplex.a = PhysTools.SupportFun_box(b1, vec) - PhysTools.SupportFun_box(b2, -vec);
				Gizmos.DrawWireSphere((Vector3)simplex.a, 0.2f);
				if (Vec2.Dot(simplex.a, vec) < Fix.Zero)
				{
					return false;
				}
				simplex.count++;
				break;
			case 3:
			{
				this.drawSimplex(simplex);
				Vec2 vec5 = simplex.c - simplex.a;
				Vec2 vec6 = simplex.b - simplex.a;
				Vec2 v = -simplex.a;
				Vec2 vec7 = -PhysTools.TripleProduct(vec6, vec5, vec6);
				if (vec7 == Vec2.zero)
				{
					this.gjk_helper(b1, b2, ref nearPoint, ref penDepth, ref penNormal);
					return true;
				}
				Gizmos.color = Color.green;
				Gizmos.DrawRay(0.5f * (Vector3)(simplex.b + simplex.a), ((Vector3)vec7).normalized);
				if (Vec2.Dot(v, vec7) > Fix.Zero)
				{
					simplex.c = simplex.b;
					simplex.b = simplex.a;
					simplex.count = 2;
					vec = vec7;
				}
				else
				{
					Vec2 vec8 = -PhysTools.TripleProduct(vec5, vec6, vec5);
					Gizmos.color = Color.cyan;
					Gizmos.DrawRay(0.5f * (Vector3)(simplex.c + simplex.a), ((Vector3)vec8).normalized);
					if (vec8 == Vec2.zero)
					{
						this.gjk_helper(b1, b2, ref nearPoint, ref penDepth, ref penNormal);
						return true;
					}
					if (!(Vec2.Dot(v, vec8) > Fix.Zero))
					{
						this.gjk_helper(b1, b2, ref nearPoint, ref penDepth, ref penNormal);
						return true;
					}
					simplex.b = simplex.a;
					simplex.count = 2;
					vec = vec8;
				}
				break;
			}
			}
		}
		return false;
	}

	// Token: 0x06000C35 RID: 3125 RVA: 0x00072570 File Offset: 0x00070770
	private bool GJK_box2box(Box b1, Box b2)
	{
		this.colorForSimplex = 0;
		Vec2 vec = b1.center - b2.center;
		Vec2 vec2 = PhysTools.SupportFun_box(b1, vec) - PhysTools.SupportFun_box(b2, -vec);
		Gizmos.DrawWireSphere((Vector3)vec2, 0.2f);
		PhysicsTester.Simplex simplex = new PhysicsTester.Simplex
		{
			c = vec2,
			count = 1
		};
		vec = -simplex.c;
		for (int i = 0; i < 1000; i++)
		{
			switch (simplex.count)
			{
			case 1:
			{
				simplex.b = PhysTools.SupportFun_box(b1, vec) - PhysTools.SupportFun_box(b2, -vec);
				Gizmos.DrawWireSphere((Vector3)simplex.b, 0.2f);
				if (Vec2.Dot(simplex.b, vec) < Fix.Zero)
				{
					return false;
				}
				simplex.count++;
				Gizmos.color = Color.yellow;
				Vec2 vec3 = simplex.b - simplex.c;
				Vec2 vec4 = PhysTools.TripleProduct(vec3, -simplex.c, vec3);
				if (vec4 == Vec2.zero)
				{
					return true;
				}
				Gizmos.DrawRay(0.5f * (Vector3)(simplex.c + simplex.b), ((Vector3)vec4).normalized);
				vec = vec4;
				break;
			}
			case 2:
				simplex.a = PhysTools.SupportFun_box(b1, vec) - PhysTools.SupportFun_box(b2, -vec);
				Gizmos.DrawWireSphere((Vector3)simplex.a, 0.2f);
				if (Vec2.Dot(simplex.a, vec) < Fix.Zero)
				{
					return false;
				}
				simplex.count++;
				break;
			case 3:
			{
				this.drawSimplex(simplex);
				Vec2 vec5 = simplex.c - simplex.a;
				Vec2 vec6 = simplex.b - simplex.a;
				Vec2 v = -simplex.a;
				Vec2 vec7 = -PhysTools.TripleProduct(vec6, vec5, vec6);
				if (vec7 == Vec2.zero)
				{
					return true;
				}
				Gizmos.color = Color.green;
				Gizmos.DrawRay(0.5f * (Vector3)(simplex.b + simplex.a), ((Vector3)vec7).normalized);
				if (Vec2.Dot(v, vec7) > Fix.Zero)
				{
					simplex.c = simplex.b;
					simplex.b = simplex.a;
					simplex.count = 2;
					vec = vec7;
				}
				else
				{
					Vec2 vec8 = -PhysTools.TripleProduct(vec5, vec6, vec5);
					Gizmos.color = Color.cyan;
					Gizmos.DrawRay(0.5f * (Vector3)(simplex.c + simplex.a), ((Vector3)vec8).normalized);
					if (vec8 == Vec2.zero)
					{
						return true;
					}
					if (!(Vec2.Dot(v, vec8) > Fix.Zero))
					{
						return true;
					}
					simplex.b = simplex.a;
					simplex.count = 2;
					vec = vec8;
				}
				break;
			}
			}
		}
		return false;
	}

	// Token: 0x06000C36 RID: 3126 RVA: 0x000728C4 File Offset: 0x00070AC4
	private void drawSimplex(PhysicsTester.Simplex simplex)
	{
		Gizmos.color = this.colors[this.colorForSimplex];
		this.colorForSimplex = (this.colorForSimplex + 1) % this.colors.Length;
		Gizmos.DrawLine((Vector3)simplex.c, (Vector3)simplex.b);
		Gizmos.DrawLine((Vector3)simplex.b, (Vector3)simplex.a);
		Gizmos.DrawLine((Vector3)simplex.a, (Vector3)simplex.c);
	}

	// Token: 0x06000C37 RID: 3127 RVA: 0x00072950 File Offset: 0x00070B50
	private void drawMinkowskiDifference(Box b1, Box b2)
	{
		Vec2 v = b1.center + b1.right + b1.up;
		Vec2 v2 = b1.center + b1.right - b1.up;
		Vec2 v3 = b1.center - b1.right + b1.up;
		Vec2 v4 = b1.center - b1.right - b1.up;
		Vec2 u = b2.center + b2.right + b2.up;
		Vec2 u2 = b2.center + b2.right - b2.up;
		Vec2 u3 = b2.center - b2.right + b2.up;
		Vec2 u4 = b2.center - b2.right - b2.up;
		List<Vector3> list = new List<Vector3>();
		list.Add((Vector3)(v - u));
		list.Add((Vector3)(v - u2));
		list.Add((Vector3)(v - u3));
		list.Add((Vector3)(v - u4));
		list.Add((Vector3)(v2 - u));
		list.Add((Vector3)(v2 - u2));
		list.Add((Vector3)(v2 - u3));
		list.Add((Vector3)(v2 - u4));
		list.Add((Vector3)(v3 - u));
		list.Add((Vector3)(v3 - u2));
		list.Add((Vector3)(v3 - u3));
		list.Add((Vector3)(v3 - u4));
		list.Add((Vector3)(v4 - u));
		list.Add((Vector3)(v4 - u2));
		list.Add((Vector3)(v4 - u3));
		list.Add((Vector3)(v4 - u4));
		Gizmos.color = Color.black;
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = 0; j < list.Count; j++)
			{
				Gizmos.DrawLine(list[i], list[j]);
			}
		}
	}

	// Token: 0x06000C38 RID: 3128 RVA: 0x00072BE0 File Offset: 0x00070DE0
	private void drawMinkowskiDifference(RoundedRect rb1, RoundedRect rb2)
	{
		Vec2 v = rb1.box.center + rb1.box.right + rb1.box.up;
		Vec2 v2 = rb1.box.center + rb1.box.right - rb1.box.up;
		Vec2 v3 = rb1.box.center - rb1.box.right + rb1.box.up;
		Vec2 v4 = rb1.box.center - rb1.box.right - rb1.box.up;
		Fix x = Vec2.Dot(rb2.box.up, rb1.box.up);
		Fix x2 = Vec2.Cross(rb2.box.up, rb1.box.up);
		Vec2 u;
		Vec2 u2;
		Vec2 u3;
		Vec2 u4;
		if (x == Fix.Zero || x2 == Fix.Zero)
		{
			Vec2 v5 = rb2.box.center + rb1.box.right + rb1.box.up;
			Vec2 v6 = rb2.box.center + rb1.box.right - rb1.box.up;
			Vec2 v7 = rb2.box.center - rb1.box.right + rb1.box.up;
			Vec2 v8 = rb2.box.center - rb1.box.right - rb1.box.up;
			if (!(x > Fix.Zero))
			{
				if (x < Fix.Zero)
				{
					u = -v5;
					u2 = -v6;
					u3 = -v7;
					u4 = -v8;
				}
			}
			if (!(x2 > Fix.Zero) && x2 > Fix.Zero)
			{
			}
		}
		else if (x == Fix.Zero && x2 >= 0L)
		{
			u = rb2.box.center + rb2.box.right + rb2.box.up;
			u2 = rb2.box.center - rb2.box.right - rb2.box.up;
			u3 = rb2.box.center + rb2.box.right - rb2.box.up;
			u4 = rb2.box.center - rb2.box.right + rb2.box.up;
		}
		else if (x2 == Fix.Zero)
		{
			u = rb2.box.center + rb2.box.right + rb2.box.up;
			u2 = rb2.box.center - rb2.box.right - rb2.box.up;
			u3 = rb2.box.center + rb2.box.right - rb2.box.up;
			u4 = rb2.box.center - rb2.box.right + rb2.box.up;
		}
		u = PhysTools.SupportFun_box(rb2.box, rb1.box.up);
		u2 = PhysTools.SupportFun_box(rb2.box, -rb1.box.up);
		u3 = PhysTools.SupportFun_box(rb2.box, rb1.box.right);
		u4 = PhysTools.SupportFun_box(rb2.box, -rb1.box.right);
		Vec2 v9 = v2 - u;
		Vec2 v10 = v4 - u;
		Vec2 v11 = v4 - u3;
		Vec2 v12 = v3 - u3;
		Vec2 v13 = v3 - u2;
		Vec2 v14 = v - u2;
		Vec2 v15 = v - u4;
		Vec2 v16 = v2 - u4;
		Gizmos.DrawLine((Vector3)v9, (Vector3)v10);
		Gizmos.DrawLine((Vector3)v10, (Vector3)v11);
		Gizmos.DrawLine((Vector3)v11, (Vector3)v12);
		Gizmos.DrawLine((Vector3)v12, (Vector3)v13);
		Gizmos.DrawLine((Vector3)v13, (Vector3)v14);
		Gizmos.DrawLine((Vector3)v14, (Vector3)v15);
		Gizmos.DrawLine((Vector3)v15, (Vector3)v16);
		Gizmos.DrawLine((Vector3)v16, (Vector3)v9);
		List<Vector3> list = new List<Vector3>();
		list.Add((Vector3)v9);
		list.Add((Vector3)v10);
		list.Add((Vector3)v11);
		list.Add((Vector3)v12);
		list.Add((Vector3)v13);
		list.Add((Vector3)v14);
		list.Add((Vector3)v15);
		list.Add((Vector3)v16);
		for (int i = 0; i < list.Count; i++)
		{
			Gizmos.DrawWireSphere(list[i], (float)(this.radius + this.radius2));
		}
		list.Add((Vector3)v9);
		v2 - u;
		v4 - u;
		v4 - u3;
		v3 - u3;
		v3 - u2;
		v - u2;
		v - u4;
		v2 - u4;
		for (int j = 0; j < list.Count - 1; j++)
		{
			Vec2 vec = (Vec2)list[j];
			Vec2 v17 = (Vec2)list[j + 1];
			Vec2 u5 = Vec2.MulByI(Vec2.NormalizedSafe(v17 - vec)) * (this.radius + this.radius2);
			Gizmos.DrawLine((Vector3)(vec + u5), (Vector3)(v17 + u5));
		}
	}

	// Token: 0x06000C39 RID: 3129 RVA: 0x000732A4 File Offset: 0x000714A4
	private void OnDrawGizmos_old()
	{
		if (DetPhysics.Get() == null)
		{
			return;
		}
		this.upVector2 = Vec2.NormalizedSafe(this.upVector2);
		Box box = new Box
		{
			center = this.pos1,
			layer = 1,
			right = (Vec2)base.transform.right * this.extents1.x,
			up = (Vec2)base.transform.up * this.extents1.y,
			inverseExtents = new Vec2(Fix.One / this.extents1.x, Fix.One / this.extents1.y)
		};
		RoundedRect r = new RoundedRect
		{
			box = box,
			layer = 1,
			radius = this.radius
		};
		Box box2 = default(Box);
		box2.center = this.pos2;
		box2.layer = 1;
		box2.right = Vec2.MulByNegI(this.upVector2) * this.extents2.x;
		box2.up = this.upVector2 * this.extents2.y;
		box2.inverseExtents = new Vec2(Fix.One / this.extents2.x, Fix.One / this.extents2.y);
		Gizmos.color = Color.black;
		if (DetPhysics.Get().roundedRects.colliders[0].OverlapPoint(this.pos2))
		{
			Gizmos.color = Color.green;
		}
		else
		{
			Gizmos.color = Color.red;
		}
		Gizmos.DrawWireSphere((Vector3)this.pos2, 10f);
		Vec2 vec = this.pos2;
		Fix angleRadians = this.rotation * (Fix)0.01f;
		Fix s = (Fix)1000L;
		Fix s2 = (Fix)1000L;
		if (Raycast.RayCastRoundedRect(this.pos2, new Vec2(angleRadians), r, out s, out s2))
		{
			Gizmos.color = Color.green;
			Gizmos.DrawLine((Vector3)this.pos2, (Vector3)(this.pos2 + new Vec2(angleRadians) * s));
		}
		else
		{
			Gizmos.color = Color.red;
			Gizmos.DrawLine((Vector3)this.pos2, (Vector3)(this.pos2 + new Vec2(angleRadians) * (Fix)10L));
		}
		Gizmos.DrawWireSphere((Vector2)(this.pos2 + new Vec2(angleRadians) * s), 0.1f);
		Gizmos.DrawWireSphere((Vector2)(this.pos2 + new Vec2(angleRadians) * s2), 0.3f);
		Gizmos.color = Color.blue;
		DetPhysics.Get();
		Vector3 b = base.transform.right * ((float)this.extents1.x + (float)this.radius);
		Vector3 b2 = base.transform.up * ((float)this.extents1.y + (float)this.radius);
		Vector3 b3 = base.transform.right * (float)this.extents1.x;
		Vector3 b4 = base.transform.up * (float)this.extents1.y;
		Vector3 a = (Vector3)this.pos1;
		Vector3 vector = a + b3 + b2;
		Vector3 vector2 = a - b3 + b2;
		Vector3 vector3 = a + b3 - b2;
		Vector3 vector4 = a - b3 - b2;
		Gizmos.DrawLine(vector, vector2);
		Gizmos.DrawLine(vector3, vector4);
		vector = a + b + b4;
		vector2 = a - b + b4;
		vector3 = a + b - b4;
		vector4 = a - b - b4;
		Gizmos.DrawLine(vector2, vector4);
		Gizmos.DrawLine(vector, vector3);
		vector = a + b3 + b4;
		vector2 = a - b3 + b4;
		vector3 = a + b3 - b4;
		vector4 = a - b3 - b4;
		Gizmos.DrawWireSphere(vector, (float)this.radius);
		Gizmos.DrawWireSphere(vector3, (float)this.radius);
		Gizmos.DrawWireSphere(vector2, (float)this.radius);
		Gizmos.DrawWireSphere(vector4, (float)this.radius);
		Vector3 b5 = (Vector3)(Vec2.MulByNegI(this.upVector2) * this.extents2.x);
		Vector3 b6 = (Vector3)(this.upVector2 * this.extents2.y);
		Vector3 a2 = (Vector3)this.pos2;
		Vector3 from = a2 + b5 + b6;
		Vector3 vector5 = a2 - b5 + b6;
		Vector3 vector6 = a2 + b5 - b6;
		Vector3 to = a2 - b5 - b6;
		Gizmos.DrawLine(from, vector5);
		Gizmos.DrawLine(vector6, to);
		Gizmos.DrawLine(vector5, to);
		Gizmos.DrawLine(from, vector6);
	}

	// Token: 0x06000C3A RID: 3130 RVA: 0x0007384C File Offset: 0x00071A4C
	private void Awake()
	{
	}

	// Token: 0x06000C3B RID: 3131 RVA: 0x0007384E File Offset: 0x00071A4E
	private void Start()
	{
	}

	// Token: 0x06000C3C RID: 3132 RVA: 0x00073850 File Offset: 0x00071A50
	private void testOldCollisionTest()
	{
		this.upVector2 = Vec2.NormalizedSafe(this.upVector2);
		Box box = new Box
		{
			center = this.pos1,
			layer = 1,
			right = new Vec2(this.rotation) * this.extents1.x,
			up = Vec2.MulByI(new Vec2(this.rotation)) * this.extents1.y,
			inverseExtents = new Vec2(Fix.One / this.extents1.x, Fix.One / this.extents1.y)
		};
		Box box2 = new Box
		{
			center = this.pos2,
			layer = 1,
			right = new Vec2(this.rotation2) * this.extents2.x,
			up = Vec2.MulByI(new Vec2(this.rotation2)) * this.extents2.y,
			inverseExtents = new Vec2(Fix.One / this.extents2.x, Fix.One / this.extents2.y)
		};
		RoundedRect r = new RoundedRect
		{
			box = box,
			radius = this.radius
		};
		RoundedRect r2 = new RoundedRect
		{
			box = box2,
			radius = this.radius2
		};
		Vec2 zero = Vec2.zero;
		Vec2 up = Vec2.up;
		Fix maxValue = Fix.MaxValue;
		CollisionManifold collisionManifold = default(CollisionManifold);
		for (int i = 0; i < this.iterations; i++)
		{
			PhysTools.CollisionTest(r, r2, ref collisionManifold);
		}
	}

	// Token: 0x06000C3D RID: 3133 RVA: 0x00073A28 File Offset: 0x00071C28
	private void testNewCollisionTest()
	{
		this.upVector2 = Vec2.NormalizedSafe(this.upVector2);
		Box box = new Box
		{
			center = this.pos1,
			layer = 1,
			right = new Vec2(this.rotation) * this.extents1.x,
			up = Vec2.MulByI(new Vec2(this.rotation)) * this.extents1.y,
			inverseExtents = new Vec2(Fix.One / this.extents1.x, Fix.One / this.extents1.y)
		};
		Box box2 = new Box
		{
			center = this.pos2,
			layer = 1,
			right = new Vec2(this.rotation2) * this.extents2.x,
			up = Vec2.MulByI(new Vec2(this.rotation2)) * this.extents2.y,
			inverseExtents = new Vec2(Fix.One / this.extents2.x, Fix.One / this.extents2.y)
		};
		RoundedRect roundedRect = new RoundedRect
		{
			box = box,
			radius = this.radius
		};
		RoundedRect roundedRect2 = new RoundedRect
		{
			box = box2,
			radius = this.radius2
		};
		Vec2 zero = Vec2.zero;
		Vec2 up = Vec2.up;
		Fix maxValue = Fix.MaxValue;
		CollisionManifold collisionManifold = default(CollisionManifold);
		for (int i = 0; i < this.iterations; i++)
		{
			this.minkowski_rbox_rbox_looped(ref roundedRect, ref roundedRect2, ref collisionManifold);
		}
	}

	// Token: 0x06000C3E RID: 3134 RVA: 0x00073C00 File Offset: 0x00071E00
	private void testNewUnrolledCollisionTest()
	{
		this.upVector2 = Vec2.NormalizedSafe(this.upVector2);
		Box box = new Box
		{
			center = this.pos1,
			layer = 1,
			right = new Vec2(this.rotation) * this.extents1.x,
			up = Vec2.MulByI(new Vec2(this.rotation)) * this.extents1.y,
			inverseExtents = new Vec2(Fix.One / this.extents1.x, Fix.One / this.extents1.y)
		};
		Box box2 = new Box
		{
			center = this.pos2,
			layer = 1,
			right = new Vec2(this.rotation2) * this.extents2.x,
			up = Vec2.MulByI(new Vec2(this.rotation2)) * this.extents2.y,
			inverseExtents = new Vec2(Fix.One / this.extents2.x, Fix.One / this.extents2.y)
		};
		RoundedRect roundedRect = new RoundedRect
		{
			box = box,
			radius = this.radius
		};
		RoundedRect roundedRect2 = new RoundedRect
		{
			box = box2,
			radius = this.radius2
		};
		Vec2 zero = Vec2.zero;
		Vec2 up = Vec2.up;
		Fix maxValue = Fix.MaxValue;
		CollisionManifold collisionManifold = default(CollisionManifold);
		for (int i = 0; i < this.iterations; i++)
		{
			this.minkowski_rbox_rbox(ref roundedRect, ref roundedRect2, ref collisionManifold);
		}
	}

	// Token: 0x06000C3F RID: 3135 RVA: 0x00073DD8 File Offset: 0x00071FD8
	private void Update()
	{
		if (!this.hasRunTest)
		{
			this.testNewCollisionTest();
		}
	}

	// Token: 0x06000C40 RID: 3136 RVA: 0x00073DE8 File Offset: 0x00071FE8
	private void LateUpdate()
	{
		if (!this.hasRunTest)
		{
			this.hasRunTest = true;
			this.testNewUnrolledCollisionTest();
		}
	}

	// Token: 0x04000EA4 RID: 3748
	public Fix radius = (Fix)1L;

	// Token: 0x04000EA5 RID: 3749
	public LayerMask mask;

	// Token: 0x04000EA6 RID: 3750
	public Vec2 pos1;

	// Token: 0x04000EA7 RID: 3751
	public Vec2 pos2;

	// Token: 0x04000EA8 RID: 3752
	public Vec2 extents1;

	// Token: 0x04000EA9 RID: 3753
	public Fix radius2;

	// Token: 0x04000EAA RID: 3754
	public Fix rotation;

	// Token: 0x04000EAB RID: 3755
	public Fix rotation2;

	// Token: 0x04000EAC RID: 3756
	public Vec2 extents2;

	// Token: 0x04000EAD RID: 3757
	public Vec2 upVector2;

	// Token: 0x04000EAE RID: 3758
	public bool showA;

	// Token: 0x04000EAF RID: 3759
	private int colorForSimplex;

	// Token: 0x04000EB0 RID: 3760
	private Color[] colors = new Color[]
	{
		Color.red,
		Color.blue,
		Color.magenta,
		Color.cyan,
		Color.gray,
		(Color.red + Color.yellow) * 0.5f,
		(Color.blue + Color.yellow) * 0.5f
	};

	// Token: 0x04000EB1 RID: 3761
	private static Vec2[] cornerBuffer = new Vec2[8];

	// Token: 0x04000EB2 RID: 3762
	private static Vec2[] outerCornerBuffer = new Vec2[8];

	// Token: 0x04000EB3 RID: 3763
	private static Vec2[] normalBuffer = new Vec2[8];

	// Token: 0x04000EB4 RID: 3764
	private static Fix[] normalLengths = new Fix[8];

	// Token: 0x04000EB5 RID: 3765
	public int iterations = 10000;

	// Token: 0x04000EB6 RID: 3766
	public bool hasRunTest = true;

	// Token: 0x020001B3 RID: 435
	public struct Simplex
	{
		// Token: 0x040010B6 RID: 4278
		public Vec2 c;

		// Token: 0x040010B7 RID: 4279
		public Vec2 b;

		// Token: 0x040010B8 RID: 4280
		public Vec2 a;

		// Token: 0x040010B9 RID: 4281
		public int count;
	}
}
