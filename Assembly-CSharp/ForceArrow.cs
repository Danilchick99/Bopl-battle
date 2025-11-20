using System;
using UnityEngine;

// Token: 0x0200009E RID: 158
public class ForceArrow : MonoBehaviour
{
	// Token: 0x060005F8 RID: 1528 RVA: 0x00042274 File Offset: 0x00040474
	private void Awake()
	{
		this.triangleStartPos = this.Triangle.transform.position;
		this.RectangleStartPos = this.rectangle.transform.position;
		this.oScaleTriangle = this.Triangle.transform.localScale;
		this.oScaleRectangle = this.rectangle.transform.localScale;
	}

	// Token: 0x060005F9 RID: 1529 RVA: 0x000422DC File Offset: 0x000404DC
	public void SetForce(Vector2 force)
	{
		force *= this.forceMultiplier;
		float magnitude = force.magnitude;
		if (magnitude < this.minLength)
		{
			this.rectangle.enabled = false;
			this.Triangle.enabled = false;
		}
		else if (!this.rectangle.enabled)
		{
			this.rectangle.enabled = true;
			this.Triangle.enabled = true;
		}
		float x = 1f / base.transform.parent.localScale.x;
		float y = 1f / base.transform.parent.localScale.y;
		base.transform.localScale = new Vector3(x, y, 1f);
		this.Triangle.transform.localPosition = new Vector3(this.Triangle.transform.localPosition.x, magnitude - 0.2f, 0f);
		this.rectangle.transform.localScale = new Vector3(this.oScaleRectangle.x, magnitude, 1f);
		if (magnitude != 0f)
		{
			base.transform.rotation = Quaternion.FromToRotation(Vector3.up, force / magnitude);
		}
	}

	// Token: 0x040007A6 RID: 1958
	public SpriteRenderer rectangle;

	// Token: 0x040007A7 RID: 1959
	public SpriteRenderer Triangle;

	// Token: 0x040007A8 RID: 1960
	public float forceMultiplier = 0.1f;

	// Token: 0x040007A9 RID: 1961
	private Vector3 triangleStartPos;

	// Token: 0x040007AA RID: 1962
	private Vector3 RectangleStartPos;

	// Token: 0x040007AB RID: 1963
	public float minLength = 1f;

	// Token: 0x040007AC RID: 1964
	private Vector3 oScaleTriangle;

	// Token: 0x040007AD RID: 1965
	private Vector3 oScaleRectangle;
}
