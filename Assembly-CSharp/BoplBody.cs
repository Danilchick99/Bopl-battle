using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000039 RID: 57
[RequireComponent(typeof(IPhysicsCollider), typeof(FixTransform))]
public class BoplBody : MonoUpdatable
{
	// Token: 0x0600018B RID: 395 RVA: 0x00010394 File Offset: 0x0000E594
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.physicsCollider = base.GetComponent<IPhysicsCollider>();
		this.fixTrans = base.GetComponent<FixTransform>();
		if (this.ForceArrowPrefab != null)
		{
			this.forceArrow = UnityEngine.Object.Instantiate<ForceArrow>(this.ForceArrowPrefab, base.transform.position, Quaternion.identity, base.transform);
		}
		else
		{
			this.forceArrow = base.GetComponentInChildren<ForceArrow>();
		}
		this.isResizable = base.gameObject.CompareTag("ResizablePlatform");
	}

	// Token: 0x0600018C RID: 396 RVA: 0x00010418 File Offset: 0x0000E618
	public PhysicsBody NewPhysicsBody(Fix orientation)
	{
		return new PhysicsBody
		{
			inverseMass = ((this.mass == Fix.Zero) ? Fix.Zero : (Fix.One / this.mass)),
			inverseMomentOfInertia = ((this.momentOfInertia == Fix.Zero) ? Fix.Zero : (Fix.One / this.momentOfInertia)),
			velocity = this.StartVelocity,
			bounciness = this.bounciness,
			staticFriction = this.friction,
			dynamicFriction = this.dynamicFriction,
			orientation = orientation,
			airDrag = this.airFriction01,
			rotationalDrag = this.rotationalDrag01,
			gravityScale = this.gravityScale,
			angularVelocity = this.StartAngularVelocity
		};
	}

	// Token: 0x1700000F RID: 15
	// (get) Token: 0x0600018D RID: 397 RVA: 0x000104FE File Offset: 0x0000E6FE
	// (set) Token: 0x0600018E RID: 398 RVA: 0x0001050B File Offset: 0x0000E70B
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

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x0600018F RID: 399 RVA: 0x00010519 File Offset: 0x0000E719
	// (set) Token: 0x06000190 RID: 400 RVA: 0x00010526 File Offset: 0x0000E726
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

	// Token: 0x17000011 RID: 17
	// (get) Token: 0x06000191 RID: 401 RVA: 0x00010534 File Offset: 0x0000E734
	// (set) Token: 0x06000192 RID: 402 RVA: 0x00010541 File Offset: 0x0000E741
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

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x06000193 RID: 403 RVA: 0x0001054F File Offset: 0x0000E74F
	// (set) Token: 0x06000194 RID: 404 RVA: 0x0001055C File Offset: 0x0000E75C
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

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x06000195 RID: 405 RVA: 0x0001056A File Offset: 0x0000E76A
	// (set) Token: 0x06000196 RID: 406 RVA: 0x00010577 File Offset: 0x0000E777
	public Fix Scale
	{
		get
		{
			return this.physicsCollider.Scale;
		}
		set
		{
			this.physicsCollider.Scale = value;
		}
	}

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x06000197 RID: 407 RVA: 0x00010585 File Offset: 0x0000E785
	public bool HasBeenInitialized
	{
		get
		{
			return this.physicsCollider.initHasBeenCalled;
		}
	}

	// Token: 0x06000198 RID: 408 RVA: 0x00010592 File Offset: 0x0000E792
	public FixTransform GetFixTransform()
	{
		return this.fixTrans;
	}

	// Token: 0x17000015 RID: 21
	// (get) Token: 0x06000199 RID: 409 RVA: 0x0001059A File Offset: 0x0000E79A
	// (set) Token: 0x0600019A RID: 410 RVA: 0x000105C5 File Offset: 0x0000E7C5
	public Fix InverseMass
	{
		get
		{
			if (this.physicsCollider.initHasBeenCalled)
			{
				return this.physicsCollider.inverseMass;
			}
			return Fix.One / this.mass;
		}
		set
		{
			if (this.physicsCollider.initHasBeenCalled)
			{
				this.physicsCollider.inverseMass = value;
				return;
			}
			this.mass = Fix.One / value;
		}
	}

	// Token: 0x17000016 RID: 22
	// (get) Token: 0x0600019B RID: 411 RVA: 0x000105F2 File Offset: 0x0000E7F2
	public Fix StartingMass
	{
		get
		{
			return this.mass;
		}
	}

	// Token: 0x17000017 RID: 23
	// (get) Token: 0x0600019C RID: 412 RVA: 0x000105FA File Offset: 0x0000E7FA
	// (set) Token: 0x0600019D RID: 413 RVA: 0x00010625 File Offset: 0x0000E825
	public Fix InverseMomentOfInertia
	{
		get
		{
			if (this.physicsCollider.initHasBeenCalled)
			{
				return this.physicsCollider.inverseMomentOfInertia;
			}
			return Fix.One / this.momentOfInertia;
		}
		set
		{
			if (this.physicsCollider.initHasBeenCalled)
			{
				this.physicsCollider.inverseMomentOfInertia = value;
				return;
			}
			this.momentOfInertia = Fix.One / value;
		}
	}

	// Token: 0x17000018 RID: 24
	// (get) Token: 0x0600019E RID: 414 RVA: 0x00010652 File Offset: 0x0000E852
	// (set) Token: 0x0600019F RID: 415 RVA: 0x0001065F File Offset: 0x0000E85F
	public Vec2 velocity
	{
		get
		{
			return this.physicsCollider.velocity;
		}
		set
		{
			if (this.physicsCollider.initHasBeenCalled)
			{
				this.physicsCollider.velocity = value;
				return;
			}
			this.StartVelocity = value;
		}
	}

	// Token: 0x17000019 RID: 25
	// (get) Token: 0x060001A0 RID: 416 RVA: 0x00010682 File Offset: 0x0000E882
	// (set) Token: 0x060001A1 RID: 417 RVA: 0x0001068F File Offset: 0x0000E88F
	public Fix angularVelocity
	{
		get
		{
			return this.physicsCollider.angularVelocity;
		}
		set
		{
			if (this.physicsCollider.initHasBeenCalled)
			{
				this.physicsCollider.angularVelocity = value;
				return;
			}
			this.StartAngularVelocity = value;
		}
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x000106B2 File Offset: 0x0000E8B2
	public void AddForce(Vec2 f, ForceMode2D forceMode = ForceMode2D.Force)
	{
		if (forceMode == ForceMode2D.Impulse)
		{
			f *= (Fix)60L;
		}
		this.physicsCollider.AddForce(f);
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x000106D4 File Offset: 0x0000E8D4
	public void AddForceAtPosition(Vec2 f, Vec2 pos, ForceMode2D forceMode = ForceMode2D.Force)
	{
		this.physicsCollider.AddForceAtPosition(f, pos, forceMode);
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x000106E4 File Offset: 0x0000E8E4
	public PhysicsBody PhysicsBody()
	{
		return this.physicsCollider.GetBody();
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x000106F4 File Offset: 0x0000E8F4
	private void Update()
	{
		if (this.forceArrow == null)
		{
			return;
		}
		if (GameTime.IsTimeStopped())
		{
			this.forceArrow.gameObject.SetActive(true);
		}
		if (this.forceArrow.gameObject.activeSelf)
		{
			if (GameTime.IsTimeStopped() && this.physicsCollider.initHasBeenCalled && !GameSessionHandler.GameIsPaused)
			{
				PhysicsBody body = this.physicsCollider.GetBody();
				this.forceArrow.SetForce((Vector2)body.velocity);
				return;
			}
			this.forceArrow.gameObject.SetActive(false);
		}
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x00010789 File Offset: 0x0000E989
	public override void Init()
	{
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x0001078C File Offset: 0x0000E98C
	public void Drop()
	{
		if (this.framesUntilDrop >= 0L)
		{
			this.magnetGunHolder = null;
			SpriteRenderer component = base.GetComponent<SpriteRenderer>();
			if (component != null)
			{
				component.sortingLayerName = this.originalSortingLayerName;
				component.sortingOrder = this.originalSortingOrder;
			}
		}
		this.framesUntilDrop = -1L;
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x000107DC File Offset: 0x0000E9DC
	public void Hold(long framesToHoldFor, MagnetGun magnetHolder, bool changeSortingLayer = true)
	{
		if (this.framesUntilDrop <= 0L)
		{
			SpriteRenderer component = base.GetComponent<SpriteRenderer>();
			if (component != null)
			{
				this.originalSortingOrder = component.sortingOrder;
				this.originalSortingLayerName = component.sortingLayerName;
				if (changeSortingLayer)
				{
					component.sortingLayerName = "Player";
					component.sortingOrder = 0;
				}
			}
		}
		this.magnetGunHolder = magnetHolder;
		this.framesUntilDrop = framesToHoldFor;
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x0001083E File Offset: 0x0000EA3E
	public bool IsBeingHeld()
	{
		return this.framesUntilDrop >= 0L;
	}

	// Token: 0x060001AA RID: 426 RVA: 0x00010850 File Offset: 0x0000EA50
	public override void UpdateSim(Fix SimDeltaTime)
	{
		this.framesUntilDrop -= 1L;
		if (this.framesUntilDrop == 0L)
		{
			this.Drop();
		}
		if (this.isResizable)
		{
			return;
		}
		if (this.physicsCollider.initHasBeenCalled && this.mass != Fix.Zero && this.momentOfInertia != Fix.Zero && this.prevScale != this.fixTrans.Scale)
		{
			if (this.physicsCollider.IsComposite() && this.physicsCollider.shape != Shape.RoundedRect)
			{
				this.prevScale = this.fixTrans.Scale;
				return;
			}
			Fix scale = this.fixTrans.Scale;
			Fix y = this.prevScale / scale;
			this.physicsCollider.inverseMass *= y;
			this.physicsCollider.inverseMomentOfInertia *= y;
			this.prevScale = this.fixTrans.Scale;
		}
	}

	// Token: 0x0400024E RID: 590
	[SerializeField]
	private Fix mass = Fix.One;

	// Token: 0x0400024F RID: 591
	public Fix bounciness = (Fix)0.5f;

	// Token: 0x04000250 RID: 592
	public Fix friction = (Fix)0.3f;

	// Token: 0x04000251 RID: 593
	public Fix dynamicFriction = (Fix)0.4f;

	// Token: 0x04000252 RID: 594
	[SerializeField]
	public Fix momentOfInertia = Fix.One;

	// Token: 0x04000253 RID: 595
	public Fix gravityScale = Fix.One;

	// Token: 0x04000254 RID: 596
	public Fix airFriction01 = Fix.One;

	// Token: 0x04000255 RID: 597
	public Fix rotationalDrag01 = Fix.One;

	// Token: 0x04000256 RID: 598
	private IPhysicsCollider physicsCollider;

	// Token: 0x04000257 RID: 599
	private FixTransform fixTrans;

	// Token: 0x04000258 RID: 600
	private bool isResizable;

	// Token: 0x04000259 RID: 601
	public Vec2 StartVelocity;

	// Token: 0x0400025A RID: 602
	public Fix StartAngularVelocity;

	// Token: 0x0400025B RID: 603
	public ForceArrow ForceArrowPrefab;

	// Token: 0x0400025C RID: 604
	private ForceArrow forceArrow;

	// Token: 0x0400025D RID: 605
	private Fix prevScale = Fix.One;

	// Token: 0x0400025E RID: 606
	private long framesUntilDrop = -1L;

	// Token: 0x0400025F RID: 607
	[NonSerialized]
	public MagnetGun magnetGunHolder;

	// Token: 0x04000260 RID: 608
	private string originalSortingLayerName;

	// Token: 0x04000261 RID: 609
	private int originalSortingOrder;
}
