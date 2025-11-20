using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000038 RID: 56
[Serializable]
public class AnimationCurveFixed
{
	// Token: 0x06000187 RID: 391 RVA: 0x0000FF44 File Offset: 0x0000E144
	public Fix Evaluate(Fix t)
	{
		if (this.keys.Length >= 2 && t <= this.keys[0].time)
		{
			Fix time = this.keys[0].time;
			Fix fix = this.keys[this.keys.Length - 1].time - time;
			WrapMode wrapMode = this.Anim.preWrapMode;
			if (wrapMode != WrapMode.Loop)
			{
				if (wrapMode != WrapMode.PingPong)
				{
					return this.keys[0].value;
				}
				t -= time;
				bool flag = (int)((long)Fix.SlowAbs(t / fix)) != 0;
				t = fix - Fix.SlowMod(Fix.SlowAbs(t), fix);
				t = Fix.SlowMod(t, fix);
				if ((flag ? 1 : 0) % 2 == 0)
				{
					t = fix - t;
				}
				t += time;
			}
			else
			{
				t -= time;
				t = fix - Fix.SlowMod(Fix.SlowAbs(t), fix);
				t += time;
			}
		}
		else if (this.keys.Length >= 2 && t >= this.keys[this.keys.Length - 1].time)
		{
			Fix time2 = this.keys[0].time;
			Fix fix2 = this.keys[this.keys.Length - 1].time - time2;
			WrapMode wrapMode = this.Anim.postWrapMode;
			if (wrapMode != WrapMode.Loop)
			{
				if (wrapMode != WrapMode.PingPong)
				{
					return this.keys[this.keys.Length - 1].value;
				}
				t -= time2;
				bool flag2 = (int)((long)Fix.SlowAbs(t / fix2)) != 0;
				t = Fix.SlowMod(t, fix2);
				if ((flag2 ? 1 : 0) % 2 != 0)
				{
					t = fix2 - t;
				}
				t += time2;
			}
			else
			{
				t -= time2;
				t = Fix.SlowMod(t, fix2);
				t += time2;
			}
		}
		for (int i = 1; i < this.keys.Length; i++)
		{
			if (t <= this.keys[i].time)
			{
				return this.Evaluate(t, this.keys[i - 1], this.keys[i]);
			}
		}
		return Fix.Zero;
	}

	// Token: 0x06000188 RID: 392 RVA: 0x000101A4 File Offset: 0x0000E3A4
	private Fix Evaluate(Fix t, KeyFrameF key1, KeyFrameF key2)
	{
		Fix y = key2.time - key1.time;
		t = (t - key1.time) / y;
		Fix y2 = key1.outTangent * y;
		Fix y3 = key2.inTangent * y;
		Fix fix = t * t;
		Fix fix2 = fix * t;
		Fix x = (Fix)2L * fix2 - (Fix)3L * fix + Fix.One;
		Fix x2 = fix2 - (Fix)2L * fix + t;
		Fix x3 = fix2 - fix;
		Fix x4 = -(Fix)2L * fix2 + (Fix)3L * fix;
		return x * key1.value + x2 * y2 + x3 * y3 + x4 * key2.value;
	}

	// Token: 0x06000189 RID: 393 RVA: 0x000102B0 File Offset: 0x0000E4B0
	public void Init()
	{
		this.keys = new KeyFrameF[this.Anim.length];
		for (int i = 0; i < this.Anim.length; i++)
		{
			this.keys[i] = new KeyFrameF
			{
				value = (Fix)this.Anim.keys[i].value,
				time = (Fix)this.Anim.keys[i].time,
				inTangent = (Fix)this.Anim.keys[i].inTangent,
				outTangent = (Fix)this.Anim.keys[i].outTangent
			};
		}
	}

	// Token: 0x0400024C RID: 588
	[SerializeField]
	private AnimationCurve Anim;

	// Token: 0x0400024D RID: 589
	public KeyFrameF[] keys;
}
