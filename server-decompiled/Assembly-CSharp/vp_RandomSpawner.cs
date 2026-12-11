using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200160A RID: 5642
[RequireComponent(typeof(AudioSource))]
public class vp_RandomSpawner : MonoBehaviour
{
	// Token: 0x0600AFC5 RID: 44997 RVA: 0x0041A020 File Offset: 0x00418220
	[PublicizedFrom(EAccessModifier.Private)]
	public void Awake()
	{
		if (this.SpawnObjects == null)
		{
			return;
		}
		int num = global::UnityEngine.Random.Range(0, this.SpawnObjects.Count);
		if (this.SpawnObjects[num] == null)
		{
			return;
		}
		((GameObject)vp_Utility.Instantiate(this.SpawnObjects[num], base.transform.position, base.transform.rotation)).transform.Rotate(global::UnityEngine.Random.rotation.eulerAngles);
		this.m_Audio = base.GetComponent<AudioSource>();
		this.m_Audio.playOnAwake = true;
		if (this.Sound != null)
		{
			this.m_Audio.rolloffMode = AudioRolloffMode.Linear;
			this.m_Audio.clip = this.Sound;
			this.m_Audio.pitch = global::UnityEngine.Random.Range(this.SoundMinPitch, this.SoundMaxPitch) * Time.timeScale;
			this.m_Audio.Play();
		}
	}

	// Token: 0x040082FC RID: 33532
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public AudioSource m_Audio;

	// Token: 0x040082FD RID: 33533
	public AudioClip Sound;

	// Token: 0x040082FE RID: 33534
	public float SoundMinPitch = 0.8f;

	// Token: 0x040082FF RID: 33535
	public float SoundMaxPitch = 1.2f;

	// Token: 0x04008300 RID: 33536
	public bool RandomAngle = true;

	// Token: 0x04008301 RID: 33537
	public List<GameObject> SpawnObjects;
}
