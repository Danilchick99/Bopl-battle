using System;
using System.Collections.Generic;

// Token: 0x0200003A RID: 58
public class CompositeBody
{
	// Token: 0x060001AC RID: 428 RVA: 0x000109F0 File Offset: 0x0000EBF0
	private CompositeBody()
	{
		this.combinedBody = default(PhysicsBody);
		this.circleIds = new List<int>(10);
		this.boxIds = new List<int>(10);
		this.roundedRectIds = new List<int>(10);
		this.IsDestroyed = false;
	}

	// Token: 0x060001AD RID: 429 RVA: 0x00010A40 File Offset: 0x0000EC40
	public void Reset()
	{
		this.circleIds.Clear();
		this.roundedRectIds.Clear();
		this.boxIds.Clear();
		this.IsDestroyed = true;
		this.position = Vec2.zero;
		this.combinedBody = default(PhysicsBody);
	}

	// Token: 0x060001AE RID: 430 RVA: 0x00010A8C File Offset: 0x0000EC8C
	public int BodyCount()
	{
		return this.boxIds.Count + this.circleIds.Count + this.roundedRectIds.Count;
	}

	// Token: 0x060001AF RID: 431 RVA: 0x00010AB4 File Offset: 0x0000ECB4
	public static CompositeBody CreateNewComposite(List<CompositeBody> composites)
	{
		CompositeBody compositeBody = null;
		for (int i = 0; i < composites.Count; i++)
		{
			if (composites[i].IsDestroyed)
			{
				compositeBody = composites[i];
				compositeBody.IsDestroyed = false;
				return compositeBody;
			}
		}
		if (compositeBody == null)
		{
			compositeBody = new CompositeBody();
			composites.Add(compositeBody);
		}
		return compositeBody;
	}

	// Token: 0x04000262 RID: 610
	public PhysicsBody combinedBody;

	// Token: 0x04000263 RID: 611
	public Vec2 position;

	// Token: 0x04000264 RID: 612
	public List<int> circleIds;

	// Token: 0x04000265 RID: 613
	public List<int> boxIds;

	// Token: 0x04000266 RID: 614
	public List<int> roundedRectIds;

	// Token: 0x04000267 RID: 615
	public bool IsDestroyed;
}
