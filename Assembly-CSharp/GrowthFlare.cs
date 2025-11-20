using System;
using UnityEngine;

// Token: 0x02000065 RID: 101
public class GrowthFlare : MonoBehaviour
{
	// Token: 0x060003EF RID: 1007 RVA: 0x0002BE1F File Offset: 0x0002A01F
	private void Awake()
	{
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.startOpacity = this.spriteRen.color.a;
	}

	// Token: 0x060003F0 RID: 1008 RVA: 0x0002BE44 File Offset: 0x0002A044
	public void Init(SpriteRenderer tar)
	{
		this.target = tar;
		Vector2 pivot = this.target.sprite.pivot;
		pivot.x /= this.target.sprite.bounds.size.x * this.target.sprite.pixelsPerUnit;
		pivot.y /= this.target.sprite.bounds.size.y * this.target.sprite.pixelsPerUnit;
		Vector2 v = new Vector2(0.5f, 0.5f) - pivot;
		v.x *= this.target.sprite.bounds.size.x * this.target.transform.localScale.x;
		v.y *= this.target.sprite.bounds.size.y * this.target.transform.localScale.y;
		base.transform.position = this.target.transform.position + v;
		base.transform.rotation = this.target.transform.rotation;
		this.timePassed = 0f;
		base.gameObject.SetActive(true);
		this.resizable = tar.GetComponent<ResizablePlatform>();
	}

	// Token: 0x060003F1 RID: 1009 RVA: 0x0002BFD4 File Offset: 0x0002A1D4
	private void Update()
	{
		if (this.target == null)
		{
			base.gameObject.SetActive(false);
			return;
		}
		Vector2 pivot = this.target.sprite.pivot;
		pivot.x /= this.target.sprite.bounds.size.x * this.target.sprite.pixelsPerUnit;
		pivot.y /= this.target.sprite.bounds.size.y * this.target.sprite.pixelsPerUnit;
		Vector2 v = new Vector2(0.5f, 0.5f) - pivot;
		v.x *= this.target.sprite.bounds.size.x * this.target.transform.localScale.x;
		v.y *= this.target.sprite.bounds.size.y * this.target.transform.localScale.y;
		base.transform.position = this.target.transform.position + this.target.transform.rotation * v;
		base.transform.rotation = this.target.transform.rotation;
		float x = this.target.sprite.bounds.size.x * this.target.transform.localScale.x * this.flareSize;
		float y = this.target.sprite.bounds.size.y * this.target.transform.localScale.y * this.flareSize;
		if (this.resizable)
		{
			Vec2 vec = this.resizable.RectangleApproximation();
			x = (float)vec.x * this.flareSize * 2.5f;
			y = (float)vec.y * this.flareSize * 2.5f;
		}
		base.transform.localScale = new Vector3(x, y, 1f);
		this.timePassed += Time.deltaTime * (float)GameTime.PlayerTimeScale;
		if (this.timePassed > this.opacityAnim01.Duration())
		{
			base.gameObject.SetActive(false);
			return;
		}
		float num = this.opacityAnim01.Evaluate(this.timePassed);
		this.spriteRen.color = new Color(this.spriteRen.color.r, this.spriteRen.color.g, this.spriteRen.color.b, num * this.startOpacity);
	}

	// Token: 0x04000448 RID: 1096
	public AnimationCurve opacityAnim01;

	// Token: 0x04000449 RID: 1097
	public float flareSize = 1f;

	// Token: 0x0400044A RID: 1098
	private SpriteRenderer target;

	// Token: 0x0400044B RID: 1099
	private float timePassed;

	// Token: 0x0400044C RID: 1100
	private SpriteRenderer spriteRen;

	// Token: 0x0400044D RID: 1101
	private float startOpacity;

	// Token: 0x0400044E RID: 1102
	private ResizablePlatform resizable;
}
