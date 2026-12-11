using System;
using UnityEngine;

namespace JBooth.MicroSplat
{
	// Token: 0x02001DC3 RID: 7619
	public class MicroSplatRuntimeUtil
	{
		// Token: 0x0600E111 RID: 57617 RVA: 0x00501A04 File Offset: 0x004FFC04
		public static Vector2 UnityUVScaleToUVScale(Vector2 uv, Terrain t)
		{
			float x = t.terrainData.size.x;
			float z = t.terrainData.size.z;
			uv.x = 1f / (uv.x / x);
			uv.y = 1f / (uv.y / z);
			return uv;
		}

		// Token: 0x0600E112 RID: 57618 RVA: 0x00501A60 File Offset: 0x004FFC60
		public static Vector2 UVScaleToUnityUVScale(Vector2 uv, Terrain t)
		{
			float x = t.terrainData.size.x;
			float z = t.terrainData.size.z;
			if (uv.x < 0f)
			{
				uv.x = 0.001f;
			}
			if (uv.y < 0f)
			{
				uv.y = 0.001f;
			}
			uv.x = x / uv.x;
			uv.y = z / uv.y;
			return uv;
		}
	}
}
