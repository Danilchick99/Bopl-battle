using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000E3 RID: 227
[RequireComponent(typeof(PlayerBody), typeof(PlayerPhysics))]
public class SlimeController : MonoUpdatable, IPlayerIdHolder, ICollisionCallback
{
	// Token: 0x0600084C RID: 2124 RVA: 0x00054811 File Offset: 0x00052A11
	public SlimeController.State getCurrentState()
	{
		return this.currentState;
	}

	// Token: 0x0600084D RID: 2125 RVA: 0x00054819 File Offset: 0x00052A19
	public int GetPlayerId()
	{
		return this.playerNumber;
	}

	// Token: 0x0600084E RID: 2126 RVA: 0x00054821 File Offset: 0x00052A21
	public Material GetPlayerMaterial()
	{
		return this.spriteRen.material;
	}

	// Token: 0x0600084F RID: 2127 RVA: 0x0005482E File Offset: 0x00052A2E
	public SpriteRenderer GetPlayerSprite()
	{
		return this.spriteRen;
	}

	// Token: 0x06000850 RID: 2128 RVA: 0x00054838 File Offset: 0x00052A38
	private void onEnterAbility()
	{
		this.isInAbility = true;
		PlayerHandler.Get().GetPlayer(this.playerNumber).timeSinceEnteredAbility = Fix.Zero;
		this.wasInvisibileWhenEnteredAbility = PlayerHandler.Get().GetPlayer(this.playerNumber).isInvisible;
		base.gameObject.SetActive(false);
	}

	// Token: 0x06000851 RID: 2129 RVA: 0x00054890 File Offset: 0x00052A90
	private void onExitAbility(AbilityExitInfo exitInfo)
	{
		if (base.gameObject == null)
		{
			return;
		}
		base.gameObject.SetActive(true);
		PlayerHandler.Get().GetPlayer(this.playerNumber).timeSinceEnteredAbility = Fix.Zero;
		if (this.wasInvisibileWhenEnteredAbility && !PlayerHandler.Get().GetPlayer(this.playerNumber).isInvisible)
		{
			this.invisibiltyEnded();
		}
		Player player = PlayerHandler.Get().GetPlayer(this.playerNumber);
		this.hurtBox.Scale = player.Scale;
		player.InSparkShot = false;
		player.InMachoThrow = false;
		player.InPlatformTransform = false;
		if (exitInfo.ropeAttachment != null)
		{
			this.body.ropeBody = exitInfo.ropeAttachment;
			this.body.topAttachment = exitInfo.topAttachment;
		}
		if (exitInfo.isDead)
		{
			this.body.position = exitInfo.position;
			base.transform.position = (Vector3)exitInfo.position;
			this.playerCollision.killPlayer(exitInfo.killerId, false, false, exitInfo.causeOfDeath);
			this.isInAbility = false;
			return;
		}
		if (exitInfo.isFacingRight != this.flipTrans.facingRight())
		{
			this.flipTrans.flipFacing();
		}
		this.playerPhysics.SyncPhysicsTo(exitInfo);
		if (this.playerPhysics.IsGrounded())
		{
			if (exitInfo.enterTurn)
			{
				this.EnterStop();
			}
			else
			{
				this.EnterIdle();
			}
			if (exitInfo.justlanded)
			{
				this.attachToGround(exitInfo.currentlyAttachedGround);
			}
			if (exitInfo.enterJump)
			{
				this.Jump();
			}
		}
		else
		{
			this.EnterFall(exitInfo.lastSprite);
		}
		this.hurtBox.UpdatePhysicsPositions();
		for (int i = 0; i < this.abilities.Count; i++)
		{
			if (!(this.abilities[i] == null) && !this.abilities[i].IsDestroyed)
			{
				this.AbilityReadyIndicators[i].gameObject.SetActive(true);
				this.AbilityReadyIndicators[i].InstantlySyncTransform();
			}
		}
		this.isInAbility = false;
	}

	// Token: 0x06000852 RID: 2130 RVA: 0x00054A98 File Offset: 0x00052C98
	private void EnterFall(Sprite lastSprite)
	{
		this.AlignTransformAir();
		this.body.rotation = Fix.Zero;
		base.transform.rotation = Quaternion.identity;
		this.currentState = SlimeController.State.fall;
		this.animationSpeedContainer.UpdateWithBody(this.body);
		this.bodyAnimator.beginYSpeedBasedAnimation(this.animData.GetVelocityMap("fallLeft"), this.animData.GetAnimation("fallLeftLoop"), lastSprite, this.animationSpeedContainer);
		this.playerPhysics.VelocityBasedRaycasts(true, Updater.standardFixedDeltaTime);
	}

	// Token: 0x170000BB RID: 187
	// (get) Token: 0x06000853 RID: 2131 RVA: 0x00054B27 File Offset: 0x00052D27
	public NamedSpriteList abilityIcons
	{
		get
		{
			if (!(this.abilityIconsFull.sprites[3].associatedGameObject == null))
			{
				return this.abilityIconsFull;
			}
			return this.abilityIconsDemo;
		}
	}

	// Token: 0x06000854 RID: 2132 RVA: 0x00054B54 File Offset: 0x00052D54
	public void DropAbilities()
	{
		if (!GameSession.IsInitialized() || GameSessionHandler.HasGameEnded() || this.abilities.Count <= 0)
		{
			return;
		}
		PlayerHandler.Get().GetPlayer(this.playerNumber);
		for (int i = 0; i < this.AbilityReadyIndicators.Length; i++)
		{
			if (this.AbilityReadyIndicators[i] != null)
			{
				this.AbilityReadyIndicators[i].InstantlySyncTransform();
			}
		}
		int num = Settings.Get().NumberOfAbilities - 1;
		while (num >= 0 && (num >= this.AbilityReadyIndicators.Length || this.AbilityReadyIndicators[num] == null))
		{
			num--;
		}
		if (num < 0)
		{
			return;
		}
		Vec2 launchDirection = Vec2.NormalizedSafe(Vec2.up + new Vec2(Updater.RandomFix((Fix)(-0.3f), (Fix)0.3f), (Fix)0L));
		Sprite primarySprite = this.AbilityReadyIndicators[num].GetPrimarySprite();
		int num2 = this.abilityIconsFull.IndexOf(primarySprite);
		if (num2 == -1)
		{
			return;
		}
		DynamicAbilityPickup dynamicAbilityPickup = FixTransform.InstantiateFixed<DynamicAbilityPickup>(this.abilityPickupPrefab, this.body.position);
		NamedSprite namedSprite = this.abilityIconsFull.sprites[num2];
		if (namedSprite.associatedGameObject == null)
		{
			namedSprite = this.abilityIconsDemo.sprites[this.abilityIconsDemo.IndexOf(primarySprite)];
		}
		dynamicAbilityPickup.InitPickup(namedSprite.associatedGameObject, primarySprite, launchDirection);
	}

	// Token: 0x06000855 RID: 2133 RVA: 0x00054CB5 File Offset: 0x00052EB5
	public Vec2 GetPos()
	{
		return this.body.position;
	}

	// Token: 0x170000BC RID: 188
	// (get) Token: 0x06000856 RID: 2134 RVA: 0x00054CC2 File Offset: 0x00052EC2
	public int NextAbiltityToChangeOnPickup
	{
		get
		{
			return this.nextAbiltityToChangeOnPickup;
		}
	}

	// Token: 0x06000857 RID: 2135 RVA: 0x00054CCC File Offset: 0x00052ECC
	public void AddAbility(AbilityMonoBehaviour ability, Sprite indicatorSprite, GameObject abilityPrefab = null)
	{
		this.abilities[this.nextAbiltityToChangeOnPickup] = ability;
		this.AbilityReadyIndicators[this.nextAbiltityToChangeOnPickup].SetSprite(indicatorSprite, true);
		this.AbilityReadyIndicators[this.nextAbiltityToChangeOnPickup].ResetAnimation();
		this.abilityCooldownTimers[this.nextAbiltityToChangeOnPickup] = (Fix)100000L;
		if (abilityPrefab != null && abilityPrefab)
		{
			PlayerHandler.Get().GetPlayer(this.playerNumber).Abilities[this.nextAbiltityToChangeOnPickup] = abilityPrefab;
			PlayerHandler.Get().GetPlayer(this.playerNumber).AbilityIcons[this.nextAbiltityToChangeOnPickup] = indicatorSprite;
		}
		this.nextAbiltityToChangeOnPickup = (this.nextAbiltityToChangeOnPickup + 1) % this.abilities.Count;
		AudioManager.Get().Play("abilityPickup");
	}

	// Token: 0x06000858 RID: 2136 RVA: 0x00054DAC File Offset: 0x00052FAC
	public void AddAdditionalAbility(AbilityMonoBehaviour ability, Sprite indicatorSprite, GameObject abilityPrefab)
	{
		if (this.abilities.Count == 3)
		{
			this.abilities[2] = ability;
			PlayerHandler.Get().GetPlayer(this.playerNumber).CurrentAbilities[2] = abilityPrefab;
			this.AbilityReadyIndicators[2].SetSprite(indicatorSprite, true);
			this.AbilityReadyIndicators[2].ResetAnimation();
			this.abilityCooldownTimers[2] = (Fix)100000L;
		}
		else if (this.abilities.Count > 0 && this.AbilityReadyIndicators[0] != null)
		{
			this.abilities.Add(ability);
			PlayerHandler.Get().GetPlayer(this.playerNumber).CurrentAbilities.Add(abilityPrefab);
			int num = this.abilities.Count - 1;
			if (num >= this.AbilityReadyIndicators.Length || this.AbilityReadyIndicators[num] == null)
			{
				GameObject original = this.playerCollision.reviveEffectPrefab.AbilityReadyIndicators[num];
				Player player = PlayerHandler.Get().GetPlayer(this.playerNumber);
				AbilityReadyIndicator[] array = new AbilityReadyIndicator[this.abilities.Count];
				for (int i = 0; i < num; i++)
				{
					array[i] = this.AbilityReadyIndicators[i];
				}
				this.AbilityReadyIndicators = array;
				this.AbilityReadyIndicators[num] = UnityEngine.Object.Instantiate<GameObject>(original).GetComponent<AbilityReadyIndicator>();
				this.AbilityReadyIndicators[num].SetSprite(indicatorSprite, true);
				this.AbilityReadyIndicators[num].Init();
				this.AbilityReadyIndicators[num].SetColor(this.playerCollision.reviveEffectPrefab.teamColors.teamColors[player.Team].fill);
				this.AbilityReadyIndicators[num].GetComponent<FollowTransform>().Leader = base.transform;
			}
			this.AbilityReadyIndicators[num].SetSprite(indicatorSprite, true);
			this.AbilityReadyIndicators[num].ResetAnimation();
			this.abilityCooldownTimers[num] = (Fix)100000L;
			for (int j = 0; j < this.abilities.Count; j++)
			{
				if (this.abilities[j] == null || this.abilities[j].IsDestroyed)
				{
					return;
				}
				this.AbilityReadyIndicators[j].gameObject.SetActive(true);
				this.AbilityReadyIndicators[j].InstantlySyncTransform();
			}
		}
		else
		{
			GameObject gameObject = FixTransform.InstantiateFixed(abilityPrefab, Vec2.zero);
			gameObject.gameObject.SetActive(false);
			this.abilities = new List<AbilityMonoBehaviour>();
			this.abilities.Add(gameObject.GetComponent<AbilityMonoBehaviour>());
			AbilityReadyIndicator[] array2 = new AbilityReadyIndicator[1];
			GameObject original2 = this.playerCollision.reviveEffectPrefab.AbilityReadyIndicators[0];
			Player player2 = PlayerHandler.Get().GetPlayer(this.playerNumber);
			array2[0] = UnityEngine.Object.Instantiate<GameObject>(original2).GetComponent<AbilityReadyIndicator>();
			array2[0].SetSprite(indicatorSprite, true);
			array2[0].Init();
			array2[0].SetColor(this.playerCollision.reviveEffectPrefab.teamColors.teamColors[player2.Team].fill);
			array2[0].GetComponent<FollowTransform>().Leader = base.transform;
			array2[0].gameObject.SetActive(true);
			array2[0].InstantlySyncTransform();
			this.abilityCooldownTimers[0] = (Fix)100L;
			this.AbilityReadyIndicators = array2;
		}
		AudioManager.Get().Play("abilityPickup");
	}

	// Token: 0x06000859 RID: 2137 RVA: 0x0005511E File Offset: 0x0005331E
	public PlayerCollision GetPlayerCollision()
	{
		return this.playerCollision;
	}

	// Token: 0x0600085A RID: 2138 RVA: 0x00055128 File Offset: 0x00053328
	public PlayerCollision GetActivePlayerCollision()
	{
		if (!base.IsDestroyed && base.gameObject.activeInHierarchy)
		{
			return this.playerCollision;
		}
		for (int i = 0; i < this.abilities.Count; i++)
		{
			if (this.abilities[i] != null && !this.abilities[i].IsDestroyed && this.abilities[i].gameObject.activeInHierarchy)
			{
				PlayerCollision playerCollision = this.abilities[i].GetPlayerCollision();
				if (playerCollision != null && !playerCollision.IsDestroyed)
				{
					return playerCollision;
				}
			}
		}
		return null;
	}

	// Token: 0x0600085B RID: 2139 RVA: 0x000551CC File Offset: 0x000533CC
	private void StartFallLoop()
	{
		this.bodyAnimator.beginAnimation(this.animData.GetAnimation("fallLeftLoop"));
	}

	// Token: 0x0600085C RID: 2140 RVA: 0x000551EC File Offset: 0x000533EC
	private void LateUpdate()
	{
		Player player = PlayerHandler.Get().GetPlayer(this.playerNumber);
		if (player == null)
		{
			return;
		}
		Invisibility.SetAlphaBasedOnPlayerInvisibiltyTime(player, this.spriteRen);
		int num = 0;
		while (num < this.AbilityReadyIndicators.Length && num < this.abilities.Count)
		{
			Invisibility.SetAlphaBasedOnPlayerInvisibiltyTime(player, this.AbilityReadyIndicators[num].GetSpriteRen());
			Color color = this.AbilityReadyIndicators[num].GetSpriteRen().color;
			float num2 = (float)this.uncastableAbilityIndicatorAlpha;
			if (color.a > num2 && !this.isAbilityCastable(num))
			{
				color.a = num2;
				this.AbilityReadyIndicators[num].GetSpriteRen().color = color;
			}
			num++;
		}
	}

	// Token: 0x0600085D RID: 2141 RVA: 0x0005529C File Offset: 0x0005349C
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.body = base.GetComponent<PlayerBody>();
		this.animationSpeedContainer = new SpeedContainer();
		this.animationSpeedContainer.UpdateWithBody(this.body);
		this.playerPhysics = base.GetComponent<PlayerPhysics>();
		this.hurtBox = base.GetComponent<IPhysicsCollider>();
		this.hurtBox.RegisterCollisionCallback(this);
		this.playerPhysics.OnAttachedToGround += this.attachToGround;
		this.playerPhysics.OnNoLongerGrounded += this.OnNoLongerGrounded;
		foreach (SpriteRenderer spriteRenderer in base.GetComponentsInChildren<SpriteRenderer>())
		{
			if (spriteRenderer.CompareTag("PlayerSprite"))
			{
				this.spriteRen = spriteRenderer;
				break;
			}
		}
		this.bodyAnimator = base.GetComponentInChildren<SpriteAnimator>();
		this.playerCollision = base.GetComponent<PlayerCollision>();
		this.flipTrans = base.GetComponentInChildren<FlippingTransform>();
		this.currentState = SlimeController.State.fall;
		this.suppressInput = true;
		if (this.abilities == null)
		{
			this.abilities = new List<AbilityMonoBehaviour>(0);
		}
		for (int j = 0; j < this.AbilityReadyIndicators.Length; j++)
		{
			if (this.AbilityReadyIndicators[j].GetSpriteRen() == null)
			{
				this.AbilityReadyIndicators[j].Init();
			}
		}
		this.body.simulated = false;
	}

	// Token: 0x0600085E RID: 2142 RVA: 0x000553E0 File Offset: 0x000535E0
	public override void Init()
	{
		this.nextAbiltityToChangeOnPickup = 0;
		this.abilityCooldownTimers = new Fix[3];
		for (int i = 0; i < this.abilityCooldownTimers.Length; i++)
		{
			this.abilityCooldownTimers[i] = (Fix)(-1.5f);
		}
		if (!this.isAbilitylessClone)
		{
			this.BeforeSpawnInit();
		}
	}

	// Token: 0x0600085F RID: 2143 RVA: 0x00055438 File Offset: 0x00053638
	private void BeforeSpawnInit()
	{
		this.playerPhysics.enabled = false;
		this.suppressInput = true;
		this.body.simulated = false;
		this.body.selfImposedVelocity = Vec2.zero;
		this.body.externalVelocity = Vec2.zero;
		Fix speed = this.playerPhysics.Speed;
		if (this.currentState != SlimeController.State.nothing)
		{
			this.hurtBox.enabled = true;
			this.bodyAnimator.beginAnimThenDoAction(this.animData.GetAnimation("spawn"), new Action(this.Spawn));
		}
		if (TutorialGameHandler.isInTutorial)
		{
			this.hurtBox.enabled = false;
		}
	}

	// Token: 0x170000BD RID: 189
	// (get) Token: 0x06000860 RID: 2144 RVA: 0x000554DF File Offset: 0x000536DF
	// (set) Token: 0x06000861 RID: 2145 RVA: 0x000554E7 File Offset: 0x000536E7
	public bool HasSpawned
	{
		get
		{
			return this.hasSpawned;
		}
		private set
		{
			this.hasSpawned = value;
		}
	}

	// Token: 0x06000862 RID: 2146 RVA: 0x000554F0 File Offset: 0x000536F0
	public void PopIntoAir(Vec2 dir)
	{
		this.body.selfImposedVelocity = dir * (Fix)1.3 * this.playerPhysics.jumpStrength;
	}

	// Token: 0x06000863 RID: 2147 RVA: 0x00055521 File Offset: 0x00053721
	public Vec2 CurrentNormal()
	{
		if (this.playerPhysics.IsGrounded())
		{
			return this.playerPhysics.getAttachedGround().currentNormal(this.body);
		}
		return Vec2.up;
	}

	// Token: 0x06000864 RID: 2148 RVA: 0x0005554C File Offset: 0x0005374C
	public void Spawn()
	{
		this.playerPhysics.enabled = true;
		this.body.simulated = true;
		this.hurtBox.enabled = true;
		this.playerPhysics.UnGround(true, true);
		this.body.selfImposedVelocity = Vec2.up * this.playerPhysics.jumpStrength * (Fix)0.25f;
		this.suppressInput = false;
		this.hasSpawned = true;
		this.playerCollision.SetInvulnerable(false, 4U);
		Player player = PlayerHandler.Get().GetPlayer(this.playerNumber);
		player.ExtraLife = ReviveStatus.NoRevive;
		player.InSparkShot = false;
		player.InMachoThrow = false;
		player.InPlatformTransform = false;
		for (int i = 0; i < this.abilities.Count; i++)
		{
			this.AbilityReadyIndicators[i].gameObject.SetActive(true);
		}
	}

	// Token: 0x06000865 RID: 2149 RVA: 0x00055628 File Offset: 0x00053828
	public void ReSpawn(Vec2 respawnLocation)
	{
		this.hurtBox.enabled = false;
		this.body.simulated = true;
		this.spriteRen.enabled = true;
		this.body.externalVelocity = Vec2.zero;
		this.body.selfImposedVelocity = Vec2.zero;
		this.body.position = respawnLocation;
		this.currentState = SlimeController.State.fall;
		PlayerHandler.Get().GetPlayer(this.playerNumber).ExtraLife = ReviveStatus.NoRevive;
		this.playerCollision.SetInvulnerable(false, 4U);
		this.BeforeSpawnInit();
	}

	// Token: 0x06000866 RID: 2150 RVA: 0x000556B8 File Offset: 0x000538B8
	public void PrepareToRevive(Vec2 respawnLocation)
	{
		Player player = PlayerHandler.Get().GetPlayer(this.playerNumber);
		player.ExtraLife = ReviveStatus.isbeingRevived;
		this.hurtBox.enabled = false;
		this.playerCollision.SetInvulnerable(true, 4U);
		this.playerPhysics.UnGround(true, true);
		this.currentState = SlimeController.State.nothing;
		this.body.rotation = Fix.Zero;
		this.body.externalVelocity = Vec2.zero;
		this.body.selfImposedVelocity = Vec2.zero;
		this.body.position = respawnLocation;
		this.hasSpawned = false;
		this.playerPhysics.enabled = false;
		this.body.simulated = false;
		this.suppressInput = true;
		this.spriteRen.enabled = false;
		for (int i = 0; i < this.abilities.Count; i++)
		{
			Revive component = this.abilities[i].GetComponent<Revive>();
			if (component != null && player.ReviveInstance != null && component.GetInstanceID() == player.ReviveInstance.GetInstanceID())
			{
				this.abilityCooldownTimers[i] = Fix.Zero;
				break;
			}
		}
		for (int j = 0; j < this.abilities.Count; j++)
		{
			this.AbilityReadyIndicators[j].gameObject.SetActive(false);
		}
	}

	// Token: 0x06000867 RID: 2151 RVA: 0x00055808 File Offset: 0x00053A08
	private void EnterAbility(int abilityIndex, bool useRopeOnOtherPlayer)
	{
		this.playerAbilityInfoPackage = default(PlayerInfo);
		this.playerAbilityInfoPackage.playerToUseRopeOn = this.ropeCastBuffer;
		this.playerAbilityInfoPackage.useRopeOnOtherPlayer = useRopeOnOtherPlayer;
		this.playerAbilityInfoPackage.AbilityButtonUsedIndex012 = abilityIndex;
		this.playerAbilityInfoPackage.groundedSpeed = this.playerPhysics.groundedSpeed;
		this.playerAbilityInfoPackage.isGrounded = this.playerPhysics.IsGrounded();
		this.playerAbilityInfoPackage.playerId = this.playerNumber;
		this.playerAbilityInfoPackage.playerMaterial = this.GetPlayerMaterial();
		this.playerAbilityInfoPackage.position = this.body.position;
		this.playerAbilityInfoPackage.EntrySprite = this.spriteRen.sprite;
		this.playerAbilityInfoPackage.radius = this.playerPhysics.radius;
		this.playerAbilityInfoPackage.forwardsVector = (this.playerPhysics.IsGrounded() ? this.playerPhysics.getAttachedGround().forwardsDirection(this.body) : (Vec2.right * (this.isFacingRight() ? ((Fix)1L) : ((Fix)(-1L)))));
		this.playerAbilityInfoPackage.slimeController = this;
		this.playerAbilityInfoPackage.externalVelocity = this.body.externalVelocity;
		this.playerAbilityInfoPackage.selfImposedVelocity = (this.playerPhysics.IsGrounded() ? (this.playerPhysics.groundedSpeed * this.playerAbilityInfoPackage.forwardsVector) : this.body.selfImposedVelocity);
		this.playerAbilityInfoPackage.ropeBody = this.body.ropeBody;
		this.playerAbilityInfoPackage.topAttachment = this.body.topAttachment;
		if (!this.abilities[abilityIndex].IsInstant())
		{
			this.body.EnterAbilityClearRope();
		}
		this.playerAbilityInfoPackage.upVector = (this.playerPhysics.IsGrounded() ? Vec2.Normalized(this.playerPhysics.getAttachedGround().currentNormal(this.body)) : Vec2.up);
		if (!this.isFacingRight())
		{
			this.playerAbilityInfoPackage.forwardsVector = this.playerAbilityInfoPackage.forwardsVector * -Fix.One;
		}
		this.playerAbilityInfoPackage.rotation = this.body.rotation;
		this.playerAbilityInfoPackage.isFacingRight = this.isFacingRight();
		this.playerAbilityInfoPackage.currentlyAttachedGround = this.playerPhysics.getAttachedGround();
		if (this.playerPhysics.IsGrounded())
		{
			this.playerAbilityInfoPackage.groundedLocalPosition = this.playerPhysics.LocalPlatformPos;
		}
		if (this.abilities[abilityIndex] == null || this.abilities[abilityIndex].IsDestroyed)
		{
			this.abilityCooldownTimers[abilityIndex] = Fix.Zero;
			return;
		}
		Player player = PlayerHandler.Get().GetPlayer(this.playerNumber);
		player.InSparkShot = false;
		player.InMachoThrow = false;
		player.InPlatformTransform = false;
		if (!this.abilities[abilityIndex].IsInstant())
		{
			this.onEnterAbility();
		}
		this.abilities[abilityIndex].EnterAbility(this.playerAbilityInfoPackage, new Action<AbilityExitInfo>(this.onExitAbility));
		this.abilityCooldownTimers[abilityIndex] = Fix.Zero;
	}

	// Token: 0x06000868 RID: 2152 RVA: 0x00055B49 File Offset: 0x00053D49
	private void Update()
	{
		if (Updater.SimulationTicks > 2 && this.playReelInSoundOnFrame + 1 == Updater.SimulationTicks)
		{
			AudioManager.Get().PlayOrContinueLoop("reelInLoop");
		}
	}

	// Token: 0x06000869 RID: 2153 RVA: 0x00055B74 File Offset: 0x00053D74
	private void OldUpdate(Fix simDeltaTime)
	{
		Player player = PlayerHandler.Get().GetPlayer(this.playerNumber);
		if (player == null)
		{
			return;
		}
		if (player != null)
		{
			player.SetPosition(this.body.position, this);
		}
		if (this.currentState == SlimeController.State.nothing)
		{
			return;
		}
		bool flag = false;
		if (!this.isInAbility)
		{
			for (int i = 0; i < this.abilities.Count; i++)
			{
				if (!(this.abilities[i] == null) && !this.abilities[i].IsDestroyed)
				{
					int num = (this.abilityCooldownTimers[i] >= this.abilities[i].GetCooldown()) ? 1 : 0;
					if (!GameTime.IsTimeStopped() || !this.abilities[i].CooldownStoppedDuringTimeStop)
					{
						this.abilityCooldownTimers[i] += GameTime.FixedDeltaTime(this.playerNumber, simDeltaTime);
					}
					bool flag2 = this.abilityCooldownTimers[i] >= this.abilities[i].GetCooldown();
					if (num == 0 && flag2 && i < this.AbilityReadyIndicators.Length)
					{
						this.AbilityReadyIndicators[i].ResetAnimation();
					}
					if (this.abilities[i].IsRope)
					{
						if (DetPhysics.Get().CircleCastClosestPlayers(this.body.position, this.RopeCircleCastRadius, (Fix)1.5, base.gameObject.GetInstanceID(), ref this.ropeCastBuffer))
						{
							flag = true;
						}
						this.abilities[i].UpdateCooldowns(this.body);
					}
					if (i < this.AbilityReadyIndicators.Length)
					{
						bool flag3 = this.abilities[i].GetCooldown() == Fix.Zero;
						if (flag3)
						{
							this.abilityCooldownTimers[i] = (Fix)0.01;
						}
						if (this.abilities[i].IsRope)
						{
							if (flag3)
							{
								this.AbilityReadyIndicators[i].UpdateOverriden(this.ReelinRopeIcon, true);
								if (player.AbilityButtonIsDown(i) && this.isAbilityReady(i) && this.isAbilityCastable(i) && !this.suppressInput)
								{
									this.playReelInSoundOnFrame = Updater.SimulationTicks;
								}
								else
								{
									this.playReelInSoundOnFrame = -1;
								}
							}
							else
							{
								this.AbilityReadyIndicators[i].UpdateOverriden(this.CloseToPlayerRopeIcon, flag);
							}
						}
						else
						{
							this.AbilityReadyIndicators[i].UpdateOverriden(this.CloseToPlayerRopeIcon, false);
						}
					}
				}
			}
			int num2 = 0;
			while (num2 < this.abilities.Count && num2 < this.AbilityReadyIndicators.Length)
			{
				if (!(this.abilities[num2] == null) && !this.abilities[num2].IsDestroyed)
				{
					this.AbilityReadyIndicators[num2].SetCooldownProgress((float)this.abilityCooldownTimers[num2] / (float)this.abilities[num2].GetCooldown());
				}
				num2++;
			}
		}
		if (this.currentState == SlimeController.State.biting || this.currentState == SlimeController.State.ragdoll)
		{
			return;
		}
		this.inputVector = player.InputVector();
		Vec2 vec = this.inputVector;
		Vec2 vec2 = this.inputVector;
		Fix fix = this.playerPhysics.InputGroundAlignment(Vec2.NormalizedSafe(this.inputVector));
		bool flag4 = player.jumpButton_PressedThisFrame();
		Fix x = Vec2.Dot(this.playerPhysics.IsGrounded() ? this.playerPhysics.getAttachedGround().currentNormal(this.body) : Vec2.up, this.inputVector);
		bool flag5 = Vec2.Magnitude(this.inputVector) >= Constants.DEADZONE && (Fix.Abs(fix) >= Constants.GROUNDALIGNMENTDEADZONE || (x < 0L && Fix.Abs(fix) >= (Fix)0.01f));
		if (flag5)
		{
			Debug.DrawRay(base.transform.position, (Vector3)player.InputVector() * 10f, Color.white);
		}
		else
		{
			Debug.DrawRay(base.transform.position, (Vector3)player.InputVector() * 10f, Color.black);
		}
		if (this.suppressInput)
		{
			flag5 = false;
			flag4 = false;
			Fix zero = Fix.Zero;
			Fix zero2 = Fix.Zero;
			this.inputVector = Vec2.zero;
			fix = Fix.Zero;
		}
		for (int j = 0; j < this.abilities.Count; j++)
		{
			if (this.abilities[j].IgnoreNextCooldown && !player.AbilityButtonIsDown(j))
			{
				this.abilityCooldownTimers[j] = this.abilities[j].GetCooldown();
			}
			if (player.AbilityButtonIsDown(j) && this.isAbilityReady(j) && this.isAbilityCastable(j) && !this.suppressInput)
			{
				this.EnterAbility(j, flag);
				return;
			}
		}
		switch (this.currentState)
		{
		case SlimeController.State.idle:
			if (flag5)
			{
				this.EnterRun(fix);
			}
			break;
		case SlimeController.State.run:
			if (!flag5 || Fix.Sign(fix * this.prevInput) < 0)
			{
				this.EnterStop();
			}
			break;
		case SlimeController.State.land:
			if (Fix.Abs(fix) >= Constants.GROUNDALIGNMENTDEADZONE || x < 0L)
			{
				this.flipTrans.alignTransform(fix >= 0L);
			}
			break;
		case SlimeController.State.turn:
			if (!flag5)
			{
				this.EnterStop();
			}
			break;
		case SlimeController.State.stop:
			if (flag5 && this.flipTrans.facingRight() != fix >= 0L)
			{
				this.EnterTurn(fix);
			}
			break;
		}
		if (this.playerPhysics.IsGrounded() && flag4)
		{
			this.Jump();
			this.bodyAnimator.UpdateAnimations();
		}
		int num3 = 0;
		while (num3 < this.AbilityReadyIndicators.Length && num3 < this.abilities.Count)
		{
			if (!(this.AbilityReadyIndicators[num3].GetSpriteRen() == null))
			{
				Color color = this.AbilityReadyIndicators[num3].GetSpriteRen().color;
				if (this.isAbilityCastable(num3))
				{
					color.a = 1f;
				}
				else
				{
					color.a = (float)this.uncastableAbilityIndicatorAlpha;
				}
				this.AbilityReadyIndicators[num3].GetSpriteRen().color = color;
			}
			num3++;
		}
		this.prevInput = fix;
		if (!this.playerPhysics.IsGrounded())
		{
			this.AlignTransformAir();
		}
	}

	// Token: 0x0600086A RID: 2154 RVA: 0x0005620C File Offset: 0x0005440C
	private void Jump()
	{
		bool flag = this.playerPhysics.getAttachedGround().currentNormal(this.body).y < 0L;
		this.wasUpsideDown = flag;
		this.playerPhysics.Jump();
	}

	// Token: 0x0600086B RID: 2155 RVA: 0x0005624E File Offset: 0x0005444E
	private void EnterStop()
	{
		this.currentState = SlimeController.State.stop;
		this.bodyAnimator.beginAnimThenDoAction(this.animData.GetAnimation("stop"), delegate
		{
			this.EnterIdle();
		});
	}

	// Token: 0x0600086C RID: 2156 RVA: 0x00056280 File Offset: 0x00054480
	private void EnterTurn(Fix relativeInput)
	{
		this.currentState = SlimeController.State.turn;
		this.flipTrans.alignTransform(relativeInput >= 0L);
		this.bodyAnimator.beginAnimThenDoAction(this.animData.GetAnimation("runTurnAround"), delegate
		{
			this.EnterRun(relativeInput);
		});
	}

	// Token: 0x0600086D RID: 2157 RVA: 0x000562E8 File Offset: 0x000544E8
	private void EnterRun(Fix relativeInput)
	{
		this.currentState = SlimeController.State.run;
		this.flipTrans.alignTransform(relativeInput >= 0L);
		this.bodyAnimator.beginAnimation(this.animData.GetAnimation("run"));
		AudioManager.Get().Play("slimeWalk" + this.playerNumber.ToString());
	}

	// Token: 0x0600086E RID: 2158 RVA: 0x00056349 File Offset: 0x00054549
	private void EnterIdle()
	{
		this.currentState = SlimeController.State.idle;
		this.bodyAnimator.beginAnimation(this.animData.GetAnimation("idle"));
	}

	// Token: 0x0600086F RID: 2159 RVA: 0x0005636D File Offset: 0x0005456D
	private bool isAbilityReady(int abilityIndex)
	{
		return this.abilityCooldownTimers[abilityIndex] > this.abilities[abilityIndex].GetCooldown();
	}

	// Token: 0x06000870 RID: 2160 RVA: 0x00056394 File Offset: 0x00054594
	private bool isAbilityCastable(int abilityIndex)
	{
		return (!this.abilities[abilityIndex].OnlyCastableOnGround || (this.abilities[abilityIndex].OnlyCastableOnGround && this.playerPhysics.IsGrounded())) && PlayerHandler.Get().GetPlayer(this.playerNumber).CanUseAbilities && this.abilities[abilityIndex].IsCastable(PlayerHandler.Get().GetPlayer(this.playerNumber));
	}

	// Token: 0x06000871 RID: 2161 RVA: 0x0005640E File Offset: 0x0005460E
	public bool isFacingRight()
	{
		return this.flipTrans.facingRight();
	}

	// Token: 0x06000872 RID: 2162 RVA: 0x0005641C File Offset: 0x0005461C
	private void OnNoLongerGrounded(Fix prevRotation)
	{
		this.currentState = SlimeController.State.fall;
		this.spriteRen.flipX = true;
		this.animationSpeedContainer.UpdateWithBody(this.body);
		if (this.body.simulated)
		{
			this.bodyAnimator.beginYSpeedBasedAnimation(this.animData.GetVelocityMap("fallLeft"), this.animData.GetAnimation("fallLeftLoop"), this.spriteRen.sprite, this.animationSpeedContainer);
		}
	}

	// Token: 0x06000873 RID: 2163 RVA: 0x00056498 File Offset: 0x00054698
	private void AlignTransformAir()
	{
		if (this.wasUpsideDown)
		{
			this.flipTrans.flipFacing();
			this.wasUpsideDown = false;
		}
		if (this.inputVector.x < -Constants.MIN_TURNSPEED)
		{
			this.flipTrans.alignTransform(false);
			return;
		}
		if (this.inputVector.x > Constants.MIN_TURNSPEED)
		{
			this.flipTrans.alignTransform(true);
		}
	}

	// Token: 0x06000874 RID: 2164 RVA: 0x0005650C File Offset: 0x0005470C
	private void invisibiltyEnded()
	{
		Fix y = Fix.MaxValue;
		Invisibility x = null;
		int num = -1;
		for (int i = 0; i < this.abilities.Count; i++)
		{
			if (this.abilities[i].IsInstant())
			{
				Invisibility component = this.abilities[i].GetComponent<Invisibility>();
				if (component != null && this.abilityCooldownTimers[i] < y)
				{
					y = this.abilityCooldownTimers[i];
					x = component;
					num = i;
				}
				if (component != null && this.abilities[i].GetCooldown() == (Fix)10000L)
				{
					component.OnInvisibiltyEnded();
				}
			}
		}
		if (x != null)
		{
			this.abilityCooldownTimers[num] = Fix.Zero;
		}
	}

	// Token: 0x06000875 RID: 2165 RVA: 0x000565E4 File Offset: 0x000547E4
	public void ApplyRagDoll(Fix ragdollDuration, Vec2 speed, bool goFast, bool resetAnimation = true, MagnetGun magnet = null)
	{
		if (resetAnimation)
		{
			if (goFast)
			{
				this.bodyAnimator.beginAnimation(this.animData.GetAnimation("ragdollFast"));
			}
			else
			{
				this.bodyAnimator.beginAnimation(this.animData.GetAnimation("ragdollSlow"));
			}
		}
		this.currentState = SlimeController.State.ragdoll;
		this.ragDollSpeed = speed;
		this.ragDollSpeed.x = this.ragDollSpeed.x / ((Fix)3L / (Fix)2L);
		this.ragdollDuration = ragdollDuration;
		this.timeInRagdoll = Fix.Zero;
		this.body.selfImposedVelocity = this.ragDollSpeed;
		Vec2 vec = Vec2.NormalizedSafe(speed);
		if (vec != Vec2.zero)
		{
			this.body.fixtrans.right = vec;
		}
	}

	// Token: 0x06000876 RID: 2166 RVA: 0x000566B5 File Offset: 0x000548B5
	public void MagnetSteal(MagnetGun magnet)
	{
		if (this.magnetHolder != null && !this.magnetHolder.IsDestroyed)
		{
			this.magnetHolder.OnItemWasStolen();
		}
		this.magnetHolder = magnet;
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x000566E4 File Offset: 0x000548E4
	public override void UpdateSim(Fix simDeltaTime)
	{
		Player player = PlayerHandler.Get().GetPlayer(this.playerNumber);
		if (this.currentState == SlimeController.State.ragdoll)
		{
			this.timeInRagdoll += GameTime.FixedDeltaTime(this.GetPlayerId(), simDeltaTime);
		}
		if (this.currentState == SlimeController.State.ragdoll && this.timeInRagdoll > this.ragdollDuration)
		{
			this.magnetHolder = null;
			this.body.externalVelocity += this.body.selfImposedVelocity;
			this.body.selfImposedVelocity = Vec2.zero;
			this.EnterFall(this.spriteRen.sprite);
		}
		if (this.playerPhysics.IsGrounded() && (this.playerPhysics.getAttachedGround() == null || this.playerPhysics.getAttachedGround().IsDestroyed))
		{
			this.body.rotation = Fix.Zero;
			this.playerPhysics.UnGround(false, true);
		}
		this.OldUpdate(simDeltaTime);
		if (this.swallowing && !GameTime.IsTimeStoppedFor(this.playerNumber))
		{
			PlayerHandler.Get().GetPlayer(this.playerNumber).Scale += this.scaleIncreaseOnNom;
		}
		if (!player.isInvisible && this.wasInvisible)
		{
			this.invisibiltyEnded();
		}
		this.wasInvisible = player.isInvisible;
		this.hurtBox.Scale = player.Scale;
		if (this.currentState != SlimeController.State.nothing && this.currentState != SlimeController.State.biting && this.currentState != SlimeController.State.ragdoll && this.hasSpawned)
		{
			this.playerPhysics.Move(this.inputVector, simDeltaTime, true);
			if (!this.playerPhysics.IsGrounded() && this.body.ropeBody != null && this.body.ropeBody.enabled)
			{
				this.body.extraSwingForce = new Vec2(this.inputVector.x * this.extraSwingForce, Fix.Zero);
			}
			if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.MoonwalkLikeABoss) && this.currentState == SlimeController.State.run)
			{
				bool flag = this.playerPhysics.groundedSpeed > 0L;
				bool flag2 = this.isFacingRight();
				if ((!flag && flag2) || (flag && !flag2))
				{
					this.timeSpentMoonwalking += simDeltaTime;
					if (this.timeSpentMoonwalking > (Fix)3L && player.IsLocalPlayer)
					{
						AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.MoonwalkLikeABoss);
					}
				}
				else
				{
					this.timeSpentMoonwalking = Fix.Zero;
				}
			}
			this.animationSpeedContainer.UpdateWithBody(this.body);
		}
	}

	// Token: 0x06000878 RID: 2168 RVA: 0x0005697B File Offset: 0x00054B7B
	private void setStateToIdle()
	{
		this.currentState = SlimeController.State.idle;
	}

	// Token: 0x06000879 RID: 2169 RVA: 0x00056984 File Offset: 0x00054B84
	private void attachToGround(RaycastInformation collision)
	{
		if (!this.hurtBox.enabled || !this.body.simulated)
		{
			return;
		}
		StickyRoundedRectangle component = collision.pp.fixTrans.GetComponent<StickyRoundedRectangle>();
		this.attachToGround(component);
	}

	// Token: 0x0600087A RID: 2170 RVA: 0x000569C4 File Offset: 0x00054BC4
	private void attachToGround(StickyRoundedRectangle attachedGround)
	{
		this.currentState = SlimeController.State.land;
		this.bodyAnimator.beginAnimThenPlayAnim(this.animData.GetAnimation("land"), this.animData.GetAnimation("idle"), new Action(this.setStateToIdle));
		AudioManager.Get().Play("slimeLand" + this.playerNumber.ToString());
		if (attachedGround.currentNormal(this.body).y < 0L)
		{
			this.flipTrans.flipFacing();
		}
	}

	// Token: 0x0600087B RID: 2171 RVA: 0x00056A53 File Offset: 0x00054C53
	public void SetPlayerId(int id)
	{
		this.playerNumber = id;
	}

	// Token: 0x0600087C RID: 2172 RVA: 0x00056A5C File Offset: 0x00054C5C
	public void Bite(PlayerCollision victim)
	{
		SlimeController component = victim.GetComponent<SlimeController>();
		AbilityMonoBehaviour component2 = victim.GetComponent<AbilityMonoBehaviour>();
		if (component != null && !component.IsDestroyed)
		{
			this.playerToEat = component;
		}
		else if (component2 != null && !component2.IsDestroyed)
		{
			this.playerToEat = component2.GetSlimeController();
		}
		if (this.playerToEat == null || this.playerToEat.IsDestroyed)
		{
			return;
		}
		PlayerCollision activePlayerCollision = this.playerToEat.GetActivePlayerCollision();
		if (activePlayerCollision != null && !activePlayerCollision.IsDestroyed)
		{
			PlayerCollision activePlayerCollision2 = this.playerToEat.GetActivePlayerCollision();
			if (activePlayerCollision2 != null && !activePlayerCollision2.IsDestroyed && activePlayerCollision2.IsInvulnerable)
			{
				return;
			}
		}
		AudioManager.Get().Play("bite");
		this.currentState = SlimeController.State.biting;
		this.bodyAnimator.beginAnimThenDoAction(this.animData.GetAnimation("bite"), new Action(this.Chew));
	}

	// Token: 0x0600087D RID: 2173 RVA: 0x00056B4C File Offset: 0x00054D4C
	public void Chew()
	{
		SlimeController slimeController = this.playerToEat;
		PlayerCollision playerCollision = (slimeController != null) ? slimeController.GetActivePlayerCollision() : null;
		if (playerCollision != null && !playerCollision.IsDestroyed)
		{
			PlayerCollision activePlayerCollision = this.playerToEat.GetActivePlayerCollision();
			if (activePlayerCollision != null)
			{
				activePlayerCollision.killPlayer(this.playerNumber, false, false, CauseOfDeath.Eaten);
			}
			Player player = PlayerHandler.Get().GetPlayer(this.playerNumber);
			Player player2 = player;
			int playersEatenCountThisRound = player2.playersEatenCountThisRound;
			player2.playersEatenCountThisRound = playersEatenCountThisRound + 1;
			if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.EatAPlayer) && player.IsLocalPlayer)
			{
				AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.EatAPlayer);
			}
			if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.Eat3Players) && player.IsLocalPlayer && player.playersEatenCountThisRound == 3)
			{
				AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.Eat3Players);
			}
		}
		this.bodyAnimator.beginAnimThenDoAction(this.animData.GetAnimation("chew"), new Action(this.Swallow));
	}

	// Token: 0x0600087E RID: 2174 RVA: 0x00056C21 File Offset: 0x00054E21
	public void Swallow()
	{
		AudioManager.Get().Play("swallow");
		this.bodyAnimator.beginAnimThenDoAction(this.animData.GetAnimation("swallow"), new Action(this.FinishEating));
		this.swallowing = true;
	}

	// Token: 0x0600087F RID: 2175 RVA: 0x00056C60 File Offset: 0x00054E60
	public void FinishEating()
	{
		this.currentState = SlimeController.State.idle;
		this.swallowing = false;
		this.bodyAnimator.beginAnim(this.animData.GetAnimation("idle"), null);
	}

	// Token: 0x06000880 RID: 2176 RVA: 0x00056C8C File Offset: 0x00054E8C
	public void OnCollide(CollisionInformation collision)
	{
		if (collision.layer == LayerMask.NameToLayer("Player"))
		{
			FixTransform fixTrans = collision.colliderPP.fixTrans;
			if (this.currentState != SlimeController.State.biting && this.playerPhysics.IsGrounded() && fixTrans != null && !GameTime.IsTimeStoppedFor(this.playerNumber) && this.body.fixtrans.Scale - fixTrans.Scale >= this.scaleDiffBeforeNomNom)
			{
				PlayerCollision component = fixTrans.GetComponent<PlayerCollision>();
				if (component != null && PlayerHandler.Get().GetPlayer(component.GetPlayerId()).Team != PlayerHandler.Get().GetPlayer(this.playerNumber).Team)
				{
					this.Bite(component);
				}
			}
			Vec2 v = this.body.position - fixTrans.position;
			Fix fix = Vec2.Magnitude(v);
			Debug.DrawLine((Vector2)this.body.position, (Vector2)fixTrans.position, Color.red);
			if (fix != Fix.Zero && fix < this.playerPhysics.radius)
			{
				v /= fix;
				this.playerPhysics.AddForce(v * this.pushOverlappingPlayersStr);
				return;
			}
			if (fix == Fix.Zero)
			{
				collision.colliderPP.fixTrans.GetComponent<PlayerBody>();
				v = Vec2.MulByI(this.body.up) / (Fix)10L;
				if (collision.pp.hierarchyNumber - collision.colliderPP.hierarchyNumber < 0)
				{
					this.playerPhysics.AddForce(v * this.pushOverlappingPlayersStr);
					return;
				}
				this.playerPhysics.AddForce(-v * this.pushOverlappingPlayersStr);
			}
		}
	}

	// Token: 0x04000A80 RID: 2688
	public int playerNumber;

	// Token: 0x04000A81 RID: 2689
	public bool suppressInput = true;

	// Token: 0x04000A82 RID: 2690
	public Fix asympRotationSpeed;

	// Token: 0x04000A83 RID: 2691
	public AnimationData animData;

	// Token: 0x04000A84 RID: 2692
	public Fix uncastableAbilityIndicatorAlpha = (Fix)0.4f;

	// Token: 0x04000A85 RID: 2693
	private Vec2 inputVector;

	// Token: 0x04000A86 RID: 2694
	private bool isInAbility;

	// Token: 0x04000A87 RID: 2695
	private SlimeController.State currentState;

	// Token: 0x04000A88 RID: 2696
	[NonSerialized]
	public PlayerBody body;

	// Token: 0x04000A89 RID: 2697
	[NonSerialized]
	public PlayerPhysics playerPhysics;

	// Token: 0x04000A8A RID: 2698
	private PlayerCollision playerCollision;

	// Token: 0x04000A8B RID: 2699
	private SpriteRenderer spriteRen;

	// Token: 0x04000A8C RID: 2700
	private SpriteAnimator bodyAnimator;

	// Token: 0x04000A8D RID: 2701
	private FlippingTransform flipTrans;

	// Token: 0x04000A8E RID: 2702
	private Fix[] airAnimationSpeedInterval;

	// Token: 0x04000A8F RID: 2703
	private VelocityFrame[] fallLeftAnim;

	// Token: 0x04000A90 RID: 2704
	private IPhysicsCollider hurtBox;

	// Token: 0x04000A91 RID: 2705
	private SpeedContainer animationSpeedContainer;

	// Token: 0x04000A92 RID: 2706
	public List<AbilityMonoBehaviour> abilities;

	// Token: 0x04000A93 RID: 2707
	private Fix[] abilityCooldownTimers;

	// Token: 0x04000A94 RID: 2708
	public AbilityReadyIndicator[] AbilityReadyIndicators;

	// Token: 0x04000A95 RID: 2709
	private PlayerInfo playerAbilityInfoPackage;

	// Token: 0x04000A96 RID: 2710
	public GameObject AbilityResetEffect;

	// Token: 0x04000A97 RID: 2711
	private bool wasInvisibileWhenEnteredAbility;

	// Token: 0x04000A98 RID: 2712
	public NamedSpriteList abilityIconsFull;

	// Token: 0x04000A99 RID: 2713
	public NamedSpriteList abilityIconsDemo;

	// Token: 0x04000A9A RID: 2714
	[SerializeField]
	private DynamicAbilityPickup abilityPickupPrefab;

	// Token: 0x04000A9B RID: 2715
	private int nextAbiltityToChangeOnPickup;

	// Token: 0x04000A9C RID: 2716
	[HideInInspector]
	public bool isAbilitylessClone;

	// Token: 0x04000A9D RID: 2717
	private bool hasSpawned;

	// Token: 0x04000A9E RID: 2718
	public Fix RopeCircleCastRadius;

	// Token: 0x04000A9F RID: 2719
	public Sprite CloseToPlayerRopeIcon;

	// Token: 0x04000AA0 RID: 2720
	public Sprite ReelinRopeIcon;

	// Token: 0x04000AA1 RID: 2721
	private PhysicsParent ropeCastBuffer;

	// Token: 0x04000AA2 RID: 2722
	private int playReelInSoundOnFrame = -1;

	// Token: 0x04000AA3 RID: 2723
	private bool wasUpsideDown;

	// Token: 0x04000AA4 RID: 2724
	public int minimumFramesBetweenAnimationSwap = 3;

	// Token: 0x04000AA5 RID: 2725
	private static Fix minTurnAroundSpeed = (Fix)0.002f;

	// Token: 0x04000AA6 RID: 2726
	public Fix airAnimationAcc = (Fix)80L;

	// Token: 0x04000AA7 RID: 2727
	private Vec2 ragDollSpeed;

	// Token: 0x04000AA8 RID: 2728
	private Fix ragdollDuration;

	// Token: 0x04000AA9 RID: 2729
	private Fix timeInRagdoll = Fix.Zero;

	// Token: 0x04000AAA RID: 2730
	private MagnetGun magnetHolder;

	// Token: 0x04000AAB RID: 2731
	public AnimationCurveFixed ragDollSpeedFallOff01;

	// Token: 0x04000AAC RID: 2732
	private Fix timeSpentMoonwalking;

	// Token: 0x04000AAD RID: 2733
	private bool wasInvisible;

	// Token: 0x04000AAE RID: 2734
	[NonSerialized]
	public MagnetGun magnetGunHolder;

	// Token: 0x04000AAF RID: 2735
	public Fix extraSwingForce;

	// Token: 0x04000AB0 RID: 2736
	private Fix prevInput = Fix.Zero;

	// Token: 0x04000AB1 RID: 2737
	public Fix pushOverlappingPlayersStr = Fix.One;

	// Token: 0x04000AB2 RID: 2738
	private SlimeController playerToEat;

	// Token: 0x04000AB3 RID: 2739
	private bool swallowing;

	// Token: 0x04000AB4 RID: 2740
	public Fix scaleDiffBeforeNomNom;

	// Token: 0x04000AB5 RID: 2741
	public Fix scaleIncreaseOnNom;

	// Token: 0x0200019C RID: 412
	public enum State
	{
		// Token: 0x0400102D RID: 4141
		idle,
		// Token: 0x0400102E RID: 4142
		run,
		// Token: 0x0400102F RID: 4143
		fall,
		// Token: 0x04001030 RID: 4144
		walk,
		// Token: 0x04001031 RID: 4145
		land,
		// Token: 0x04001032 RID: 4146
		ability,
		// Token: 0x04001033 RID: 4147
		turn,
		// Token: 0x04001034 RID: 4148
		stop,
		// Token: 0x04001035 RID: 4149
		nothing,
		// Token: 0x04001036 RID: 4150
		biting,
		// Token: 0x04001037 RID: 4151
		ragdoll
	}
}
