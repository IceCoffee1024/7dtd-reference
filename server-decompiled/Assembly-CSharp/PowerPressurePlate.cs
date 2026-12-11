using System;
using Audio;

// Token: 0x0200092A RID: 2346
public class PowerPressurePlate : PowerTrigger
{
	// Token: 0x17000755 RID: 1877
	// (get) Token: 0x06004365 RID: 17253 RVA: 0x000817A2 File Offset: 0x0007F9A2
	public override PowerItem.PowerItemTypes PowerItemType
	{
		get
		{
			return PowerItem.PowerItemTypes.PressurePlate;
		}
	}

	// Token: 0x17000756 RID: 1878
	// (get) Token: 0x06004366 RID: 17254 RVA: 0x001A661E File Offset: 0x001A481E
	// (set) Token: 0x06004367 RID: 17255 RVA: 0x001A6626 File Offset: 0x001A4826
	public bool Pressed
	{
		get
		{
			return this.pressed;
		}
		set
		{
			this.pressed = value;
			if (this.pressed && !this.lastPressed)
			{
				Manager.BroadcastPlay(this.Position.ToVector3(), "pressureplate_down", 0f);
			}
			this.lastPressed = this.pressed;
		}
	}

	// Token: 0x06004368 RID: 17256 RVA: 0x001A6668 File Offset: 0x001A4868
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void CheckForActiveChange()
	{
		base.CheckForActiveChange();
		if (!this.pressed && this.lastPressed)
		{
			Manager.BroadcastPlay(this.Position.ToVector3(), "pressureplate_up", 0f);
			if (this.powerTime == 0f)
			{
				this.isActive = false;
				this.HandleDisconnectChildren();
				base.SendHasLocalChangesToRoot();
				this.powerTime = -1f;
			}
		}
	}

	// Token: 0x06004369 RID: 17257 RVA: 0x001A66D0 File Offset: 0x001A48D0
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void HandleSoundDisable()
	{
		base.HandleSoundDisable();
		this.lastPressed = this.pressed;
		this.pressed = false;
	}

	// Token: 0x040036C7 RID: 14023
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool pressed;

	// Token: 0x040036C8 RID: 14024
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool lastPressed;
}
