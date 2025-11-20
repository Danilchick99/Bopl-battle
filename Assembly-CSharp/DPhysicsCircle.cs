using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200004D RID: 77
[RequireComponent(typeof(FixTransform))]
public class DPhysicsCircle : MonoUpdatable, ICollisionCallback, IPhysicsCollider
{
	// Token: 0x17000035 RID: 53
	// (get) Token: 0x0600027D RID: 637 RVA: 0x0001DA13 File Offset: 0x0001BC13
	// (set) Token: 0x0600027E RID: 638 RVA: 0x0001DA1B File Offset: 0x0001BC1B
	public PhysicsParent pp
	{
		get
		{
			return this.pp_local;
		}
		set
		{
			this.pp_local = value;
		}
	}

	// Token: 0x0600027F RID: 639 RVA: 0x0001DA24 File Offset: 0x0001BC24
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.body = base.GetComponent<BoplBody>();
		this.fixTrans = base.GetComponent<FixTransform>();
		this.pp_local = new PhysicsParent
		{
			fixTrans = this.fixTrans,
			monobehaviourCollider = this,
			instanceId = base.gameObject.GetInstanceID(),
			collisionCallback = this,
			hierarchyNumber = base.HierarchyNumber
		};
	}

	// Token: 0x06000280 RID: 640 RVA: 0x0001DA9A File Offset: 0x0001BC9A
	public void ManualInit()
	{
		this.Initialize();
	}

	// Token: 0x06000281 RID: 641 RVA: 0x0001DAA2 File Offset: 0x0001BCA2
	public override void Init()
	{
		if (!this.manuallyCallInit)
		{
			this.Initialize();
		}
	}

	// Token: 0x06000282 RID: 642 RVA: 0x0001DAB4 File Offset: 0x0001BCB4
	private void Initialize()
	{
		this.pp_local = new PhysicsParent
		{
			fixTrans = this.fixTrans,
			monobehaviourCollider = this,
			instanceId = base.gameObject.GetInstanceID(),
			collisionCallback = this,
			hierarchyNumber = base.HierarchyNumber
		};
		if (this.body == null)
		{
			DetPhysics.Get().circles.AddBody(this.pp_local, this.Circle(), new PhysicsBody
			{
				inverseMass = -Fix.One,
				orientation = this.fixTrans.rotation
			});
		}
		else
		{
			DetPhysics.Get().circles.AddBody(this.pp_local, this.Circle(), this.body.NewPhysicsBody(this.fixTrans.rotation));
		}
		this.initHasBeenCalled = true;
	}

	// Token: 0x17000036 RID: 54
	// (get) Token: 0x06000283 RID: 643 RVA: 0x0001DB9B File Offset: 0x0001BD9B
	// (set) Token: 0x06000284 RID: 644 RVA: 0x0001DBA3 File Offset: 0x0001BDA3
	public bool initHasBeenCalled { get; set; }

	// Token: 0x06000285 RID: 645 RVA: 0x0001DBAC File Offset: 0x0001BDAC
	private Circle Circle()
	{
		return new Circle
		{
			center = this.fixTrans.position + Vec2.ComplexMul(this.fixTrans.offset, this.fixTrans.right),
			layer = base.gameObject.layer,
			radius = this.startRadius
		};
	}

	// Token: 0x06000286 RID: 646 RVA: 0x0001DC13 File Offset: 0x0001BE13
	public override void UpdateSim(Fix deltaTime)
	{
	}

	// Token: 0x06000287 RID: 647 RVA: 0x0001DC18 File Offset: 0x0001BE18
	public void UpdatePhysicsPositions()
	{
		if (!this.initHasBeenCalled)
		{
			return;
		}
		PhysicsBodyList<Circle> circles = DetPhysics.Get().circles;
		if (this.IsComposite())
		{
			DetPhysics.Get().SynCompositeToFixTransAndRelativeValues(circles.physicsBodies[circles.ColliderIndex(this.pp.instanceId)].compositeParent);
			return;
		}
		int num = circles.ColliderIndex(this.pp_local.instanceId);
		circles.colliders[num].SetRotation(this.fixTrans.rotation);
		circles.colliders[num].center = this.fixTrans.position + Vec2.ComplexMul(this.fixTrans.right, this.fixTrans.offset);
		circles.physicsBodies[num].orientation = this.fixTrans.rotation;
	}

	// Token: 0x06000288 RID: 648 RVA: 0x0001DCF3 File Offset: 0x0001BEF3
	public PhysicsParent GetPhysicsParent()
	{
		return this.pp;
	}

	// Token: 0x06000289 RID: 649 RVA: 0x0001DCFC File Offset: 0x0001BEFC
	public void RegisterCollisionCallback(ICollisionCallback callback)
	{
		this.OnCollisionCallbackers.Add(callback);
		int num = 0;
		for (int i = this.OnCollisionCallbackers.Count - 2; i >= 0; i--)
		{
			if (this.OnCollisionCallbackers[i].HierarchyNumber > callback.HierarchyNumber)
			{
				num++;
			}
		}
		int num2 = this.OnCollisionCallbackers.Count - num - 1;
		ICollisionCallback value = callback;
		for (int j = num2; j < this.OnCollisionCallbackers.Count; j++)
		{
			ICollisionCallback collisionCallback = this.OnCollisionCallbackers[j];
			this.OnCollisionCallbackers[j] = value;
			value = collisionCallback;
		}
	}

	// Token: 0x0600028A RID: 650 RVA: 0x0001DD8C File Offset: 0x0001BF8C
	public void UnRegisterCollisionCallback(ICollisionCallback callback)
	{
		this.OnCollisionCallbackers.Remove(callback);
	}

	// Token: 0x0600028B RID: 651 RVA: 0x0001DD9C File Offset: 0x0001BF9C
	public void OnCollide(CollisionInformation colInfo)
	{
		for (int i = 0; i < this.OnCollisionCallbackers.Count; i++)
		{
			ICollisionCallback collisionCallback = this.OnCollisionCallbackers[i];
			if (collisionCallback != null)
			{
				collisionCallback.OnCollide(colInfo);
			}
		}
	}

	// Token: 0x0600028C RID: 652 RVA: 0x0001DDD8 File Offset: 0x0001BFD8
	private void OnDrawGizmos()
	{
		FixTransform component = base.GetComponent<FixTransform>();
		if (component != null)
		{
			Gizmos.DrawWireSphere(base.transform.position + base.transform.up * (float)component.offset.y + base.transform.right * (float)component.offset.x, (float)this.radius);
		}
	}

	// Token: 0x17000037 RID: 55
	// (get) Token: 0x0600028D RID: 653 RVA: 0x0001DE5D File Offset: 0x0001C05D
	// (set) Token: 0x0600028E RID: 654 RVA: 0x0001DE6A File Offset: 0x0001C06A
	public Vec2 position
	{
		get
		{
			return this.fixTrans.position;
		}
		set
		{
			this.fixTrans.position = value;
		}
	}

	// Token: 0x17000038 RID: 56
	// (get) Token: 0x0600028F RID: 655 RVA: 0x0001DE78 File Offset: 0x0001C078
	// (set) Token: 0x06000290 RID: 656 RVA: 0x0001DE85 File Offset: 0x0001C085
	public Fix rotation
	{
		get
		{
			return this.fixTrans.rotation;
		}
		set
		{
			this.fixTrans.rotation = value;
		}
	}

	// Token: 0x17000039 RID: 57
	// (get) Token: 0x06000291 RID: 657 RVA: 0x0001DE93 File Offset: 0x0001C093
	// (set) Token: 0x06000292 RID: 658 RVA: 0x0001DEA0 File Offset: 0x0001C0A0
	public Vec2 up
	{
		get
		{
			return this.fixTrans.up;
		}
		set
		{
			this.fixTrans.up = value;
		}
	}

	// Token: 0x1700003A RID: 58
	// (get) Token: 0x06000293 RID: 659 RVA: 0x0001DEAE File Offset: 0x0001C0AE
	// (set) Token: 0x06000294 RID: 660 RVA: 0x0001DEBB File Offset: 0x0001C0BB
	public Vec2 right
	{
		get
		{
			return this.fixTrans.right;
		}
		set
		{
			this.fixTrans.right = value;
		}
	}

	// Token: 0x1700003B RID: 59
	// (get) Token: 0x06000295 RID: 661 RVA: 0x0001DECC File Offset: 0x0001C0CC
	// (set) Token: 0x06000296 RID: 662 RVA: 0x0001DF28 File Offset: 0x0001C128
	public Vec2 velocity
	{
		get
		{
			PhysicsBody physicsBody = DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)];
			if (!physicsBody.IsComposite())
			{
				return physicsBody.velocity;
			}
			return physicsBody.compositeParent.combinedBody.velocity;
		}
		set
		{
			if (DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].IsComposite())
			{
				DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].compositeParent.combinedBody.velocity = value;
				return;
			}
			DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].velocity = value;
		}
	}

	// Token: 0x1700003C RID: 60
	// (get) Token: 0x06000297 RID: 663 RVA: 0x0001DFE0 File Offset: 0x0001C1E0
	// (set) Token: 0x06000298 RID: 664 RVA: 0x0001E03C File Offset: 0x0001C23C
	public Fix angularVelocity
	{
		get
		{
			PhysicsBody physicsBody = DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)];
			if (!physicsBody.IsComposite())
			{
				return physicsBody.angularVelocity;
			}
			return physicsBody.compositeParent.combinedBody.angularVelocity;
		}
		set
		{
			if (DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].IsComposite())
			{
				DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].compositeParent.combinedBody.angularVelocity = value;
				return;
			}
			DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].angularVelocity = value;
		}
	}

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x06000299 RID: 665 RVA: 0x0001E0F4 File Offset: 0x0001C2F4
	// (set) Token: 0x0600029A RID: 666 RVA: 0x0001E150 File Offset: 0x0001C350
	public Fix inverseMass
	{
		get
		{
			PhysicsBody physicsBody = DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)];
			if (!physicsBody.IsComposite())
			{
				return physicsBody.inverseMass;
			}
			return physicsBody.compositeParent.combinedBody.inverseMass;
		}
		set
		{
			if (DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].IsComposite())
			{
				DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].compositeParent.combinedBody.inverseMass = value;
				return;
			}
			DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].inverseMass = value;
		}
	}

	// Token: 0x1700003E RID: 62
	// (get) Token: 0x0600029B RID: 667 RVA: 0x0001E208 File Offset: 0x0001C408
	// (set) Token: 0x0600029C RID: 668 RVA: 0x0001E264 File Offset: 0x0001C464
	public Fix inverseMomentOfInertia
	{
		get
		{
			PhysicsBody physicsBody = DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)];
			if (!physicsBody.IsComposite())
			{
				return physicsBody.inverseMomentOfInertia;
			}
			return physicsBody.compositeParent.combinedBody.inverseMomentOfInertia;
		}
		set
		{
			if (DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].IsComposite())
			{
				DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].compositeParent.combinedBody.inverseMomentOfInertia = value;
				return;
			}
			DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].inverseMomentOfInertia = value;
		}
	}

	// Token: 0x1700003F RID: 63
	// (get) Token: 0x0600029D RID: 669 RVA: 0x0001E31C File Offset: 0x0001C51C
	// (set) Token: 0x0600029E RID: 670 RVA: 0x0001E36C File Offset: 0x0001C56C
	public Fix radius
	{
		get
		{
			if (!this.initHasBeenCalled)
			{
				return this.startRadius;
			}
			return DetPhysics.Get().circles.colliders[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].radius;
		}
		set
		{
			if (this.initHasBeenCalled)
			{
				DetPhysics.Get().circles.colliders[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].radius = value;
				return;
			}
			this.startRadius = value;
		}
	}

	// Token: 0x17000040 RID: 64
	// (get) Token: 0x0600029F RID: 671 RVA: 0x0001E3BD File Offset: 0x0001C5BD
	// (set) Token: 0x060002A0 RID: 672 RVA: 0x0001E3C8 File Offset: 0x0001C5C8
	public Fix Scale
	{
		get
		{
			return this.scale;
		}
		set
		{
			Fix x = Fix.One / this.scale;
			this.scale = Fix.Min(Fix.Max(value, this.MinScale), this.MaxScale);
			this.fixTrans.SetScale_DPhysicsOnly(this.scale);
			Fix y = x * this.scale;
			this.radius *= y;
			IPlatformAttachable component = this.fixTrans.GetComponent<IPlatformAttachable>();
			if (component == null)
			{
				return;
			}
			component.RepositionOnParent();
		}
	}

	// Token: 0x17000041 RID: 65
	// (get) Token: 0x060002A1 RID: 673 RVA: 0x0001E446 File Offset: 0x0001C646
	public Shape shape
	{
		get
		{
			return Shape.Circle;
		}
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x0001E449 File Offset: 0x0001C649
	public Fix GetStartRadius()
	{
		return this.startRadius;
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x0001E454 File Offset: 0x0001C654
	public void AddForceAtPosition(Vec2 f, Vec2 pos, ForceMode2D forceMode)
	{
		if (forceMode == ForceMode2D.Impulse)
		{
			f *= (Fix)60L;
		}
		Vec2 contactVector = Vec2.NormalizedSafe(pos - this.position);
		PhysicsBody physicsBody = DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)];
		if (physicsBody.IsComposite())
		{
			PhysTools.ApplyImpulseToBody(f, contactVector, ref physicsBody.compositeParent.combinedBody);
			return;
		}
		PhysTools.ApplyImpulseToBody(f, contactVector, ref DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)]);
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x0001E508 File Offset: 0x0001C708
	public PhysicsBody GetBody()
	{
		PhysicsBody physicsBody = DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)];
		if (!physicsBody.IsComposite())
		{
			return physicsBody;
		}
		return physicsBody.compositeParent.combinedBody;
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x0001E55C File Offset: 0x0001C75C
	public void AddForce(Vec2 force)
	{
		int num = DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId);
		PhysicsBodyList<Circle> circles = DetPhysics.Get().circles;
		if (circles.physicsBodies[num].IsComposite())
		{
			CompositeBody compositeParent = circles.physicsBodies[num].compositeParent;
			compositeParent.combinedBody.force = compositeParent.combinedBody.force + force;
			return;
		}
		PhysicsBody[] physicsBodies = circles.physicsBodies;
		int num2 = num;
		physicsBodies[num2].force = physicsBodies[num2].force + force;
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x0001E5F1 File Offset: 0x0001C7F1
	public void UpdateLayer()
	{
		DetPhysics.Get().circles.colliders[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].layer = base.gameObject.layer;
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x0001E634 File Offset: 0x0001C834
	public void SetRelativePositionOfChildBody(Vec2 relativePos, Vec2 relativeRightVector)
	{
		DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].relativePos = relativePos + Vec2.ComplexMul(relativeRightVector, this.fixTrans.offset);
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x0001E68B File Offset: 0x0001C88B
	public void SetRelativeOrientationOfChildBody(Fix rotation)
	{
		DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].relativeOrientation = rotation;
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x0001E6C1 File Offset: 0x0001C8C1
	public bool IsComposite()
	{
		return DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(this.pp.instanceId)].IsComposite();
	}

	// Token: 0x060002AB RID: 683 RVA: 0x0001E731 File Offset: 0x0001C931
	bool IPhysicsCollider.get_enabled()
	{
		return base.enabled;
	}

	// Token: 0x060002AC RID: 684 RVA: 0x0001E739 File Offset: 0x0001C939
	void IPhysicsCollider.set_enabled(bool value)
	{
		base.enabled = value;
	}

	// Token: 0x04000305 RID: 773
	private PhysicsParent pp_local;

	// Token: 0x04000306 RID: 774
	private BoplBody body;

	// Token: 0x04000307 RID: 775
	private FixTransform fixTrans;

	// Token: 0x04000308 RID: 776
	[SerializeField]
	private Fix startRadius;

	// Token: 0x04000309 RID: 777
	public bool manuallyCallInit;

	// Token: 0x0400030B RID: 779
	public List<ICollisionCallback> OnCollisionCallbackers = new List<ICollisionCallback>();

	// Token: 0x0400030C RID: 780
	private Fix scale = Fix.One;

	// Token: 0x0400030D RID: 781
	public Fix MaxScale = (Fix)5L;

	// Token: 0x0400030E RID: 782
	public Fix MinScale = (Fix)0.1f;
}
