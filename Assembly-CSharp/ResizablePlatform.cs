using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000DD RID: 221
[RequireComponent(typeof(StickyRoundedRectangle))]
public class ResizablePlatform : MonoUpdatable
{
	// Token: 0x0600081A RID: 2074 RVA: 0x000531DC File Offset: 0x000513DC
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.StickyRect = base.GetComponent<StickyRoundedRectangle>();
		this.rr = base.GetComponent<DPhysicsRoundedRect>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.animVel = base.GetComponent<AnimateVelocity>();
		this.body = base.GetComponent<BoplBody>();
		this.shakablePlatform = base.GetComponent<ShakablePlatform>();
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x0600081B RID: 2075 RVA: 0x00053243 File Offset: 0x00051443
	public override void Init()
	{
	}

	// Token: 0x0600081C RID: 2076 RVA: 0x00053248 File Offset: 0x00051448
	public void ResizePlatform(Fix rHeight, Fix rWidth, Fix bevelRadius, bool resizeChildren = true)
	{
		this.body.InverseMass = Fix.One / ((Fix)10L + this.MassPerArea * this.StickyRect.rr.PlatformArea(rHeight, rWidth, bevelRadius));
		this.body.InverseMomentOfInertia = Fix.One / this.rr.ApproximateMOI(rWidth, rHeight, bevelRadius);
		this.StickyRect.rr.CalcExtents();
		Fix radius = this.StickyRect.rr.radius;
		this.StickyRect.rr.radius = bevelRadius;
		this.StickyRect.rr.SetExtents(new Vec2(rWidth, rHeight));
		float num = (float)this.spriteRen.sprite.texture.width / this.spriteRen.sprite.pixelsPerUnit;
		float num2 = (float)this.spriteRen.sprite.texture.height / this.spriteRen.sprite.pixelsPerUnit;
		float a = ((float)bevelRadius * 2f + (float)rWidth * 2f) * num;
		float b = ((float)bevelRadius * 2f + (float)rHeight * 2f) * num2;
		float num3 = Mathf.Max(a, b);
		Vector2 vector = base.transform.localScale;
		base.transform.localScale = new Vector3(num3, num3, 1f);
		this.fixTrans.startScale = new Vector3(num3 / (float)this.fixTrans.Scale, num3 / (float)this.fixTrans.Scale, 1f);
		Fix fix = (rWidth + bevelRadius) / (rHeight + bevelRadius);
		this.animVel.rotationResistence = Fix.Max(Fix.Max(fix, Fix.One / fix) * (Fix)4.5f - (Fix)4L, Fix.One);
		if (resizeChildren)
		{
			int childCount = base.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				GameObject gameObject = base.transform.GetChild(i).gameObject;
				IPlatformAttachable component = gameObject.GetComponent<IPlatformAttachable>();
				if (component != null)
				{
					float num4 = gameObject.transform.localScale.x * vector.x / num3;
					float num5 = gameObject.transform.localScale.y * vector.y / num3;
					gameObject.transform.localScale = new Vector3(num4, num5, 1f);
					IPhysicsCollider component2 = gameObject.GetComponent<IPhysicsCollider>();
					if (component2 != null && !component2.IsDestroyed)
					{
						FixTransform fixTransform = component2.GetPhysicsParent().fixTrans;
						fixTransform.startScale = new Vector3(num4 / (float)fixTransform.Scale, num5 / (float)fixTransform.Scale, 1f);
					}
					component.RepositionOnParent();
				}
			}
		}
		this.spriteRen.material.SetFloat("_Scale", base.transform.localScale.x);
		this.spriteRen.material.SetFloat("_BevelRadius", (float)bevelRadius);
		this.spriteRen.material.SetFloat("_RHeight", (float)rHeight);
		this.spriteRen.material.SetFloat("_RWidth", (float)rWidth);
		if (this.shakablePlatform != null && this.shakablePlatform.Original() != null)
		{
			this.shakablePlatform.Original().SetFloat("_Scale", base.transform.localScale.x);
			this.shakablePlatform.Original().SetFloat("_BevelRadius", (float)bevelRadius);
			this.shakablePlatform.Original().SetFloat("_RHeight", (float)rHeight);
			this.shakablePlatform.Original().SetFloat("_RWidth", (float)rWidth);
		}
		this.StickyRect.UpdateBounds();
	}

	// Token: 0x0600081D RID: 2077 RVA: 0x00053674 File Offset: 0x00051874
	public void RemovePlatform()
	{
		this.isBeingRemoved = true;
		Vec2 vec = this.StickyRect.rr.CalcExtents();
		this.oBevelRadius = this.StickyRect.rr.radius;
		this.oRHeight = vec.y;
		this.oRWidth = vec.x;
	}

	// Token: 0x0600081E RID: 2078 RVA: 0x000536C8 File Offset: 0x000518C8
	public Vec2 RectangleApproximation()
	{
		Vec2 vec = this.rr.CalcExtents();
		return new Vec2(vec.x + this.rr.radius, vec.y + this.rr.radius);
	}

	// Token: 0x0600081F RID: 2079 RVA: 0x00053714 File Offset: 0x00051914
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (!this.isBeingRemoved)
		{
			Vec2 vec = this.rr.CalcExtents();
			this.ResizePlatform(vec.y, vec.x, this.rr.radius, true);
			return;
		}
		Fix t = this.RemoveAnimation.Evaluate(this.timePassed);
		if (this.timePassed >= this.RemoveAnimation.keys[this.RemoveAnimation.keys.Length - 1].time)
		{
			Updater.DestroyFix(base.gameObject);
			return;
		}
		this.timePassed += GameTime.FixedTimeStep * GameTime.PlayerTimeScale;
		this.ResizePlatform(Fix.Lerp((Fix)0.1f, this.oRHeight, t), Fix.Lerp((Fix)0.1f, this.oRWidth, t), Fix.Lerp((Fix)0.1f, this.oBevelRadius, t), true);
	}

	// Token: 0x04000A38 RID: 2616
	private StickyRoundedRectangle StickyRect;

	// Token: 0x04000A39 RID: 2617
	private DPhysicsRoundedRect rr;

	// Token: 0x04000A3A RID: 2618
	private BoplBody body;

	// Token: 0x04000A3B RID: 2619
	private FixTransform fixTrans;

	// Token: 0x04000A3C RID: 2620
	private SpriteRenderer spriteRen;

	// Token: 0x04000A3D RID: 2621
	private AnimateVelocity animVel;

	// Token: 0x04000A3E RID: 2622
	public AnimationCurveFixed RemoveAnimation;

	// Token: 0x04000A3F RID: 2623
	public Fix MassPerArea = (Fix)0.05f;

	// Token: 0x04000A40 RID: 2624
	private ShakablePlatform shakablePlatform;

	// Token: 0x04000A41 RID: 2625
	private Fix oBevelRadius;

	// Token: 0x04000A42 RID: 2626
	private Fix oRHeight;

	// Token: 0x04000A43 RID: 2627
	private Fix oRWidth;

	// Token: 0x04000A44 RID: 2628
	private bool isBeingRemoved;

	// Token: 0x04000A45 RID: 2629
	private Fix timePassed;
}
