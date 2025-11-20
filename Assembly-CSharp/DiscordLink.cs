using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200000E RID: 14
public class DiscordLink : MonoBehaviour
{
	// Token: 0x0600004F RID: 79 RVA: 0x0000506E File Offset: 0x0000326E
	private void Awake()
	{
		this.image = base.GetComponent<Image>();
	}

	// Token: 0x06000050 RID: 80 RVA: 0x0000507C File Offset: 0x0000327C
	private void Update()
	{
	}

	// Token: 0x06000051 RID: 81 RVA: 0x0000507E File Offset: 0x0000327E
	public void OnHoverEnter()
	{
		this.image.color = this.hoverColor;
	}

	// Token: 0x06000052 RID: 82 RVA: 0x00005091 File Offset: 0x00003291
	public void OnHoverExit()
	{
		this.image.color = this.normalColor;
	}

	// Token: 0x06000053 RID: 83 RVA: 0x000050A4 File Offset: 0x000032A4
	public void OnClick()
	{
		Application.OpenURL("https://discord.gg/JRFXKWsTRW");
	}

	// Token: 0x04000085 RID: 133
	public Color normalColor;

	// Token: 0x04000086 RID: 134
	public Color hoverColor;

	// Token: 0x04000087 RID: 135
	public AnimationCurve scaleAnim;

	// Token: 0x04000088 RID: 136
	private Image image;
}
