using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x0200004B RID: 75
[RequireComponent(typeof(UITexture))]
public class DownloadTexture : MonoBehaviour
{
	// Token: 0x06000198 RID: 408 RVA: 0x0000FCF0 File Offset: 0x0000DEF0
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator Start()
	{
		UnityWebRequest www = UnityWebRequest.Get(this.url);
		yield return www.SendWebRequest();
		this.mTex = DownloadHandlerTexture.GetContent(www);
		if (this.mTex != null)
		{
			UITexture component = base.GetComponent<UITexture>();
			component.mainTexture = this.mTex;
			if (this.pixelPerfect)
			{
				component.MakePixelPerfect();
			}
		}
		www.Dispose();
		yield break;
	}

	// Token: 0x06000199 RID: 409 RVA: 0x0000FCFF File Offset: 0x0000DEFF
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDestroy()
	{
		if (this.mTex != null)
		{
			global::UnityEngine.Object.Destroy(this.mTex);
		}
	}

	// Token: 0x0400024A RID: 586
	public string url = "http://www.yourwebsite.com/logo.png";

	// Token: 0x0400024B RID: 587
	public bool pixelPerfect = true;

	// Token: 0x0400024C RID: 588
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Texture2D mTex;
}
