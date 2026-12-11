using System;

namespace SharpEXR
{
	// Token: 0x02001729 RID: 5929
	public struct EXRVersion
	{
		// Token: 0x0600B913 RID: 47379 RVA: 0x00447778 File Offset: 0x00445978
		public EXRVersion(int version, bool multiPart, bool longNames, bool nonImageParts, bool isSingleTiled = false)
		{
			this.Value = (EXRVersionFlags)(version & 255);
			if (version == 1)
			{
				if (multiPart || nonImageParts)
				{
					throw new EXRFormatException("Invalid or corrupt EXR version: Version 1 EXR files cannot be multi part or have non image parts.");
				}
				if (isSingleTiled)
				{
					this.Value |= EXRVersionFlags.IsSinglePartTiled;
				}
				if (longNames)
				{
					this.Value |= EXRVersionFlags.LongNames;
				}
			}
			else
			{
				if (isSingleTiled)
				{
					this.Value |= EXRVersionFlags.IsSinglePartTiled;
				}
				if (longNames)
				{
					this.Value |= EXRVersionFlags.LongNames;
				}
				if (nonImageParts)
				{
					this.Value |= EXRVersionFlags.NonImageParts;
				}
				if (multiPart)
				{
					this.Value |= EXRVersionFlags.MultiPart;
				}
			}
			this.Verify();
		}

		// Token: 0x0600B914 RID: 47380 RVA: 0x00447830 File Offset: 0x00445A30
		public EXRVersion(int value)
		{
			this.Value = (EXRVersionFlags)value;
			this.Verify();
		}

		// Token: 0x0600B915 RID: 47381 RVA: 0x0044783F File Offset: 0x00445A3F
		[PublicizedFrom(EAccessModifier.Private)]
		public void Verify()
		{
			if (this.IsSinglePartTiled && (this.IsMultiPart || this.HasNonImageParts))
			{
				throw new EXRFormatException("Invalid or corrupt EXR version: Version's single part bit was set, but multi part and/or non image data bits were also set.");
			}
		}

		// Token: 0x1700174C RID: 5964
		// (get) Token: 0x0600B916 RID: 47382 RVA: 0x00447864 File Offset: 0x00445A64
		public int Version
		{
			get
			{
				return (int)(this.Value & (EXRVersionFlags)255);
			}
		}

		// Token: 0x1700174D RID: 5965
		// (get) Token: 0x0600B917 RID: 47383 RVA: 0x00447872 File Offset: 0x00445A72
		public bool IsSinglePartTiled
		{
			get
			{
				return this.Value.HasFlag(EXRVersionFlags.IsSinglePartTiled);
			}
		}

		// Token: 0x1700174E RID: 5966
		// (get) Token: 0x0600B918 RID: 47384 RVA: 0x0044788E File Offset: 0x00445A8E
		public bool HasLongNames
		{
			get
			{
				return this.Value.HasFlag(EXRVersionFlags.LongNames);
			}
		}

		// Token: 0x1700174F RID: 5967
		// (get) Token: 0x0600B919 RID: 47385 RVA: 0x004478AA File Offset: 0x00445AAA
		public bool HasNonImageParts
		{
			get
			{
				return this.Value.HasFlag(EXRVersionFlags.NonImageParts);
			}
		}

		// Token: 0x17001750 RID: 5968
		// (get) Token: 0x0600B91A RID: 47386 RVA: 0x004478C6 File Offset: 0x00445AC6
		public bool IsMultiPart
		{
			get
			{
				return this.Value.HasFlag(EXRVersionFlags.MultiPart);
			}
		}

		// Token: 0x17001751 RID: 5969
		// (get) Token: 0x0600B91B RID: 47387 RVA: 0x004478E2 File Offset: 0x00445AE2
		public int MaxNameLength
		{
			get
			{
				if (!this.HasLongNames)
				{
					return 31;
				}
				return 255;
			}
		}

		// Token: 0x04008A52 RID: 35410
		public readonly EXRVersionFlags Value;
	}
}
