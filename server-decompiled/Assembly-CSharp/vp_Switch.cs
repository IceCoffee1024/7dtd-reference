using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200161B RID: 5659
public class vp_Switch : vp_Interactable
{
	// Token: 0x0600B01F RID: 45087 RVA: 0x0041C244 File Offset: 0x0041A444
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Start()
	{
		base.Start();
		if (this.AudioSource == null)
		{
			this.AudioSource = ((base.GetComponent<AudioSource>() == null) ? base.gameObject.AddComponent<AudioSource>() : base.GetComponent<AudioSource>());
		}
	}

	// Token: 0x0600B020 RID: 45088 RVA: 0x0041C281 File Offset: 0x0041A481
	public override bool TryInteract(vp_FPPlayerEventHandler player)
	{
		if (this.Target == null)
		{
			return false;
		}
		if (this.m_Player == null)
		{
			this.m_Player = player;
		}
		this.PlaySound();
		this.Target.SendMessage(this.TargetMessage, SendMessageOptions.DontRequireReceiver);
		return true;
	}

	// Token: 0x0600B021 RID: 45089 RVA: 0x0041C2C4 File Offset: 0x0041A4C4
	public virtual void PlaySound()
	{
		if (this.AudioSource == null)
		{
			return;
		}
		if (this.SwitchSounds.Count == 0)
		{
			return;
		}
		AudioClip audioClip = this.SwitchSounds[global::UnityEngine.Random.Range(0, this.SwitchSounds.Count)];
		if (audioClip == null)
		{
			return;
		}
		this.AudioSource.pitch = global::UnityEngine.Random.Range(this.SwitchPitchRange.x, this.SwitchPitchRange.y);
		this.AudioSource.PlayOneShot(audioClip);
	}

	// Token: 0x0600B022 RID: 45090 RVA: 0x0041C348 File Offset: 0x0041A548
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnTriggerEnter(Collider col)
	{
		if (this.InteractType != vp_Interactable.vp_InteractType.Trigger)
		{
			return;
		}
		foreach (string text in this.RecipientTags)
		{
			if (col.gameObject.tag == text)
			{
				goto IL_004F;
			}
		}
		return;
		IL_004F:
		if (this.m_Player == null)
		{
			this.m_Player = global::UnityEngine.Object.FindAnyObjectByType<vp_FPPlayerEventHandler>();
		}
		this.TryInteract(this.m_Player);
	}

	// Token: 0x04008371 RID: 33649
	public GameObject Target;

	// Token: 0x04008372 RID: 33650
	public string TargetMessage = "";

	// Token: 0x04008373 RID: 33651
	public AudioSource AudioSource;

	// Token: 0x04008374 RID: 33652
	public Vector2 SwitchPitchRange = new Vector2(1f, 1.5f);

	// Token: 0x04008375 RID: 33653
	public List<AudioClip> SwitchSounds = new List<AudioClip>();
}
