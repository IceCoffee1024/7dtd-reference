using System;

namespace DynamicMusic
{
	// Token: 0x02001A97 RID: 6807
	public abstract class ContentPlayer : IPlayable
	{
		// Token: 0x170019CC RID: 6604
		// (get) Token: 0x0600CE14 RID: 52756 RVA: 0x004B10DF File Offset: 0x004AF2DF
		// (set) Token: 0x0600CE15 RID: 52757 RVA: 0x004B10E7 File Offset: 0x004AF2E7
		public virtual float Volume { get; set; } = 1f;

		// Token: 0x170019CD RID: 6605
		// (get) Token: 0x0600CE16 RID: 52758 RVA: 0x004B10F0 File Offset: 0x004AF2F0
		// (set) Token: 0x0600CE17 RID: 52759 RVA: 0x004B10F8 File Offset: 0x004AF2F8
		public virtual bool IsDone
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x170019CE RID: 6606
		// (get) Token: 0x0600CE18 RID: 52760 RVA: 0x004B1101 File Offset: 0x004AF301
		// (set) Token: 0x0600CE19 RID: 52761 RVA: 0x004B1109 File Offset: 0x004AF309
		public virtual bool IsPaused
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x170019CF RID: 6607
		// (get) Token: 0x0600CE1A RID: 52762 RVA: 0x004B1112 File Offset: 0x004AF312
		// (set) Token: 0x0600CE1B RID: 52763 RVA: 0x004B111A File Offset: 0x004AF31A
		public virtual bool IsPlaying
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x170019D0 RID: 6608
		// (get) Token: 0x0600CE1C RID: 52764 RVA: 0x004B1123 File Offset: 0x004AF323
		// (set) Token: 0x0600CE1D RID: 52765 RVA: 0x004B112B File Offset: 0x004AF32B
		public virtual bool IsReady
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x0600CE1E RID: 52766
		public abstract void Init();

		// Token: 0x0600CE1F RID: 52767 RVA: 0x004B1134 File Offset: 0x004AF334
		public virtual void Play()
		{
			this.IsDone = false;
			this.IsPlaying = true;
			this.IsPaused = false;
		}

		// Token: 0x0600CE20 RID: 52768 RVA: 0x004B114B File Offset: 0x004AF34B
		public virtual void Pause()
		{
			this.IsPlaying = false;
			this.IsPaused = true;
		}

		// Token: 0x0600CE21 RID: 52769 RVA: 0x004B115B File Offset: 0x004AF35B
		public virtual void UnPause()
		{
			this.IsPlaying = true;
			this.IsPaused = false;
		}

		// Token: 0x0600CE22 RID: 52770 RVA: 0x004B116B File Offset: 0x004AF36B
		public virtual void Stop()
		{
			this.IsDone = true;
			this.IsPlaying = false;
			this.IsPaused = false;
		}

		// Token: 0x0600CE23 RID: 52771 RVA: 0x004B1182 File Offset: 0x004AF382
		[PublicizedFrom(EAccessModifier.Protected)]
		public ContentPlayer()
		{
		}
	}
}
