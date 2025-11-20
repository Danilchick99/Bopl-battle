using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000B0 RID: 176
public class ManualPlayerController : MonoBehaviour
{
	// Token: 0x06000674 RID: 1652 RVA: 0x0004490C File Offset: 0x00042B0C
	private void Awake()
	{
		if (this.player == null)
		{
			this.player = PlayerHandler.Get().GetPlayer(this.PlayerId);
		}
	}

	// Token: 0x06000675 RID: 1653 RVA: 0x0004492C File Offset: 0x00042B2C
	private void Update()
	{
		if (this.player == null)
		{
			this.player = PlayerHandler.Get().GetPlayer(this.PlayerId);
		}
		if (this.player != null)
		{
			Vec2 v = new Vec2((Fix)this.xInput, (Fix)this.yInput);
			if (this.runBackAndForth)
			{
				if (Time.timeSinceLevelLoad % this.oscillationSpeed < this.oscillationSpeed / 2f)
				{
					v.x = Fix.One;
				}
				else
				{
					v.x = -Fix.One;
				}
			}
			this.player.ForceSetInputProfile(this.Start, this.Select, this.jump, this.Ability1, this.Ability2, this.Ability3, Player.InputProfile.JoyStickAngleByteFromVector(v), this.w, this.a, this.s, this.d);
		}
		if (this.RESET_EVERY_FRAME)
		{
			this.ResetProperties();
		}
	}

	// Token: 0x06000676 RID: 1654 RVA: 0x00044A1C File Offset: 0x00042C1C
	private void ResetProperties()
	{
		this.jump = false;
		this.Ability1 = false;
		this.Ability2 = false;
		this.Ability3 = false;
		this.xInput = 0f;
		this.yInput = 0f;
		this.Select = false;
		this.Start = false;
	}

	// Token: 0x04000814 RID: 2068
	public int PlayerId = 1;

	// Token: 0x04000815 RID: 2069
	public bool jump;

	// Token: 0x04000816 RID: 2070
	public bool Ability1;

	// Token: 0x04000817 RID: 2071
	public bool Ability2;

	// Token: 0x04000818 RID: 2072
	public bool Ability3;

	// Token: 0x04000819 RID: 2073
	[Range(-1f, 1f)]
	public float xInput;

	// Token: 0x0400081A RID: 2074
	[Range(-1f, 1f)]
	public float yInput;

	// Token: 0x0400081B RID: 2075
	public bool Start;

	// Token: 0x0400081C RID: 2076
	public bool Select;

	// Token: 0x0400081D RID: 2077
	public bool w;

	// Token: 0x0400081E RID: 2078
	public bool a;

	// Token: 0x0400081F RID: 2079
	public bool s;

	// Token: 0x04000820 RID: 2080
	public bool d;

	// Token: 0x04000821 RID: 2081
	public bool RESET_EVERY_FRAME;

	// Token: 0x04000822 RID: 2082
	public bool runBackAndForth;

	// Token: 0x04000823 RID: 2083
	public float oscillationSpeed = 2f;

	// Token: 0x04000824 RID: 2084
	private Player player;
}
