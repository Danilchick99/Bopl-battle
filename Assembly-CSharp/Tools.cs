using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200015E RID: 350
public static class Tools
{
	// Token: 0x06000C0E RID: 3086 RVA: 0x0006ECE7 File Offset: 0x0006CEE7
	public static void print(string msg)
	{
		Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "{0}", new object[]
		{
			msg
		});
	}

	// Token: 0x06000C0F RID: 3087 RVA: 0x0006ED00 File Offset: 0x0006CF00
	public static Vec2 Reflect(Vec2 v, Vec2 n)
	{
		Vec2 v2 = Vec2.MulByNegI(n);
		return n * Vec2.Dot(-v, n) + v2 * Vec2.Dot(v2, v);
	}

	// Token: 0x06000C10 RID: 3088 RVA: 0x0006ED38 File Offset: 0x0006CF38
	public static Fix GetRotationFromDirection(Vec2 dir, Vec2 upVector)
	{
		Fix fix = Fix.Acos(Vec2.Dot(Vec2.Normalized(dir), Vec2.Normalized(upVector)));
		if (dir.x > 0L)
		{
			fix = Fix.PiTimes2 - fix;
		}
		return fix;
	}

	// Token: 0x06000C11 RID: 3089 RVA: 0x0006ED78 File Offset: 0x0006CF78
	public static float Duration(this AnimationCurve curve)
	{
		return curve.keys[curve.keys.Length - 1].time;
	}

	// Token: 0x06000C12 RID: 3090 RVA: 0x0006ED94 File Offset: 0x0006CF94
	public static Fix Duration(this AnimationCurveFixed curve)
	{
		return curve.keys[curve.keys.Length - 1].time;
	}

	// Token: 0x06000C13 RID: 3091 RVA: 0x0006EDB0 File Offset: 0x0006CFB0
	public static void SetRotationFromUpDirection(Vec2 direction, FixTransform t)
	{
		t.up = direction;
	}

	// Token: 0x06000C14 RID: 3092 RVA: 0x0006EDBC File Offset: 0x0006CFBC
	public static void SetRotationFromInput(FixTransform fixTrans, Vec2 input, Fix deadZoneRadius, Vec2 upVector)
	{
		if (Fix.Abs(input.x) < deadZoneRadius && Fix.Abs(input.y) < deadZoneRadius)
		{
			return;
		}
		Fix fix = Fix.Acos(Vec2.Dot(input, upVector));
		if (input.x > 0L)
		{
			fix = Fix.PiTimes2 - fix;
		}
		fixTrans.rotation = fix * (Fix)180L / Fix.Pi;
	}

	// Token: 0x06000C15 RID: 3093 RVA: 0x0006EE3C File Offset: 0x0006D03C
	public static Fix Angle2(Vec2 a, Vec2 b)
	{
		Vec2 v = a * Vec2.Magnitude(b);
		Vec2 u = b * Vec2.Magnitude(a);
		return (Fix)2L * Fix.Atan2(Vec2.Magnitude(v - u), Vec2.Magnitude(v + u));
	}

	// Token: 0x06000C16 RID: 3094 RVA: 0x0006EE8C File Offset: 0x0006D08C
	public static bool LayerMaskContains(LayerMask mask, string LayerMaskName)
	{
		return (1 << LayerMask.NameToLayer(LayerMaskName) & mask.value) != 0;
	}

	// Token: 0x06000C17 RID: 3095 RVA: 0x0006EEA4 File Offset: 0x0006D0A4
	public static bool LayerMaskContains(LayerMask mask, int layer)
	{
		return (1 << layer & mask.value) != 0;
	}

	// Token: 0x06000C18 RID: 3096 RVA: 0x0006EEB7 File Offset: 0x0006D0B7
	public static void Debug_DrawLine_fu(Vec2 from, Vec2 to, Color c)
	{
		Debug.DrawLine((Vector3)from, (Vector3)to, c, (float)GameTime.FixedTimeStep);
	}

	// Token: 0x06000C19 RID: 3097 RVA: 0x0006EED6 File Offset: 0x0006D0D6
	public static void Debug_DrawLine(Vec2 from, Vec2 to, Color c, float time)
	{
		Debug.DrawLine((Vector3)from, (Vector3)to, c, time);
	}

	// Token: 0x06000C1A RID: 3098 RVA: 0x0006EEEC File Offset: 0x0006D0EC
	public static void Debug_DrawPos_fu(Vec2 pos, Color c)
	{
		Vector3 b = new Vector2(0.3f, 0.3f);
		Debug.DrawLine((Vector3)pos + b, (Vector3)pos - b, c, (float)GameTime.FixedTimeStep);
		b = new Vector2(-0.3f, 0.3f);
		Debug.DrawLine((Vector3)pos + b, (Vector3)pos - b, c, (float)GameTime.FixedTimeStep);
	}

	// Token: 0x06000C1B RID: 3099 RVA: 0x0006EF78 File Offset: 0x0006D178
	public static void Debug_DrawPos_u(Vec2 pos, Color c)
	{
		Vector3 b = new Vector2(0.3f, 0.3f);
		Debug.DrawLine((Vector3)pos + b, (Vector3)pos - b, c, Time.deltaTime);
		b = new Vector2(-0.3f, 0.3f);
		Debug.DrawLine((Vector3)pos + b, (Vector3)pos - b, c, Time.deltaTime);
	}

	// Token: 0x06000C1C RID: 3100 RVA: 0x0006EFF8 File Offset: 0x0006D1F8
	public static void Debug_DrawPos(Vec2 pos, Color c, float time)
	{
		Vector3 b = new Vector2(0.3f, 0.3f);
		Debug.DrawLine((Vector3)pos + b, (Vector3)pos - b, c, time);
		b = new Vector2(-0.3f, 0.3f);
		Debug.DrawLine((Vector3)pos + b, (Vector3)pos - b, c, time);
	}

	// Token: 0x06000C1D RID: 3101 RVA: 0x0006F070 File Offset: 0x0006D270
	public static void Debug_DrawAABB(AABB bb, Color c, float time)
	{
		Vector2 vector = (Vector2)bb.min;
		Vector2 vector2 = (Vector2)bb.max;
		Vector2 v = (Vector2)bb.min;
		v.y = vector2.y;
		Vector2 v2 = (Vector2)bb.max;
		v2.y = vector.y;
		Debug.DrawLine(v, vector2, c, time);
		Debug.DrawLine(vector2, v2, c, time);
		Debug.DrawLine(v2, vector, c, time);
		Debug.DrawLine(vector, v, c, time);
	}

	// Token: 0x06000C1E RID: 3102 RVA: 0x0006F113 File Offset: 0x0006D313
	public static void Debug_DrawLine_u(Vec2 from, Vec2 to, Color c)
	{
		Debug.DrawLine((Vector3)from, (Vector3)to, c, Time.deltaTime);
	}
}
