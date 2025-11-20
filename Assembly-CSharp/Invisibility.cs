using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200001A RID: 26
public class Invisibility : MonoBehaviour
{
	// Token: 0x060000BA RID: 186 RVA: 0x00008FC5 File Offset: 0x000071C5
	private void Awake()
	{
		this.ia = base.GetComponent<InstantAbility>();
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00008FD4 File Offset: 0x000071D4
	public void CastInvisibility()
	{
		Player player = PlayerHandler.Get().GetPlayer(this.ia.GetPlayerId());
		player.isInvisible = true;
		player.timeSpentInvisible = Fix.Zero;
		player.timeSinceEnteredAbility = Fix.Zero;
		this.ia.SetCoolDown((Fix)10000L);
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00009028 File Offset: 0x00007228
	public void OnInvisibiltyEnded()
	{
		if (this.ia != null && !this.ia.IsDestroyed)
		{
			this.ia.SetCoolDown(this.cooldown);
		}
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00009058 File Offset: 0x00007258
	public static void SetAlphaBasedOnPlayerInvisibiltyTime(Player player, SpriteRenderer spriteRen)
	{
		if (player == null)
		{
			return;
		}
		if (player.isInvisible)
		{
			if (spriteRen == null)
			{
				return;
			}
			float num = 5f - (float)player.timeSpentInvisible;
			float num2;
			if (num <= 1f)
			{
				num2 = Invisibility.fadeOutAnim.Evaluate(num);
			}
			else
			{
				num2 = Invisibility.fadeOutAnim.Evaluate((float)player.timeSinceEnteredAbility);
			}
			if (GameLobby.isOnlineGame && player.IsLocalPlayer)
			{
				num2 = Mathf.Max(0.2f, num2);
			}
			Color color = spriteRen.color;
			color.a = num2;
			spriteRen.color = color;
			return;
		}
		else
		{
			if (spriteRen == null)
			{
				return;
			}
			Color color2 = spriteRen.color;
			color2.a = 1f;
			spriteRen.color = color2;
			return;
		}
	}

	// Token: 0x04000120 RID: 288
	private Ability ability;

	// Token: 0x04000121 RID: 289
	private InstantAbility ia;

	// Token: 0x04000122 RID: 290
	public Fix cooldown;

	// Token: 0x04000123 RID: 291
	public const int duration = 5;

	// Token: 0x04000124 RID: 292
	private static AnimationCurve fadeOutAnim = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
}
