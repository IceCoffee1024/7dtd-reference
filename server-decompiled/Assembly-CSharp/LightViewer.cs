using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001287 RID: 4743
public class LightViewer : MonoBehaviour
{
	// Token: 0x06009682 RID: 38530 RVA: 0x0038ED4A File Offset: 0x0038CF4A
	public static void SetEnabled(bool _on)
	{
		LightViewer.IsEnabled = _on;
		LightLOD.DebugViewDistance = (_on ? float.MaxValue : 0f);
	}

	// Token: 0x06009683 RID: 38531 RVA: 0x0038ED66 File Offset: 0x0038CF66
	public void OnDestroy()
	{
		this.Disable();
	}

	// Token: 0x06009684 RID: 38532 RVA: 0x0038ED6E File Offset: 0x0038CF6E
	public void SetUpdateFrequency(float _updateFrequency)
	{
		this.updateFrequency = _updateFrequency;
	}

	// Token: 0x06009685 RID: 38533 RVA: 0x0038ED78 File Offset: 0x0038CF78
	public void Disable()
	{
		for (int i = 0; i < this.spheres.Count; i++)
		{
			global::UnityEngine.Object.DestroyImmediate(this.spheres[i]);
		}
		this.spheres.Clear();
		this.TurnOnAllLights();
		this.allLights = null;
	}

	// Token: 0x06009686 RID: 38534 RVA: 0x0038EDC4 File Offset: 0x0038CFC4
	public void TurnOnAllLights()
	{
		foreach (KeyValuePair<Light, bool> keyValuePair in this.lightsOn)
		{
			if (keyValuePair.Key != null)
			{
				keyValuePair.Key.enabled = keyValuePair.Value;
			}
		}
		this.lightsOn.Clear();
	}

	// Token: 0x06009687 RID: 38535 RVA: 0x0038EE40 File Offset: 0x0038D040
	public void TurnOffAllLights()
	{
		if (this.allLights == null)
		{
			this.allLights = global::UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
		}
		this.lightsOn.Clear();
		for (int i = 0; i < this.allLights.Length; i++)
		{
			if (this.allLights[i].type != LightType.Directional)
			{
				this.lightsOn.Add(this.allLights[i], this.allLights[i].enabled);
				this.allLights[i].enabled = false;
			}
		}
	}

	// Token: 0x06009688 RID: 38536 RVA: 0x0038EEC0 File Offset: 0x0038D0C0
	public void Update()
	{
		if (this.lightsOn.Count > 0)
		{
			return;
		}
		if (!LightViewer.IsEnabled)
		{
			this.Disable();
			return;
		}
		if (this.sourceSphereClear == null)
		{
			this.sourceSphereClear = Resources.Load<GameObject>("Prefabs/LightViewerClear");
		}
		if (this.sourceSphereInc == null)
		{
			this.sourceSphereInc = Resources.Load<GameObject>("Prefabs/LightViewerInc");
		}
		if (this.sourceSphereInvInc == null)
		{
			this.sourceSphereInvInc = Resources.Load<GameObject>("Prefabs/LightViewerInvInc");
		}
		if (this.sourceSphereColor == null)
		{
			this.sourceSphereColor = Resources.Load<GameObject>("Prefabs/LightViewerColor");
		}
		if (this.sourceSphereInvColor == null)
		{
			this.sourceSphereInvColor = Resources.Load<GameObject>("Prefabs/LightViewerInvColor");
		}
		if (this.sourceSphereNoShadowColor == null)
		{
			this.sourceSphereNoShadowColor = Resources.Load<GameObject>("Prefabs/LightViewerNoShadowColor");
		}
		if (this.sourceSphereNoShadowInvColor == null)
		{
			this.sourceSphereNoShadowInvColor = Resources.Load<GameObject>("Prefabs/LightViewerNoShadowInvColor");
		}
		if ((this.prevCameraPos - Camera.main.transform.position).magnitude > 1f || Time.realtimeSinceStartup >= this.timeLastGathered + this.updateFrequency)
		{
			this.allLights = global::UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
			for (int i = 0; i < this.spheres.Count; i++)
			{
				global::UnityEngine.Object.DestroyImmediate(this.spheres[i]);
			}
			this.spheres.Clear();
			if (this.noShadowList == null)
			{
				this.noShadowList = new List<Light>();
			}
			if (this.shadowList == null)
			{
				this.shadowList = new List<Light>();
			}
			for (int j = 0; j < this.allLights.Length; j++)
			{
				if (this.allLights[j].type != LightType.Directional)
				{
					if (this.allLights[j].shadows == LightShadows.None)
					{
						this.noShadowList.Add(this.allLights[j]);
					}
					else
					{
						this.shadowList.Add(this.allLights[j]);
					}
				}
			}
			for (int k = 0; k < this.noShadowList.Count; k++)
			{
				if (this.noShadowList[k].type != LightType.Directional)
				{
					GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.sourceSphereClear);
					gameObject.transform.position = this.noShadowList[k].transform.position;
					gameObject.transform.localScale = Vector3.one * this.noShadowList[k].range * 2f;
					gameObject.transform.parent = GameManager.Instance.gameObject.transform;
					gameObject.GetComponent<Renderer>().sortingOrder = k;
					this.spheres.Add(gameObject);
					if (this.noShadowList[k].enabled)
					{
						bool flag = (Camera.main.transform.position - this.noShadowList[k].transform.position).magnitude < this.noShadowList[k].range;
						gameObject = global::UnityEngine.Object.Instantiate<GameObject>(flag ? this.sourceSphereInvInc : this.sourceSphereInc);
						gameObject.transform.position = this.noShadowList[k].transform.position;
						gameObject.transform.localScale = Vector3.one * this.noShadowList[k].range * 2f;
						gameObject.transform.parent = GameManager.Instance.gameObject.transform;
						gameObject.GetComponent<Renderer>().sortingOrder = k + this.noShadowList.Count;
						this.spheres.Add(gameObject);
						gameObject = global::UnityEngine.Object.Instantiate<GameObject>(flag ? this.sourceSphereNoShadowInvColor : this.sourceSphereNoShadowColor);
						gameObject.transform.position = this.noShadowList[k].transform.position;
						gameObject.transform.localScale = Vector3.one * this.noShadowList[k].range * 2f;
						gameObject.transform.parent = GameManager.Instance.gameObject.transform;
						gameObject.GetComponent<Renderer>().sortingOrder = k + this.noShadowList.Count * 2;
						this.spheres.Add(gameObject);
					}
				}
			}
			for (int l = 0; l < this.shadowList.Count; l++)
			{
				if (this.shadowList[l].type != LightType.Directional)
				{
					GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.sourceSphereClear);
					gameObject2.transform.position = this.shadowList[l].transform.position;
					gameObject2.transform.localScale = Vector3.one * this.shadowList[l].range * 2f;
					gameObject2.transform.parent = GameManager.Instance.gameObject.transform;
					gameObject2.GetComponent<Renderer>().sortingOrder = l + this.noShadowList.Count * 3;
					this.spheres.Add(gameObject2);
					if (this.shadowList[l].enabled)
					{
						bool flag2 = (Camera.main.transform.position - this.shadowList[l].transform.position).magnitude < this.shadowList[l].range;
						gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(flag2 ? this.sourceSphereInvInc : this.sourceSphereInc);
						gameObject2.transform.position = this.shadowList[l].transform.position;
						gameObject2.transform.localScale = Vector3.one * this.shadowList[l].range * 2f;
						gameObject2.transform.parent = GameManager.Instance.gameObject.transform;
						gameObject2.GetComponent<Renderer>().sortingOrder = l + this.shadowList.Count + this.noShadowList.Count * 3;
						this.spheres.Add(gameObject2);
						gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(flag2 ? this.sourceSphereInvColor : this.sourceSphereColor);
						gameObject2.transform.position = this.shadowList[l].transform.position;
						gameObject2.transform.localScale = Vector3.one * this.shadowList[l].range * 2f;
						gameObject2.transform.parent = GameManager.Instance.gameObject.transform;
						gameObject2.GetComponent<Renderer>().sortingOrder = l + this.shadowList.Count * 2 + this.noShadowList.Count * 3;
						this.spheres.Add(gameObject2);
					}
				}
			}
			this.noShadowList.Clear();
			this.shadowList.Clear();
			this.prevCameraPos = Camera.main.transform.position;
			this.timeLastGathered = Time.realtimeSinceStartup;
		}
	}

	// Token: 0x040070EE RID: 28910
	public static bool IsEnabled;

	// Token: 0x040070EF RID: 28911
	public static bool IsAllOff;

	// Token: 0x040070F0 RID: 28912
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Light[] allLights;

	// Token: 0x040070F1 RID: 28913
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Dictionary<Light, bool> lightsOn = new Dictionary<Light, bool>();

	// Token: 0x040070F2 RID: 28914
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public List<GameObject> spheres = new List<GameObject>();

	// Token: 0x040070F3 RID: 28915
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public GameObject sourceSphereClear;

	// Token: 0x040070F4 RID: 28916
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public GameObject sourceSphereInc;

	// Token: 0x040070F5 RID: 28917
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public GameObject sourceSphereInvInc;

	// Token: 0x040070F6 RID: 28918
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public GameObject sourceSphereColor;

	// Token: 0x040070F7 RID: 28919
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public GameObject sourceSphereInvColor;

	// Token: 0x040070F8 RID: 28920
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public GameObject sourceSphereNoShadowColor;

	// Token: 0x040070F9 RID: 28921
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public GameObject sourceSphereNoShadowInvColor;

	// Token: 0x040070FA RID: 28922
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float timeLastGathered;

	// Token: 0x040070FB RID: 28923
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float updateFrequency = 1f;

	// Token: 0x040070FC RID: 28924
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Vector3 prevCameraPos;

	// Token: 0x040070FD RID: 28925
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public List<Light> noShadowList;

	// Token: 0x040070FE RID: 28926
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public List<Light> shadowList;
}
