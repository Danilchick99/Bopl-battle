using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200007F RID: 127
public class SimpleSparkNode : MonoUpdatable, IPlayerIdHolder, IPlatformAttachable
{
	// Token: 0x17000061 RID: 97
	// (get) Token: 0x060004D4 RID: 1236 RVA: 0x00039F2D File Offset: 0x0003812D
	// (set) Token: 0x060004D5 RID: 1237 RVA: 0x00039F35 File Offset: 0x00038135
	public Fix SurfaceOffset { get; private set; }

	// Token: 0x17000062 RID: 98
	// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00039F3E File Offset: 0x0003813E
	// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00039F46 File Offset: 0x00038146
	public Fix LocalPlatformPosition { get; private set; }

	// Token: 0x060004D8 RID: 1240 RVA: 0x00039F4F File Offset: 0x0003814F
	public bool CanConnect()
	{
		return this.childNode != null && this.childNode.gameObject.activeInHierarchy;
	}

	// Token: 0x060004D9 RID: 1241 RVA: 0x00039F71 File Offset: 0x00038171
	public override void Init()
	{
	}

	// Token: 0x060004DA RID: 1242 RVA: 0x00039F74 File Offset: 0x00038174
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.hitbox = base.GetComponent<DPhysicsCircle>();
		this.origColor = this.LitOrbs[0].color;
		this.LitOrbs[0].enabled = false;
		this.LitOrbs[1].enabled = false;
		this.isConnected = false;
		this.originalFlareScale = this.LitOrbs[1].transform.localScale.x;
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x060004DB RID: 1243 RVA: 0x00039FF4 File Offset: 0x000381F4
	public void Initialize(int ownerId, SimpleSparkNode childNode, Fix surfaceOffset, Fix localPlatformPosition, StickyRoundedRectangle attachedGround, Fix startScale, bool skipInit = false)
	{
		this.startScale = Fix.Clamp(startScale, this.hitbox.MinScale, this.hitbox.MaxScale);
		this.id = ownerId;
		this.childNode = childNode;
		if (childNode != null)
		{
			childNode.parentNode = this;
			childNode.InitializedWithAParent = true;
		}
		this.isConnected = false;
		this.LocalPlatformPosition = localPlatformPosition;
		this.SurfaceOffset = surfaceOffset;
		if (!skipInit)
		{
			this.hitbox.ManualInit();
		}
		this.attachedGround = attachedGround;
		this.SurfaceOffset *= startScale;
		this._hitBoxOffsetY = this.hitBoxOffsetY * startScale;
		this.hitbox.Scale = startScale;
		this.prevScale = startScale;
		this.fixTrans.startScale = new Vector3(this.fixTrans.startScale.x / attachedGround.transform.localScale.x, this.fixTrans.startScale.y / attachedGround.transform.localScale.y, 1f);
		base.transform.localScale = new Vector3((float)startScale / attachedGround.transform.localScale.x, (float)startScale / attachedGround.transform.localScale.y, 1f);
		DetPhysics.Get().AddCircleToRR(base.gameObject.GetInstanceID(), attachedGround.gameObject.GetInstanceID());
		this.RepositionOnParent();
	}

	// Token: 0x060004DC RID: 1244 RVA: 0x0003A17C File Offset: 0x0003837C
	public void ActivateLightning()
	{
		if (this.lightningLine != null)
		{
			this.lightningLine.gameObject.SetActive(true);
		}
		AudioManager.Get().Play("lightning");
		base.gameObject.layer = LayerMask.NameToLayer("LethalTerrain");
		this.hitbox.UpdateLayer();
		this.OrbAnimation.beginAnimThenDoAction(this.OrbAnimationData.GetAnimation("TransitionOrb"), new Action(this.LoopOrb));
	}

	// Token: 0x060004DD RID: 1245 RVA: 0x0003A1FE File Offset: 0x000383FE
	private void LoopOrb()
	{
		this.LitOrbs[0].color = Color.white;
		this.OrbAnimation.beginAnimation(this.OrbAnimationData.GetAnimation("LoopOrb"));
	}

	// Token: 0x060004DE RID: 1246 RVA: 0x0003A230 File Offset: 0x00038430
	private void ActivatePartnerLightning()
	{
		this.childNode.gameObject.layer = LayerMask.NameToLayer("LethalTerrain");
		this.childNode.hitbox.UpdateLayer();
		this.childNode.OrbAnimation.beginAnimThenDoAction(this.OrbAnimationData.GetAnimation("TransitionOrb"), new Action(this.childNode.LoopOrb));
	}

	// Token: 0x060004DF RID: 1247 RVA: 0x0003A298 File Offset: 0x00038498
	public override void OnDestroyUpdatable()
	{
		if (this.isConnected)
		{
			this.Deactivate();
		}
		if (this.parentNode != null && this.parentNode.isConnected)
		{
			this.parentNode.Deactivate();
		}
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x0003A2D0 File Offset: 0x000384D0
	private void Deactivate()
	{
		this.isConnected = false;
		if (this.lightningLine != null)
		{
			Updater.DestroyFix(this.lightningLine.gameObject);
		}
		if (!base.IsDestroyed)
		{
			for (int i = 0; i < this.LitOrbs.Length; i++)
			{
				this.LitOrbs[i].enabled = false;
			}
			base.gameObject.layer = LayerMask.NameToLayer("NonLethalTerrain");
			this.hitbox.UpdateLayer();
		}
		if (this.childNode != null)
		{
			this.childNode.isConnected = false;
			if (this.childNode.lightningLine != null)
			{
				Updater.DestroyFix(this.childNode.lightningLine.gameObject);
			}
			if (!this.childNode.IsDestroyed)
			{
				for (int j = 0; j < this.childNode.LitOrbs.Length; j++)
				{
					this.childNode.LitOrbs[j].enabled = false;
				}
				this.childNode.gameObject.layer = LayerMask.NameToLayer("NonLethalTerrain");
				this.childNode.hitbox.UpdateLayer();
			}
		}
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x0003A3F4 File Offset: 0x000385F4
	private void ConnectToPartner()
	{
		this.isConnected = true;
		this.childNode.isConnected = true;
		this.LitOrbs[0].color = this.origColor;
		this.childNode.LitOrbs[0].color = this.origColor;
		this.timeSinceActivated = 0f;
		this.childNode.timeSinceActivated = 0f;
		this.OrbAnimation.beginAnimThenDoAction(this.OrbAnimationData.GetAnimation("EnterOrb"), new Action(this.ActivateLightning));
		this.childNode.OrbAnimation.beginAnimThenDoAction(this.OrbAnimationData.GetAnimation("EnterOrb"), new Action(this.ActivatePartnerLightning));
		for (int i = 0; i < this.LitOrbs.Length; i++)
		{
			this.LitOrbs[i].enabled = true;
		}
		for (int j = 0; j < this.childNode.LitOrbs.Length; j++)
		{
			this.childNode.LitOrbs[j].enabled = true;
		}
		Vec2.Distance(this.childNode.hitbox.position, this.hitbox.position);
		Vec2 up = Vec2.NormalizedSafe(this.childNode.hitbox.position - this.hitbox.position);
		GameObject gameObject = FixTransform.InstantiateFixed(this.lightningPrefab, this.hitbox.position);
		gameObject.SetActive(false);
		this.lightningLine = gameObject.GetComponent<DPhysicsBox>();
		this.lightningLineFixTrans = gameObject.GetComponent<FixTransform>();
		this.lightningLineFixTrans.up = up;
		this.UpdateLightningLine();
		this.lightningLineFixTrans.SyncTransform();
		AudioManager.Get().Play("loadLightning");
		this.lightningLine.GetComponent<StretchableLightning>().InitLightning(this.id);
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x0003A5B8 File Offset: 0x000387B8
	public override bool IsEnabled()
	{
		return true;
	}

	// Token: 0x060004E3 RID: 1251 RVA: 0x0003A5BC File Offset: 0x000387BC
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (this.fixTrans.Scale != this.prevScale)
		{
			Fix y = this.fixTrans.Scale / this.prevScale;
			this.SurfaceOffset *= y;
			this._hitBoxOffsetY *= y;
			this.prevScale = this.fixTrans.Scale;
		}
		if (this.childNode != null && this.isConnected && !this.CanConnect())
		{
			this.Deactivate();
		}
		if (this.isConnected && this.parentNode != null && !this.parentNode.gameObject.activeInHierarchy)
		{
			this.parentNode.Deactivate();
		}
		if (!this.isConnected && this.CanConnect() && base.gameObject.activeInHierarchy)
		{
			this.ConnectToPartner();
		}
		if (this.isConnected && this.lightningLine != null)
		{
			if (this.childNode == null)
			{
				Updater.DestroyFix(this.lightningLine.gameObject);
			}
			else
			{
				this.UpdateLightningLine();
			}
		}
		if (!this.isConnected && base.gameObject.layer == LayerMask.NameToLayer("LethalTerrain"))
		{
			base.gameObject.layer = LayerMask.NameToLayer("NonLethalTerrain");
			this.hitbox.UpdateLayer();
		}
	}

	// Token: 0x060004E4 RID: 1252 RVA: 0x0003A724 File Offset: 0x00038924
	private void Update()
	{
		this.timeSinceActivated += Time.deltaTime * (float)GameTime.PlayerTimeScale;
		float num = this.ScaleAnim.Evaluate(this.timeSinceActivated) * this.originalFlareScale;
		this.LitOrbs[1].transform.localScale = new Vector3(num, num, 1f);
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x0003A788 File Offset: 0x00038988
	private void UpdateLightningLine()
	{
		Vec2 vec = this.hitbox.position + this.hitbox.up * this._hitBoxOffsetY;
		Vec2 v = this.childNode.hitbox.position + this.childNode.hitbox.up * this.childNode._hitBoxOffsetY - vec;
		Fix fix = Vec2.Magnitude(v);
		Vec2 vec2 = (fix != 0L) ? (v / fix) : Vec2.up;
		Vec2 up = new Vec2(-vec2.y, vec2.x);
		this.lightningLineFixTrans.position = vec + v * (Fix)0.5f;
		this.lightningLineFixTrans.up = up;
		Fix value = Fix.Max(fix / this.lightningLineLength, (Fix)0.01f);
		Vec2 vec3 = this.lightningLine.CalcExtents();
		this.lightningLine.SetExtents(new Vec2(fix * (Fix)0.5f, vec3.y));
		this.lightningLine.transform.localScale = new Vector3((float)value, this.lightningLine.transform.localScale.y, this.lightningLine.transform.localScale.z);
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x0003A8F6 File Offset: 0x00038AF6
	public void SetPlayerId(int id)
	{
		this.id = id;
	}

	// Token: 0x060004E7 RID: 1255 RVA: 0x0003A8FF File Offset: 0x00038AFF
	public int GetPlayerId()
	{
		return this.id;
	}

	// Token: 0x060004E8 RID: 1256 RVA: 0x0003A907 File Offset: 0x00038B07
	public Material GetPlayerMaterial()
	{
		return null;
	}

	// Token: 0x060004E9 RID: 1257 RVA: 0x0003A90A File Offset: 0x00038B0A
	public void SetLocalPlatformPos(Fix localPlatformPos)
	{
		this.LocalPlatformPosition = localPlatformPos;
		this.RepositionOnParent();
	}

	// Token: 0x060004EA RID: 1258 RVA: 0x0003A91C File Offset: 0x00038B1C
	public void RepositionOnParent()
	{
		if (this.attachedGround == null || this.attachedGround.IsDestroyed)
		{
			return;
		}
		Vec2 v = this.attachedGround.PositionFromLocalPlayerPos(this.LocalPlatformPosition, Fix.Zero);
		if (this.hitbox != null && !this.hitbox.IsDestroyed)
		{
			v += this.hitbox.up * this.SurfaceOffset;
			Vec2 vec = new Vec2(Fix.PiTimes2 - this.attachedGround.rr.rotation);
			Vec2 relativePos = Vec2.ComplexMul(vec, v - this.attachedGround.rr.position);
			Vec2 relativeRightVector = Vec2.ComplexMul(this.hitbox.right, vec);
			this.hitbox.SetRelativePositionOfChildBody(relativePos, relativeRightVector);
		}
	}

	// Token: 0x04000618 RID: 1560
	[SerializeField]
	private GameObject lightningPrefab;

	// Token: 0x04000619 RID: 1561
	[SerializeField]
	private Fix lightningLineLength;

	// Token: 0x0400061A RID: 1562
	[SerializeField]
	private AnimationCurve ScaleAnim;

	// Token: 0x0400061B RID: 1563
	private DPhysicsCircle hitbox;

	// Token: 0x0400061C RID: 1564
	public SpriteRenderer[] LitOrbs;

	// Token: 0x0400061D RID: 1565
	public SpriteAnimator OrbAnimation;

	// Token: 0x0400061E RID: 1566
	public AnimationData OrbAnimationData;

	// Token: 0x0400061F RID: 1567
	private int id;

	// Token: 0x04000620 RID: 1568
	[NonSerialized]
	public SimpleSparkNode childNode;

	// Token: 0x04000621 RID: 1569
	private SimpleSparkNode parentNode;

	// Token: 0x04000622 RID: 1570
	private Color origColor;

	// Token: 0x04000623 RID: 1571
	private DPhysicsBox lightningLine;

	// Token: 0x04000624 RID: 1572
	private FixTransform lightningLineFixTrans;

	// Token: 0x04000627 RID: 1575
	private bool isConnected;

	// Token: 0x04000628 RID: 1576
	private FixTransform fixTrans;

	// Token: 0x04000629 RID: 1577
	private float originalFlareScale = 1f;

	// Token: 0x0400062A RID: 1578
	public bool InitializedWithAParent;

	// Token: 0x0400062B RID: 1579
	[NonSerialized]
	public Fix startScale;

	// Token: 0x0400062C RID: 1580
	private StickyRoundedRectangle attachedGround;

	// Token: 0x0400062D RID: 1581
	private float timeSinceActivated;

	// Token: 0x0400062E RID: 1582
	private Fix prevScale = Fix.One;

	// Token: 0x0400062F RID: 1583
	public Fix hitBoxOffsetY = Fix.One;

	// Token: 0x04000630 RID: 1584
	private Fix _hitBoxOffsetY;
}
