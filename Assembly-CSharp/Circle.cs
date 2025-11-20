using System;
using BoplFixedMath;

// Token: 0x02000043 RID: 67
public struct Circle : IShape
{
	// Token: 0x060001BE RID: 446 RVA: 0x00010C5C File Offset: 0x0000EE5C
	public void Translate(Vec2 pos)
	{
		this.center += pos;
	}

	// Token: 0x060001BF RID: 447 RVA: 0x00010C70 File Offset: 0x0000EE70
	public Vec2 Pos()
	{
		return this.center;
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x00010C78 File Offset: 0x0000EE78
	public void SetRotation(Fix radians)
	{
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x00010C7A File Offset: 0x0000EE7A
	public int Layer()
	{
		return this.layer;
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x00010C82 File Offset: 0x0000EE82
	public bool OverlapPoint(Vec2 point)
	{
		return PhysTools.OverlapPoint(this, point);
	}

	// Token: 0x04000274 RID: 628
	public Fix radius;

	// Token: 0x04000275 RID: 629
	public Vec2 center;

	// Token: 0x04000276 RID: 630
	public int layer;
}
