using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200004B RID: 75
public class DPhysicsBox : MonoUpdatable, ICollisionCallback, IPhysicsCollider
{
	// Token: 0x06000227 RID: 551 RVA: 0x0001C9AD File Offset: 0x0001ABAD
	public Vec2 GetStartExtents()
	{
		return this.startExtents;
	}

	// Token: 0x1700001B RID: 27
	// (get) Token: 0x06000228 RID: 552 RVA: 0x0001C9B5 File Offset: 0x0001ABB5
	// (set) Token: 0x06000229 RID: 553 RVA: 0x0001C9BD File Offset: 0x0001ABBD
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

	// Token: 0x1700001C RID: 28
	// (get) Token: 0x0600022A RID: 554 RVA: 0x0001C9C6 File Offset: 0x0001ABC6
	// (set) Token: 0x0600022B RID: 555 RVA: 0x0001C9F6 File Offset: 0x0001ABF6
	public Box physicsBox
	{
		get
		{
			return DetPhysics.Get().boxes.colliders[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)];
		}
		set
		{
			DetPhysics.Get().boxes.colliders[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)] = value;
		}
	}

	// Token: 0x0600022C RID: 556 RVA: 0x0001CA28 File Offset: 0x0001AC28
	public Vec2 CalcExtents()
	{
		if (this.initHasBeenCalled)
		{
			Vec2 inverseExtents = DetPhysics.Get().boxes.colliders[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].inverseExtents;
			inverseExtents.x = Fix.One / inverseExtents.x;
			inverseExtents.y = Fix.One / inverseExtents.y;
			return inverseExtents;
		}
		return this.startExtents;
	}

	// Token: 0x0600022D RID: 557 RVA: 0x0001CAA8 File Offset: 0x0001ACA8
	public void SetExtents(Vec2 newExtents)
	{
		if (newExtents.x == 0L)
		{
			newExtents.x = this.minimumExtents;
		}
		if (newExtents.y == 0L)
		{
			newExtents.y = this.minimumExtents;
		}
		if (this.initHasBeenCalled)
		{
			DetPhysics.Get().boxes.colliders[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].UpdateExtents(newExtents);
			return;
		}
		this.startExtents = newExtents;
	}

	// Token: 0x0600022E RID: 558 RVA: 0x0001CB34 File Offset: 0x0001AD34
	public void UpdatePhysicsPositions()
	{
		if (!this.initHasBeenCalled)
		{
			return;
		}
		PhysicsBodyList<Box> boxes = DetPhysics.Get().boxes;
		if (this.IsComposite())
		{
			DetPhysics.Get().SynCompositeToFixTransAndRelativeValues(boxes.physicsBodies[boxes.ColliderIndex(this.pp.instanceId)].compositeParent);
			return;
		}
		int num = boxes.ColliderIndex(this.pp_local.instanceId);
		boxes.colliders[num].SetRotation(this.fixTrans.rotation);
		boxes.colliders[num].center = this.fixTrans.position + Vec2.ComplexMul(this.fixTrans.right, this.fixTrans.offset);
		boxes.physicsBodies[num].orientation = this.fixTrans.rotation;
	}

	// Token: 0x0600022F RID: 559 RVA: 0x0001CC10 File Offset: 0x0001AE10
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

	// Token: 0x06000230 RID: 560 RVA: 0x0001CC86 File Offset: 0x0001AE86
	public void ManualInit()
	{
		this.Initialize();
	}

	// Token: 0x06000231 RID: 561 RVA: 0x0001CC8E File Offset: 0x0001AE8E
	public override void Init()
	{
		if (!this.manuallyCallInit)
		{
			this.Initialize();
		}
	}

	// Token: 0x06000232 RID: 562 RVA: 0x0001CCA0 File Offset: 0x0001AEA0
	public void Initialize()
	{
		this.pp_local = new PhysicsParent
		{
			fixTrans = this.fixTrans,
			monobehaviourCollider = this,
			instanceId = base.gameObject.GetInstanceID(),
			collisionCallback = this,
			hierarchyNumber = base.HierarchyNumber
		};
		if (this.startExtents.x == 0L)
		{
			this.startExtents.x = this.minimumExtents;
		}
		if (this.startExtents.y == 0L)
		{
			this.startExtents.y = this.minimumExtents;
		}
		if (this.body == null)
		{
			DetPhysics.Get().boxes.AddBody(this.pp_local, this.Box(), new PhysicsBody
			{
				inverseMass = -Fix.One,
				orientation = this.fixTrans.rotation
			});
		}
		else
		{
			DetPhysics.Get().boxes.AddBody(this.pp_local, this.Box(), this.body.NewPhysicsBody(this.fixTrans.rotation));
		}
		this.initHasBeenCalled = true;
	}

	// Token: 0x06000233 RID: 563 RVA: 0x0001CDD4 File Offset: 0x0001AFD4
	private Box Box()
	{
		Vec2 right = this.fixTrans.right * this.startExtents.x;
		Vec2 up = this.fixTrans.up * this.startExtents.y;
		Vec2 inverseExtents = new Vec2(Fix.Abs(Fix.One / this.startExtents.x), Fix.Abs(Fix.One / this.startExtents.y));
		return new Box
		{
			center = this.fixTrans.position + Vec2.ComplexMul(this.fixTrans.offset, this.fixTrans.right),
			right = right,
			up = up,
			inverseExtents = inverseExtents,
			layer = base.gameObject.layer
		};
	}

	// Token: 0x06000234 RID: 564 RVA: 0x0001CEB9 File Offset: 0x0001B0B9
	public override bool IsEnabled()
	{
		return false;
	}

	// Token: 0x06000235 RID: 565 RVA: 0x0001CEBC File Offset: 0x0001B0BC
	public override void UpdateSim(Fix deltaTime)
	{
	}

	// Token: 0x06000236 RID: 566 RVA: 0x0001CEBE File Offset: 0x0001B0BE
	public PhysicsParent GetPhysicsParent()
	{
		return this.pp;
	}

	// Token: 0x06000237 RID: 567 RVA: 0x0001CEC8 File Offset: 0x0001B0C8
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

	// Token: 0x06000238 RID: 568 RVA: 0x0001CF58 File Offset: 0x0001B158
	public void UnRegisterCollisionCallback(ICollisionCallback callback)
	{
		this.OnCollisionCallbackers.Remove(callback);
	}

	// Token: 0x06000239 RID: 569 RVA: 0x0001CF68 File Offset: 0x0001B168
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

	// Token: 0x0600023A RID: 570 RVA: 0x0001CFA4 File Offset: 0x0001B1A4
	private void OnDrawGizmos()
	{
		FixTransform component = base.GetComponent<FixTransform>();
		Vector2 vector = (Vector2)this.CalcExtents();
		Vector3 b = base.transform.right * vector.x;
		Vector3 b2 = base.transform.up * vector.y;
		Vector3 a = (component == null) ? base.transform.position : (base.transform.position + base.transform.up * (float)component.offset.y + base.transform.right * (float)component.offset.x);
		Vector3 vector2 = a + b + b2;
		Vector3 vector3 = a + b - b2;
		Vector3 vector4 = a - b + b2;
		Vector3 vector5 = a - b - b2;
		Gizmos.color = Color.green;
		Gizmos.DrawLine(vector2, vector3);
		Gizmos.DrawLine(vector3, vector5);
		Gizmos.DrawLine(vector5, vector4);
		Gizmos.DrawLine(vector4, vector2);
	}

	// Token: 0x1700001D RID: 29
	// (get) Token: 0x0600023B RID: 571 RVA: 0x0001D0CA File Offset: 0x0001B2CA
	// (set) Token: 0x0600023C RID: 572 RVA: 0x0001D0D7 File Offset: 0x0001B2D7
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

	// Token: 0x1700001E RID: 30
	// (get) Token: 0x0600023D RID: 573 RVA: 0x0001D0E5 File Offset: 0x0001B2E5
	// (set) Token: 0x0600023E RID: 574 RVA: 0x0001D0F2 File Offset: 0x0001B2F2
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

	// Token: 0x1700001F RID: 31
	// (get) Token: 0x0600023F RID: 575 RVA: 0x0001D100 File Offset: 0x0001B300
	// (set) Token: 0x06000240 RID: 576 RVA: 0x0001D10D File Offset: 0x0001B30D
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

	// Token: 0x17000020 RID: 32
	// (get) Token: 0x06000241 RID: 577 RVA: 0x0001D11B File Offset: 0x0001B31B
	// (set) Token: 0x06000242 RID: 578 RVA: 0x0001D128 File Offset: 0x0001B328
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

	// Token: 0x17000021 RID: 33
	// (get) Token: 0x06000243 RID: 579 RVA: 0x0001D138 File Offset: 0x0001B338
	// (set) Token: 0x06000244 RID: 580 RVA: 0x0001D194 File Offset: 0x0001B394
	public Vec2 velocity
	{
		get
		{
			PhysicsBody physicsBody = DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)];
			if (!physicsBody.IsComposite())
			{
				return physicsBody.velocity;
			}
			return physicsBody.compositeParent.combinedBody.velocity;
		}
		set
		{
			if (DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].IsComposite())
			{
				DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].compositeParent.combinedBody.velocity = value;
				return;
			}
			DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].velocity = value;
		}
	}

	// Token: 0x17000022 RID: 34
	// (get) Token: 0x06000245 RID: 581 RVA: 0x0001D24C File Offset: 0x0001B44C
	// (set) Token: 0x06000246 RID: 582 RVA: 0x0001D2A8 File Offset: 0x0001B4A8
	public Fix angularVelocity
	{
		get
		{
			PhysicsBody physicsBody = DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)];
			if (!physicsBody.IsComposite())
			{
				return physicsBody.angularVelocity;
			}
			return physicsBody.compositeParent.combinedBody.angularVelocity;
		}
		set
		{
			if (DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].IsComposite())
			{
				DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].compositeParent.combinedBody.angularVelocity = value;
				return;
			}
			DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].angularVelocity = value;
		}
	}

	// Token: 0x17000023 RID: 35
	// (get) Token: 0x06000247 RID: 583 RVA: 0x0001D360 File Offset: 0x0001B560
	// (set) Token: 0x06000248 RID: 584 RVA: 0x0001D3BC File Offset: 0x0001B5BC
	public Fix inverseMass
	{
		get
		{
			PhysicsBody physicsBody = DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)];
			if (!physicsBody.IsComposite())
			{
				return physicsBody.inverseMass;
			}
			return physicsBody.compositeParent.combinedBody.inverseMass;
		}
		set
		{
			if (DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].IsComposite())
			{
				DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].compositeParent.combinedBody.inverseMass = value;
				return;
			}
			DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].inverseMass = value;
		}
	}

	// Token: 0x17000024 RID: 36
	// (get) Token: 0x06000249 RID: 585 RVA: 0x0001D474 File Offset: 0x0001B674
	// (set) Token: 0x0600024A RID: 586 RVA: 0x0001D4D0 File Offset: 0x0001B6D0
	public Fix inverseMomentOfInertia
	{
		get
		{
			PhysicsBody physicsBody = DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)];
			if (!physicsBody.IsComposite())
			{
				return physicsBody.inverseMomentOfInertia;
			}
			return physicsBody.compositeParent.combinedBody.inverseMomentOfInertia;
		}
		set
		{
			if (DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].IsComposite())
			{
				DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].compositeParent.combinedBody.inverseMomentOfInertia = value;
				return;
			}
			DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].inverseMomentOfInertia = value;
		}
	}

	// Token: 0x17000025 RID: 37
	// (get) Token: 0x0600024B RID: 587 RVA: 0x0001D585 File Offset: 0x0001B785
	// (set) Token: 0x0600024C RID: 588 RVA: 0x0001D590 File Offset: 0x0001B790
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
			IPlatformAttachable component = this.fixTrans.GetComponent<IPlatformAttachable>();
			if (component != null)
			{
				component.RepositionOnParent();
			}
			Fix s = x * this.scale;
			if (this.initHasBeenCalled)
			{
				Box[] colliders = DetPhysics.Get().boxes.colliders;
				int num = DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId);
				colliders[num].right = colliders[num].right * s;
				Box[] colliders2 = DetPhysics.Get().boxes.colliders;
				int num2 = DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId);
				colliders2[num2].up = colliders2[num2].up * s;
				Box[] colliders3 = DetPhysics.Get().boxes.colliders;
				int num3 = DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId);
				colliders3[num3].inverseExtents = colliders3[num3].inverseExtents / s;
				return;
			}
			this.startExtents *= s;
		}
	}

	// Token: 0x17000026 RID: 38
	// (get) Token: 0x0600024D RID: 589 RVA: 0x0001D6E7 File Offset: 0x0001B8E7
	public Shape shape
	{
		get
		{
			return Shape.Box;
		}
	}

	// Token: 0x17000027 RID: 39
	// (get) Token: 0x0600024E RID: 590 RVA: 0x0001D6EA File Offset: 0x0001B8EA
	// (set) Token: 0x0600024F RID: 591 RVA: 0x0001D6F2 File Offset: 0x0001B8F2
	public bool initHasBeenCalled { get; set; }

	// Token: 0x06000250 RID: 592 RVA: 0x0001D6FC File Offset: 0x0001B8FC
	public void AddForceAtPosition(Vec2 f, Vec2 pos, ForceMode2D forceMode)
	{
		if (forceMode == ForceMode2D.Impulse)
		{
			f *= (Fix)60L;
		}
		Vec2 contactVector = Vec2.NormalizedSafe(pos - this.position);
		PhysicsBody physicsBody = DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)];
		if (physicsBody.IsComposite())
		{
			PhysTools.ApplyImpulseToBody(f, contactVector, ref physicsBody.compositeParent.combinedBody);
			return;
		}
		PhysTools.ApplyImpulseToBody(f, contactVector, ref DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)]);
	}

	// Token: 0x06000251 RID: 593 RVA: 0x0001D7B0 File Offset: 0x0001B9B0
	public void SetRelativePositionOfChildBody(Vec2 relativePos, Vec2 relativeRightVector)
	{
		DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].relativePos = relativePos + Vec2.ComplexMul(relativeRightVector, this.fixTrans.offset);
	}

	// Token: 0x06000252 RID: 594 RVA: 0x0001D807 File Offset: 0x0001BA07
	public void SetRelativeOrientationOfChildBody(Fix rotation)
	{
		DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].relativeOrientation = rotation;
	}

	// Token: 0x06000253 RID: 595 RVA: 0x0001D840 File Offset: 0x0001BA40
	public PhysicsBody GetBody()
	{
		PhysicsBody physicsBody = DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)];
		if (!physicsBody.IsComposite())
		{
			return physicsBody;
		}
		return physicsBody.compositeParent.combinedBody;
	}

	// Token: 0x06000254 RID: 596 RVA: 0x0001D894 File Offset: 0x0001BA94
	public void AddForce(Vec2 force)
	{
		int num = DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId);
		PhysicsBodyList<Box> boxes = DetPhysics.Get().boxes;
		if (boxes.physicsBodies[num].IsComposite())
		{
			CompositeBody compositeParent = boxes.physicsBodies[num].compositeParent;
			compositeParent.combinedBody.force = compositeParent.combinedBody.force + force;
			return;
		}
		PhysicsBody[] physicsBodies = boxes.physicsBodies;
		int num2 = num;
		physicsBodies[num2].force = physicsBodies[num2].force + force;
	}

	// Token: 0x06000255 RID: 597 RVA: 0x0001D92C File Offset: 0x0001BB2C
	public int Cast(ref PhysicsParent[] hitObjects, LayerMask mask)
	{
		int num = DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId);
		return DetPhysics.Get().CollideBox(DetPhysics.Get().boxes.colliders[num], ref hitObjects, mask);
	}

	// Token: 0x06000256 RID: 598 RVA: 0x0001D975 File Offset: 0x0001BB75
	public bool IsComposite()
	{
		return DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(this.pp.instanceId)].IsComposite();
	}

	// Token: 0x06000258 RID: 600 RVA: 0x0001DA02 File Offset: 0x0001BC02
	bool IPhysicsCollider.get_enabled()
	{
		return base.enabled;
	}

	// Token: 0x06000259 RID: 601 RVA: 0x0001DA0A File Offset: 0x0001BC0A
	void IPhysicsCollider.set_enabled(bool value)
	{
		base.enabled = value;
	}

	// Token: 0x040002FA RID: 762
	[SerializeField]
	private Vec2 startExtents;

	// Token: 0x040002FB RID: 763
	private PhysicsParent pp_local;

	// Token: 0x040002FC RID: 764
	private BoplBody body;

	// Token: 0x040002FD RID: 765
	private FixTransform fixTrans;

	// Token: 0x040002FE RID: 766
	public bool manuallyCallInit;

	// Token: 0x040002FF RID: 767
	[HideInInspector]
	public Fix minimumExtents = (Fix)0.001f;

	// Token: 0x04000300 RID: 768
	public List<ICollisionCallback> OnCollisionCallbackers = new List<ICollisionCallback>();

	// Token: 0x04000301 RID: 769
	private Fix scale = Fix.One;

	// Token: 0x04000302 RID: 770
	public Fix MaxScale = (Fix)5L;

	// Token: 0x04000303 RID: 771
	public Fix MinScale = (Fix)0.1f;
}
