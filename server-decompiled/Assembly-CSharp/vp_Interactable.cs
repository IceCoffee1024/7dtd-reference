using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001618 RID: 5656
[RequireComponent(typeof(Collider))]
public abstract class vp_Interactable : MonoBehaviour
{
	// Token: 0x0600B013 RID: 45075 RVA: 0x0041BE90 File Offset: 0x0041A090
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Start()
	{
		this.m_Transform = base.transform;
		if (this.RecipientTags.Count == 0)
		{
			this.RecipientTags.Add("Player");
		}
		if (this.InteractType == vp_Interactable.vp_InteractType.Trigger && base.GetComponent<Collider>() != null)
		{
			base.GetComponent<Collider>().isTrigger = true;
		}
	}

	// Token: 0x0600B014 RID: 45076 RVA: 0x0041BEE9 File Offset: 0x0041A0E9
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnEnable()
	{
		if (this.m_Player != null)
		{
			this.m_Player.Register(this);
		}
	}

	// Token: 0x0600B015 RID: 45077 RVA: 0x0041BF05 File Offset: 0x0041A105
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnDisable()
	{
		if (this.m_Player != null)
		{
			this.m_Player.Unregister(this);
		}
	}

	// Token: 0x0600B016 RID: 45078 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool TryInteract(vp_FPPlayerEventHandler player)
	{
		return false;
	}

	// Token: 0x0600B017 RID: 45079 RVA: 0x0041BF24 File Offset: 0x0041A124
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnTriggerEnter(Collider col)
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
		this.m_Player = col.gameObject.GetComponent<vp_FPPlayerEventHandler>();
		if (this.m_Player == null)
		{
			return;
		}
		this.TryInteract(this.m_Player);
	}

	// Token: 0x0600B018 RID: 45080 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void FinishInteraction()
	{
	}

	// Token: 0x0600B019 RID: 45081 RVA: 0x0041BFC0 File Offset: 0x0041A1C0
	[PublicizedFrom(EAccessModifier.Protected)]
	public vp_Interactable()
	{
	}

	// Token: 0x0400835B RID: 33627
	public vp_Interactable.vp_InteractType InteractType;

	// Token: 0x0400835C RID: 33628
	public List<string> RecipientTags = new List<string>();

	// Token: 0x0400835D RID: 33629
	public float InteractDistance;

	// Token: 0x0400835E RID: 33630
	public Texture m_InteractCrosshair;

	// Token: 0x0400835F RID: 33631
	public string InteractText = "";

	// Token: 0x04008360 RID: 33632
	public float DelayShowingText = 2f;

	// Token: 0x04008361 RID: 33633
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Transform m_Transform;

	// Token: 0x04008362 RID: 33634
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public vp_FPController m_Controller;

	// Token: 0x04008363 RID: 33635
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public vp_FPCamera m_Camera;

	// Token: 0x04008364 RID: 33636
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public vp_WeaponHandler m_WeaponHandler;

	// Token: 0x04008365 RID: 33637
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public vp_FPPlayerEventHandler m_Player;

	// Token: 0x02001619 RID: 5657
	public enum vp_InteractType
	{
		// Token: 0x04008367 RID: 33639
		Normal,
		// Token: 0x04008368 RID: 33640
		Trigger,
		// Token: 0x04008369 RID: 33641
		CollisionTrigger
	}
}
