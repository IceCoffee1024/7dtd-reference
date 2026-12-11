using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;
using UnityEngine.UI;

// Token: 0x02001281 RID: 4737
public class LightManager
{
	// Token: 0x06009658 RID: 38488 RVA: 0x0038DF88 File Offset: 0x0038C188
	public static void Init()
	{
		for (int i = 0; i < 512; i++)
		{
			LightManager.regLightBins[i] = new Dictionary<Vector3i, LightManager.RegLightGroup>();
		}
	}

	// Token: 0x06009659 RID: 38489 RVA: 0x0038DFB4 File Offset: 0x0038C1B4
	public static void RegisterMovingLight(Entity owner, Light _light)
	{
		int num = ((owner == null) ? (-1) : owner.entityId);
		List<Light> list;
		if (!LightManager.movingLights.dict.TryGetValue(num, out list))
		{
			list = new List<Light>();
			LightManager.movingLights.Add(num, list);
		}
		list.Add(_light);
	}

	// Token: 0x0600965A RID: 38490 RVA: 0x0038E004 File Offset: 0x0038C204
	public static void UnRegisterMovingLight(Entity owner, Light _light)
	{
		int num = ((owner == null) ? (-1) : owner.entityId);
		List<Light> list;
		if (LightManager.movingLights.dict.TryGetValue(num, out list))
		{
			list.Remove(_light);
			if (list.Count < 1)
			{
				LightManager.movingLights.Remove(num);
			}
		}
	}

	// Token: 0x0600965B RID: 38491 RVA: 0x0038E058 File Offset: 0x0038C258
	public static float RegisterLight(Light _light)
	{
		float range = _light.range;
		if (range > 0f)
		{
			Vector3 vector = _light.transform.position + Origin.position;
			LightManager.RegisterLight(vector - Vector3.one * range, _light, range, vector, LightManager.SearchDir.All, true);
		}
		return range;
	}

	// Token: 0x0600965C RID: 38492 RVA: 0x0038E0A6 File Offset: 0x0038C2A6
	public static void UnRegisterLight(Vector3 _worldPosition, float _lightRange)
	{
		if (_lightRange <= 0f)
		{
			return;
		}
		LightManager.RegisterLight(_worldPosition - Vector3.one * _lightRange, null, _lightRange, _worldPosition, LightManager.SearchDir.All, false);
	}

	// Token: 0x0600965D RID: 38493 RVA: 0x0038E0CC File Offset: 0x0038C2CC
	public static void Clear()
	{
		for (int i = 0; i < 512; i++)
		{
			LightManager.regLightBins[i] = new Dictionary<Vector3i, LightManager.RegLightGroup>();
		}
		LightManager.movingLights.Clear();
		foreach (KeyValuePair<Vector3i, GameObject> keyValuePair in LightManager.debugPoints)
		{
			global::UnityEngine.Object.Destroy(keyValuePair.Value);
		}
		LightManager.debugPoints.Clear();
	}

	// Token: 0x0600965E RID: 38494 RVA: 0x0038E154 File Offset: 0x0038C354
	public static void ShowSearchPattern(bool _bShow = true)
	{
		LightManager.ShowSearchPatternOn = _bShow;
		foreach (KeyValuePair<Vector3i, GameObject> keyValuePair in LightManager.debugPoints)
		{
			keyValuePair.Value.SetActive(LightManager.ShowSearchPatternOn);
		}
	}

	// Token: 0x0600965F RID: 38495 RVA: 0x0038E1B8 File Offset: 0x0038C3B8
	public static void ShowLightLevel(bool _bShow = true)
	{
		LightManager.ShowLightLevelOn = _bShow;
	}

	// Token: 0x06009660 RID: 38496 RVA: 0x000027FC File Offset: 0x000009FC
	public static void UpdateUI()
	{
	}

	// Token: 0x06009661 RID: 38497 RVA: 0x0038E1C0 File Offset: 0x0038C3C0
	[PublicizedFrom(EAccessModifier.Private)]
	public static float GetLightLevelFromMovingLights(int _excludeEntityId, Vector3 _worldPosition)
	{
		float num = 0f;
		foreach (KeyValuePair<int, List<Light>> keyValuePair in LightManager.movingLights.dict)
		{
			if (keyValuePair.Key != _excludeEntityId)
			{
				for (int i = 0; i < keyValuePair.Value.Count; i++)
				{
					num += LightManager.GetLightLevel(keyValuePair.Value[i], _worldPosition, true);
					if (num >= 1f)
					{
						return 1f;
					}
				}
			}
		}
		return Utils.FastClamp01(num);
	}

	// Token: 0x06009662 RID: 38498 RVA: 0x0038E268 File Offset: 0x0038C468
	[PublicizedFrom(EAccessModifier.Private)]
	public static float GetLightLevel(Light _light, Vector3 _worldPosition, bool _bAllowPointToSpot = false)
	{
		if (_light == null || !_light.isActiveAndEnabled)
		{
			return 0f;
		}
		Vector3 vector = _light.transform.position + Origin.position;
		Vector3 vector2 = _worldPosition - vector;
		float range = _light.range;
		float magnitude = vector2.magnitude;
		if (magnitude >= range)
		{
			return 0f;
		}
		Vector3 vector3 = vector;
		vector3.x = Mathf.Floor(vector3.x) + 0.02f;
		vector3.y = Mathf.Floor(vector3.y) + 0.02f;
		vector3.z = Mathf.Floor(vector3.z) + 0.02f;
		if (_worldPosition.x > vector3.x)
		{
			vector3.x += 0.96f;
		}
		if (_worldPosition.y > vector3.y)
		{
			vector3.y += 0.96f;
		}
		if (_worldPosition.z > vector3.z)
		{
			vector3.z += 0.96f;
		}
		Vector3 vector4 = _worldPosition - vector3;
		RaycastHit raycastHit;
		if (Physics.Raycast(new Ray(vector3 - Origin.position, vector4), out raycastHit, range + 0.25f, 65536) && raycastHit.distance < vector4.magnitude - 0.25f)
		{
			return 0f;
		}
		LightType lightType = _light.type;
		float num = _light.spotAngle;
		if (_bAllowPointToSpot && _light.cookie)
		{
			float cookieSize = _light.cookieSize;
			float num2 = Mathf.Sqrt(Mathf.Pow(cookieSize * 0.5f, 2f) + Mathf.Pow(range, 2f));
			num = Mathf.Acos(cookieSize * 0.5f / num2) * 57.295776f;
			lightType = LightType.Spot;
		}
		Color color = _light.color;
		if (lightType != LightType.Spot)
		{
			return (1f - magnitude / range) * Utils.FastClamp01(_light.intensity) * SkyManager.GetLuma(color) * color.a;
		}
		float num3 = Vector3.Dot(_light.transform.forward, vector2.normalized);
		float num4 = 1f - num / 180f;
		num4 = Utils.FastClamp01(num4 * 1.1f);
		if (num3 < num4)
		{
			return 0f;
		}
		float num5 = Utils.FastClamp01(num3);
		if (num4 < 1f)
		{
			num5 = (num3 - num4) / (1f - num4);
		}
		num5 = Mathf.Pow(num5, 1.25f);
		return (1f - magnitude / range) * Utils.FastClamp01(_light.intensity) * SkyManager.GetLuma(color) * num5;
	}

	// Token: 0x06009663 RID: 38499 RVA: 0x0038E4EC File Offset: 0x0038C6EC
	[PublicizedFrom(EAccessModifier.Private)]
	public static float BlockLight(Vector3 _worldPosition)
	{
		float num = 1f;
		Vector3i vector3i = World.worldToBlockPos(_worldPosition);
		IChunk chunkFromWorldPos = GameManager.Instance.World.GetChunkFromWorldPos(vector3i);
		if (chunkFromWorldPos != null && vector3i.y >= 0 && vector3i.y < 255)
		{
			num = (float)Utils.FastMax(chunkFromWorldPos.GetLight(vector3i.x, vector3i.y, vector3i.z, Chunk.LIGHT_TYPE.SUN), chunkFromWorldPos.GetLight(vector3i.x, vector3i.y + 1, vector3i.z, Chunk.LIGHT_TYPE.SUN));
			num /= 15f;
		}
		return num;
	}

	// Token: 0x06009664 RID: 38500 RVA: 0x0038E574 File Offset: 0x0038C774
	[PublicizedFrom(EAccessModifier.Private)]
	public static float CalcShadeLight(Vector3 _worldPosition)
	{
		bool flag = false;
		Vector3 vector;
		if (SkyManager.GetSunIntensity() < 0.05f)
		{
			vector = SkyManager.GetMoonDirection();
			if (vector.y > -0.087f)
			{
				return 0f;
			}
			flag = true;
		}
		else
		{
			vector = SkyManager.GetSunLightDirection();
		}
		float num = (float)(flag ? (-1) : 1);
		Vector3 vector2 = _worldPosition - Origin.position;
		RaycastHit raycastHit;
		if (Physics.Raycast(new Ray(vector2, -vector), out raycastHit, float.PositiveInfinity, 8454417) && raycastHit.distance < float.PositiveInfinity)
		{
			num = 0f;
		}
		return num;
	}

	// Token: 0x06009665 RID: 38501 RVA: 0x0038E5FC File Offset: 0x0038C7FC
	[PublicizedFrom(EAccessModifier.Private)]
	public static float GetLightLevel(Vector3 _worldPosition)
	{
		float num = 0f;
		Dictionary<Vector3, Light> lightsEffecting = LightManager.GetLightsEffecting(_worldPosition);
		if (lightsEffecting != null && lightsEffecting.Count > 0)
		{
			LightManager.lightsEffectingRemovals.Clear();
			foreach (KeyValuePair<Vector3, Light> keyValuePair in lightsEffecting)
			{
				Light value = keyValuePair.Value;
				if (value == null)
				{
					LightManager.lightsEffectingRemovals.Add(keyValuePair.Key);
				}
				else
				{
					num += LightManager.GetLightLevel(value, _worldPosition, false);
					if (num >= 1f)
					{
						break;
					}
				}
			}
			for (int i = LightManager.lightsEffectingRemovals.Count - 1; i >= 0; i--)
			{
				lightsEffecting.Remove(LightManager.lightsEffectingRemovals[i]);
			}
		}
		if (num >= 1f)
		{
			return 1f;
		}
		float num2 = Mathf.Pow(WorldEnvironment.AmbientTotal, 0.6f);
		num += num2 * 0.5f;
		num += LightManager.BlockLight(_worldPosition) * num2 * 0.5f;
		if (num >= 1f)
		{
			return 1f;
		}
		float num3 = LightManager.CalcShadeLight(_worldPosition);
		if (num3 >= 0f)
		{
			num += num3;
		}
		else
		{
			num += SkyManager.GetMoonBrightness();
		}
		return Utils.FastClamp01(num);
	}

	// Token: 0x06009666 RID: 38502 RVA: 0x0038E744 File Offset: 0x0038C944
	public static Dictionary<Vector3, Light> GetLightsEffecting(Vector3 _worldPosition)
	{
		Dictionary<Vector3i, LightManager.RegLightGroup> dictionary = LightManager.regLightBins[(Utils.Fastfloor(_worldPosition.x) >> 3) & 511];
		Vector3i vector3i = World.worldToBlockPos(_worldPosition);
		vector3i &= -8;
		LightManager.RegLightGroup regLightGroup;
		if (!dictionary.TryGetValue(vector3i, out regLightGroup))
		{
			return null;
		}
		return regLightGroup.lights;
	}

	// Token: 0x06009667 RID: 38503 RVA: 0x0038E78C File Offset: 0x0038C98C
	[PublicizedFrom(EAccessModifier.Private)]
	public static void RegisterLight(Vector3 _searchPosition, Light _light, float _lightRange, Vector3 _lightPosition, LightManager.SearchDir _, bool _bRegister)
	{
		int num = Mathf.CeilToInt(_lightRange * 0.89f);
		if (num <= 0)
		{
			return;
		}
		int num2 = num * 2;
		Vector3i vector3i = World.worldToBlockPos(_searchPosition);
		Vector3i vector3i2 = vector3i + new Vector3i(num2, num2, num2);
		Vector3i vector3i3 = vector3i & -8;
		Vector3i vector3i4;
		vector3i4.y = vector3i3.y;
		while (vector3i4.y <= vector3i2.y)
		{
			vector3i4.z = vector3i3.z;
			while (vector3i4.z <= vector3i2.z)
			{
				vector3i4.x = vector3i3.x;
				while (vector3i4.x <= vector3i2.x)
				{
					Dictionary<Vector3i, LightManager.RegLightGroup> dictionary = LightManager.regLightBins[(vector3i4.x >> 3) & 511];
					LightManager.RegLightGroup regLightGroup;
					if (!dictionary.TryGetValue(vector3i4, out regLightGroup))
					{
						regLightGroup.lights = new Dictionary<Vector3, Light>();
						dictionary.Add(vector3i4, regLightGroup);
					}
					if (_bRegister)
					{
						regLightGroup.lights[_lightPosition] = _light;
					}
					else
					{
						regLightGroup.lights.Remove(_lightPosition);
						if (regLightGroup.lights.Count == 0)
						{
							dictionary.Remove(vector3i4);
							regLightGroup.lights = null;
						}
					}
					vector3i4.x += 8;
				}
				vector3i4.z += 8;
			}
			vector3i4.y += 8;
		}
	}

	// Token: 0x06009668 RID: 38504 RVA: 0x0038E8D9 File Offset: 0x0038CAD9
	public static void SetPlayerLightLevel(float _lightLevel)
	{
		LightManager.PlayerLightLevel = _lightLevel;
	}

	// Token: 0x06009669 RID: 38505 RVA: 0x0038E8E4 File Offset: 0x0038CAE4
	public static float GetStealthLightLevel(EntityAlive _entity, out float selfLight)
	{
		if (LightManager.myServer != null)
		{
			Vector3 position = _entity.position;
			position.y += 1.68f;
			float num = LightManager.GetLightLevel(position) + LightManager.GetLightLevelFromMovingLights(_entity.entityId, position);
			selfLight = _entity.GetLightLevel();
			return Utils.FastClamp01(num);
		}
		selfLight = 0f;
		return 0f;
	}

	// Token: 0x0600966A RID: 38506 RVA: 0x0038E93C File Offset: 0x0038CB3C
	public static float GetWorldLightLevelInRange(Vector3 pos, float distanceMax)
	{
		float lightLevel = LightManager.GetLightLevel(pos);
		if (lightLevel >= 1f)
		{
			return 1f;
		}
		return lightLevel;
	}

	// Token: 0x0600966B RID: 38507 RVA: 0x0038E960 File Offset: 0x0038CB60
	public static void LightChanged(Vector3 lightPos)
	{
		List<EntityPlayerLocal> localPlayers = GameManager.Instance.World.GetLocalPlayers();
		for (int i = localPlayers.Count - 1; i >= 0; i--)
		{
			localPlayers[i].renderManager.reflectionManager.LightChanged(lightPos);
		}
	}

	// Token: 0x0600966C RID: 38508 RVA: 0x0038E9A7 File Offset: 0x0038CBA7
	public static void Dispose()
	{
		if (LightManager.myServer != null)
		{
			LightManager.myServer.Dispose();
			LightManager.myServer = null;
		}
	}

	// Token: 0x0600966D RID: 38509 RVA: 0x0038E9C0 File Offset: 0x0038CBC0
	public static void AttachLocalPlayer(EntityPlayerLocal localPlayer, World world)
	{
		if (LightManager.myServer != null)
		{
			LightManager.myServer.AttachLocalPlayer(localPlayer);
		}
	}

	// Token: 0x0600966E RID: 38510 RVA: 0x0038E9D4 File Offset: 0x0038CBD4
	public static void EntityAddedToWorld(Entity entity, World world)
	{
		if (LightManager.myServer != null)
		{
			LightManager.myServer.EntityAddedToWorld(entity, world);
		}
	}

	// Token: 0x0600966F RID: 38511 RVA: 0x0038E9E9 File Offset: 0x0038CBE9
	public static void EntityRemovedFromWorld(Entity entity, World world)
	{
		if (entity == null)
		{
			return;
		}
		if (LightManager.myServer != null)
		{
			LightManager.myServer.EntityRemovedFromWorld(entity, world);
		}
	}

	// Token: 0x06009670 RID: 38512 RVA: 0x0038EA08 File Offset: 0x0038CC08
	public static void CreateServer()
	{
		if (LightManager.myServer == null && SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			LightManager.myServer = new LightManager.Server();
		}
	}

	// Token: 0x040070D3 RID: 28883
	[PublicizedFrom(EAccessModifier.Private)]
	public const int raycastMask = 65536;

	// Token: 0x040070D4 RID: 28884
	[PublicizedFrom(EAccessModifier.Private)]
	public const int enclosureRaycastMask = 8454417;

	// Token: 0x040070D5 RID: 28885
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cRegGridSize = 8;

	// Token: 0x040070D6 RID: 28886
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cRegPosMask = -8;

	// Token: 0x040070D7 RID: 28887
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cRegBins = 512;

	// Token: 0x040070D8 RID: 28888
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cRegBinShift = 3;

	// Token: 0x040070D9 RID: 28889
	[PublicizedFrom(EAccessModifier.Private)]
	public static Dictionary<Vector3i, LightManager.RegLightGroup>[] regLightBins = new Dictionary<Vector3i, LightManager.RegLightGroup>[512];

	// Token: 0x040070DA RID: 28890
	[PublicizedFrom(EAccessModifier.Private)]
	public static DictionaryList<int, List<Light>> movingLights = new DictionaryList<int, List<Light>>();

	// Token: 0x040070DB RID: 28891
	[PublicizedFrom(EAccessModifier.Private)]
	public static LightManager.Server myServer = null;

	// Token: 0x040070DC RID: 28892
	[PublicizedFrom(EAccessModifier.Private)]
	public static float PlayerLightLevel = 0f;

	// Token: 0x040070DD RID: 28893
	public static bool ShowSearchPatternOn = false;

	// Token: 0x040070DE RID: 28894
	public static bool ShowLightLevelOn = false;

	// Token: 0x040070DF RID: 28895
	[PublicizedFrom(EAccessModifier.Private)]
	public static Canvas debugUI = null;

	// Token: 0x040070E0 RID: 28896
	[PublicizedFrom(EAccessModifier.Private)]
	public static Text debugText;

	// Token: 0x040070E1 RID: 28897
	[PublicizedFrom(EAccessModifier.Private)]
	public static Dictionary<Vector3i, GameObject> debugPoints = new Dictionary<Vector3i, GameObject>();

	// Token: 0x040070E2 RID: 28898
	[PublicizedFrom(EAccessModifier.Private)]
	public static GameObject LightLevelDebugPoints = new GameObject("LightLevelDebugPoints");

	// Token: 0x040070E3 RID: 28899
	[PublicizedFrom(EAccessModifier.Private)]
	public static List<Vector3> lightsEffectingRemovals = new List<Vector3>();

	// Token: 0x02001282 RID: 4738
	[PublicizedFrom(EAccessModifier.Private)]
	public enum SearchDir
	{
		// Token: 0x040070E5 RID: 28901
		All,
		// Token: 0x040070E6 RID: 28902
		Forward,
		// Token: 0x040070E7 RID: 28903
		Right
	}

	// Token: 0x02001283 RID: 4739
	[PublicizedFrom(EAccessModifier.Private)]
	public struct RegLightGroup
	{
		// Token: 0x040070E8 RID: 28904
		public Dictionary<Vector3, Light> lights;
	}

	// Token: 0x02001284 RID: 4740
	[Preserve]
	public class NetPackageLight : NetPackage
	{
		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x06009673 RID: 38515 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
		public override NetPackageDirection PackageDirection
		{
			get
			{
				return NetPackageDirection.ToClient;
			}
		}

		// Token: 0x06009674 RID: 38516 RVA: 0x0038EA93 File Offset: 0x0038CC93
		public LightManager.NetPackageLight Setup(int _entityId, float _lightLevel = 0f)
		{
			this.entityId = _entityId;
			this.lightLevel = _lightLevel;
			return this;
		}

		// Token: 0x06009675 RID: 38517 RVA: 0x0038EAA4 File Offset: 0x0038CCA4
		public override void read(PooledBinaryReader _reader)
		{
			this.entityId = _reader.ReadInt32();
			this.lightLevel = _reader.ReadSingle();
		}

		// Token: 0x06009676 RID: 38518 RVA: 0x0038EABE File Offset: 0x0038CCBE
		public override void write(PooledBinaryWriter _writer)
		{
			base.write(_writer);
			_writer.Write(this.entityId);
			_writer.Write(this.lightLevel);
		}

		// Token: 0x06009677 RID: 38519 RVA: 0x0038EAE0 File Offset: 0x0038CCE0
		public override void ProcessPackage(World _world, GameManager _callbacks)
		{
			if (GameManager.Instance == null || GameManager.Instance.World == null)
			{
				return;
			}
			if (LightManager.myServer == null)
			{
				LightManager.SetPlayerLightLevel(this.lightLevel);
				return;
			}
			Entity entity = GameManager.Instance.World.GetEntity(this.entityId);
			if (entity == null)
			{
				return;
			}
			float num = LightManager.GetLightLevel(entity.position + Vector3.up * 1.68f) + LightManager.GetLightLevelFromMovingLights(this.entityId, entity.position + Vector3.up * 1.68f);
			num += ((EntityAlive)entity).GetLightLevel();
			LightManager.myServer.SendLightLevel(this.entityId, num);
		}

		// Token: 0x040070E9 RID: 28905
		public int entityId;

		// Token: 0x040070EA RID: 28906
		public float lightLevel;
	}

	// Token: 0x02001285 RID: 4741
	public class Server : IDisposable
	{
		// Token: 0x0600967A RID: 38522 RVA: 0x0038EBB8 File Offset: 0x0038CDB8
		public void SendLightLevel(int entityId, float lightLevel)
		{
			LightManager.Client client;
			if (this.m_players.TryGetValue(entityId, out client))
			{
				client.SetPlayerLightLevel(lightLevel);
			}
		}

		// Token: 0x0600967B RID: 38523 RVA: 0x0038EBDC File Offset: 0x0038CDDC
		public void AttachLocalPlayer(EntityPlayerLocal localPlayer)
		{
			this.m_localPlayer = localPlayer;
		}

		// Token: 0x0600967C RID: 38524 RVA: 0x0038EBE8 File Offset: 0x0038CDE8
		public void EntityAddedToWorld(Entity entity, World world)
		{
			if (entity is EntityPlayer && (this.m_localPlayer == null || entity.entityId != this.m_localPlayer.entityId))
			{
				LightManager.Client client;
				if (this.m_players.TryGetValue(entity.entityId, out client))
				{
					return;
				}
				client = new LightManager.Client(entity.entityId);
				this.m_players[entity.entityId] = client;
			}
		}

		// Token: 0x0600967D RID: 38525 RVA: 0x0038EC54 File Offset: 0x0038CE54
		public void EntityRemovedFromWorld(Entity entity, World world)
		{
			LightManager.Client client;
			if (this.m_players.TryGetValue(entity.entityId, out client))
			{
				this.m_players.Remove(entity.entityId);
				client.Dispose();
			}
		}

		// Token: 0x0600967E RID: 38526 RVA: 0x0038EC90 File Offset: 0x0038CE90
		public void Dispose()
		{
			foreach (KeyValuePair<int, LightManager.Client> keyValuePair in this.m_players)
			{
				keyValuePair.Value.Dispose();
			}
			this.m_players = null;
			this.m_localPlayer = null;
		}

		// Token: 0x040070EB RID: 28907
		[PublicizedFrom(EAccessModifier.Private)]
		public EntityPlayerLocal m_localPlayer;

		// Token: 0x040070EC RID: 28908
		[PublicizedFrom(EAccessModifier.Private)]
		public Dictionary<int, LightManager.Client> m_players = new Dictionary<int, LightManager.Client>();
	}

	// Token: 0x02001286 RID: 4742
	public class Client : IDisposable
	{
		// Token: 0x0600967F RID: 38527 RVA: 0x0038ECF8 File Offset: 0x0038CEF8
		public Client(int _entityId)
		{
			this.entityId = _entityId;
		}

		// Token: 0x06009680 RID: 38528 RVA: 0x000027FC File Offset: 0x000009FC
		public void Dispose()
		{
		}

		// Token: 0x06009681 RID: 38529 RVA: 0x0038ED08 File Offset: 0x0038CF08
		public void SetPlayerLightLevel(float _lightLevel)
		{
			LightManager.NetPackageLight netPackageLight = NetPackageManager.GetPackage<LightManager.NetPackageLight>().Setup(this.entityId, _lightLevel);
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(netPackageLight, false, this.entityId, -1, -1, null, 192, false);
		}

		// Token: 0x040070ED RID: 28909
		public int entityId;
	}
}
