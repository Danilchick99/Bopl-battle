using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000EA RID: 234
[RequireComponent(typeof(DPhysicsRoundedRect))]
[SelectionBase]
public class StickyRoundedRectangle : MonoUpdatable
{
	// Token: 0x170000BE RID: 190
	// (get) Token: 0x0600088F RID: 2191 RVA: 0x000571C3 File Offset: 0x000553C3
	public bool isIcePlatform
	{
		get
		{
			return this.platformType == PlatformType.ice;
		}
	}

	// Token: 0x170000BF RID: 191
	// (get) Token: 0x06000890 RID: 2192 RVA: 0x000571CE File Offset: 0x000553CE
	public bool pickUpPlayersInsteadOfSquish
	{
		get
		{
			return this.pickupPlayerFrames > 0;
		}
	}

	// Token: 0x06000891 RID: 2193 RVA: 0x000571D9 File Offset: 0x000553D9
	public override void Init()
	{
	}

	// Token: 0x06000892 RID: 2194 RVA: 0x000571DB File Offset: 0x000553DB
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.groundBody = base.GetComponent<BoplBody>();
		this.rr = base.GetComponent<DPhysicsRoundedRect>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.UpdateBounds();
	}

	// Token: 0x06000893 RID: 2195 RVA: 0x00057210 File Offset: 0x00055410
	public void UpdateBounds()
	{
		this.extents = this.rr.CalcExtents();
		this.circumferences[0] = (this.circumferences[4] = this.extents.x * (Fix)2L);
		this.circumferences[1] = (this.circumferences[3] = (this.circumferences[5] = (this.circumferences[7] = this.rr.radius * Fix.PiOver2)));
		this.circumferences[2] = (this.circumferences[6] = this.extents.y * (Fix)2L);
		this.totalCircum = this.circumferences[0] * (Fix)2L + this.circumferences[1] * (Fix)4L + this.circumferences[2] * (Fix)2L;
	}

	// Token: 0x06000894 RID: 2196 RVA: 0x00057338 File Offset: 0x00055538
	public Fix Circumference()
	{
		return this.totalCircum;
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x00057340 File Offset: 0x00055540
	private Fix totalWidth()
	{
		return this.extents.x * (Fix)2L + this.rr.radius * (Fix)2L;
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x00057375 File Offset: 0x00055575
	private Fix totalHeight()
	{
		return this.extents.y * (Fix)2L + this.rr.radius * (Fix)2L;
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x000573AA File Offset: 0x000555AA
	public DPhysicsRoundedRect DPhysicsShape()
	{
		return this.rr;
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x000573B2 File Offset: 0x000555B2
	public SpriteRenderer GetSpriteRenderer()
	{
		return this.spriteRen;
	}

	// Token: 0x06000899 RID: 2201 RVA: 0x000573BC File Offset: 0x000555BC
	private StickyRoundedRectangle.ZoneNormal currentNormalZoned(Vec2 p)
	{
		Fix y = this.extents.y;
		Fix x = this.extents.x;
		Vec2 position = this.groundBody.position;
		Vec2 up = this.groundBody.up;
		Vec2 right = this.groundBody.right;
		Vec2 u = up * y;
		Vec2 u2 = right * x;
		Fix x2 = Vec2.Dot(p - position, right);
		Fix x3 = Vec2.Dot(p - position, up);
		if (x2 <= -x)
		{
			if (x3 >= y)
			{
				Vec2 u3 = position - u2 + u;
				return new StickyRoundedRectangle.ZoneNormal(Vec2.NormalizedSafe(p - u3), StickyRoundedRectangle.Zone.TOP_LEFT);
			}
			if (x3 <= -y)
			{
				Vec2 u4 = position - u2 - u;
				return new StickyRoundedRectangle.ZoneNormal(Vec2.NormalizedSafe(p - u4), StickyRoundedRectangle.Zone.BOT_LEFT);
			}
			return new StickyRoundedRectangle.ZoneNormal(-right, StickyRoundedRectangle.Zone.LEFT);
		}
		else if (x2 >= x)
		{
			if (x3 >= y)
			{
				Vec2 u5 = position + u2 + u;
				return new StickyRoundedRectangle.ZoneNormal(Vec2.NormalizedSafe(p - u5), StickyRoundedRectangle.Zone.TOP_RIGHT);
			}
			if (x3 <= -y)
			{
				Vec2 u6 = position + u2 - u;
				return new StickyRoundedRectangle.ZoneNormal(Vec2.NormalizedSafe(p - u6), StickyRoundedRectangle.Zone.BOT_RIGHT);
			}
			return new StickyRoundedRectangle.ZoneNormal(right, StickyRoundedRectangle.Zone.RIGHT);
		}
		else
		{
			if (x3 >= 0L)
			{
				return new StickyRoundedRectangle.ZoneNormal(up, StickyRoundedRectangle.Zone.UP);
			}
			return new StickyRoundedRectangle.ZoneNormal(-up, StickyRoundedRectangle.Zone.DOWN);
		}
	}

	// Token: 0x0600089A RID: 2202 RVA: 0x0005754D File Offset: 0x0005574D
	public Vec2 currentNormal(PlayerBody body)
	{
		return this.currentNormalZoned(body.position).normal;
	}

	// Token: 0x0600089B RID: 2203 RVA: 0x00057560 File Offset: 0x00055760
	public bool inCorner(Vec2 pos)
	{
		StickyRoundedRectangle.ZoneNormal zoneNormal = this.currentNormalZoned(pos);
		return zoneNormal.zone == StickyRoundedRectangle.Zone.TOP_LEFT || zoneNormal.zone == StickyRoundedRectangle.Zone.TOP_RIGHT || zoneNormal.zone == StickyRoundedRectangle.Zone.BOT_LEFT || zoneNormal.zone == StickyRoundedRectangle.Zone.BOT_RIGHT;
	}

	// Token: 0x0600089C RID: 2204 RVA: 0x0005759B File Offset: 0x0005579B
	public Vec2 currentNormal(Vec2 v)
	{
		return this.currentNormalZoned(v).normal;
	}

	// Token: 0x0600089D RID: 2205 RVA: 0x000575A9 File Offset: 0x000557A9
	public Vec2 forwardsDirection(PlayerBody body)
	{
		return Vec2.MulByNegI(this.currentNormal(body));
	}

	// Token: 0x0600089E RID: 2206 RVA: 0x000575B8 File Offset: 0x000557B8
	public Vec2 VelocityAtPos(Vec2 pos)
	{
		Vec2 v = pos - this.groundBody.position;
		Fix s = Vec2.Magnitude(v) * this.groundBody.angularVelocity;
		Vec2 v2 = Vec2.MulByI(Vec2.NormalizedSafe(v));
		return s * v2 + this.groundBody.velocity;
	}

	// Token: 0x0600089F RID: 2207 RVA: 0x00057610 File Offset: 0x00055810
	public Vec2 PositionFromLocalPlayerPos(Fix localPlayerPos, Fix playerRadius)
	{
		localPlayerPos *= this.totalCircum + playerRadius * Fix.PiTimes2;
		Fix fix = Fix.Zero;
		int i = 0;
		while (i < this.circumferences.Length)
		{
			Fix fix2 = localPlayerPos - fix;
			fix += this.circumferences[i];
			StickyRoundedRectangle.Zone zone = (StickyRoundedRectangle.Zone)i;
			if (zone == StickyRoundedRectangle.Zone.TOP_RIGHT || zone == StickyRoundedRectangle.Zone.BOT_RIGHT || zone == StickyRoundedRectangle.Zone.BOT_LEFT || zone == StickyRoundedRectangle.Zone.TOP_LEFT)
			{
				fix += playerRadius * Fix.PiOver2;
			}
			if (localPlayerPos < fix)
			{
				Vec2 position = this.groundBody.position;
				Vec2 up = this.groundBody.up;
				Vec2 right = this.groundBody.right;
				Fix fix3 = this.rr.radius + playerRadius;
				Fix x = Fix.Zero;
				Fix y = this.extents.y;
				Fix x2 = this.extents.x;
				switch (zone)
				{
				case StickyRoundedRectangle.Zone.UP:
					return position - right * x2 + up * (y + fix3) + right * fix2;
				case StickyRoundedRectangle.Zone.TOP_RIGHT:
					x = Fix.PiOver2 - fix2 / fix3;
					return position + right * x2 + up * y + (right * Fix.Cos(x) + up * Fix.Sin(x)) * fix3;
				case StickyRoundedRectangle.Zone.RIGHT:
					return position + right * (x2 + fix3) + up * (y - fix2);
				case StickyRoundedRectangle.Zone.BOT_RIGHT:
					x = -fix2 / fix3;
					return position + right * x2 - up * y + (right * Fix.Cos(x) + up * Fix.Sin(x)) * fix3;
				case StickyRoundedRectangle.Zone.DOWN:
					return position + right * x2 - up * (y + fix3) - right * fix2;
				case StickyRoundedRectangle.Zone.BOT_LEFT:
					x = Fix.PiOver2 - fix2 / fix3 + Fix.Pi;
					return position - right * x2 - up * y + (right * Fix.Cos(x) + up * Fix.Sin(x)) * fix3;
				case StickyRoundedRectangle.Zone.LEFT:
					return position - right * (x2 + fix3) + up * (fix2 - y);
				case StickyRoundedRectangle.Zone.TOP_LEFT:
					x = Fix.Pi - fix2 / fix3;
					return position - right * x2 + up * y + (right * Fix.Cos(x) + up * Fix.Sin(x)) * fix3;
				default:
					return Vec2.zero;
				}
			}
			else
			{
				i++;
			}
		}
		return Vec2.zero;
	}

	// Token: 0x060008A0 RID: 2208 RVA: 0x0005797C File Offset: 0x00055B7C
	public Fix LocalPlayerPosFromPos(Vec2 pos, Fix playerRadius)
	{
		StickyRoundedRectangle.ZoneNormal zoneNormal = this.currentNormalZoned(pos);
		Fix x = Fix.Zero;
		for (int i = 0; i < (int)zoneNormal.zone; i++)
		{
			x += this.circumferences[i];
			StickyRoundedRectangle.Zone zone = (StickyRoundedRectangle.Zone)i;
			if (zone != StickyRoundedRectangle.Zone.UP && zone != StickyRoundedRectangle.Zone.DOWN && zone != StickyRoundedRectangle.Zone.RIGHT && zone != StickyRoundedRectangle.Zone.LEFT)
			{
				x += playerRadius * Fix.PiOver2;
			}
		}
		Vec2 position = this.groundBody.position;
		Vec2 up = this.groundBody.up;
		Vec2 right = this.groundBody.right;
		Fix y = this.rr.radius + playerRadius;
		Fix y2 = this.extents.y;
		Fix x2 = this.extents.x;
		Vec2 closestPoint = this.GetClosestPoint(pos);
		Fix x3;
		switch (zoneNormal.zone)
		{
		case StickyRoundedRectangle.Zone.UP:
			x3 = x + Vec2.Distance(position + up * (y2 + this.rr.radius) - right * x2, closestPoint);
			break;
		case StickyRoundedRectangle.Zone.TOP_RIGHT:
		{
			Vec2 u = position + up * y2 + right * x2;
			x3 = x + Fix.Abs(Tools.Angle2(up, closestPoint - u) * y);
			break;
		}
		case StickyRoundedRectangle.Zone.RIGHT:
			x3 = x + Vec2.Distance(position + up * y2 + right * (x2 + this.rr.radius), closestPoint);
			break;
		case StickyRoundedRectangle.Zone.BOT_RIGHT:
		{
			Vec2 u2 = position - up * y2 + right * x2;
			x3 = x + Fix.Abs(Tools.Angle2(right, closestPoint - u2) * y);
			break;
		}
		case StickyRoundedRectangle.Zone.DOWN:
			x3 = x + Vec2.Distance(position - up * (y2 + this.rr.radius) + right * x2, closestPoint);
			break;
		case StickyRoundedRectangle.Zone.BOT_LEFT:
		{
			Vec2 u3 = position - up * y2 - right * x2;
			x3 = x + Fix.Abs(Tools.Angle2(-up, closestPoint - u3) * y);
			break;
		}
		case StickyRoundedRectangle.Zone.LEFT:
			x3 = x + Vec2.Distance(position - up * y2 - right * (x2 + this.rr.radius), closestPoint);
			break;
		case StickyRoundedRectangle.Zone.TOP_LEFT:
		{
			Vec2 u4 = position + up * y2 - right * x2;
			x3 = x + Fix.Abs(Tools.Angle2(-right, closestPoint - u4) * y);
			break;
		}
		default:
			return Fix.Zero;
		}
		return x3 / (this.totalCircum + playerRadius * Fix.PiTimes2);
	}

	// Token: 0x060008A1 RID: 2209 RVA: 0x00057CBC File Offset: 0x00055EBC
	public Fix moveAlongSurface(PlayerBody body, Fix playerRadius, Fix speed, Fix deltaTime, Fix localPlatFormPos, ref RaycastHit2D[] hitsBuffer)
	{
		Fix x = speed;
		if (hitsBuffer != null)
		{
			Vec2 v = this.forwardsDirection(body);
			StickyRoundedRectangle stickyRoundedRectangle;
			x = Fix.Min(this.maxMovementAllowed(playerRadius, body.position, speed * v, deltaTime, ref hitsBuffer, out stickyRoundedRectangle), Fix.Abs(speed));
			x *= (Fix)((long)Fix.Sign(speed));
		}
		x *= deltaTime;
		Fix y = this.totalCircum + playerRadius * Fix.PiTimes2;
		return Fix.SlowMod(Fix.One + localPlatFormPos + x / y, Fix.One);
	}

	// Token: 0x060008A2 RID: 2210 RVA: 0x00057D54 File Offset: 0x00055F54
	public Fix moveAlongSurfaceMultiple(PlayerBody body, Fix playerRadius, Fix speed, Fix deltaTime, Fix localPlatFormPos, Vec2 pos2, Fix radius2, ref RaycastHit2D[] hitsBuffer)
	{
		Fix x = speed;
		if (hitsBuffer != null)
		{
			Vec2 v = this.forwardsDirection(body);
			StickyRoundedRectangle stickyRoundedRectangle;
			x = Fix.Min(this.maxMovementAllowed(playerRadius, body.position, speed * v, deltaTime, ref hitsBuffer, out stickyRoundedRectangle), Fix.Abs(speed));
			x = Fix.Min(this.maxMovementAllowed(radius2, pos2, speed * v, deltaTime, ref hitsBuffer, out stickyRoundedRectangle), Fix.Abs(speed));
			x *= (Fix)((long)Fix.Sign(speed));
		}
		x *= deltaTime;
		Fix y = this.totalCircum + playerRadius * Fix.PiTimes2;
		return Fix.SlowMod(Fix.One + localPlatFormPos + x / y, Fix.One);
	}

	// Token: 0x060008A3 RID: 2211 RVA: 0x00057E0E File Offset: 0x0005600E
	public Fix externalForceAlongSurface(PlayerBody body)
	{
		return Vec2.Dot(body.externalVelocity, this.forwardsDirection(body));
	}

	// Token: 0x060008A4 RID: 2212 RVA: 0x00057E24 File Offset: 0x00056024
	public Fix PlatformHopMove(PlayerBody body, Fix playerRadius, Fix speed, Fix deltaTime, Fix localPlatFormPos, ref RaycastHit2D[] hitsBuffer, ref int[] disAllowedPlatformIds, out StickyRoundedRectangle blockingPlatform, out Fix remainingMovement)
	{
		speed *= deltaTime;
		Fix fix = speed;
		remainingMovement = Fix.Zero;
		blockingPlatform = null;
		if (hitsBuffer != null)
		{
			Vec2 v = this.forwardsDirection(body);
			Vec2 pos = this.PositionFromLocalPlayerPos(localPlatFormPos, playerRadius);
			Fix fix2 = this.MaxPlatformHoppingMovemementAllowed(playerRadius, pos, speed * v, deltaTime, ref disAllowedPlatformIds, out blockingPlatform);
			if (Fix.Abs(fix) < fix2)
			{
				blockingPlatform = null;
			}
			fix = Fix.Min(Fix.Abs(speed), fix2);
			remainingMovement = Fix.Abs(fix - Fix.Abs(speed)) * (Fix)((long)Fix.Sign(speed));
			fix *= (Fix)((long)Fix.Sign(speed));
		}
		Fix y = this.totalCircum + playerRadius * Fix.PiTimes2;
		return Fix.SlowMod(localPlatFormPos + fix / y + Fix.One, Fix.One);
	}

	// Token: 0x060008A5 RID: 2213 RVA: 0x00057F14 File Offset: 0x00056114
	public void DropAllAttachedPlayers(int dontDropPlayerId, Fix dropForce)
	{
		this.dropPlayersForFrames = 2;
		this.dontDropPlayerId = dontDropPlayerId;
		this.dropForce = dropForce;
	}

	// Token: 0x060008A6 RID: 2214 RVA: 0x00057F2B File Offset: 0x0005612B
	public bool AmIdropped(int playerId, out Fix dropForce)
	{
		dropForce = this.dropForce;
		return this.dropPlayersForFrames > 0 && playerId != this.dontDropPlayerId;
	}

	// Token: 0x060008A7 RID: 2215 RVA: 0x00057F50 File Offset: 0x00056150
	public Fix moveAlongSurface(PlayerBody body, Fix playerRadius, Fix speed, Fix deltaTime, Fix localPlatFormPos)
	{
		Fix x = speed * deltaTime;
		Fix y = this.totalCircum + playerRadius * Fix.PiTimes2;
		return Fix.SlowMod(Fix.One + localPlatFormPos + x / y, Fix.One);
	}

	// Token: 0x060008A8 RID: 2216 RVA: 0x00057FA4 File Offset: 0x000561A4
	private Fix MaxPlatformHoppingMovemementAllowed(Fix playerRadius, Vec2 pos, Vec2 velocity, Fix deltaTime, ref int[] disAllowedPlatformIds, out StickyRoundedRectangle blockingPlatform)
	{
		Fix fix = (Fix)1000000000L;
		blockingPlatform = null;
		Vec2 dir = Vec2.NormalizedSafe(velocity);
		for (int i = 0; i < DetPhysics.Get().roundedRects.Length; i++)
		{
			Fix zero = Fix.Zero;
			Fix zero2 = Fix.Zero;
			if (Raycast.RayCastRoundedRect(pos, dir, DetPhysics.Get().roundedRects.colliders[i], out zero, out zero2))
			{
				bool flag = true;
				for (int j = 0; j < disAllowedPlatformIds.Length; j++)
				{
					FixTransform fixTrans = DetPhysics.Get().roundedRects.physicsParents[i].fixTrans;
					flag &= (DetPhysics.Get().roundedRects.physicsParents[i].instanceId != disAllowedPlatformIds[j] && fixTrans != null && !fixTrans.IsDestroyed && fixTrans.gameObject.activeSelf);
				}
				if (flag && zero < fix)
				{
					fix = zero;
					blockingPlatform = DetPhysics.Get().roundedRects.physicsParents[i].fixTrans.GetComponent<StickyRoundedRectangle>();
				}
			}
		}
		return fix;
	}

	// Token: 0x060008A9 RID: 2217 RVA: 0x000580C8 File Offset: 0x000562C8
	private Fix maxMovementAllowed(Fix playerRadius, Vec2 pos, Vec2 velocity, Fix deltaTime, ref RaycastHit2D[] hitsBuffer, out StickyRoundedRectangle blockingPlatform)
	{
		Fix fix = (Fix)10000000000L;
		this.rr.enabled = false;
		Vec2 vec = Vec2.NormalizedSafe(velocity);
		Fix distance = Vec2.Magnitude(velocity) * deltaTime;
		Vec2 vec2 = playerRadius * vec;
		RaycastInformation raycastInformation = DetPhysics.Get().RaycastToClosestRoundedRect(pos + vec2, vec, distance);
		RaycastInformation raycastInformation2 = DetPhysics.Get().RaycastToClosestRoundedRect(pos + vec2 + Vec2.MulByI(vec2), vec, distance);
		RaycastInformation raycastInformation3 = DetPhysics.Get().RaycastToClosestRoundedRect(pos + vec2 + Vec2.MulByNegI(vec2), vec, distance);
		blockingPlatform = null;
		if (raycastInformation)
		{
			fix = raycastInformation.nearDist;
			blockingPlatform = raycastInformation.pp.fixTrans.GetComponent<StickyRoundedRectangle>();
		}
		if (raycastInformation2 && raycastInformation2.nearDist < fix)
		{
			fix = raycastInformation2.nearDist;
			blockingPlatform = raycastInformation2.pp.fixTrans.GetComponent<StickyRoundedRectangle>();
		}
		if (raycastInformation3 && raycastInformation3.nearDist < fix)
		{
			fix = raycastInformation3.nearDist;
			blockingPlatform = raycastInformation3.pp.fixTrans.GetComponent<StickyRoundedRectangle>();
		}
		this.rr.enabled = true;
		return fix;
	}

	// Token: 0x060008AA RID: 2218 RVA: 0x00058200 File Offset: 0x00056400
	private Fix VectorAngle(Vec2 normal)
	{
		return Fix.Atan2(normal.y, normal.x);
	}

	// Token: 0x060008AB RID: 2219 RVA: 0x00058213 File Offset: 0x00056413
	public GameObject ThisGameObject()
	{
		return base.gameObject;
	}

	// Token: 0x060008AC RID: 2220 RVA: 0x0005821C File Offset: 0x0005641C
	public Vec2 GetClosestPoint(Vec2 p)
	{
		Vec2 position = this.groundBody.position;
		Vec2 up = this.groundBody.up;
		Vec2 right = this.groundBody.right;
		Fix x = this.extents.x;
		Fix y = this.extents.y;
		Vec2 u = up * y;
		Vec2 u2 = right * x;
		Fix fix = Vec2.Dot(p - position, right);
		Fix fix2 = Vec2.Dot(p - position, up);
		if (fix <= -x)
		{
			if (fix2 >= y)
			{
				Vec2 vec = position - u2 + u;
				return vec + Vec2.Normalized(p - vec) * this.rr.radius;
			}
			if (fix2 <= -y)
			{
				Vec2 vec2 = position - u2 - u;
				return vec2 + Vec2.Normalized(p - vec2) * this.rr.radius;
			}
			Vec2 u3 = -right * (x + this.rr.radius);
			Vec2 u4 = up * fix2;
			return position + u3 + u4;
		}
		else if (fix >= x)
		{
			if (fix2 >= y)
			{
				Vec2 vec3 = position + u2 + u;
				return vec3 + Vec2.Normalized(p - vec3) * this.rr.radius;
			}
			if (fix2 <= -y)
			{
				Vec2 vec4 = position + u2 - u;
				return vec4 + Vec2.Normalized(p - vec4) * this.rr.radius;
			}
			Vec2 u5 = right * (x + this.rr.radius);
			Vec2 u6 = up * fix2;
			return position + u5 + u6;
		}
		else
		{
			if (fix2 >= 0L)
			{
				Vec2 u7 = right * fix;
				Vec2 u8 = up * (y + this.rr.radius);
				return position + u7 + u8;
			}
			Vec2 u9 = right * fix;
			Vec2 u10 = -up * (y + this.rr.radius);
			return position + u9 + u10;
		}
	}

	// Token: 0x060008AD RID: 2221 RVA: 0x000584A8 File Offset: 0x000566A8
	public bool ContainsPoint(Vec2 point)
	{
		Fix x = this.extents.x;
		Fix y = this.extents.y;
		Vec2 position = this.groundBody.position;
		Vec2 u = this.groundBody.up * y;
		Vec2 u2 = this.groundBody.right * x;
		Vec2 u3 = position + u2 + u;
		Vec2 u4 = position + u2 - u;
		Vec2 u5 = position - u2 - u;
		Vec2 u6 = position - u2 + u;
		return Vec2.Distance(point, u3) <= this.rr.radius || Vec2.Distance(point, u4) <= this.rr.radius || Vec2.Distance(point, u5) <= this.rr.radius || Vec2.Distance(point, u6) <= this.rr.radius || this.innerRectanglesContain(point);
	}

	// Token: 0x060008AE RID: 2222 RVA: 0x000585A8 File Offset: 0x000567A8
	private bool innerRectanglesContain(Vec2 point)
	{
		Vec2 position = this.groundBody.position;
		Vec2 up = this.groundBody.up;
		Vec2 right = this.groundBody.right;
		Fix x = this.extents.x;
		Fix y = this.extents.y;
		Fix value = Vec2.Dot(position - point, right);
		Fix value2 = Vec2.Dot(position - point, up);
		if (Fix.Abs(value) <= this.totalWidth() * (Fix)0.5f && Fix.Abs(value2) <= this.totalHeight() * (Fix)0.5f)
		{
			if (Fix.Abs(value) <= x)
			{
				return true;
			}
			if (Fix.Abs(value2) <= y)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x0005867C File Offset: 0x0005687C
	public StickyRoundedRectangle.Corners GetBoundingRect()
	{
		Fix x = this.extents.x;
		Fix y = this.extents.y;
		Vec2 position = this.groundBody.position;
		Vec2 u = this.groundBody.up * (y + this.rr.radius);
		Vec2 u2 = this.groundBody.right * (x + this.rr.radius);
		Vec2 tr = position + u2 + u;
		Vec2 br = position + u2 - u;
		Vec2 bl = position - u2 - u;
		return new StickyRoundedRectangle.Corners(position - u2 + u, tr, bl, br);
	}

	// Token: 0x060008B0 RID: 2224 RVA: 0x00058734 File Offset: 0x00056934
	public BoplBody GetGroundBody()
	{
		return this.groundBody;
	}

	// Token: 0x060008B1 RID: 2225 RVA: 0x0005873C File Offset: 0x0005693C
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (this.dropPlayersForFrames >= 0)
		{
			this.dropPlayersForFrames--;
		}
		if (this.pickupPlayerFrames >= 0)
		{
			this.pickupPlayerFrames--;
		}
		this.rr.timeSinceLastScaledUp += simDeltaTime * GameTime.PlayerTimeScale;
		if ((this.rr.timeSinceLastScaledUp > Constants.timeUntilPlatformsReturnToOriginalSize || GameSessionHandler.SuddenDeathInProgress) && this.rr.Scale > this.baseScaleForPlatform && !GameTime.IsTimeStopped())
		{
			this.rr.Scale = Fix.Lerp(this.rr.Scale, this.baseScaleForPlatform, simDeltaTime);
		}
		this.UpdateBounds();
	}

	// Token: 0x060008B2 RID: 2226 RVA: 0x00058800 File Offset: 0x00056A00
	public void alignRotation(PlayerBody body)
	{
		Vec2 up = this.currentNormal(body);
		body.up = up;
		body.transform.rotation = Quaternion.AngleAxis((float)body.rotation * 57.29578f, Vector3.forward);
	}

	// Token: 0x060008B3 RID: 2227 RVA: 0x00058844 File Offset: 0x00056A44
	public void alignRotation(BoplBody body)
	{
		Vec2 up = this.currentNormal(body.position);
		body.up = up;
		body.transform.rotation = Quaternion.AngleAxis((float)body.rotation * 57.29578f, Vector3.forward);
	}

	// Token: 0x04000AD4 RID: 2772
	public PlatformType platformType;

	// Token: 0x04000AD5 RID: 2773
	private BoplBody groundBody;

	// Token: 0x04000AD6 RID: 2774
	[HideInInspector]
	public DPhysicsRoundedRect rr;

	// Token: 0x04000AD7 RID: 2775
	[HideInInspector]
	public int pickupPlayerFrames;

	// Token: 0x04000AD8 RID: 2776
	[HideInInspector]
	public DuplicatePlatformEffect currentDuplicatePlatformEffect;

	// Token: 0x04000AD9 RID: 2777
	private SpriteRenderer spriteRen;

	// Token: 0x04000ADA RID: 2778
	private Fix totalCircum;

	// Token: 0x04000ADB RID: 2779
	private Fix[] circumferences = new Fix[8];

	// Token: 0x04000ADC RID: 2780
	private Vec2 extents;

	// Token: 0x04000ADD RID: 2781
	private static Fix epsilon = (Fix)1E-05f;

	// Token: 0x04000ADE RID: 2782
	private Fix dropForce;

	// Token: 0x04000ADF RID: 2783
	private int dropPlayersForFrames;

	// Token: 0x04000AE0 RID: 2784
	private int dontDropPlayerId = -1;

	// Token: 0x04000AE1 RID: 2785
	[NonSerialized]
	public Fix baseScaleForPlatform = Fix.One;

	// Token: 0x0200019E RID: 414
	private enum Zone
	{
		// Token: 0x0400103B RID: 4155
		UP,
		// Token: 0x0400103C RID: 4156
		TOP_RIGHT,
		// Token: 0x0400103D RID: 4157
		RIGHT,
		// Token: 0x0400103E RID: 4158
		BOT_RIGHT,
		// Token: 0x0400103F RID: 4159
		DOWN,
		// Token: 0x04001040 RID: 4160
		BOT_LEFT,
		// Token: 0x04001041 RID: 4161
		LEFT,
		// Token: 0x04001042 RID: 4162
		TOP_LEFT
	}

	// Token: 0x0200019F RID: 415
	private struct ZoneNormal
	{
		// Token: 0x06000D39 RID: 3385 RVA: 0x00079013 File Offset: 0x00077213
		public ZoneNormal(Vec2 n, StickyRoundedRectangle.Zone z)
		{
			this.normal = n;
			this.zone = z;
		}

		// Token: 0x04001043 RID: 4163
		public Vec2 normal;

		// Token: 0x04001044 RID: 4164
		public StickyRoundedRectangle.Zone zone;
	}

	// Token: 0x020001A0 RID: 416
	public struct Corners
	{
		// Token: 0x06000D3A RID: 3386 RVA: 0x00079023 File Offset: 0x00077223
		public Corners(Vec2 tl, Vec2 tr, Vec2 bl, Vec2 br)
		{
			this.tl = tl;
			this.tr = tr;
			this.bl = bl;
			this.br = br;
		}

		// Token: 0x04001045 RID: 4165
		public Vec2 tl;

		// Token: 0x04001046 RID: 4166
		public Vec2 tr;

		// Token: 0x04001047 RID: 4167
		public Vec2 bl;

		// Token: 0x04001048 RID: 4168
		public Vec2 br;
	}
}
