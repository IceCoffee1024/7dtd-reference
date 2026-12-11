using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Video;

// Token: 0x02001191 RID: 4497
public class XUiV_Video : XUiV_TextureBased
{
	// Token: 0x140000EC RID: 236
	// (add) Token: 0x06008F68 RID: 36712 RVA: 0x00361D70 File Offset: 0x0035FF70
	// (remove) Token: 0x06008F69 RID: 36713 RVA: 0x00361DA8 File Offset: 0x0035FFA8
	public event XUiV_Video.VideoErrorDelegate VideoError;

	// Token: 0x140000ED RID: 237
	// (add) Token: 0x06008F6A RID: 36714 RVA: 0x00361DE0 File Offset: 0x0035FFE0
	// (remove) Token: 0x06008F6B RID: 36715 RVA: 0x00361E18 File Offset: 0x00360018
	public event XUiV_Video.VideoFinishedDelegate VideoFinished;

	// Token: 0x17001150 RID: 4432
	// (get) Token: 0x06008F6C RID: 36716 RVA: 0x00361E4D File Offset: 0x0036004D
	// (set) Token: 0x06008F6D RID: 36717 RVA: 0x00361E55 File Offset: 0x00360055
	[XuiXmlAttribute("loop", false)]
	public bool Loop
	{
		get
		{
			return this.loop;
		}
		set
		{
			if (this.loop == value)
			{
				return;
			}
			this.loop = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001151 RID: 4433
	// (get) Token: 0x06008F6E RID: 36718 RVA: 0x00361E6E File Offset: 0x0036006E
	// (set) Token: 0x06008F6F RID: 36719 RVA: 0x00361E76 File Offset: 0x00360076
	[XuiXmlAttribute("uri", false)]
	public string VideoUri
	{
		get
		{
			return this.videoUri;
		}
		set
		{
			if (this.videoUri == value)
			{
				return;
			}
			this.videoUri = value;
			this.videoUriChanged = true;
			base.SetDirty();
		}
	}

	// Token: 0x17001152 RID: 4434
	// (get) Token: 0x06008F70 RID: 36720 RVA: 0x00361E9B File Offset: 0x0036009B
	// (set) Token: 0x06008F71 RID: 36721 RVA: 0x00361EA3 File Offset: 0x003600A3
	[XuiXmlAttribute("videoaspect", false)]
	public VideoAspectRatio VideoAspect
	{
		get
		{
			return this.videoAspect;
		}
		set
		{
			if (this.videoAspect == value)
			{
				return;
			}
			this.videoAspect = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001153 RID: 4435
	// (get) Token: 0x06008F72 RID: 36722 RVA: 0x00361EBC File Offset: 0x003600BC
	// (set) Token: 0x06008F73 RID: 36723 RVA: 0x00361EC9 File Offset: 0x003600C9
	public bool Playing
	{
		get
		{
			return this.videoPlayer.isPlaying;
		}
		set
		{
			if (this.videoPlayer.isPlaying == value)
			{
				return;
			}
			if (value)
			{
				this.videoPlayer.Play();
				return;
			}
			this.videoPlayer.Stop();
		}
	}

	// Token: 0x17001154 RID: 4436
	// (get) Token: 0x06008F74 RID: 36724 RVA: 0x00361EF4 File Offset: 0x003600F4
	// (set) Token: 0x06008F75 RID: 36725 RVA: 0x00361EFC File Offset: 0x003600FC
	public EnumGamePrefs VolumeSetting
	{
		get
		{
			return this.volumeSetting;
		}
		set
		{
			if (this.volumeSetting == value)
			{
				return;
			}
			this.volumeSetting = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001155 RID: 4437
	// (get) Token: 0x06008F76 RID: 36726 RVA: 0x00361F15 File Offset: 0x00360115
	// (set) Token: 0x06008F77 RID: 36727 RVA: 0x00361F22 File Offset: 0x00360122
	public double CurrentTime
	{
		get
		{
			return this.videoPlayer.time;
		}
		set
		{
			this.videoPlayer.time = value;
		}
	}

	// Token: 0x06008F78 RID: 36728 RVA: 0x00361F30 File Offset: 0x00360130
	public XUiV_Video(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x06008F79 RID: 36729 RVA: 0x00361F48 File Offset: 0x00360148
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createComponents(GameObject _go)
	{
		base.createComponents(_go);
		_go.AddComponent<VideoPlayer>();
	}

	// Token: 0x06008F7A RID: 36730 RVA: 0x00361F58 File Offset: 0x00360158
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void captureComponents()
	{
		base.captureComponents();
		this.videoPlayer = this.uiTransform.gameObject.GetComponent<VideoPlayer>();
	}

	// Token: 0x06008F7B RID: 36731 RVA: 0x00361F78 File Offset: 0x00360178
	public override void InitView()
	{
		base.InitView();
		this.videoPlayer.playOnAwake = false;
		this.videoPlayer.renderMode = VideoRenderMode.RenderTexture;
		this.videoPlayer.prepareCompleted += this.OnVideoPrepared;
		this.videoPlayer.loopPointReached += this.OnVideoFinished;
		this.videoPlayer.errorReceived += this.OnVideoErrorReceived;
		GamePrefs.OnGamePrefChanged += this.OnGamePrefChanged;
	}

	// Token: 0x06008F7C RID: 36732 RVA: 0x00361FF9 File Offset: 0x003601F9
	public override void Cleanup()
	{
		base.Cleanup();
		GamePrefs.OnGamePrefChanged -= this.OnGamePrefChanged;
		this.destroyRenderTexture();
	}

	// Token: 0x06008F7D RID: 36733 RVA: 0x00362018 File Offset: 0x00360218
	public override void OnOpen()
	{
		base.OnOpen();
		ThreadManager.StartCoroutine(this.startVideoEndOfFrame());
	}

	// Token: 0x06008F7E RID: 36734 RVA: 0x0036202C File Offset: 0x0036022C
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator startVideoEndOfFrame()
	{
		yield return new WaitForEndOfFrame();
		this.startVideo();
		yield break;
	}

	// Token: 0x06008F7F RID: 36735 RVA: 0x0036203B File Offset: 0x0036023B
	public override void OnClose()
	{
		base.OnClose();
		this.destroyRenderTexture();
	}

	// Token: 0x06008F80 RID: 36736 RVA: 0x00362049 File Offset: 0x00360249
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnGamePrefChanged(EnumGamePrefs _pref)
	{
		if (_pref != this.VolumeSetting)
		{
			return;
		}
		this.updateVolumeLevel();
	}

	// Token: 0x06008F81 RID: 36737 RVA: 0x0036205C File Offset: 0x0036025C
	[PublicizedFrom(EAccessModifier.Private)]
	public void startVideo()
	{
		if (string.IsNullOrEmpty(this.VideoUri))
		{
			this.destroyRenderTexture();
			return;
		}
		this.updateRenderTexture();
		string text = null;
		string text2;
		if (ModManager.TryPatchModPathString(this.VideoUri, out text2))
		{
			text = text2;
		}
		else if (this.VideoUri[0] == '@' && this.VideoUri[1] != ':')
		{
			string text3 = this.VideoUri.Substring(1);
			if (text3.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
			{
				text = text3.Substring(5);
				if (text[0] != '/' && text[0] != '\\')
				{
					text = new Uri(((Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXServer) ? (Application.dataPath + "/../../") : (Application.dataPath + "/../")) + text).AbsoluteUri;
				}
			}
			if (text == null)
			{
				this.videoPlayer.url = text3;
			}
		}
		else
		{
			text = Application.streamingAssetsPath + this.VideoUri;
		}
		if (text != null)
		{
			string extension = Path.GetExtension(text);
			if (string.IsNullOrEmpty(extension) || extension.Length > 5)
			{
				string text4;
				if (Application.platform == RuntimePlatform.PS5)
				{
					text4 = ".mp4";
				}
				else
				{
					text4 = ".webm";
				}
				string text5 = text4;
				if (Application.platform == RuntimePlatform.PS5)
				{
					text4 = ".webm";
				}
				else
				{
					text4 = ".mp4";
				}
				string text6 = text4;
				if (File.Exists(text + text5))
				{
					text += text5;
				}
				else if (File.Exists(text + text6))
				{
					text += text6;
				}
				else
				{
					text = null;
				}
			}
			this.videoPlayer.url = text;
		}
		this.videoPlayer.Prepare();
	}

	// Token: 0x06008F82 RID: 36738 RVA: 0x00362203 File Offset: 0x00360403
	[PublicizedFrom(EAccessModifier.Private)]
	public void stopVideo()
	{
		if (!this.videoPlayer.isPlaying)
		{
			return;
		}
		this.videoPlayer.Stop();
		this.videoPlayer.url = null;
	}

	// Token: 0x06008F83 RID: 36739 RVA: 0x0036222A File Offset: 0x0036042A
	public override void Update(float _dt)
	{
		base.Update(_dt);
		this.updateRenderTexture();
	}

	// Token: 0x06008F84 RID: 36740 RVA: 0x0036223C File Offset: 0x0036043C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateData()
	{
		base.updateData();
		this.uiTexture.enabled = true;
		this.videoPlayer.aspectRatio = this.VideoAspect;
		this.videoPlayer.isLooping = this.Loop;
		if (this.videoUriChanged)
		{
			ThreadManager.StartCoroutine(this.videoUriChangedCo());
		}
	}

	// Token: 0x06008F85 RID: 36741 RVA: 0x00362291 File Offset: 0x00360491
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator videoUriChangedCo()
	{
		this.stopVideo();
		int i = 0;
		while ((long)i <= 2L)
		{
			yield return null;
			int num = i;
			i = num + 1;
		}
		this.startVideo();
		yield break;
	}

	// Token: 0x06008F86 RID: 36742 RVA: 0x003622A0 File Offset: 0x003604A0
	[PublicizedFrom(EAccessModifier.Protected)]
	public void updateVolumeLevel()
	{
		if (!this.videoPlayer.isPrepared || this.videoPlayer.audioTrackCount < 1)
		{
			return;
		}
		float @float = GamePrefs.GetFloat(this.VolumeSetting);
		this.videoPlayer.SetDirectAudioVolume(0, @float);
	}

	// Token: 0x06008F87 RID: 36743 RVA: 0x003622E4 File Offset: 0x003604E4
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateRenderTexture()
	{
		Vector3[] worldCorners = this.uiTexture.worldCorners;
		Vector3 vector = this.xui.playerUI.camera.WorldToScreenPoint(worldCorners[2]);
		Vector3 vector2 = this.xui.playerUI.camera.WorldToScreenPoint(worldCorners[0]);
		int num = Mathf.RoundToInt(vector.x - vector2.x);
		int num2 = Mathf.RoundToInt(vector.y - vector2.y);
		if (num < 2 || num2 < 2)
		{
			return;
		}
		if (this.rt != null && this.rt.width == num && this.rt.height == num2)
		{
			return;
		}
		this.destroyRenderTexture();
		this.rt = new RenderTexture(num, num2, 16);
		this.rt.Create();
		this.Texture = (this.videoPlayer.targetTexture = this.rt);
	}

	// Token: 0x06008F88 RID: 36744 RVA: 0x003623CC File Offset: 0x003605CC
	[PublicizedFrom(EAccessModifier.Private)]
	public void destroyRenderTexture()
	{
		if (this.rt == null)
		{
			return;
		}
		this.Texture = (this.videoPlayer.targetTexture = null);
		this.rt.Release();
		global::UnityEngine.Object.Destroy(this.rt);
		this.rt = null;
	}

	// Token: 0x06008F89 RID: 36745 RVA: 0x0036241A File Offset: 0x0036061A
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnVideoPrepared(VideoPlayer _source)
	{
		ThreadManager.StartCoroutine(this.playCo());
	}

	// Token: 0x06008F8A RID: 36746 RVA: 0x00362428 File Offset: 0x00360628
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator playCo()
	{
		int i = 0;
		while ((long)i <= 2L)
		{
			yield return null;
			int num = i;
			i = num + 1;
		}
		this.videoPlayer.Play();
		this.updateVolumeLevel();
		yield break;
	}

	// Token: 0x06008F8B RID: 36747 RVA: 0x00362437 File Offset: 0x00360637
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnVideoErrorReceived(VideoPlayer _source, string _message)
	{
		Log.Error("[XUi] Video player encountered an error. Skipping video. Message: " + _message);
		XUiV_Video.VideoErrorDelegate videoError = this.VideoError;
		if (videoError == null)
		{
			return;
		}
		videoError(this);
	}

	// Token: 0x06008F8C RID: 36748 RVA: 0x0036245A File Offset: 0x0036065A
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnVideoFinished(VideoPlayer _source)
	{
		XUiV_Video.VideoFinishedDelegate videoFinished = this.VideoFinished;
		if (videoFinished == null)
		{
			return;
		}
		videoFinished(this);
	}

	// Token: 0x04006921 RID: 26913
	[PublicizedFrom(EAccessModifier.Private)]
	public VideoPlayer videoPlayer;

	// Token: 0x04006922 RID: 26914
	[PublicizedFrom(EAccessModifier.Private)]
	public RenderTexture rt;

	// Token: 0x04006923 RID: 26915
	[PublicizedFrom(EAccessModifier.Private)]
	public const uint FrameDelay = 2U;

	// Token: 0x04006924 RID: 26916
	[PublicizedFrom(EAccessModifier.Private)]
	public bool loop;

	// Token: 0x04006925 RID: 26917
	[PublicizedFrom(EAccessModifier.Private)]
	public string videoUri;

	// Token: 0x04006926 RID: 26918
	[PublicizedFrom(EAccessModifier.Private)]
	public bool videoUriChanged;

	// Token: 0x04006927 RID: 26919
	[PublicizedFrom(EAccessModifier.Private)]
	public VideoAspectRatio videoAspect = VideoAspectRatio.FitInside;

	// Token: 0x04006928 RID: 26920
	[PublicizedFrom(EAccessModifier.Private)]
	public EnumGamePrefs volumeSetting = EnumGamePrefs.OptionsMenuMusicVolumeLevel;

	// Token: 0x02001192 RID: 4498
	// (Invoke) Token: 0x06008F8E RID: 36750
	public delegate void VideoErrorDelegate(XUiV_Video _sender);

	// Token: 0x02001193 RID: 4499
	// (Invoke) Token: 0x06008F92 RID: 36754
	public delegate void VideoFinishedDelegate(XUiV_Video _sender);
}
