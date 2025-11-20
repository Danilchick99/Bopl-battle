using System;
using BoplFixedMath;

// Token: 0x02000049 RID: 73
public struct PhysicsBody
{
	// Token: 0x060001E2 RID: 482 RVA: 0x00011F51 File Offset: 0x00010151
	public bool IsTrigger()
	{
		return Fix.Sign2(this.inverseMass) < 0;
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x00011F61 File Offset: 0x00010161
	public bool IsComposite()
	{
		return this.compositeParent != null && !this.compositeParent.IsDestroyed;
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x00011F7B File Offset: 0x0001017B
	public bool SameCompositeAs(PhysicsBody b)
	{
		return this.compositeParent == b.compositeParent && this.IsComposite() && b.IsComposite();
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x00011F9C File Offset: 0x0001019C
	public PhysicsBody(Fix inverseMass, Fix inverseMomentOfInertia, Fix orientation, Fix bounciness, Fix staticFriction, Fix dynamicFriction, Fix gravityScale, Fix airFriction, Fix rotationalDrag)
	{
		this.inverseMass = inverseMass;
		this.orientation = orientation;
		this.inverseMomentOfInertia = inverseMomentOfInertia;
		this.bounciness = bounciness;
		this.staticFriction = staticFriction;
		this.dynamicFriction = dynamicFriction;
		this.velocity = Vec2.zero;
		this.force = Vec2.zero;
		this.angularVelocity = Fix.Zero;
		this.airDrag = airFriction;
		this.rotationalDrag = rotationalDrag;
		this.gravityScale = gravityScale;
		this.relativePos = Vec2.zero;
		this.relativeOrientation = Fix.Zero;
		this.compositeParent = null;
	}

	// Token: 0x0400029A RID: 666
	public Fix inverseMass;

	// Token: 0x0400029B RID: 667
	public Vec2 velocity;

	// Token: 0x0400029C RID: 668
	public Vec2 force;

	// Token: 0x0400029D RID: 669
	public Fix angularVelocity;

	// Token: 0x0400029E RID: 670
	public Fix orientation;

	// Token: 0x0400029F RID: 671
	public Fix inverseMomentOfInertia;

	// Token: 0x040002A0 RID: 672
	public Fix bounciness;

	// Token: 0x040002A1 RID: 673
	public Fix staticFriction;

	// Token: 0x040002A2 RID: 674
	public Fix dynamicFriction;

	// Token: 0x040002A3 RID: 675
	public Fix gravityScale;

	// Token: 0x040002A4 RID: 676
	public Fix airDrag;

	// Token: 0x040002A5 RID: 677
	public Fix rotationalDrag;

	// Token: 0x040002A6 RID: 678
	public CompositeBody compositeParent;

	// Token: 0x040002A7 RID: 679
	public Vec2 relativePos;

	// Token: 0x040002A8 RID: 680
	public Fix relativeOrientation;
}
