using System;
using UnityEngine;

// Token: 0x02000008 RID: 8
public class BeamEffect : MonoBehaviour
{
	// Token: 0x06000030 RID: 48 RVA: 0x00004702 File Offset: 0x00002902
	private void Awake()
	{
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000031 RID: 49 RVA: 0x00004704 File Offset: 0x00002904
	public Color redCol
	{
		get
		{
			return this.red.color;
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000032 RID: 50 RVA: 0x00004711 File Offset: 0x00002911
	public Color orangeCol
	{
		get
		{
			return this.orange.color;
		}
	}

	// Token: 0x06000033 RID: 51 RVA: 0x0000471E File Offset: 0x0000291E
	public void Init()
	{
		this.framesAlive = 0;
		this.particleFlareBOT.Stop();
		this.particleFlareTOP.Stop();
		this.particleFlareBOT.Clear();
		this.particleFlareTOP.Clear();
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00004754 File Offset: 0x00002954
	public void SetColors(DetPhysics.BeamColors colors)
	{
		if (this.orange.color != colors.orange)
		{
			this.Init();
		}
		this.white.color = colors.white;
		this.orange.color = colors.orange;
		this.yellow.color = colors.yellow;
		this.red.color = colors.red;
		this.additiveGlow.color = colors.red;
		this.particleFlareTOP.main.startColor = colors.orange;
		this.particleFlareBOT.main.startColor = colors.orange;
	}

	// Token: 0x06000035 RID: 53 RVA: 0x00004810 File Offset: 0x00002A10
	private void LateUpdate()
	{
		float num = this.whiteScale.Evaluate(Time.timeSinceLevelLoad);
		float y = this.white.transform.localScale.y + num - this.prevOffset;
		float y2 = this.yellow.transform.localScale.y + num - this.prevOffset;
		this.prevOffset = num;
		this.white.transform.localScale = new Vector3(this.beamLength, y);
		this.yellow.transform.localScale = new Vector3(this.beamLength, y2);
		this.orange.transform.localScale = new Vector3(this.beamLength + 2.8f, this.orange.transform.localScale.y);
		this.red.transform.localScale = new Vector3(this.beamLength, this.red.transform.localScale.y);
		this.additiveGlow.transform.localScale = new Vector3(this.white.transform.localScale.x, this.additiveGlow.transform.localScale.y, 1f);
		this.white.material.SetFloat("_Scale", this.white.transform.localScale.x);
		this.orange.material.SetFloat("_Scale", this.orange.transform.localScale.x);
		this.yellow.material.SetFloat("_Scale", this.yellow.transform.localScale.x);
		this.red.material.SetFloat("_Scale", this.red.transform.localScale.x);
		this.additiveGlow.material.SetFloat("_Scale", this.additiveGlow.transform.localScale.x);
		if (this.auraMultiplier >= 1f)
		{
			this.white.material.SetFloat("_Aura", this.whiteAura.Evaluate(Time.timeSinceLevelLoad) * this.auraMultiplier);
			this.orange.material.SetFloat("_Aura", this.orangeBaseAura * this.auraMultiplier);
			this.yellow.material.SetFloat("_Aura", this.yellowBaseAura * this.auraMultiplier);
		}
		else
		{
			this.white.material.SetFloat("_Aura", 0f);
			this.orange.material.SetFloat("_Aura", 0f);
			this.yellow.material.SetFloat("_Aura", 0f);
		}
		this.red.material.SetFloat("_NoiseFreq", this.auraMultiplier);
		this.additiveGlow.material.SetFloat("_Aura", this.additiveBaseAura * this.auraMultiplier);
		if (this.framesAlive > 1)
		{
			ParticleSystem.MainModule main = this.particleFlareBOT.main;
			float y3 = base.transform.localScale.y;
			main.startSizeX = 4f * y3;
			main.startSizeY = 4f * y3;
			ParticleSystem.MainModule main2 = this.particleFlareTOP.main;
			float y4 = base.transform.localScale.y;
			main2.startSizeX = 4f * y4;
			main2.startSizeY = 4f * y4;
			if (this.beamLength < 8f && this.particleFlareTOP.isPlaying)
			{
				this.particleFlareTOP.Stop();
			}
			if (this.beamLength >= 8f && !this.particleFlareTOP.isPlaying)
			{
				this.particleFlareTOP.Play();
			}
			if (this.beamLength < 8f && this.particleFlareBOT.isPlaying)
			{
				this.particleFlareBOT.Stop();
			}
			if (this.beamLength >= 8f && !this.particleFlareBOT.isPlaying)
			{
				this.particleFlareBOT.Play();
			}
		}
		this.additiveGlow.enabled = (this.beamLength > 2f);
		this.framesAlive++;
	}

	// Token: 0x0400005B RID: 91
	public SpriteRenderer white;

	// Token: 0x0400005C RID: 92
	public SpriteRenderer yellow;

	// Token: 0x0400005D RID: 93
	public SpriteRenderer orange;

	// Token: 0x0400005E RID: 94
	public SpriteRenderer red;

	// Token: 0x0400005F RID: 95
	public SpriteRenderer additiveGlow;

	// Token: 0x04000060 RID: 96
	public AnimationCurve whiteScale;

	// Token: 0x04000061 RID: 97
	public AnimationCurve whiteAura;

	// Token: 0x04000062 RID: 98
	public ParticleSystem particleFlareTOP;

	// Token: 0x04000063 RID: 99
	public ParticleSystem particleFlareBOT;

	// Token: 0x04000064 RID: 100
	public float beamLength;

	// Token: 0x04000065 RID: 101
	private float prevOffset;

	// Token: 0x04000066 RID: 102
	public float particleRadiusScaling;

	// Token: 0x04000067 RID: 103
	public float particleRadiusOffset;

	// Token: 0x04000068 RID: 104
	public float whiteBaseAura;

	// Token: 0x04000069 RID: 105
	public float orangeBaseAura;

	// Token: 0x0400006A RID: 106
	public float yellowBaseAura;

	// Token: 0x0400006B RID: 107
	public float redBaseAura;

	// Token: 0x0400006C RID: 108
	public float additiveBaseAura;

	// Token: 0x0400006D RID: 109
	public float auraMultiplier = 1f;

	// Token: 0x0400006E RID: 110
	private int framesAlive;
}
