using System;
using BoplFixedMath;

// Token: 0x0200003B RID: 59
public interface IShape
{
	// Token: 0x060001B0 RID: 432
	void Translate(Vec2 pos);

	// Token: 0x060001B1 RID: 433
	Vec2 Pos();

	// Token: 0x060001B2 RID: 434
	void SetRotation(Fix radians);

	// Token: 0x060001B3 RID: 435
	int Layer();

	// Token: 0x060001B4 RID: 436
	bool OverlapPoint(Vec2 point);
}
