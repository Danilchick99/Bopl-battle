using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000046 RID: 70
public class RopeBody : IDisposable
{
	// Token: 0x1700001A RID: 26
	// (get) Token: 0x060001CF RID: 463 RVA: 0x00011103 File Offset: 0x0000F303
	public bool hookHasArrived
	{
		get
		{
			return this.timeSinceHookArrived > 0L;
		}
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x00011112 File Offset: 0x0000F312
	public void SetForce(Vec2 force, bool topAttachment)
	{
		if (topAttachment)
		{
			this.force_start = force;
			return;
		}
		this.force_end = force;
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x00011126 File Offset: 0x0000F326
	public void SetTimeInAir(Fix time, bool topAttachment)
	{
		if (topAttachment)
		{
			this.timeInAir_start = time;
			return;
		}
		this.timeInAir_end = time;
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x0001113C File Offset: 0x0000F33C
	public void SetMass01(Fix mass01, bool topAttachment, Fix scale)
	{
		mass01 = Fix.Clamp01(mass01 + scale * (Fix)0.1 - (Fix)0.1);
		if (topAttachment)
		{
			this.mass_start = mass01;
			return;
		}
		this.mass_end = mass01;
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x00011190 File Offset: 0x0000F390
	public void Dettach(bool topAttachment)
	{
		this.hasBeenDettached = true;
		Fix fix = (Fix)0.5;
		if (topAttachment)
		{
			this.mass_end = fix;
			return;
		}
		this.mass_start = fix;
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x000111C8 File Offset: 0x0000F3C8
	public bool SpawnAdditionalSegment(Vec2 spawnPos)
	{
		if (this.segmentCount >= this.segment.Length)
		{
			return false;
		}
		this.segmentCount++;
		this.segment[this.segmentCount - 1] = this.segment[this.segmentCount - 2];
		this.segmentPrev[this.segmentCount - 1] = this.segmentPrev[this.segmentCount - 2];
		this.segment[this.segmentCount - 2] = spawnPos;
		this.segmentPrev[this.segmentCount - 2] = spawnPos;
		return true;
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x0001126C File Offset: 0x0000F46C
	public bool ReelInSegment(int minSegments)
	{
		if (this.segmentCount <= minSegments)
		{
			return false;
		}
		this.segment[this.segmentCount - 2] = this.segment[this.segmentCount - 1];
		this.segmentPrev[this.segmentCount - 2] = this.segmentPrev[this.segmentCount - 1];
		this.segmentCount--;
		return true;
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x000112E0 File Offset: 0x0000F4E0
	public bool ReverseReelInSegment(int minSegments)
	{
		if (this.segmentCount <= minSegments)
		{
			return false;
		}
		for (int i = 1; i < this.segmentCount - 1; i++)
		{
			this.segment[i] = this.segment[i + 1];
			this.segmentPrev[i] = this.segmentPrev[i + 1];
		}
		this.segmentCount--;
		return true;
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x0001134E File Offset: 0x0000F54E
	public void Dispose()
	{
		this.ropeMesh.Dispose();
	}

	// Token: 0x0400027F RID: 639
	public Vec2[] segment = new Vec2[40];

	// Token: 0x04000280 RID: 640
	public Vec2[] segmentPrev = new Vec2[40];

	// Token: 0x04000281 RID: 641
	public int segmentCount;

	// Token: 0x04000282 RID: 642
	public bool enabled;

	// Token: 0x04000283 RID: 643
	public RopeMesh ropeMesh;

	// Token: 0x04000284 RID: 644
	public byte ownerId;

	// Token: 0x04000285 RID: 645
	public uint number;

	// Token: 0x04000286 RID: 646
	public int indexInArray;

	// Token: 0x04000287 RID: 647
	public Vec2 force_end;

	// Token: 0x04000288 RID: 648
	public Fix timeInAir_end;

	// Token: 0x04000289 RID: 649
	public Fix mass_end;

	// Token: 0x0400028A RID: 650
	public Vec2 force_start;

	// Token: 0x0400028B RID: 651
	public Fix timeInAir_start;

	// Token: 0x0400028C RID: 652
	public Fix mass_start;

	// Token: 0x0400028D RID: 653
	public Vector2 transformPos;

	// Token: 0x0400028E RID: 654
	public bool hasBeenDettached;

	// Token: 0x0400028F RID: 655
	public Fix timeSinceHookArrived;

	// Token: 0x04000290 RID: 656
	public bool disabledThisFrame;

	// Token: 0x04000291 RID: 657
	public Fix segmentSeparation;

	// Token: 0x04000292 RID: 658
	public int[] collidingRoundedRects = new int[32];

	// Token: 0x04000293 RID: 659
	public int nrOfCollidingRects;

	// Token: 0x04000294 RID: 660
	public const int MaxSegments = 40;
}
