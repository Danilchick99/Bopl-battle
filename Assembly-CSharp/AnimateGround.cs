using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200008A RID: 138
[RequireComponent(typeof(AnimateVelocity))]
public class AnimateGround : MonoUpdatable
{
	// Token: 0x06000573 RID: 1395 RVA: 0x0003EBA7 File Offset: 0x0003CDA7
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animateVelocity = base.GetComponent<AnimateVelocity>();
	}

	// Token: 0x06000574 RID: 1396 RVA: 0x0003EBBB File Offset: 0x0003CDBB
	public override void Init()
	{
		this.framesSinceActivation = 0;
	}

	// Token: 0x06000575 RID: 1397 RVA: 0x0003EBC4 File Offset: 0x0003CDC4
	public void Reverse()
	{
		this.framesSinceActivation = 0;
		for (int i = 0; i < this.PathKeys.Length / 2; i++)
		{
			Vec2 vec = this.PathKeys[i];
			this.PathKeys[i] = this.PathKeys[this.PathKeys.Length - i - 1];
			this.PathKeys[this.PathKeys.Length - i - 1] = vec;
		}
	}

	// Token: 0x06000576 RID: 1398 RVA: 0x0003EC38 File Offset: 0x0003CE38
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (this.PathKeys == null || this.PositionCurve == null)
		{
			return;
		}
		Vec2 homePosition = this.animateVelocity.HomePosition;
		Fix fix = this.PositionCurve.Evaluate((Fix)((long)this.framesSinceActivation) * simDeltaTime * GameTime.PlayerTimeScale - this.DelaySeconds);
		this.framesSinceActivation++;
		Fix fix2 = Fix.Zero;
		if (this.PathKeys.Length < 2)
		{
			fix2 = Fix.Zero;
		}
		else
		{
			Vec2 u = this.PathKeys[0];
			for (int i = 1; i < this.PathKeys.Length; i++)
			{
				Vec2 vec = this.PathKeys[i];
				fix2 += Vec2.Magnitude(vec - u);
				u = vec;
			}
		}
		Fix fix3 = fix * fix2;
		int num = 0;
		Fix s = Fix.Zero;
		Fix fix4 = Fix.Zero;
		if (this.PathKeys.Length < 2)
		{
			num = 0;
			s = fix;
		}
		else
		{
			Vec2 u2 = this.PathKeys[0];
			for (int j = 1; j < this.PathKeys.Length; j++)
			{
				Vec2 vec2 = this.PathKeys[j];
				Fix fix5 = Vec2.Magnitude(vec2 - u2);
				Fix y = fix4;
				fix4 += fix5;
				if (fix4 >= fix3)
				{
					num = j - 1;
					if (fix5 == 0L)
					{
						fix5 = (Fix)0.0001f;
					}
					s = (fix3 - y) / fix5;
					break;
				}
				u2 = vec2;
			}
		}
		Vec2 vec3 = this.PathKeys[num];
		Vec2 v = this.PathKeys[Mathf.Clamp(num + 1, 0, this.PathKeys.Length)];
		homePosition = vec3 + (v - vec3) * s;
		this.animateVelocity.HomePosition = homePosition;
	}

	// Token: 0x06000577 RID: 1399 RVA: 0x0003EE1C File Offset: 0x0003D01C
	private void OnDrawGizmosSelected()
	{
		if (this.PathKeys == null)
		{
			return;
		}
		float radius = 0.5f;
		if (this.PathKeys.Length < 2)
		{
			for (int i = 0; i < this.PathKeys.Length; i++)
			{
				Gizmos.DrawSphere((Vector2)this.PathKeys[i], radius);
			}
		}
		else
		{
			Vector2 v = (Vector2)this.PathKeys[0];
			Gizmos.DrawSphere(v, radius);
			for (int j = 1; j < this.PathKeys.Length; j++)
			{
				Vector2 vector = (Vector2)this.PathKeys[j];
				Gizmos.DrawLine(v, vector);
				Gizmos.DrawSphere(vector, radius);
				v = vector;
			}
		}
		if (this.animateVelocity != null)
		{
			Gizmos.DrawSphere((Vector2)this.animateVelocity.HomePosition, radius);
		}
	}

	// Token: 0x040006E8 RID: 1768
	public Vec2[] PathKeys;

	// Token: 0x040006E9 RID: 1769
	public AnimationCurveFixed PositionCurve;

	// Token: 0x040006EA RID: 1770
	public Fix DelaySeconds;

	// Token: 0x040006EB RID: 1771
	private AnimateVelocity animateVelocity;

	// Token: 0x040006EC RID: 1772
	private int framesSinceActivation;
}
