using System;

namespace SharpEXR.AttributeTypes
{
	// Token: 0x02001741 RID: 5953
	public struct Rational
	{
		// Token: 0x0600B9B9 RID: 47545 RVA: 0x004490B6 File Offset: 0x004472B6
		public Rational(int numerator, uint denominator)
		{
			this.Numerator = numerator;
			this.Denominator = denominator;
		}

		// Token: 0x0600B9BA RID: 47546 RVA: 0x004490C6 File Offset: 0x004472C6
		public override string ToString()
		{
			return string.Format("{0}/{1}", this.Numerator, this.Denominator);
		}

		// Token: 0x17001758 RID: 5976
		// (get) Token: 0x0600B9BB RID: 47547 RVA: 0x004490E8 File Offset: 0x004472E8
		public double Value
		{
			get
			{
				return (double)this.Numerator / this.Denominator;
			}
		}

		// Token: 0x04008AB7 RID: 35511
		public readonly int Numerator;

		// Token: 0x04008AB8 RID: 35512
		public readonly uint Denominator;
	}
}
