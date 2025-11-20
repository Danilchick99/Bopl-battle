using System;
using BoplFixedMath;

// Token: 0x02000044 RID: 68
public struct Box : IShape
{
	// Token: 0x060001C3 RID: 451 RVA: 0x00010C90 File Offset: 0x0000EE90
	public void Translate(Vec2 pos)
	{
		this.center += pos;
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x00010CA4 File Offset: 0x0000EEA4
	public Vec2 Pos()
	{
		return this.center;
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x00010CAC File Offset: 0x0000EEAC
	public int Layer()
	{
		return this.layer;
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x00010CB4 File Offset: 0x0000EEB4
	public void SetRotation(Fix radians)
	{
		Vec2 u = new Vec2(radians);
		this.right = Vec2.ComplexMul(Vec2.right / this.inverseExtents.x, u);
		this.up = Vec2.ComplexMul(Vec2.up / this.inverseExtents.y, u);
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x00010D0C File Offset: 0x0000EF0C
	public void UpdateExtents(Vec2 extents)
	{
		this.right *= this.inverseExtents.x;
		this.up *= this.inverseExtents.y;
		this.inverseExtents = new Vec2(Fix.One / extents.x, Fix.One / extents.y);
		this.right *= extents.x;
		this.up *= extents.y;
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x00010DAA File Offset: 0x0000EFAA
	public bool OverlapPoint(Vec2 point)
	{
		return PhysTools.OverlapPoint(this, point);
	}

	// Token: 0x04000277 RID: 631
	public Vec2 center;

	// Token: 0x04000278 RID: 632
	public Vec2 right;

	// Token: 0x04000279 RID: 633
	public Vec2 up;

	// Token: 0x0400027A RID: 634
	public Vec2 inverseExtents;

	// Token: 0x0400027B RID: 635
	public int layer;
}
