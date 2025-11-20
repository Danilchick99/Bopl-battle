using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000091 RID: 145
public class AudioManager : MonoBehaviour
{
	// Token: 0x17000068 RID: 104
	// (get) Token: 0x06000591 RID: 1425 RVA: 0x0003F551 File Offset: 0x0003D751
	public float originalMusicVolume
	{
		get
		{
			return (float)this.settings.MusicVolume * 0.1f;
		}
	}

	// Token: 0x17000069 RID: 105
	// (get) Token: 0x06000592 RID: 1426 RVA: 0x0003F565 File Offset: 0x0003D765
	public float sfxVolume
	{
		get
		{
			return (float)this.settings.SfxVolume * 0.1f;
		}
	}

	// Token: 0x06000593 RID: 1427 RVA: 0x0003F579 File Offset: 0x0003D779
	public int TimesSoundsPlayed(InterruptableAudio interruptableAudio)
	{
		return this.timesSoundPlayed[interruptableAudio.index];
	}

	// Token: 0x06000594 RID: 1428 RVA: 0x0003F588 File Offset: 0x0003D788
	private void Update()
	{
		if (this.musicFadeThisFrame == 0f)
		{
			this.currentMusicVolume = Mathf.Lerp(this.currentMusicVolume, this.originalMusicVolume, this.MusicRecoveryPerSecond01 * Time.deltaTime);
		}
		else
		{
			this.currentMusicVolume = Mathf.Clamp(this.currentMusicVolume - this.musicFadeThisFrame * Time.deltaTime, 0f, this.originalMusicVolume);
			this.musicFadeThisFrame = 0f;
		}
		this.musicPlayer.volume = this.currentMusicVolume * this.currentMasterVolume * this.musicVolumeMultiplier;
		this.introMusicPlayer.volume = this.currentMusicVolume * this.currentMasterVolume * this.musicVolumeMultiplier;
		this.timeSpentOnThisSong += Time.deltaTime;
		if (this.realTimeUpdateVolumes_testOnly)
		{
			for (int i = 0; i < this.sounds.Length; i++)
			{
				this.sounds[i].source.volume = this.sounds[i].volume * this.currentMasterVolume * this.sfxVolume;
			}
		}
	}

	// Token: 0x06000595 RID: 1429 RVA: 0x0003F69C File Offset: 0x0003D89C
	private void LateUpdate()
	{
		for (int i = 0; i < this.isSoundLooping.Length; i++)
		{
			float num = this.sounds[i].volume * this.currentMasterVolume * this.sfxVolume;
			if (this.sounds[i].loop)
			{
				if (this.isSoundLooping[i] && !this.sounds[i].source.isPlaying)
				{
					this.sounds[i].source.Play();
				}
				else if (this.isSoundLooping[i] && this.sounds[i].source.isPlaying)
				{
					if (this.sounds[i].fadeLoop)
					{
						this.sounds[i].source.volume = Mathf.Min(this.sounds[i].source.volume + Time.deltaTime * num, num);
					}
					else
					{
						this.sounds[i].source.volume = num;
					}
				}
				else if (!this.isSoundLooping[i] && this.sounds[i].source.isPlaying)
				{
					if (this.sounds[i].source.volume <= 0f)
					{
						this.sounds[i].source.Stop();
					}
					else if (this.sounds[i].fadeLoop)
					{
						this.sounds[i].source.volume = Mathf.Max(this.sounds[i].source.volume - Time.deltaTime * num, 0f);
					}
					else
					{
						this.sounds[i].source.Stop();
					}
				}
				this.isSoundLooping[i] = false;
			}
		}
	}

	// Token: 0x06000596 RID: 1430 RVA: 0x0003F897 File Offset: 0x0003DA97
	public void FadeOutMusicTick(float str01)
	{
		this.musicFadeThisFrame = Mathf.Max(str01, this.musicFadeThisFrame);
	}

	// Token: 0x06000597 RID: 1431 RVA: 0x0003F8AB File Offset: 0x0003DAAB
	public static AudioManager Get()
	{
		if (AudioManager.instance == null)
		{
			Debug.LogError("Attempted to access AudioManager before it has been initialized. Do not call Get() in awake");
		}
		return AudioManager.instance;
	}

	// Token: 0x06000598 RID: 1432 RVA: 0x0003F8C9 File Offset: 0x0003DAC9
	public void UpdateMusicMasterVolume()
	{
		this.currentMasterVolume = this.originalMasterVolume;
		this.currentMusicVolume = this.originalMusicVolume;
	}

	// Token: 0x06000599 RID: 1433 RVA: 0x0003F8E4 File Offset: 0x0003DAE4
	private void Awake()
	{
		this.UpdateMusicMasterVolume();
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		if (AudioManager.instance == null)
		{
			AudioManager.instance = this;
			this.seed = new System.Random();
			AudioManager.instance = this;
			this.timesSoundPlayed = new int[this.sounds.Length];
			this.isSoundLooping = new bool[this.sounds.Length];
			for (int i = 0; i < this.sounds.Length; i++)
			{
				this.sounds[i].source = base.gameObject.AddComponent<AudioSource>();
			}
			this.ReInitializeSfx();
			this.introMusicPlayer = base.gameObject.AddComponent<AudioSource>();
			this.musicPlayer = base.gameObject.AddComponent<AudioSource>();
			return;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600059A RID: 1434 RVA: 0x0003F9B4 File Offset: 0x0003DBB4
	public void ReInitializeSfx()
	{
		for (int i = 0; i < this.sounds.Length; i++)
		{
			this.sounds[i].source.clip = this.sounds[i].clip;
			this.sounds[i].source.volume = this.sounds[i].volume * this.currentMasterVolume * this.sfxVolume;
			this.sounds[i].source.pitch = this.sounds[i].pitch;
			this.sounds[i].source.loop = this.sounds[i].loop;
		}
	}

	// Token: 0x0600059B RID: 1435 RVA: 0x0003FA84 File Offset: 0x0003DC84
	public AudioSource Play(string name, float delay)
	{
		for (int i = 0; i < this.sounds.Length; i++)
		{
			if (this.sounds[i].name != null && this.sounds[i].name.Equals(name))
			{
				this.sounds[i].source.pitch = this.sounds[i].pitch;
				this.sounds[i].source.PlayDelayed(delay);
				this.timesSoundPlayed[i]++;
				return this.sounds[i].source;
			}
		}
		Debug.LogWarning("Could not play non-existent sound " + name);
		return null;
	}

	// Token: 0x0600059C RID: 1436 RVA: 0x0003FB48 File Offset: 0x0003DD48
	public AudioSource Play(string name, float delay, float pitchVariation)
	{
		for (int i = 0; i < this.sounds.Length; i++)
		{
			if (this.sounds[i].name != null && this.sounds[i].name.Equals(name))
			{
				this.sounds[i].source.pitch = this.sounds[i].pitch + ((float)this.seed.NextDouble() - 0.5f) * 2f * pitchVariation;
				this.sounds[i].source.PlayDelayed(delay);
				this.timesSoundPlayed[i]++;
				return this.sounds[i].source;
			}
		}
		Debug.LogWarning("Could not play non-existent sound " + name);
		return null;
	}

	// Token: 0x0600059D RID: 1437 RVA: 0x0003FC2C File Offset: 0x0003DE2C
	public void PlayOrContinueLoop(string name)
	{
		for (int i = 0; i < this.sounds.Length; i++)
		{
			if (this.sounds[i].name != null && this.sounds[i].name.Equals(name))
			{
				this.isSoundLooping[i] = true;
				return;
			}
		}
		Debug.LogWarning("Could not play non-existent sound " + name);
	}

	// Token: 0x0600059E RID: 1438 RVA: 0x0003FC94 File Offset: 0x0003DE94
	public InterruptableAudio PlayInterruptable(string name)
	{
		for (int i = 0; i < this.sounds.Length; i++)
		{
			if (this.sounds[i].name != null && this.sounds[i].name.Equals(name))
			{
				this.sounds[i].source.Play();
				this.timesSoundPlayed[i]++;
				return new InterruptableAudio(this.sounds[i].source, this.timesSoundPlayed[i], i);
			}
		}
		Debug.LogWarning("Could not play non-existent sound " + name);
		return new InterruptableAudio(null, -1, -1);
	}

	// Token: 0x0600059F RID: 1439 RVA: 0x0003FD42 File Offset: 0x0003DF42
	public void Play(string name)
	{
		this.Play(name, 0f);
	}

	// Token: 0x060005A0 RID: 1440 RVA: 0x0003FD51 File Offset: 0x0003DF51
	public void PlayWithRandomPitchVariation(string name, float variation = 0.2f)
	{
		this.Play(name, 0f, variation);
	}

	// Token: 0x060005A1 RID: 1441 RVA: 0x0003FD61 File Offset: 0x0003DF61
	public void OnEnteredMenus()
	{
		if (!this.inMenus)
		{
			this.StartMenuMusic();
			this.inMenus = true;
		}
	}

	// Token: 0x060005A2 RID: 1442 RVA: 0x0003FD78 File Offset: 0x0003DF78
	public void OnMatchStarted()
	{
		if (this.inMenus)
		{
			this.currentSongIndex = 0;
			this.timeSpentOnThisSong = 0f;
			this.inMenus = false;
			this.StartMusic(this.currentSongIndex);
			return;
		}
		Song[] array = (this.test_songs != null && this.test_songs.Length != 0) ? this.test_songs : this.songs;
		if (this.timeSpentOnThisSong > array[this.currentSongIndex].intro.length + array[this.currentSongIndex].songLoop.length)
		{
			this.currentSongIndex = (this.currentSongIndex + 1) % array.Length;
			this.timeSpentOnThisSong = 0f;
			this.StartMusic(this.currentSongIndex);
		}
	}

	// Token: 0x060005A3 RID: 1443 RVA: 0x0003FE31 File Offset: 0x0003E031
	public void OnMatchEnded(bool isDraw)
	{
		if (isDraw)
		{
			this.musicPlayer.Stop();
			this.timeSpentOnThisSong = 10000000f;
		}
		this.stopSuddenDeathShift();
	}

	// Token: 0x060005A4 RID: 1444 RVA: 0x0003FE54 File Offset: 0x0003E054
	private void StartMenuMusic()
	{
		this.musicPlayer.Stop();
		this.introMusicPlayer.Stop();
		Song song = this.menuSong;
		this.currentClipPitch = song.pitch;
		this.musicPlayer.clip = song.songLoop;
		this.musicPlayer.volume = this.currentMusicVolume * this.currentMasterVolume * this.musicVolumeMultiplier;
		this.musicPlayer.pitch = song.pitch;
		this.musicPlayer.loop = true;
		this.musicPlayer.PlayDelayed((song.introLength > 0f) ? song.introLength : song.intro.length);
		this.introMusicPlayer.clip = song.intro;
		this.introMusicPlayer.volume = this.currentMusicVolume * this.currentMasterVolume * this.musicVolumeMultiplier;
		this.introMusicPlayer.pitch = song.pitch;
		this.introMusicPlayer.loop = false;
		this.introMusicPlayer.Play();
	}

	// Token: 0x060005A5 RID: 1445 RVA: 0x0003FF5C File Offset: 0x0003E15C
	private void StartMusic(int songIndex)
	{
		this.musicPlayer.Stop();
		this.introMusicPlayer.Stop();
		Song song = ((this.test_songs != null && this.test_songs.Length != 0) ? this.test_songs : this.songs)[songIndex];
		this.currentClipPitch = song.pitch;
		this.musicPlayer.clip = song.songLoop;
		this.musicPlayer.volume = this.currentMusicVolume * this.currentMasterVolume * this.musicVolumeMultiplier;
		this.musicPlayer.pitch = song.pitch;
		this.musicPlayer.loop = true;
		this.musicPlayer.PlayDelayed((song.introLength > 0f) ? song.introLength : song.intro.length);
		this.introMusicPlayer.clip = song.intro;
		this.introMusicPlayer.volume = this.currentMusicVolume * this.currentMasterVolume * this.musicVolumeMultiplier;
		this.introMusicPlayer.pitch = song.pitch;
		this.introMusicPlayer.loop = false;
		this.introMusicPlayer.Play();
	}

	// Token: 0x060005A6 RID: 1446 RVA: 0x00040081 File Offset: 0x0003E281
	public void suddenDeathMusicShift()
	{
		this.musicPlayer.pitch = this.currentClipPitch + this.suddenDeathSpeedUp;
		this.introMusicPlayer.pitch = this.currentClipPitch + this.suddenDeathSpeedUp;
	}

	// Token: 0x060005A7 RID: 1447 RVA: 0x000400B3 File Offset: 0x0003E2B3
	public void stopSuddenDeathShift()
	{
		this.musicPlayer.pitch = this.currentClipPitch;
		this.introMusicPlayer.pitch = this.currentClipPitch;
	}

	// Token: 0x060005A8 RID: 1448 RVA: 0x000400D7 File Offset: 0x0003E2D7
	public void StopMusic()
	{
		this.musicPlayer.Stop();
		this.introMusicPlayer.Stop();
	}

	// Token: 0x060005A9 RID: 1449 RVA: 0x000400EF File Offset: 0x0003E2EF
	public void PauseMusic()
	{
		this.musicPlayer.Pause();
		this.introMusicPlayer.Pause();
	}

	// Token: 0x060005AA RID: 1450 RVA: 0x00040107 File Offset: 0x0003E307
	public void UnPauseMusic()
	{
		this.musicPlayer.UnPause();
		this.introMusicPlayer.UnPause();
	}

	// Token: 0x060005AB RID: 1451 RVA: 0x00040120 File Offset: 0x0003E320
	public void PlayRandomWithPrefix(string prefix, float delay = 0f)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < this.sounds.Length; i++)
		{
			if (this.sounds[i].name.StartsWith(prefix) && !this.sounds[i].source.isPlaying && !this.sounds[i].loop)
			{
				list.Add(i);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		int index = this.seed.Next(0, list.Count - 1);
		this.sounds[list[index]].source.PlayDelayed(delay);
		this.timesSoundPlayed[list[index]]++;
	}

	// Token: 0x060005AC RID: 1452 RVA: 0x000401E4 File Offset: 0x0003E3E4
	public void PlayPrefixWithInterrupts(string prefix)
	{
		int num = 0;
		int num2 = -1;
		float num3 = 10000f;
		for (int i = 0; i < this.sounds.Length; i++)
		{
			if (this.sounds[i].name.StartsWith(prefix) && !this.sounds[i].loop)
			{
				num++;
				if (this.sounds[i].source.time / this.sounds[i].source.clip.length < num3)
				{
					num3 = this.sounds[i].source.time;
					num2 = i;
				}
			}
		}
		if (num == 0)
		{
			Debug.LogWarning("Could not find sound with prefix: " + prefix);
			return;
		}
		this.timesSoundPlayed[num2]++;
		this.sounds[num2].source.Play();
	}

	// Token: 0x04000709 RID: 1801
	public Settings settings;

	// Token: 0x0400070A RID: 1802
	public float originalMasterVolume = 1f;

	// Token: 0x0400070B RID: 1803
	public float musicVolumeMultiplier = 0.3f;

	// Token: 0x0400070C RID: 1804
	private float currentMasterVolume;

	// Token: 0x0400070D RID: 1805
	private float currentMusicVolume;

	// Token: 0x0400070E RID: 1806
	private int[] timesSoundPlayed;

	// Token: 0x0400070F RID: 1807
	private bool[] isSoundLooping;

	// Token: 0x04000710 RID: 1808
	public Sound[] sounds;

	// Token: 0x04000711 RID: 1809
	public Song[] songs;

	// Token: 0x04000712 RID: 1810
	public Song menuSong;

	// Token: 0x04000713 RID: 1811
	public Song[] test_songs;

	// Token: 0x04000714 RID: 1812
	private static AudioManager instance;

	// Token: 0x04000715 RID: 1813
	public float MusicRecoveryPerSecond01 = 0.3f;

	// Token: 0x04000716 RID: 1814
	public bool realTimeUpdateVolumes_testOnly;

	// Token: 0x04000717 RID: 1815
	private float musicFadeThisFrame;

	// Token: 0x04000718 RID: 1816
	private System.Random seed;

	// Token: 0x04000719 RID: 1817
	private AudioSource musicPlayer;

	// Token: 0x0400071A RID: 1818
	private AudioSource introMusicPlayer;

	// Token: 0x0400071B RID: 1819
	private bool inMenus;

	// Token: 0x0400071C RID: 1820
	private int currentSongIndex;

	// Token: 0x0400071D RID: 1821
	private float timeSpentOnThisSong;

	// Token: 0x0400071E RID: 1822
	private float currentClipPitch;

	// Token: 0x0400071F RID: 1823
	public float suddenDeathSpeedUp = 0.2f;
}
