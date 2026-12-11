using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x0200118E RID: 4494
public class XUiV_Texture : XUiV_TextureBased
{
	// Token: 0x17001142 RID: 4418
	// (set) Token: 0x06008F38 RID: 36664 RVA: 0x00361536 File Offset: 0x0035F736
	public override Texture Texture
	{
		set
		{
			if (this.AutoUnload && base.Texture != null)
			{
				this.UnloadTexture();
			}
			base.Texture = value;
			if (value == null)
			{
				this.isExternalTexture = false;
			}
		}
	}

	// Token: 0x17001143 RID: 4419
	// (get) Token: 0x06008F39 RID: 36665 RVA: 0x0036156B File Offset: 0x0035F76B
	// (set) Token: 0x06008F3A RID: 36666 RVA: 0x00361573 File Offset: 0x0035F773
	[XuiXmlAttribute("textures", false)]
	public string[] TextureUris
	{
		get
		{
			return this.textureUris;
		}
		set
		{
			if (value == null || value.Length == 0)
			{
				this.textureUris = Array.Empty<string>();
				this.Texture = null;
				base.SetDirty();
				return;
			}
			this.textureUris = value;
			this.loadTexture(0);
		}
	}

	// Token: 0x17001144 RID: 4420
	// (get) Token: 0x06008F3B RID: 36667 RVA: 0x003615A3 File Offset: 0x0035F7A3
	// (set) Token: 0x06008F3C RID: 36668 RVA: 0x003615AD File Offset: 0x0035F7AD
	[XuiXmlAttribute("texture", false)]
	public string Path
	{
		get
		{
			return this.textureUris[0];
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				this.TextureUris = null;
				return;
			}
			if (this.TextureUris.Length == 1 && this.TextureUris[0] == value)
			{
				return;
			}
			this.TextureUris = new string[] { value };
		}
	}

	// Token: 0x17001145 RID: 4421
	// (get) Token: 0x06008F3D RID: 36669 RVA: 0x003615EB File Offset: 0x0035F7EB
	// (set) Token: 0x06008F3E RID: 36670 RVA: 0x003615F3 File Offset: 0x0035F7F3
	[XuiXmlAttribute("autounload", false)]
	public bool AutoUnload
	{
		get
		{
			return this.autoUnload;
		}
		set
		{
			if (this.autoUnload == value)
			{
				return;
			}
			this.autoUnload = value;
		}
	}

	// Token: 0x06008F3F RID: 36671 RVA: 0x00361606 File Offset: 0x0035F806
	public XUiV_Texture(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x06008F40 RID: 36672 RVA: 0x0036161C File Offset: 0x0035F81C
	[PublicizedFrom(EAccessModifier.Private)]
	public void loadTexture(int _index = 0)
	{
		if (_index >= this.TextureUris.Length)
		{
			return;
		}
		string text = this.TextureUris[_index];
		try
		{
			string text2;
			if (ModManager.TryPatchModPathString(text, out text2))
			{
				this.<loadTexture>g__FetchWwwTexture|15_0(_index, "file://" + text2);
			}
			else if (text[0] == '@' && text[1] != ':')
			{
				string text3 = text.Substring(1);
				if (text3.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
				{
					string text4 = text3.Substring(5);
					if (text4[0] != '/' && text4[0] != '\\')
					{
						text3 = new Uri(((Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXServer) ? (Application.dataPath + "/../../") : (Application.dataPath + "/../")) + text4).AbsoluteUri;
					}
				}
				this.<loadTexture>g__FetchWwwTexture|15_0(_index, text3);
			}
			else
			{
				this.xui.LoadData<Texture>(text, delegate(Texture _o)
				{
					this.Texture = _o;
					this.isExternalTexture = false;
				});
			}
		}
		catch (Exception ex)
		{
			Log.Exception(ex, "[XUi] Could not load texture: " + text + ", on " + base.GetXuiHierarchy(), "Engine.XUi", new SdtdErrorCodes?(SdtdErrorCodes.TextureLoadError));
		}
		base.SetDirty();
	}

	// Token: 0x06008F41 RID: 36673 RVA: 0x00361758 File Offset: 0x0035F958
	public override void UnloadTexture()
	{
		Texture texture = this.Texture;
		base.UnloadTexture();
		this.TextureUris = null;
		if (texture == null)
		{
			return;
		}
		if (!this.isExternalTexture)
		{
			Resources.UnloadAsset(texture);
			return;
		}
		global::UnityEngine.Object.DestroyImmediate(texture);
	}

	// Token: 0x06008F43 RID: 36675 RVA: 0x003617A8 File Offset: 0x0035F9A8
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public void <loadTexture>g__FetchWwwTexture|15_0(int _currentIndex, string _fetchUri)
	{
		_fetchUri = _fetchUri.Replace("#", "%23").Replace("+", "%2B");
		UnityWebRequest texture = UnityWebRequestTexture.GetTexture(_fetchUri);
		texture.SendWebRequest();
		ThreadManager.StartCoroutine(this.<loadTexture>g__WaitForWwwData|15_1(_currentIndex, texture, _fetchUri));
	}

	// Token: 0x06008F44 RID: 36676 RVA: 0x003617F3 File Offset: 0x0035F9F3
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator <loadTexture>g__WaitForWwwData|15_1(int _currentIndex, UnityWebRequest _www, string _fetchUri)
	{
		while (!_www.isDone)
		{
			yield return null;
		}
		if (_www.result != UnityWebRequest.Result.Success)
		{
			if (this.TextureUris.Length == 1)
			{
				Log.Warning(string.Concat(new string[] { "[XUi] Retrieving texture file from '", _fetchUri, "' failed (", _www.error, ")." }));
			}
			else if (_currentIndex + 1 < this.TextureUris.Length)
			{
				Log.Warning(string.Format("[XUi] Retrieving texture file {0} from '{1}' failed: ({2}). Trying next URI.", _currentIndex + 1, _fetchUri, _www.error));
				this.loadTexture(_currentIndex + 1);
			}
			else
			{
				Log.Warning(string.Format("[XUi] Retrieving texture file {0} from '{1}' failed: ({2}). No URIs successful.", _currentIndex + 1, _fetchUri, _www.error));
			}
			yield break;
		}
		Texture2D texture = ((DownloadHandlerTexture)_www.downloadHandler).texture;
		this.Texture = TextureUtils.CloneTexture(texture, false, false, true);
		global::UnityEngine.Object.DestroyImmediate(texture);
		_www.Dispose();
		this.isExternalTexture = true;
		yield break;
	}

	// Token: 0x0400690C RID: 26892
	[PublicizedFrom(EAccessModifier.Private)]
	public string[] textureUris = Array.Empty<string>();

	// Token: 0x0400690D RID: 26893
	[PublicizedFrom(EAccessModifier.Private)]
	public bool autoUnload;

	// Token: 0x0400690E RID: 26894
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool isExternalTexture;
}
