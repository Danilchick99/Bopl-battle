using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200005C RID: 92
public class Arrow : MonoUpdatable, IPlatformAttachable, ICollisionCallback
{
	// Token: 0x0600037A RID: 890 RVA: 0x00026517 File Offset: 0x00024717
	public override void Init()
	{
	}

	// Token: 0x0600037B RID: 891 RVA: 0x0002651C File Offset: 0x0002471C
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.hitbox = base.GetComponent<DPhysicsCircle>();
		if (this.hitbox == null || this.hitbox.IsDestroyed)
		{
			this.hasLanded = true;
			if (base.transform.parent != null && base.transform.parent.gameObject.layer == LayerMask.NameToLayer("wall") && !base.transform.parent.CompareTag("ResizablePlatform"))
			{
				base.transform.localScale = base.transform.localScale * base.transform.parent.localScale.x;
			}
			return;
		}
		this.hitbox.RegisterCollisionCallback(this);
		this.body = base.GetComponent<BoplBody>();
		this.proj = base.GetComponent<Projectile>();
		this.fixTrans = base.GetComponent<FixTransform>();
		this.destroyIfOutside = base.GetComponent<DestroyIfOutsideSceneBounds>();
	}

	// Token: 0x0600037C RID: 892 RVA: 0x00026618 File Offset: 0x00024818
	private void Start()
	{
		if (this.hasLanded && base.transform.parent != null && base.transform.parent.CompareTag("ResizablePlatform"))
		{
			FixTransform component = base.transform.parent.GetComponent<FixTransform>();
			if (component != null && !component.IsDestroyed)
			{
				base.transform.localScale = base.transform.localScale * (float)component.Scale;
			}
		}
	}

	// Token: 0x0600037D RID: 893 RVA: 0x000266A0 File Offset: 0x000248A0
	public override void UpdateSim(Fix fixedDeltaTime)
	{
		if (this.body.IsBeingHeld())
		{
			return;
		}
		Fix fix = Vec2.Magnitude(this.body.velocity);
		Vec2 up = (fix == 0L) ? Vec2.up : (this.body.velocity / fix);
		this.body.up = up;
	}

	// Token: 0x0600037E RID: 894 RVA: 0x000266FB File Offset: 0x000248FB
	public override bool IsEnabled()
	{
		return base.IsEnabled() && !this.hasLanded;
	}

	// Token: 0x1700005B RID: 91
	// (get) Token: 0x0600037F RID: 895 RVA: 0x00026710 File Offset: 0x00024910
	// (set) Token: 0x06000380 RID: 896 RVA: 0x00026718 File Offset: 0x00024918
	public Fix SurfaceOffset { get; private set; }

	// Token: 0x1700005C RID: 92
	// (get) Token: 0x06000381 RID: 897 RVA: 0x00026721 File Offset: 0x00024921
	// (set) Token: 0x06000382 RID: 898 RVA: 0x00026729 File Offset: 0x00024929
	public Fix LocalPlatformPosition { get; private set; }

	// Token: 0x1700005D RID: 93
	// (get) Token: 0x06000383 RID: 899 RVA: 0x00026732 File Offset: 0x00024932
	// (set) Token: 0x06000384 RID: 900 RVA: 0x0002673A File Offset: 0x0002493A
	public Vec2 HitNormal { get; private set; } = Vec2.up;

	// Token: 0x06000385 RID: 901 RVA: 0x00026744 File Offset: 0x00024944
	public void OnCollide(CollisionInformation collision)
	{
		if (!Tools.LayerMaskContains(this.StickTo, collision.layer) || this.hasLanded)
		{
			return;
		}
		if (this.body != null && !this.body.IsDestroyed)
		{
			this.body.Drop();
		}
		if (collision.layer == LayerMask.NameToLayer("Player") && collision.colliderPP.fixTrans.GetComponent<BoplBody>() == null)
		{
			return;
		}
		if (collision.colliderPP.fixTrans == null || collision.colliderPP.fixTrans.IsDestroyed)
		{
			return;
		}
		base.transform.position = (Vector3)collision.contactPoint;
		base.transform.SetParent(collision.colliderPP.fixTrans.transform);
		if (collision.layer == LayerMask.NameToLayer("wall"))
		{
			this.stuckToGround = collision.colliderPP.fixTrans.GetComponent<StickyRoundedRectangle>();
			this.LocalPlatformPosition = this.stuckToGround.LocalPlayerPosFromPos(collision.contactPoint, Fix.Zero);
			this.RepositionOnParent();
		}
		if (collision.colliderPP.fixTrans.transform.childCount > 80)
		{
			int num = 0;
			Transform child = collision.colliderPP.fixTrans.transform.GetChild(num);
			while (child != null)
			{
				Arrow component = child.GetComponent<Arrow>();
				if (component != null)
				{
					Updater.DestroyFix(component.gameObject);
					break;
				}
				num++;
				child = collision.colliderPP.fixTrans.transform.GetChild(num);
			}
		}
		AudioManager.Get().Play("arrowHit");
		Updater.DestroyFix(this.body);
		Updater.DestroyFix(this.hitbox);
		Updater.DestroyFix(this.proj);
		Updater.DestroyFix(this.destroyIfOutside);
		Updater.DestroyFix(this.fixTrans);
		this.hasLanded = true;
		for (int i = 0; i < base.transform.childCount; i++)
		{
			UnityEngine.Object.Destroy(base.transform.GetChild(i).gameObject);
		}
	}

	// Token: 0x06000386 RID: 902 RVA: 0x00026950 File Offset: 0x00024B50
	public void RepositionOnParent()
	{
		if (this.stuckToGround)
		{
			Vec2 v = this.stuckToGround.PositionFromLocalPlayerPos(this.LocalPlatformPosition, Fix.Zero);
			base.transform.position = (Vector3)v;
		}
	}

	// Token: 0x0400035A RID: 858
	private BoplBody body;

	// Token: 0x0400035B RID: 859
	private DPhysicsCircle hitbox;

	// Token: 0x0400035C RID: 860
	private Projectile proj;

	// Token: 0x0400035D RID: 861
	private FixTransform fixTrans;

	// Token: 0x0400035E RID: 862
	private DestroyIfOutsideSceneBounds destroyIfOutside;

	// Token: 0x0400035F RID: 863
	public LayerMask StickTo;

	// Token: 0x04000363 RID: 867
	private bool hasLanded;

	// Token: 0x04000364 RID: 868
	private StickyRoundedRectangle stuckToGround;
}
