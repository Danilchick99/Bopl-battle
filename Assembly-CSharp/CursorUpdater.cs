using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x02000095 RID: 149
public class CursorUpdater : MonoBehaviour
{
	// Token: 0x060005BD RID: 1469 RVA: 0x00040B34 File Offset: 0x0003ED34
	private void Awake()
	{
		CursorUpdater.selfRef = this;
	}

	// Token: 0x060005BE RID: 1470 RVA: 0x00040B3C File Offset: 0x0003ED3C
	private void Start()
	{
		this.initialize();
	}

	// Token: 0x060005BF RID: 1471 RVA: 0x00040B44 File Offset: 0x0003ED44
	private void initialize()
	{
		if (this.alwaysHideCursorInstead)
		{
			Cursor.SetCursor(null, Vector2.one / 2f, CursorMode.Auto);
			Cursor.visible = false;
			return;
		}
		if (!Cursor.visible)
		{
			Cursor.visible = true;
		}
		PlayerInput[] array = UnityEngine.Object.FindObjectsOfType<PlayerInput>();
		if (array.Length == 0)
		{
			this.SetCursor(this.defaultCursorColor);
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].currentControlScheme.Equals("KeyboardAndMouse"))
			{
				int claimerId = array[i].GetComponent<InputUpdater>().GetClaimerId();
				Player player = PlayerHandler.Get().GetPlayer(claimerId);
				if (player != null)
				{
					Color color = player.Color.GetColor("_ShadowColor");
					this.SetCursor(color);
				}
				return;
			}
		}
	}

	// Token: 0x060005C0 RID: 1472 RVA: 0x00040BF4 File Offset: 0x0003EDF4
	public void SetCursor(Color CursorColor)
	{
		Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
		Color[] pixels = this.originalTexture.GetPixels(0, 0, this.originalTexture.width, this.originalTexture.height);
		for (int i = 0; i < pixels.Length; i++)
		{
			float a = pixels[i].a;
			pixels[i] = Color.Lerp(Color.black, CursorColor, pixels[i].g);
			pixels[i].a = a;
		}
		this.CursorBufferTexture.SetPixels(0, 0, this.originalTexture.width, this.originalTexture.height, pixels);
		this.CursorBufferTexture.Apply(false, false);
		Cursor.SetCursor(this.CursorBufferTexture, Vector2.zero, CursorMode.Auto);
	}

	// Token: 0x04000751 RID: 1873
	public Texture2D originalTexture;

	// Token: 0x04000752 RID: 1874
	public Texture2D CursorBufferTexture;

	// Token: 0x04000753 RID: 1875
	public bool alwaysHideCursorInstead;

	// Token: 0x04000754 RID: 1876
	public Color defaultCursorColor;

	// Token: 0x04000755 RID: 1877
	public static CursorUpdater selfRef;

	// Token: 0x04000756 RID: 1878
	private Texture2D tempTexture;

	// Token: 0x04000757 RID: 1879
	private Texture texNative;
}
