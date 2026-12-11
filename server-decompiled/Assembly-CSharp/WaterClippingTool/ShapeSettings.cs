using System;
using UnityEngine;

namespace WaterClippingTool
{
	// Token: 0x02001698 RID: 5784
	[Serializable]
	public class ShapeSettings : IEquatable<ShapeSettings>
	{
		// Token: 0x170015E7 RID: 5607
		// (get) Token: 0x0600B51B RID: 46363 RVA: 0x0043CA70 File Offset: 0x0043AC70
		public bool hasPlane
		{
			get
			{
				return this.plane != WaterClippingPlanePlacer.DisabledPlaneVec;
			}
		}

		// Token: 0x0600B51C RID: 46364 RVA: 0x0043CA82 File Offset: 0x0043AC82
		public ShapeSettings()
		{
			this.ResetToDefault();
		}

		// Token: 0x0600B51D RID: 46365 RVA: 0x0043CA98 File Offset: 0x0043AC98
		public void ResetToDefault()
		{
			this.shapeName = string.Empty;
			this.shapeModel = null;
			this.modelOffset = WaterClippingPlanePlacer.DefaultModelOffset;
			this.plane = WaterClippingPlanePlacer.DisabledPlaneVec;
			this.waterFlowMask = BlockFaceFlag.All;
		}

		// Token: 0x0600B51E RID: 46366 RVA: 0x0043CACA File Offset: 0x0043ACCA
		public void CopyFrom(ShapeSettings other)
		{
			this.shapeName = other.shapeName;
			this.shapeModel = other.shapeModel;
			this.modelOffset = other.modelOffset;
			this.plane = other.plane;
			this.waterFlowMask = other.waterFlowMask;
		}

		// Token: 0x0600B51F RID: 46367 RVA: 0x0043CB08 File Offset: 0x0043AD08
		public bool Equals(ShapeSettings other)
		{
			return !(this.plane != other.plane) && !(this.shapeName != other.shapeName) && !(this.shapeModel != other.shapeModel) && !(this.modelOffset != other.modelOffset) && this.waterFlowMask == other.waterFlowMask;
		}

		// Token: 0x040087AC RID: 34732
		public string shapeName;

		// Token: 0x040087AD RID: 34733
		public GameObject shapeModel;

		// Token: 0x040087AE RID: 34734
		public Vector3 modelOffset;

		// Token: 0x040087AF RID: 34735
		public Vector4 plane;

		// Token: 0x040087B0 RID: 34736
		public BlockFaceFlag waterFlowMask = BlockFaceFlag.All;
	}
}
