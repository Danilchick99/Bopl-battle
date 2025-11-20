using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000048 RID: 72
public class RopeBodyList : IDisposable
{
	// Token: 0x060001DD RID: 477 RVA: 0x000117E8 File Offset: 0x0000F9E8
	public RopeBodyList()
	{
		this.ropeBodies = new RopeBody[128];
		for (int i = 0; i < this.ropeBodies.Length; i++)
		{
			this.ropeBodies[i] = new RopeBody();
			this.ropeBodies[i].ropeMesh = new RopeMesh();
		}
	}

	// Token: 0x060001DE RID: 478 RVA: 0x00011840 File Offset: 0x0000FA40
	public RopeBody AddRope(int nrOfSegments)
	{
		for (int i = 0; i < this.ropeBodies.Length; i++)
		{
			if (!this.ropeBodies[i].enabled && !this.ropeBodies[i].disabledThisFrame)
			{
				this.ropeBodies[i].segmentCount = nrOfSegments;
				this.ropeBodies[i].enabled = true;
				this.ropeBodies[i].indexInArray = i;
				this.ropeBodies[i].force_end = Vec2.zero;
				this.ropeBodies[i].force_start = Vec2.zero;
				this.ropeBodies[i].disabledThisFrame = false;
				this.ropeBodies[i].hasBeenDettached = false;
				this.ropeBodies[i].segmentSeparation = Fix.Zero;
				this.ropeBodies[i].timeInAir_end = Fix.Zero;
				this.ropeBodies[i].timeInAir_start = Fix.Zero;
				this.ropeBodies[i].timeSinceHookArrived = Fix.Zero;
				this.ropeBodies[i].transformPos = Vector2.zero;
				return this.ropeBodies[i];
			}
		}
		Debug.LogError("created too many ropes! overflow!");
		return null;
	}

	// Token: 0x060001DF RID: 479 RVA: 0x00011962 File Offset: 0x0000FB62
	public void RemoveRope(RopeBody rope)
	{
		rope.enabled = false;
		rope.disabledThisFrame = true;
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x00011974 File Offset: 0x0000FB74
	public void SimulateRopes(Fix gravityStr, Fix SimDeltaTime, int relaxationIterations, Fix playerMass01, Fix segmentLength)
	{
		DetPhysics detPhysics = DetPhysics.Get();
		if (SimDeltaTime == Fix.Zero)
		{
			SimDeltaTime = GameTime.FixedTimeStep * (Fix)0.1;
		}
		for (int i = 0; i < this.ropeBodies.Length; i++)
		{
			if (this.ropeBodies[i].enabled)
			{
				Vec2 v = Vec2.down * gravityStr;
				RopeBody ropeBody = this.ropeBodies[i];
				int num = ropeBody.segmentCount - 1;
				Vec2 vec = ropeBody.segment[0];
				ropeBody.segment[0] = (Fix)2L * ropeBody.segment[0] - ropeBody.segmentPrev[0] + SimDeltaTime * ropeBody.force_start;
				ropeBody.segmentPrev[0] = vec;
				for (int j = 1; j < num; j++)
				{
					Vec2 vec2 = ropeBody.segment[j];
					ropeBody.segment[j] = (Fix)2L * ropeBody.segment[j] - ropeBody.segmentPrev[j] + SimDeltaTime * v;
					ropeBody.segmentPrev[j] = vec2;
				}
				Vec2 vec3 = ropeBody.segment[num];
				ropeBody.segment[num] = (Fix)2L * ropeBody.segment[num] - ropeBody.segmentPrev[num] + SimDeltaTime * ropeBody.force_end;
				ropeBody.segmentPrev[num] = vec3;
				Fix s = (Fix)0.5f;
				for (int k = 0; k < relaxationIterations; k++)
				{
					Vec2 v2 = ropeBody.segment[1] - ropeBody.segment[0];
					Fix fix = Vec2.Magnitude(v2);
					if (!(fix == Fix.Zero))
					{
						Fix s2 = -fix;
						Vec2 v3 = v2 / fix;
						ropeBody.segment[1] += s2 * v3 * ropeBody.mass_start;
						ropeBody.segment[0] -= s2 * v3 * (Fix.One - ropeBody.mass_start);
						for (int l = 1; l < ropeBody.segmentCount - 2; l++)
						{
							v2 = ropeBody.segment[l] - ropeBody.segment[l + 1];
							fix = Vec2.Magnitude(v2);
							if (!(fix == Fix.Zero))
							{
								s2 = segmentLength - fix;
								v3 = v2 / fix;
								ropeBody.segment[l] += s2 * v3 * s;
								ropeBody.segment[l + 1] -= s2 * v3 * s;
							}
						}
						v2 = ropeBody.segment[ropeBody.segmentCount - 2] - ropeBody.segment[ropeBody.segmentCount - 1];
						fix = Vec2.Magnitude(v2);
						if (!(fix == Fix.Zero))
						{
							s2 = -fix;
							v3 = v2 / fix;
							ropeBody.segment[ropeBody.segmentCount - 2] += s2 * v3 * ropeBody.mass_end;
							ropeBody.segment[ropeBody.segmentCount - 1] -= s2 * v3 * (Fix.One - ropeBody.mass_end);
						}
					}
				}
				for (int m = 0; m < detPhysics.roundedRects.Length; m++)
				{
					for (int n = 1; n < ropeBody.segmentCount - 1; n++)
					{
						if (detPhysics.roundedRects.colliders[m].OverlapPoint(ropeBody.segment[n]))
						{
							Vec2 closestPoint = detPhysics.roundedRects.physicsParents[m].fixTrans.GetComponent<StickyRoundedRectangle>().GetClosestPoint(ropeBody.segment[n]);
							ropeBody.segment[n] = closestPoint;
							Fix x = Vec2.SqrMagnitude(ropeBody.segment[n] - ropeBody.segment[n - 1]);
							Fix y = ropeBody.segmentSeparation * ropeBody.segmentSeparation;
							Fix t = Fix.Clamp01(x * detPhysics.platformStretchiness / y) * (Fix)0.5;
							ropeBody.segment[n] = Vec2.Lerp(ropeBody.segment[n], ropeBody.segment[n - 1], t);
							closestPoint = detPhysics.roundedRects.physicsParents[m].fixTrans.GetComponent<StickyRoundedRectangle>().GetClosestPoint(ropeBody.segment[n]);
							ropeBody.segment[n] = closestPoint;
						}
					}
				}
			}
		}
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x00011F24 File Offset: 0x00010124
	public void Dispose()
	{
		for (int i = 0; i < this.ropeBodies.Length; i++)
		{
			this.ropeBodies[i].Dispose();
		}
	}

	// Token: 0x04000299 RID: 665
	public RopeBody[] ropeBodies;
}
