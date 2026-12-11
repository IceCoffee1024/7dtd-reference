using System;

// Token: 0x0200155C RID: 5468
public static class MetricConversion
{
	// Token: 0x0600AB4A RID: 43850 RVA: 0x00400B84 File Offset: 0x003FED84
	public static string ToShortestBytesString(long bytes)
	{
		if (bytes < 1024L)
		{
			return string.Format("{0} B", bytes);
		}
		if (bytes < 1048576L)
		{
			return string.Format("{0:F2} KB", 0.0009765625 * (double)bytes);
		}
		if (bytes < 1073741824L)
		{
			return string.Format("{0:F2} MB", 9.5367431640625E-07 * (double)bytes);
		}
		return string.Format("{0:F2} GB", 9.313225746154785E-10 * (double)bytes);
	}

	// Token: 0x04007F29 RID: 32553
	public const double nanoToMilli = 1E-06;

	// Token: 0x04007F2A RID: 32554
	public const int kilobyte = 1024;

	// Token: 0x04007F2B RID: 32555
	public const int megabyte = 1048576;

	// Token: 0x04007F2C RID: 32556
	public const int gigabyte = 1073741824;

	// Token: 0x04007F2D RID: 32557
	public const double bytesToKilobyte = 0.0009765625;

	// Token: 0x04007F2E RID: 32558
	public const double bytesToMegabyte = 9.5367431640625E-07;

	// Token: 0x04007F2F RID: 32559
	public const double bytesToGigabyte = 9.313225746154785E-10;
}
