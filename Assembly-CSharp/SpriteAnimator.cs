using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000036 RID: 54
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteAnimator : MonoUpdatable
{
	// Token: 0x1700000E RID: 14
	// (get) Token: 0x06000165 RID: 357 RVA: 0x0000F1FE File Offset: 0x0000D3FE
	public bool swappedAnimationThisUpdate
	{
		get
		{
			return this.swappedAnim;
		}
	}

	// Token: 0x06000166 RID: 358 RVA: 0x0000F206 File Offset: 0x0000D406
	public override void Init()
	{
	}

	// Token: 0x06000167 RID: 359 RVA: 0x0000F208 File Offset: 0x0000D408
	public void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.currentSpritePos = 0;
		this.currentSpriteIndex = 0;
		this.idHolder = base.GetComponentInParent<IPlayerIdHolder>();
	}

	// Token: 0x06000168 RID: 360 RVA: 0x0000F238 File Offset: 0x0000D438
	public override void UpdateSim(Fix deltaTime)
	{
		if (GameTime.IsTimeStopped())
		{
			if (this.idHolder != null && !this.AlwaysStopDuringTimeStop)
			{
				Player player = PlayerHandler.Get().GetPlayer(this.idHolder.GetPlayerId());
				if (player != null && player.isProtectedFromTimeStop)
				{
					this.UpdateAnimations();
					return;
				}
			}
		}
		else
		{
			this.UpdateAnimations();
		}
	}

	// Token: 0x06000169 RID: 361 RVA: 0x0000F28C File Offset: 0x0000D48C
	public void UpdateAnimations()
	{
		if (this.animType == SpriteAnimator.AnimationType.looped)
		{
			this.loopedAnimation();
			return;
		}
		if (this.animType == SpriteAnimator.AnimationType.speedMapY)
		{
			this.speedBasedAnimation();
			return;
		}
		if (this.animType == SpriteAnimator.AnimationType.speedMapXY)
		{
			this.speedBasedXYAnimation();
			return;
		}
		if (this.animType == SpriteAnimator.AnimationType.rotationMap)
		{
			this.rotationAnimation();
			return;
		}
		if (this.animType == SpriteAnimator.AnimationType.nonlooped2D)
		{
			this.Animation2D();
		}
	}

	// Token: 0x0600016A RID: 362 RVA: 0x0000F2E8 File Offset: 0x0000D4E8
	private void SetFirstFrame(SpriteAnimator.AnimationType type)
	{
		if (this.animType == SpriteAnimator.AnimationType.looped)
		{
			this.spriteRen.sprite = this.currentAnim[0].sprite;
			this.spriteRen.flipX = (this.currentAnim[0].frameDuration < 0);
			return;
		}
		if (this.animType == SpriteAnimator.AnimationType.speedMapY)
		{
			this.speedBasedAnimation();
			return;
		}
		if (this.animType == SpriteAnimator.AnimationType.rotationMap)
		{
			this.rotationAnimation();
			return;
		}
		if (this.animType == SpriteAnimator.AnimationType.nonlooped2D)
		{
			this.spriteRen.sprite = this.animation2D[this.currAnimIndex].animation[this.currentSpriteIndex].sprite;
		}
	}

	// Token: 0x0600016B RID: 363 RVA: 0x0000F394 File Offset: 0x0000D594
	private void rotationAnimation()
	{
		int num = 45;
		Fix y = (this.animatedBody.rotation + (Fix)((long)num)) % (Fix)360L;
		int num2 = 0;
		Fix x = Fix.Zero;
		int i = 0;
		while (i < this.currentAnim.Length)
		{
			x += Fix.Abs((Fix)((long)this.currentAnim[i].frameDuration));
			if (x > y)
			{
				num2 = i - 1;
				if (num2 < 0)
				{
					num2 = this.currentAnim.Length - 1;
					break;
				}
				break;
			}
			else
			{
				i++;
			}
		}
		if (i == this.currentAnim.Length)
		{
			num2 = this.currentAnim.Length - 1;
		}
		this.spriteRen.sprite = this.currentAnim[num2].sprite;
		if (this.currentAnim[num2].frameDuration < 0)
		{
			this.spriteRen.flipY = true;
			return;
		}
		this.spriteRen.flipY = false;
	}

	// Token: 0x0600016C RID: 364 RVA: 0x0000F491 File Offset: 0x0000D691
	public void SkipToSpriteOfIndex(int index)
	{
		this.currentSpriteIndex = index;
		this.currentSpritePos = 0;
	}

	// Token: 0x0600016D RID: 365 RVA: 0x0000F4A4 File Offset: 0x0000D6A4
	private void loopedAnimation()
	{
		if (this.currentAnim == null)
		{
			return;
		}
		int num = this.currentSpritePos;
		this.currentSpritePos++;
		this.swappedAnim = false;
		bool flag = false;
		for (int i = this.currentSpriteIndex; i < this.currentAnim.Length; i++)
		{
			int num2 = Math.Abs(this.currentAnim[this.currentSpriteIndex].frameDuration);
			if (this.currentSpritePos <= num2)
			{
				break;
			}
			this.currentSpritePos -= num2;
			this.currentSpriteIndex++;
			if (this.currentSpriteIndex >= this.currentAnim.Length)
			{
				flag = true;
				this.currentSpriteIndex = 0;
				if (this.nextAnim != null)
				{
					this.currentAnim = this.nextAnim;
					this.nextAnim = null;
					this.swappedAnim = true;
				}
			}
		}
		if (!this.callBackOnLastFrame || !flag)
		{
			this.spriteRen.sprite = this.currentAnim[this.currentSpriteIndex].sprite;
			this.spriteRen.flipX = (this.currentAnim[this.currentSpriteIndex].frameDuration < 0);
		}
		if (flag && this.animationSwappedCallBack != null)
		{
			Action action = this.animationSwappedCallBack;
			this.animationSwappedCallBack = null;
			action();
		}
	}

	// Token: 0x0600016E RID: 366 RVA: 0x0000F5E0 File Offset: 0x0000D7E0
	private void speedBasedAnimation()
	{
		this.currAnimIndex = 0;
		Fix y = this.animatedBody.velocity.y;
		VelocityFrame[] array = this.currentVAnim[this.currAnimIndex];
		int num = 0;
		int i;
		for (i = 0; i < array.Length; i++)
		{
			if (y >= array[i].speedFrom && y <= array[i].speedTo)
			{
				num = i;
				break;
			}
		}
		if (y > array[0].speedTo)
		{
			num = 0;
		}
		else if (i >= array.Length)
		{
			this.loopedAnimation();
			return;
		}
		if (num >= array.Length - 1)
		{
			this.spriteRen.sprite = array[array.Length - 1].sprite;
			if (this.animationSwappedCallBack != null)
			{
				this.animationSwappedCallBack();
				return;
			}
		}
		else
		{
			num = Mathf.Min(num, array.Length - 1);
			num = Mathf.Max(num, 0);
			this.spriteRen.sprite = this.currentVAnim[this.currAnimIndex][num].sprite;
		}
	}

	// Token: 0x0600016F RID: 367 RVA: 0x0000F6E2 File Offset: 0x0000D8E2
	public void Setanim2DtargetAnim(int x)
	{
		this.anim2DtargetAnim = x;
	}

	// Token: 0x06000170 RID: 368 RVA: 0x0000F6EC File Offset: 0x0000D8EC
	private void Animation2D()
	{
		if (this.animation2D == null)
		{
			return;
		}
		if (this.currAnimIndex < this.anim2DtargetAnim)
		{
			this.currentSpritePosY++;
			for (int i = this.currAnimIndex; i < this.anim2DtargetAnim; i++)
			{
				int num = Math.Abs(this.animation2D[this.currAnimIndex].frameDuration);
				if (this.currentSpritePosY <= num)
				{
					break;
				}
				this.currentSpritePosY -= num;
				this.currAnimIndex++;
				if (this.currAnimIndex >= this.animation2D.Length)
				{
					this.currAnimIndex = this.animation2D.Length - 1;
				}
			}
		}
		else if (this.currAnimIndex > this.anim2DtargetAnim)
		{
			this.currentSpritePosY++;
			while (this.currAnimIndex > this.anim2DtargetAnim)
			{
				int num2 = Math.Abs(this.animation2D[this.currAnimIndex].frameDuration);
				if (this.currentSpritePosY <= num2)
				{
					break;
				}
				this.currentSpritePosY -= num2;
				this.currAnimIndex--;
				if (this.currAnimIndex >= this.animation2D.Length)
				{
					this.currAnimIndex = this.animation2D.Length - 1;
				}
			}
		}
		if (this.currentSpriteIndex != this.animation2D[this.currAnimIndex].animation.Length - 1)
		{
			this.currentSpritePos++;
		}
		for (int j = this.currentSpriteIndex; j < this.animation2D[this.currAnimIndex].animation.Length; j++)
		{
			int num3 = Math.Abs(this.animation2D[this.currAnimIndex].animation[this.currentSpriteIndex].frameDuration);
			if (this.currentSpritePos <= num3)
			{
				break;
			}
			this.currentSpritePos -= num3;
			this.currentSpriteIndex++;
			if (this.currentSpriteIndex >= this.animation2D[this.currAnimIndex].animation.Length)
			{
				this.currentSpriteIndex = this.animation2D[this.currAnimIndex].animation.Length - 1;
			}
		}
		if (this.animation2D[this.currAnimIndex].frameDuration < 0 || this.animation2D[this.currAnimIndex].animation[this.currentSpriteIndex].frameDuration < 0)
		{
			this.spriteRen.flipX = true;
		}
		else
		{
			this.spriteRen.flipX = false;
		}
		this.spriteRen.sprite = this.animation2D[this.currAnimIndex].animation[this.currentSpriteIndex].sprite;
	}

	// Token: 0x06000171 RID: 369 RVA: 0x0000F9AC File Offset: 0x0000DBAC
	public bool XYAnimIsLeftOfMidPoint()
	{
		return this.currAnimIndex >= this.currentVAnim.Length / 2;
	}

	// Token: 0x06000172 RID: 370 RVA: 0x0000F9C4 File Offset: 0x0000DBC4
	private void speedBasedXYAnimation()
	{
		this.curr2DAnimPos++;
		bool flag = this.curr2DAnimPos >= this.animationSwapTiming;
		Fix x = this.animatedBody.velocity.x;
		if (flag)
		{
			Fix y = this.minXSpeed;
			for (int i = 0; i < this.XSpeeds.Length; i++)
			{
				if (x >= y && x <= this.XSpeeds[i])
				{
					this.currAnimIndex = i;
					break;
				}
				y = this.XSpeeds[i];
			}
			this.currAnimIndex = Mathf.Min(this.currAnimIndex, this.currentVAnim.Length - 1);
			this.currAnimIndex = Mathf.Max(this.currAnimIndex, 0);
			this.curr2DAnimPos = 0;
		}
		Fix y2 = this.animatedBody.velocity.y;
		VelocityFrame[] array = this.currentVAnim[this.currAnimIndex];
		for (int j = 0; j < array.Length; j++)
		{
			if (y2 >= array[j].speedFrom && y2 <= array[j].speedTo)
			{
				this.currentSpriteIndex = j;
				break;
			}
		}
		if (this.currentSpriteIndex >= array.Length - 1)
		{
			this.spriteRen.sprite = array[array.Length - 1].sprite;
			if (this.animationSwappedCallBack != null)
			{
				this.animationSwappedCallBack();
				return;
			}
		}
		else
		{
			this.currentSpriteIndex = Mathf.Min(this.currentSpriteIndex, array.Length - 1);
			this.currentSpriteIndex = Mathf.Max(this.currentSpriteIndex, 0);
			this.spriteRen.sprite = this.currentVAnim[this.currAnimIndex][this.currentSpriteIndex].sprite;
		}
	}

	// Token: 0x06000173 RID: 371 RVA: 0x0000FB7F File Offset: 0x0000DD7F
	public Sprite getCurrentSprite()
	{
		return this.currentAnim[this.currentSpriteIndex].sprite;
	}

	// Token: 0x06000174 RID: 372 RVA: 0x0000FB97 File Offset: 0x0000DD97
	public int getNumberOfPassedSprites()
	{
		return this.currentSpriteIndex + 1;
	}

	// Token: 0x06000175 RID: 373 RVA: 0x0000FBA1 File Offset: 0x0000DDA1
	public int CurrentSpriteIndex()
	{
		return this.currentSpriteIndex;
	}

	// Token: 0x06000176 RID: 374 RVA: 0x0000FBA9 File Offset: 0x0000DDA9
	public SpriteFrame[] GetCurrentAnimation()
	{
		return this.currentAnim;
	}

	// Token: 0x06000177 RID: 375 RVA: 0x0000FBB4 File Offset: 0x0000DDB4
	public void beginAnimation(SpriteFrame[] anim)
	{
		this.animType = SpriteAnimator.AnimationType.looped;
		this.currentSpritePos = 0;
		this.currentSpriteIndex = 0;
		this.currentAnim = anim;
		this.nextAnim = null;
		this.animationSwappedCallBack = null;
		this.callBackOnLastFrame = false;
		this.spriteRen.flipX = false;
		this.SetFirstFrame(SpriteAnimator.AnimationType.looped);
	}

	// Token: 0x06000178 RID: 376 RVA: 0x0000FC05 File Offset: 0x0000DE05
	public void beginAnimThenPlayAnim(SpriteFrame[] anim, SpriteFrame[] anim2, Action OnAnimationSwapped)
	{
		this.animType = SpriteAnimator.AnimationType.looped;
		this.currentSpritePos = 0;
		this.currentSpriteIndex = 0;
		this.currentAnim = anim;
		this.nextAnim = anim2;
		this.spriteRen.flipX = false;
		this.animationSwappedCallBack = OnAnimationSwapped;
		this.SetFirstFrame(SpriteAnimator.AnimationType.looped);
	}

	// Token: 0x06000179 RID: 377 RVA: 0x0000FC44 File Offset: 0x0000DE44
	public void beginAnimThenPlayAnim(SpriteFrame[] anim, SpriteFrame[] anim2)
	{
		this.animType = SpriteAnimator.AnimationType.looped;
		this.currentSpritePos = 0;
		this.currentSpriteIndex = 0;
		this.currentAnim = anim;
		this.nextAnim = anim2;
		this.spriteRen.flipX = false;
		this.animationSwappedCallBack = null;
		this.SetFirstFrame(SpriteAnimator.AnimationType.looped);
	}

	// Token: 0x0600017A RID: 378 RVA: 0x0000FC83 File Offset: 0x0000DE83
	public void beginAnimation(string anim, AnimationData data)
	{
		this.beginAnimation(data.GetAnimation(anim));
	}

	// Token: 0x0600017B RID: 379 RVA: 0x0000FC92 File Offset: 0x0000DE92
	public void beginAnim(SpriteFrame[] anim, Action onAnimationSwapped)
	{
		this.beginAnimation(anim);
		this.animationSwappedCallBack = onAnimationSwapped;
	}

	// Token: 0x0600017C RID: 380 RVA: 0x0000FCA2 File Offset: 0x0000DEA2
	public void beginAnimThenPlayAnim(string anim, string anim2, AnimationData data)
	{
		this.beginAnimThenPlayAnim(data.GetAnimation(anim), data.GetAnimation(anim2));
	}

	// Token: 0x0600017D RID: 381 RVA: 0x0000FCB8 File Offset: 0x0000DEB8
	public void beginAnimThenDoAction(SpriteFrame[] anim, Action action)
	{
		this.beginAnimation(anim);
		this.callBackOnLastFrame = true;
		this.animationSwappedCallBack = action;
	}

	// Token: 0x0600017E RID: 382 RVA: 0x0000FCCF File Offset: 0x0000DECF
	public void beginYSpeedBasedAnimation(VelocityFrame[] anim, SpriteFrame[] endOfAnimLoop, SpeedContainer body)
	{
		this.beginYSpeedBasedAnimation(anim, endOfAnimLoop, null, body);
	}

	// Token: 0x0600017F RID: 383 RVA: 0x0000FCDC File Offset: 0x0000DEDC
	public void beginYSpeedBasedAnimation(VelocityFrame[] anim, SpriteFrame[] endOfAnimLoop, Sprite anticipationFrame, SpeedContainer body)
	{
		this.currentVAnim = new VelocityFrame[][]
		{
			anim
		};
		this.currentSpritePos = 0;
		this.currentSpriteIndex = 0;
		this.currentAnim = endOfAnimLoop;
		this.animType = SpriteAnimator.AnimationType.speedMapY;
		this.animatedBody = body;
		this.spriteRen.flipX = false;
		this.nextAnim = null;
		this.animationSwappedCallBack = null;
		if (anticipationFrame == null)
		{
			this.SetFirstFrame(SpriteAnimator.AnimationType.speedMapY);
			return;
		}
		this.spriteRen.sprite = anticipationFrame;
	}

	// Token: 0x06000180 RID: 384 RVA: 0x0000FD54 File Offset: 0x0000DF54
	public void beginXYSpeedBasedAnimation(VelocityFrame[][] anim2D, Fix[] xSpeeds, Fix minXSpeed, int animationSwapTiming, Sprite anticipationFrame, SpeedContainer body, bool flipX)
	{
		this.currAnimIndex = 0;
		this.currentVAnim = anim2D;
		this.currentSpritePos = 0;
		this.currentSpriteIndex = 0;
		this.currentAnim = null;
		this.animType = SpriteAnimator.AnimationType.speedMapXY;
		this.animatedBody = body;
		this.animationSwappedCallBack = null;
		this.animationSwapTiming = animationSwapTiming;
		this.spriteRen.sprite = anticipationFrame;
		this.spriteRen.flipX = flipX;
		this.minXSpeed = minXSpeed;
		this.XSpeeds = xSpeeds;
	}

	// Token: 0x06000181 RID: 385 RVA: 0x0000FDCC File Offset: 0x0000DFCC
	public void beginImmediateXYSpeedBasedAnimation(VelocityFrame[][] anim2D, Fix[] xSpeeds, Fix minXSpeed, int animationSwapTiming, SpeedContainer body, bool flipX)
	{
		this.currAnimIndex = 0;
		this.currentVAnim = anim2D;
		this.currentSpritePos = 0;
		this.currentSpriteIndex = 0;
		this.currentAnim = null;
		this.animType = SpriteAnimator.AnimationType.speedMapXY;
		this.animatedBody = body;
		this.animationSwappedCallBack = null;
		this.animationSwapTiming = animationSwapTiming;
		this.minXSpeed = minXSpeed;
		this.XSpeeds = xSpeeds;
		this.spriteRen.flipX = flipX;
		this.speedBasedXYAnimation();
	}

	// Token: 0x06000182 RID: 386 RVA: 0x0000FE3C File Offset: 0x0000E03C
	public void beginAnimation2D(Animation2DFrame[] anim2D, int startX, int startY, bool goingRight, int targetYIndex)
	{
		this.animation2D = anim2D;
		this.anim2DGoingRight = goingRight;
		this.anim2DtargetAnim = targetYIndex;
		this.currentSpriteIndex = startX;
		this.currAnimIndex = startY;
		this.currentAnim = null;
		this.animType = SpriteAnimator.AnimationType.nonlooped2D;
		this.nextAnim = null;
		this.animationSwappedCallBack = null;
		this.callBackOnLastFrame = false;
		this.spriteRen.flipX = false;
		this.currentSpritePos = 0;
		this.currentSpritePosY = 0;
		this.SetFirstFrame(SpriteAnimator.AnimationType.nonlooped2D);
	}

	// Token: 0x06000183 RID: 387 RVA: 0x0000FEB2 File Offset: 0x0000E0B2
	public void beginAnimation2D(Animation2DFrame[] anim2D, int startX, int startY, bool goingRight, int targetYIndex, Sprite anticipationFrame)
	{
		this.beginAnimation2D(anim2D, startX, startY, goingRight, targetYIndex);
		this.spriteRen.sprite = anticipationFrame;
	}

	// Token: 0x06000184 RID: 388 RVA: 0x0000FED0 File Offset: 0x0000E0D0
	public void beginRotationAnimation(SpriteFrame[] anim, SpeedContainer body)
	{
		this.currentSpritePos = 0;
		this.currentSpriteIndex = 0;
		this.currentAnim = anim;
		this.nextAnim = null;
		this.animType = SpriteAnimator.AnimationType.rotationMap;
		this.animatedBody = body;
		this.spriteRen.flipX = false;
		this.animationSwappedCallBack = null;
		this.SetFirstFrame(SpriteAnimator.AnimationType.rotationMap);
	}

	// Token: 0x06000185 RID: 389 RVA: 0x0000FF21 File Offset: 0x0000E121
	public void StartChildAnimations(string name)
	{
		this.childAnimationSuffix = name;
	}

	// Token: 0x0400022F RID: 559
	public int defaultFrameDuration = 10;

	// Token: 0x04000230 RID: 560
	private IPlayerIdHolder idHolder;

	// Token: 0x04000231 RID: 561
	private int fps = 60;

	// Token: 0x04000232 RID: 562
	private SpriteFrame[] currentAnim;

	// Token: 0x04000233 RID: 563
	private int currentSpriteIndex;

	// Token: 0x04000234 RID: 564
	[NonSerialized]
	public SpriteRenderer spriteRen;

	// Token: 0x04000235 RID: 565
	private int currentSpritePos;

	// Token: 0x04000236 RID: 566
	private SpriteAnimator.AnimationType animType;

	// Token: 0x04000237 RID: 567
	private SpriteFrame[] nextAnim;

	// Token: 0x04000238 RID: 568
	private bool swappedAnim;

	// Token: 0x04000239 RID: 569
	private Action animationSwappedCallBack;

	// Token: 0x0400023A RID: 570
	private SpeedContainer animatedBody;

	// Token: 0x0400023B RID: 571
	private VelocityFrame[][] currentVAnim;

	// Token: 0x0400023C RID: 572
	private Animation2DFrame[] animation2D;

	// Token: 0x0400023D RID: 573
	private int currentSpritePosY;

	// Token: 0x0400023E RID: 574
	private bool anim2DGoingRight;

	// Token: 0x0400023F RID: 575
	private int anim2DtargetAnim;

	// Token: 0x04000240 RID: 576
	private Fix[] XSpeeds;

	// Token: 0x04000241 RID: 577
	private Fix minXSpeed;

	// Token: 0x04000242 RID: 578
	private int animationSwapTiming;

	// Token: 0x04000243 RID: 579
	private bool callBackOnLastFrame;

	// Token: 0x04000244 RID: 580
	public bool AlwaysStopDuringTimeStop;

	// Token: 0x04000245 RID: 581
	private int curr2DAnimPos;

	// Token: 0x04000246 RID: 582
	private int currAnimIndex;

	// Token: 0x04000247 RID: 583
	[HideInInspector]
	public string childAnimationSuffix;

	// Token: 0x02000183 RID: 387
	public enum AnimationType
	{
		// Token: 0x04000FB0 RID: 4016
		looped,
		// Token: 0x04000FB1 RID: 4017
		speedMapX,
		// Token: 0x04000FB2 RID: 4018
		speedMapY,
		// Token: 0x04000FB3 RID: 4019
		speedMapXY,
		// Token: 0x04000FB4 RID: 4020
		rotationMap,
		// Token: 0x04000FB5 RID: 4021
		nonlooped2D
	}
}
