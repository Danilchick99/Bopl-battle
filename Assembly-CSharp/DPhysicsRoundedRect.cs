using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200004E RID: 78
public class DPhysicsRoundedRect : MonoUpdatable, ICollisionCallback, IPhysicsCollider
{
	// Token: 0x17000042 RID: 66
	// (get) Token: 0x060002AD RID: 685 RVA: 0x0001E742 File Offset: 0x0001C942
	// (set) Token: 0x060002AE RID: 686 RVA: 0x0001E74A File Offset: 0x0001C94A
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

	// Token: 0x060002AF RID: 687 RVA: 0x0001E754 File Offset: 0x0001C954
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
		this.lethalTerrainLayer = LayerMask.NameToLayer("NonLethalTerrain");
		this.nonLethalTerrainLayer = LayerMask.NameToLayer("LethalTerrain");
		this.projectileLayer = LayerMask.NameToLayer("Projectile");
		this.stickyRR = base.GetComponent<StickyRoundedRectangle>();
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x0001E806 File Offset: 0x0001CA06
	public void ManualInit()
	{
		this.Initialize();
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x0001E80E File Offset: 0x0001CA0E
	public override void Init()
	{
		if (!this.manuallyCallInit)
		{
			this.Initialize();
		}
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x0001E820 File Offset: 0x0001CA20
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
		if (this.body == null)
		{
			DetPhysics.Get().roundedRects.AddBody(this.pp_local, this.RoundedRect(), new PhysicsBody
			{
				inverseMass = -Fix.One,
				orientation = this.fixTrans.rotation
			});
		}
		else
		{
			DetPhysics.Get().roundedRects.AddBody(this.pp_local, this.RoundedRect(), this.body.NewPhysicsBody(this.fixTrans.rotation));
		}
		this.initHasBeenCalled = true;
	}

	// Token: 0x17000043 RID: 67
	// (get) Token: 0x060002B3 RID: 691 RVA: 0x0001E907 File Offset: 0x0001CB07
	// (set) Token: 0x060002B4 RID: 692 RVA: 0x0001E90F File Offset: 0x0001CB0F
	public bool initHasBeenCalled { get; set; }

	// Token: 0x060002B5 RID: 693 RVA: 0x0001E918 File Offset: 0x0001CB18
	public Vec2 CalcExtents()
	{
		if (this.initHasBeenCalled)
		{
			Vec2 inverseExtents = DetPhysics.Get().roundedRects.colliders[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].box.inverseExtents;
			inverseExtents.x = Fix.One / inverseExtents.x;
			inverseExtents.y = Fix.One / inverseExtents.y;
			return inverseExtents;
		}
		return this.startExtents;
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x0001E99C File Offset: 0x0001CB9C
	public void SetExtents(Vec2 newExtents)
	{
		if (this.initHasBeenCalled)
		{
			DetPhysics.Get().roundedRects.colliders[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].box.UpdateExtents(newExtents);
			return;
		}
		this.startExtents = newExtents;
	}

	// Token: 0x17000044 RID: 68
	// (get) Token: 0x060002B7 RID: 695 RVA: 0x0001E9F4 File Offset: 0x0001CBF4
	// (set) Token: 0x060002B8 RID: 696 RVA: 0x0001EA44 File Offset: 0x0001CC44
	public Fix radius
	{
		get
		{
			if (!this.initHasBeenCalled)
			{
				return this.startRadius;
			}
			return DetPhysics.Get().roundedRects.colliders[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].radius;
		}
		set
		{
			if (this.initHasBeenCalled)
			{
				DetPhysics.Get().roundedRects.colliders[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].radius = value;
				return;
			}
			this.startRadius = value;
		}
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x0001EA98 File Offset: 0x0001CC98
	public void SetBounciness(Fix newBounciness)
	{
		if (this.initHasBeenCalled)
		{
			DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].bounciness = newBounciness;
			return;
		}
		this.body.bounciness = newBounciness;
	}

	// Token: 0x17000045 RID: 69
	// (get) Token: 0x060002BA RID: 698 RVA: 0x0001EAEE File Offset: 0x0001CCEE
	public Shape shape
	{
		get
		{
			return Shape.RoundedRect;
		}
	}

	// Token: 0x17000046 RID: 70
	// (get) Token: 0x060002BB RID: 699 RVA: 0x0001EAF1 File Offset: 0x0001CCF1
	// (set) Token: 0x060002BC RID: 700 RVA: 0x0001EAFC File Offset: 0x0001CCFC
	public Fix Scale
	{
		get
		{
			return this.scale;
		}
		set
		{
			if (this.stickyRR != null && this.scale > this.stickyRR.baseScaleForPlatform && this.scale < value)
			{
				this.timeSinceLastScaledUp = Fix.Zero;
			}
			Fix fix = Fix.One / this.scale;
			this.scale = Fix.Min(Fix.Max(value, this.MinScale), this.MaxScale);
			this.fixTrans.SetScale_DPhysicsOnly(this.scale);
			Fix fix2 = fix * this.scale;
			if (this.stickyRR != null)
			{
				int childCount = base.transform.childCount;
				float num = 1f / (float)fix2;
				(float)fix;
				(float)this.scale;
				for (int i = 0; i < childCount; i++)
				{
					Transform child = base.transform.GetChild(i);
					if (child.gameObject.layer == this.lethalTerrainLayer || child.gameObject.layer == this.nonLethalTerrainLayer || child.gameObject.layer == this.projectileLayer)
					{
						IPlatformAttachable component = child.GetComponent<IPlatformAttachable>();
						if (component != null)
						{
							float x = child.transform.localScale.x * num;
							float y = child.transform.localScale.y * num;
							child.transform.localScale = new Vector3(x, y, 1f);
							IPhysicsCollider component2 = child.GetComponent<IPhysicsCollider>();
							if (component2 != null)
							{
								component2.GetPhysicsParent().fixTrans.startScale *= num;
							}
							component.RepositionOnParent();
						}
					}
				}
			}
			this.radius *= fix2;
			if (this.initHasBeenCalled)
			{
				RoundedRect[] colliders = DetPhysics.Get().roundedRects.colliders;
				int num2 = DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId);
				colliders[num2].box.right = colliders[num2].box.right * fix2;
				RoundedRect[] colliders2 = DetPhysics.Get().roundedRects.colliders;
				int num3 = DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId);
				colliders2[num3].box.up = colliders2[num3].box.up * fix2;
				RoundedRect[] colliders3 = DetPhysics.Get().roundedRects.colliders;
				int num4 = DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId);
				colliders3[num4].box.inverseExtents = colliders3[num4].box.inverseExtents / fix2;
				return;
			}
			this.startExtents *= fix2;
		}
	}

	// Token: 0x060002BD RID: 701 RVA: 0x0001EDC4 File Offset: 0x0001CFC4
	public void UpdatePhysicsPositions()
	{
		if (!this.initHasBeenCalled)
		{
			return;
		}
		PhysicsBodyList<RoundedRect> roundedRects = DetPhysics.Get().roundedRects;
		if (this.IsComposite())
		{
			DetPhysics.Get().SynCompositeToFixTransAndRelativeValues(roundedRects.physicsBodies[roundedRects.ColliderIndex(this.pp.instanceId)].compositeParent);
			return;
		}
		int num = roundedRects.ColliderIndex(this.pp_local.instanceId);
		roundedRects.colliders[num].SetRotation(this.fixTrans.rotation);
		roundedRects.colliders[num].box.center = this.fixTrans.position + Vec2.ComplexMul(this.fixTrans.right, this.fixTrans.offset);
		roundedRects.physicsBodies[num].orientation = this.fixTrans.rotation;
	}

	// Token: 0x060002BE RID: 702 RVA: 0x0001EEA4 File Offset: 0x0001D0A4
	private RoundedRect RoundedRect()
	{
		Vec2 right = this.fixTrans.right * this.startExtents.x;
		Vec2 up = this.fixTrans.up * this.startExtents.y;
		Fix value = (this.startExtents.x == Fix.Zero) ? Fix.Zero : (Fix.One / this.startExtents.x);
		Fix value2 = (this.startExtents.y == Fix.Zero) ? Fix.Zero : (Fix.One / this.startExtents.y);
		Vec2 inverseExtents = new Vec2(Fix.Abs(value), Fix.Abs(value2));
		Box box = new Box
		{
			center = this.fixTrans.position + Vec2.ComplexMul(this.fixTrans.offset, this.fixTrans.right),
			right = right,
			up = up,
			inverseExtents = inverseExtents,
			layer = base.gameObject.layer
		};
		return new RoundedRect
		{
			box = box,
			radius = this.startRadius,
			layer = base.gameObject.layer
		};
	}

	// Token: 0x060002BF RID: 703 RVA: 0x0001F000 File Offset: 0x0001D200
	public RoundedRect AsRoundedRect()
	{
		Vec2 vec = this.CalcExtents();
		Vec2 right = this.fixTrans.right * vec.x;
		Vec2 up = this.fixTrans.up * vec.y;
		Fix value = (vec.x == Fix.Zero) ? Fix.Zero : (Fix.One / vec.x);
		Fix value2 = (vec.y == Fix.Zero) ? Fix.Zero : (Fix.One / vec.y);
		vec = new Vec2(Fix.Abs(value), Fix.Abs(value2));
		Box box = new Box
		{
			center = this.fixTrans.position + Vec2.ComplexMul(this.fixTrans.offset, this.fixTrans.right),
			right = right,
			up = up,
			inverseExtents = vec,
			layer = base.gameObject.layer
		};
		return new RoundedRect
		{
			box = box,
			radius = this.startRadius,
			layer = base.gameObject.layer
		};
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x0001F148 File Offset: 0x0001D348
	private void OnValidate()
	{
		if (this.startExtents.x < (Fix)0.01f)
		{
			this.startExtents.x = (Fix)0.01f;
		}
		if (this.startExtents.y < (Fix)0.01f)
		{
			this.startExtents.y = (Fix)0.01f;
		}
		if (this.startRadius < Fix.Zero)
		{
			this.startRadius = Fix.Zero;
		}
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x0001F1D4 File Offset: 0x0001D3D4
	public override bool IsEnabled()
	{
		return false;
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x0001F1D7 File Offset: 0x0001D3D7
	public override void UpdateSim(Fix deltaTime)
	{
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x0001F1D9 File Offset: 0x0001D3D9
	public PhysicsParent GetPhysicsParent()
	{
		return this.pp;
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x0001F1E4 File Offset: 0x0001D3E4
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

	// Token: 0x060002C5 RID: 709 RVA: 0x0001F274 File Offset: 0x0001D474
	public void UnRegisterCollisionCallback(ICollisionCallback callback)
	{
		this.OnCollisionCallbackers.Remove(callback);
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x0001F284 File Offset: 0x0001D484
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

	// Token: 0x060002C7 RID: 711 RVA: 0x0001F2C0 File Offset: 0x0001D4C0
	private void OnDrawGizmos()
	{
		Fix fix = Fix.One;
		if (!this.initHasBeenCalled)
		{
			GrowOnStart component = base.GetComponent<GrowOnStart>();
			if (component != null)
			{
				fix = component.scaleUp;
			}
		}
		Vec2 vec = this.CalcExtents() * fix;
		Vector3 b = base.transform.right * ((float)vec.x + (float)this.radius * (float)fix);
		Vector3 b2 = base.transform.up * ((float)vec.y + (float)this.radius * (float)fix);
		Vector3 b3 = base.transform.right * (float)vec.x;
		Vector3 b4 = base.transform.up * (float)vec.y;
		FixTransform component2 = base.GetComponent<FixTransform>();
		Vector3 a = (component2 == null) ? base.transform.position : (base.transform.position + base.transform.up * (float)component2.offset.y + base.transform.right * (float)component2.offset.x);
		Vector3 vector = a + b3 + b2;
		Vector3 vector2 = a - b3 + b2;
		Vector3 vector3 = a + b3 - b2;
		Vector3 vector4 = a - b3 - b2;
		Gizmos.DrawLine(vector, vector2);
		Gizmos.DrawLine(vector3, vector4);
		vector = a + b + b4;
		vector2 = a - b + b4;
		vector3 = a + b - b4;
		vector4 = a - b - b4;
		Gizmos.DrawLine(vector2, vector4);
		Gizmos.DrawLine(vector, vector3);
		vector = a + b3 + b4;
		vector2 = a - b3 + b4;
		vector3 = a + b3 - b4;
		vector4 = a - b3 - b4;
		Gizmos.DrawWireSphere(vector, (float)this.radius * (float)fix);
		Gizmos.DrawWireSphere(vector3, (float)this.radius * (float)fix);
		Gizmos.DrawWireSphere(vector2, (float)this.radius * (float)fix);
		Gizmos.DrawWireSphere(vector4, (float)this.radius * (float)fix);
	}

	// Token: 0x17000047 RID: 71
	// (get) Token: 0x060002C8 RID: 712 RVA: 0x0001F56D File Offset: 0x0001D76D
	// (set) Token: 0x060002C9 RID: 713 RVA: 0x0001F57A File Offset: 0x0001D77A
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

	// Token: 0x17000048 RID: 72
	// (get) Token: 0x060002CA RID: 714 RVA: 0x0001F588 File Offset: 0x0001D788
	// (set) Token: 0x060002CB RID: 715 RVA: 0x0001F595 File Offset: 0x0001D795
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

	// Token: 0x17000049 RID: 73
	// (get) Token: 0x060002CC RID: 716 RVA: 0x0001F5A3 File Offset: 0x0001D7A3
	// (set) Token: 0x060002CD RID: 717 RVA: 0x0001F5B0 File Offset: 0x0001D7B0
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

	// Token: 0x1700004A RID: 74
	// (get) Token: 0x060002CE RID: 718 RVA: 0x0001F5BE File Offset: 0x0001D7BE
	// (set) Token: 0x060002CF RID: 719 RVA: 0x0001F5CB File Offset: 0x0001D7CB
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

	// Token: 0x1700004B RID: 75
	// (get) Token: 0x060002D0 RID: 720 RVA: 0x0001F5DC File Offset: 0x0001D7DC
	// (set) Token: 0x060002D1 RID: 721 RVA: 0x0001F638 File Offset: 0x0001D838
	public Vec2 velocity
	{
		get
		{
			PhysicsBody physicsBody = DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)];
			if (!physicsBody.IsComposite())
			{
				return physicsBody.velocity;
			}
			return physicsBody.compositeParent.combinedBody.velocity;
		}
		set
		{
			if (DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].IsComposite())
			{
				DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].compositeParent.combinedBody.velocity = value;
				return;
			}
			DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].velocity = value;
		}
	}

	// Token: 0x1700004C RID: 76
	// (get) Token: 0x060002D2 RID: 722 RVA: 0x0001F6F0 File Offset: 0x0001D8F0
	// (set) Token: 0x060002D3 RID: 723 RVA: 0x0001F74C File Offset: 0x0001D94C
	public Fix angularVelocity
	{
		get
		{
			PhysicsBody physicsBody = DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)];
			if (!physicsBody.IsComposite())
			{
				return physicsBody.angularVelocity;
			}
			return physicsBody.compositeParent.combinedBody.angularVelocity;
		}
		set
		{
			if (DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].IsComposite())
			{
				DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].compositeParent.combinedBody.angularVelocity = value;
				return;
			}
			DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].angularVelocity = value;
		}
	}

	// Token: 0x1700004D RID: 77
	// (get) Token: 0x060002D4 RID: 724 RVA: 0x0001F804 File Offset: 0x0001DA04
	// (set) Token: 0x060002D5 RID: 725 RVA: 0x0001F860 File Offset: 0x0001DA60
	public Fix inverseMass
	{
		get
		{
			PhysicsBody physicsBody = DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)];
			if (!physicsBody.IsComposite())
			{
				return physicsBody.inverseMass;
			}
			return physicsBody.compositeParent.combinedBody.inverseMass;
		}
		set
		{
			if (DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].IsComposite())
			{
				DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].compositeParent.combinedBody.inverseMass = value;
				return;
			}
			DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].inverseMass = value;
		}
	}

	// Token: 0x1700004E RID: 78
	// (get) Token: 0x060002D6 RID: 726 RVA: 0x0001F918 File Offset: 0x0001DB18
	// (set) Token: 0x060002D7 RID: 727 RVA: 0x0001F974 File Offset: 0x0001DB74
	public Fix inverseMomentOfInertia
	{
		get
		{
			PhysicsBody physicsBody = DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)];
			if (!physicsBody.IsComposite())
			{
				return physicsBody.inverseMomentOfInertia;
			}
			return physicsBody.compositeParent.combinedBody.inverseMomentOfInertia;
		}
		set
		{
			if (DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].IsComposite())
			{
				DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].compositeParent.combinedBody.inverseMomentOfInertia = value;
				return;
			}
			DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].inverseMomentOfInertia = value;
		}
	}

	// Token: 0x060002D8 RID: 728 RVA: 0x0001FA29 File Offset: 0x0001DC29
	public RoundedRect GetRoundedRect()
	{
		return DetPhysics.Get().roundedRects.colliders[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)];
	}

	// Token: 0x060002D9 RID: 729 RVA: 0x0001FA5C File Offset: 0x0001DC5C
	public void AddForceAtPosition(Vec2 f, Vec2 pos, ForceMode2D forceMode)
	{
		if (forceMode == ForceMode2D.Impulse)
		{
			f *= (Fix)60L;
		}
		Vec2 contactVector = Vec2.NormalizedSafe(pos - this.position);
		PhysicsBody physicsBody = DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)];
		if (physicsBody.IsComposite())
		{
			PhysTools.ApplyImpulseToBody(f, contactVector, ref physicsBody.compositeParent.combinedBody);
			return;
		}
		PhysTools.ApplyImpulseToBody(f, contactVector, ref DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)]);
	}

	// Token: 0x060002DA RID: 730 RVA: 0x0001FB10 File Offset: 0x0001DD10
	public PhysicsBody GetBody()
	{
		PhysicsBody physicsBody = DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)];
		if (!physicsBody.IsComposite())
		{
			return physicsBody;
		}
		return physicsBody.compositeParent.combinedBody;
	}

	// Token: 0x060002DB RID: 731 RVA: 0x0001FB64 File Offset: 0x0001DD64
	public void SetGravityScale(Fix newGravityScale)
	{
		int num = DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId);
		PhysicsBodyList<RoundedRect> roundedRects = DetPhysics.Get().roundedRects;
		roundedRects.physicsBodies[num].gravityScale = newGravityScale;
		if (roundedRects.physicsBodies[num].IsComposite())
		{
			roundedRects.physicsBodies[num].compositeParent.combinedBody.gravityScale = newGravityScale;
		}
	}

	// Token: 0x060002DC RID: 732 RVA: 0x0001FBD8 File Offset: 0x0001DDD8
	public void AddForce(Vec2 force)
	{
		int num = DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId);
		PhysicsBodyList<RoundedRect> roundedRects = DetPhysics.Get().roundedRects;
		if (roundedRects.physicsBodies[num].IsComposite())
		{
			CompositeBody compositeParent = roundedRects.physicsBodies[num].compositeParent;
			compositeParent.combinedBody.force = compositeParent.combinedBody.force + force;
			return;
		}
		PhysicsBody[] physicsBodies = roundedRects.physicsBodies;
		int num2 = num;
		physicsBodies[num2].force = physicsBodies[num2].force + force;
	}

	// Token: 0x060002DD RID: 733 RVA: 0x0001FC70 File Offset: 0x0001DE70
	public Fix PlatformArea()
	{
		RoundedRect roundedRect = this.GetRoundedRect();
		Fix rHeight = Fix.One / roundedRect.box.inverseExtents.y;
		Fix rWidth = Fix.One / roundedRect.box.inverseExtents.x;
		return this.PlatformArea(rWidth, rHeight, roundedRect.radius);
	}

	// Token: 0x060002DE RID: 734 RVA: 0x0001FCC8 File Offset: 0x0001DEC8
	public Fix PlatformArea(Fix rWidth, Fix rHeight, Fix radius)
	{
		Fix x = (Fix)2L * rHeight * radius;
		Fix y = ((Fix)2L * rHeight + (Fix)2L * radius) * (Fix)2L * rWidth;
		Fix y2 = Fix.Pi * radius * radius;
		return x * (Fix)2L + y + y2;
	}

	// Token: 0x060002DF RID: 735 RVA: 0x0001FD44 File Offset: 0x0001DF44
	public void SetRelativePositionOfChildBody(Vec2 relativePos, Vec2 relativeRightVector)
	{
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x0001FD46 File Offset: 0x0001DF46
	public void SetRelativeOrientationOfChildBody(Fix rotation)
	{
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x0001FD48 File Offset: 0x0001DF48
	public Fix ApproximateMOI(Fix w, Fix h, Fix r)
	{
		w += r;
		h += r;
		Fix y = Fix.Max(w, h);
		return Fix.Min(w, h) * y * y * (Fix)0.2f + (Fix)40L;
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x0001FD9E File Offset: 0x0001DF9E
	public bool IsComposite()
	{
		return DetPhysics.Get().roundedRects.physicsBodies[DetPhysics.Get().roundedRects.ColliderIndex(this.pp.instanceId)].IsComposite();
	}

	// Token: 0x060002E4 RID: 740 RVA: 0x0001FE2A File Offset: 0x0001E02A
	bool IPhysicsCollider.get_enabled()
	{
		return base.enabled;
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x0001FE32 File Offset: 0x0001E032
	void IPhysicsCollider.set_enabled(bool value)
	{
		base.enabled = value;
	}

	// Token: 0x0400030F RID: 783
	[SerializeField]
	private Vec2 startExtents;

	// Token: 0x04000310 RID: 784
	[SerializeField]
	private Fix startRadius = (Fix)0.3f;

	// Token: 0x04000311 RID: 785
	private PhysicsParent pp_local;

	// Token: 0x04000312 RID: 786
	private BoplBody body;

	// Token: 0x04000313 RID: 787
	private FixTransform fixTrans;

	// Token: 0x04000314 RID: 788
	private StickyRoundedRectangle stickyRR;

	// Token: 0x04000315 RID: 789
	private int lethalTerrainLayer;

	// Token: 0x04000316 RID: 790
	private int nonLethalTerrainLayer;

	// Token: 0x04000317 RID: 791
	private int projectileLayer;

	// Token: 0x04000318 RID: 792
	public bool manuallyCallInit;

	// Token: 0x0400031A RID: 794
	private Fix scale = Fix.One;

	// Token: 0x0400031B RID: 795
	public Fix MaxScale = (Fix)5L;

	// Token: 0x0400031C RID: 796
	public Fix MinScale = (Fix)0.1f;

	// Token: 0x0400031D RID: 797
	[NonSerialized]
	public Fix timeSinceLastScaledUp;

	// Token: 0x0400031E RID: 798
	public List<ICollisionCallback> OnCollisionCallbackers = new List<ICollisionCallback>();
}
