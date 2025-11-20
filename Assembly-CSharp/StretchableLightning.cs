using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000083 RID: 131
public class StretchableLightning : MonoUpdatable, IPlayerIdHolder
{
	// Token: 0x06000515 RID: 1301 RVA: 0x0003C1DC File Offset: 0x0003A3DC
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
	}

	// Token: 0x06000516 RID: 1302 RVA: 0x0003C1E4 File Offset: 0x0003A3E4
	public override void Init()
	{
	}

	// Token: 0x06000517 RID: 1303 RVA: 0x0003C1E8 File Offset: 0x0003A3E8
	public void InitLightning(int id)
	{
		this.id = id;
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.timePassed = Fix.Zero;
		if (base.transform.childCount > 0)
		{
			this.childSpriteRen = base.transform.GetChild(0).GetComponent<SpriteRenderer>();
			this.childLightning = base.transform.GetChild(0).GetComponent<StretchableLightning>();
			this.hitbox = base.GetComponent<DPhysicsBox>();
			if (this.childLightning != null)
			{
				this.childLightning.InitLightning(id);
				this.childSpriteAnime = base.transform.GetChild(0).GetComponent<SpriteAnimator>();
			}
		}
		this.spriteAnim = base.GetComponent<SpriteAnimator>();
		this.spriteAnim.beginAnimation(this.animData.GetAnimation(this.AnimationToPlay));
		this.Update();
	}

	// Token: 0x06000518 RID: 1304 RVA: 0x0003C2BC File Offset: 0x0003A4BC
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (this.spriteRen != null && this.childSpriteRen != null && this.hitbox != null && this.hitbox.enabled)
		{
			this.timePassed += GameTime.FixedDeltaTime(this.id, simDeltaTime);
			if (this.timePassed > this.flickerPeriod)
			{
				this.spriteAnim.beginAnimThenDoAction(this.animData.GetAnimation("flicker"), new Action(this.UnFlicker));
				this.hitbox.enabled = false;
				this.childSpriteRen.enabled = false;
			}
		}
	}

	// Token: 0x06000519 RID: 1305 RVA: 0x0003C378 File Offset: 0x0003A578
	private void UnFlicker()
	{
		this.timePassed = Fix.Zero;
		this.spriteAnim.beginAnimation(this.animData.GetAnimation(this.AnimationToPlay));
		this.childSpriteAnime.beginAnimation(this.animData.GetAnimation(this.childLightning.AnimationToPlay));
		this.hitbox.enabled = true;
		this.childSpriteRen.enabled = true;
	}

	// Token: 0x0600051A RID: 1306 RVA: 0x0003C3E8 File Offset: 0x0003A5E8
	public void Update()
	{
		if (this.spriteRen.sprite == null)
		{
			return;
		}
		float value = this.spriteRen.sprite.textureRect.min.y / (float)this.spriteRen.sprite.texture.height;
		float value2 = this.spriteRen.sprite.textureRect.max.y / (float)this.spriteRen.sprite.texture.height;
		this.spriteRen.material.SetFloat("_Scale", base.transform.lossyScale.x);
		this.spriteRen.material.SetFloat("_UVYMin", value);
		this.spriteRen.material.SetFloat("_UVYMax", value2);
	}

	// Token: 0x0600051B RID: 1307 RVA: 0x0003C4C4 File Offset: 0x0003A6C4
	public void SetPlayerId(int id)
	{
		this.id = id;
	}

	// Token: 0x0600051C RID: 1308 RVA: 0x0003C4CD File Offset: 0x0003A6CD
	public int GetPlayerId()
	{
		return this.id;
	}

	// Token: 0x0600051D RID: 1309 RVA: 0x0003C4D5 File Offset: 0x0003A6D5
	public Material GetPlayerMaterial()
	{
		return null;
	}

	// Token: 0x0400066C RID: 1644
	private SpriteRenderer spriteRen;

	// Token: 0x0400066D RID: 1645
	private SpriteRenderer childSpriteRen;

	// Token: 0x0400066E RID: 1646
	private StretchableLightning childLightning;

	// Token: 0x0400066F RID: 1647
	private DPhysicsBox hitbox;

	// Token: 0x04000670 RID: 1648
	private SpriteAnimator spriteAnim;

	// Token: 0x04000671 RID: 1649
	private SpriteAnimator childSpriteAnime;

	// Token: 0x04000672 RID: 1650
	public string AnimationToPlay;

	// Token: 0x04000673 RID: 1651
	public AnimationData animData;

	// Token: 0x04000674 RID: 1652
	public Fix flickerPeriod;

	// Token: 0x04000675 RID: 1653
	private Fix timePassed;

	// Token: 0x04000676 RID: 1654
	private int id;
}
