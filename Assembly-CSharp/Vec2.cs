using System;
using System.Collections.Generic;
using System.Diagnostics;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200005A RID: 90
[DebuggerStepThrough]
[Serializable]
public struct Vec2 : IEquatable<Vec2>
{
	// Token: 0x06000355 RID: 853 RVA: 0x00025E87 File Offset: 0x00024087
	public Vec2(Fix x, Fix y)
	{
		this.x = x;
		this.y = y;
	}

	// Token: 0x06000356 RID: 854 RVA: 0x00025E97 File Offset: 0x00024097
	public Vec2(Fix angleRadians)
	{
		this.x = Fix.FastCos(angleRadians);
		this.y = Fix.FastSin(angleRadians);
	}

	// Token: 0x06000357 RID: 855 RVA: 0x00025EB1 File Offset: 0x000240B1
	public static Vec2 operator +(Vec2 v, Vec2 u)
	{
		return new Vec2(v.x + u.x, v.y + u.y);
	}

	// Token: 0x06000358 RID: 856 RVA: 0x00025EDA File Offset: 0x000240DA
	public static Vec2 operator -(Vec2 v, Vec2 u)
	{
		return new Vec2(v.x - u.x, v.y - u.y);
	}

	// Token: 0x06000359 RID: 857 RVA: 0x00025F03 File Offset: 0x00024103
	public static Vec2 operator -(Vec2 v)
	{
		return new Vec2(-v.x, -v.y);
	}

	// Token: 0x0600035A RID: 858 RVA: 0x00025F20 File Offset: 0x00024120
	public static Vec2 operator *(Fix s, Vec2 v)
	{
		return new Vec2(s * v.x, s * v.y);
	}

	// Token: 0x0600035B RID: 859 RVA: 0x00025F3F File Offset: 0x0002413F
	public static Vec2 operator *(Vec2 v, Fix s)
	{
		return new Vec2(s * v.x, s * v.y);
	}

	// Token: 0x0600035C RID: 860 RVA: 0x00025F5E File Offset: 0x0002415E
	public static Vec2 operator /(Vec2 v, Fix s)
	{
		return new Vec2(v.x / s, v.y / s);
	}

	// Token: 0x0600035D RID: 861 RVA: 0x00025F7D File Offset: 0x0002417D
	public static bool operator ==(Vec2 v, Vec2 u)
	{
		return v.x == u.x && v.y == u.y;
	}

	// Token: 0x0600035E RID: 862 RVA: 0x00025FA5 File Offset: 0x000241A5
	public static bool operator !=(Vec2 v, Vec2 u)
	{
		return v.x != u.x || v.y != u.y;
	}

	// Token: 0x0600035F RID: 863 RVA: 0x00025FCD File Offset: 0x000241CD
	public static Fix Dot(Vec2 v, Vec2 u)
	{
		return v.x * u.x + v.y * u.y;
	}

	// Token: 0x06000360 RID: 864 RVA: 0x00025FF6 File Offset: 0x000241F6
	public static Fix Cross(Vec2 v, Vec2 u)
	{
		return v.x * u.y - v.y * u.x;
	}

	// Token: 0x06000361 RID: 865 RVA: 0x0002601F File Offset: 0x0002421F
	public static Vec2 CrossProduct2(Fix s, Vec2 v)
	{
		return new Vec2(-s * v.y, s * v.x);
	}

	// Token: 0x06000362 RID: 866 RVA: 0x00026043 File Offset: 0x00024243
	public static Vec2 CrossProduct2(Vec2 v, Fix s)
	{
		return new Vec2(s * v.y, -s * v.x);
	}

	// Token: 0x06000363 RID: 867 RVA: 0x00026067 File Offset: 0x00024267
	public static Vec2 Normalized(Vec2 v)
	{
		return v / Vec2.Magnitude(v);
	}

	// Token: 0x06000364 RID: 868 RVA: 0x00026078 File Offset: 0x00024278
	public static Vec2 NormalizedSafe(Vec2 v)
	{
		Fix s = Vec2.Magnitude(v);
		if (s == Fix.Zero)
		{
			return v;
		}
		return v / s;
	}

	// Token: 0x06000365 RID: 869 RVA: 0x000260A2 File Offset: 0x000242A2
	public static Fix Magnitude(Vec2 v)
	{
		return Fix.Sqrt(v.x * v.x + v.y * v.y);
	}

	// Token: 0x06000366 RID: 870 RVA: 0x000260D0 File Offset: 0x000242D0
	public static Fix SqrMagnitude(Vec2 v)
	{
		return v.x * v.x + v.y * v.y;
	}

	// Token: 0x06000367 RID: 871 RVA: 0x000260F9 File Offset: 0x000242F9
	public static Fix Distance(Vec2 v, Vec2 u)
	{
		return Vec2.Magnitude(v - u);
	}

	// Token: 0x06000368 RID: 872 RVA: 0x00026107 File Offset: 0x00024307
	public static Vec2 MulByI(Vec2 v)
	{
		return new Vec2(-v.y, v.x);
	}

	// Token: 0x06000369 RID: 873 RVA: 0x0002611F File Offset: 0x0002431F
	public static Vec2 MulByNegI(Vec2 v)
	{
		return new Vec2(v.y, -v.x);
	}

	// Token: 0x0600036A RID: 874 RVA: 0x00026138 File Offset: 0x00024338
	public static Vec2 ComplexMul(Vec2 v, Vec2 u)
	{
		return new Vec2(v.x * u.x - v.y * u.y, v.y * u.x + v.x * u.y);
	}

	// Token: 0x0600036B RID: 875 RVA: 0x00026198 File Offset: 0x00024398
	public static Vec2 Lerp(Vec2 v, Vec2 u, Fix t)
	{
		return new Vec2(Fix.Lerp(v.x, u.x, t), Fix.Lerp(v.y, u.y, t));
	}

	// Token: 0x0600036C RID: 876 RVA: 0x000261C4 File Offset: 0x000243C4
	public static Vec2 ApproachNormalizedVector(Vec2 v, Vec2 target, Fix angularIncrement)
	{
		Fix fix = Vec2.Cross(v, target);
		Vec2 u = (fix < 0L) ? new Vec2(-angularIncrement) : new Vec2(angularIncrement);
		v = Vec2.ComplexMul(v, u);
		Fix fix2 = Vec2.Cross(v, target);
		if (fix * fix2 <= 0L)
		{
			v = target;
		}
		return v;
	}

	// Token: 0x0600036D RID: 877 RVA: 0x0002621C File Offset: 0x0002441C
	public static Vec2 Slerp(Vec2 v, Vec2 u, Fix s)
	{
		Fix fix = Fix.Acos(Fix.Min(Fix.Clamp(Vec2.Dot(v, u), -Fix.One, Fix.One), (Fix)0.9999f));
		Fix fix2 = Fix.Sin(fix);
		fix2 = ((fix2 == Fix.Zero) ? ((Fix)1E-05f) : fix2);
		Fix s2 = Fix.One / fix2;
		return v * Fix.Sin((Fix.One - s) * fix) * s2 + u * Fix.Sin(s * fix) * s2;
	}

	// Token: 0x0600036E RID: 878 RVA: 0x000262C6 File Offset: 0x000244C6
	public static Vec2 nlerp(Vec2 v, Vec2 u, Fix t)
	{
		return Vec2.NormalizedSafe(Vec2.Lerp(v, u, t));
	}

	// Token: 0x0600036F RID: 879 RVA: 0x000262D8 File Offset: 0x000244D8
	public static Fix NormalizedVectorAngle(Vec2 v)
	{
		Fix fix = Fix.FromRaw(Fix.One.m_rawValue + 1L);
		v.x = Fix.SlowMod(v.x, fix);
		Fix result = Fix.Acos(Vec2.Dot(v, Vec2.right));
		if (!(v.y > 0L))
		{
			return Fix.PiTimes2 - result;
		}
		return result;
	}

	// Token: 0x06000370 RID: 880 RVA: 0x00026338 File Offset: 0x00024538
	public override bool Equals(object obj)
	{
		return obj is Vec2 && this.Equals((Vec2)obj);
	}

	// Token: 0x06000371 RID: 881 RVA: 0x00026350 File Offset: 0x00024550
	public bool Equals(Vec2 other)
	{
		return this.x.Equals(other.x) && this.y.Equals(other.y);
	}

	// Token: 0x06000372 RID: 882 RVA: 0x00026378 File Offset: 0x00024578
	public override int GetHashCode()
	{
		return (1502939027 * -1521134295 + EqualityComparer<Fix>.Default.GetHashCode(this.x)) * -1521134295 + EqualityComparer<Fix>.Default.GetHashCode(this.y);
	}

	// Token: 0x06000373 RID: 883 RVA: 0x000263B0 File Offset: 0x000245B0
	public override string ToString()
	{
		string[] array = new string[5];
		array[0] = "(";
		int num = 1;
		Fix fix = this.x;
		array[num] = fix.ToString();
		array[2] = ", ";
		int num2 = 3;
		fix = this.y;
		array[num2] = fix.ToString();
		array[4] = ")";
		return string.Concat(array);
	}

	// Token: 0x06000374 RID: 884 RVA: 0x0002640E File Offset: 0x0002460E
	public static explicit operator Vec2(Vector2 v)
	{
		return new Vec2((Fix)v.x, (Fix)v.y);
	}

	// Token: 0x06000375 RID: 885 RVA: 0x0002642B File Offset: 0x0002462B
	public static explicit operator Vector2(Vec2 v)
	{
		return new Vector2((float)v.x, (float)v.y);
	}

	// Token: 0x06000376 RID: 886 RVA: 0x0002644A File Offset: 0x0002464A
	public static explicit operator Vec2(Vector3 v)
	{
		return new Vec2((Fix)v.x, (Fix)v.y);
	}

	// Token: 0x06000377 RID: 887 RVA: 0x00026467 File Offset: 0x00024667
	public static explicit operator Vector3(Vec2 v)
	{
		return new Vector3((float)v.x, (float)v.y, 0f);
	}

	// Token: 0x04000351 RID: 849
	public Fix x;

	// Token: 0x04000352 RID: 850
	public Fix y;

	// Token: 0x04000353 RID: 851
	public static readonly Vec2 zero = new Vec2(Fix.Zero, Fix.Zero);

	// Token: 0x04000354 RID: 852
	public static readonly Vec2 up = new Vec2(Fix.Zero, Fix.One);

	// Token: 0x04000355 RID: 853
	public static readonly Vec2 down = new Vec2(Fix.Zero, -Fix.One);

	// Token: 0x04000356 RID: 854
	public static readonly Vec2 left = new Vec2(-Fix.One, Fix.Zero);

	// Token: 0x04000357 RID: 855
	public static readonly Vec2 right = new Vec2(Fix.One, Fix.Zero);
}
