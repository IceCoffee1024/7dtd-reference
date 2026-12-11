using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AddressableAssets;

// Token: 0x020013F9 RID: 5113
public static class DataLoader
{
	// Token: 0x0600A060 RID: 41056 RVA: 0x003C9600 File Offset: 0x003C7800
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsInResources(string _uri)
	{
		return _uri.IndexOf('#') < 0 && _uri.IndexOf('@') < 0;
	}

	// Token: 0x0600A061 RID: 41057 RVA: 0x003C961C File Offset: 0x003C781C
	public static DataLoader.DataPathIdentifier ParseDataPathIdentifier(string _inputUri)
	{
		if (_inputUri == null)
		{
			return new DataLoader.DataPathIdentifier(null, DataLoader.DataPathIdentifier.AssetLocation.Resources, false);
		}
		string text = ModManager.PatchModPathString(_inputUri);
		if (text != null)
		{
			_inputUri = text;
		}
		if (_inputUri.IndexOf('#') == 0 && _inputUri.IndexOf('?') > 0)
		{
			int num = _inputUri.IndexOf('?');
			string text2 = _inputUri.Substring(1, num - 1);
			_inputUri = _inputUri.Substring(num + 1);
			return new DataLoader.DataPathIdentifier(_inputUri, text2, text != null);
		}
		if (_inputUri.IndexOf("@:") == 0)
		{
			return new DataLoader.DataPathIdentifier(_inputUri.Substring(2), DataLoader.DataPathIdentifier.AssetLocation.Addressable, text != null);
		}
		return new DataLoader.DataPathIdentifier(_inputUri, DataLoader.DataPathIdentifier.AssetLocation.Resources, false);
	}

	// Token: 0x0600A062 RID: 41058 RVA: 0x003C96A9 File Offset: 0x003C78A9
	public static T LoadAsset<T>(DataLoader.DataPathIdentifier _identifier, bool _ignoreDlcEntitlements = false) where T : global::UnityEngine.Object
	{
		return LoadManager.LoadAsset<T>(_identifier, null, null, false, true, _ignoreDlcEntitlements).Asset;
	}

	// Token: 0x0600A063 RID: 41059 RVA: 0x003C96BB File Offset: 0x003C78BB
	public static T LoadAsset<T>(string _uri, bool _ignoreDlcEntitlements = false) where T : global::UnityEngine.Object
	{
		return DataLoader.LoadAsset<T>(DataLoader.ParseDataPathIdentifier(_uri), _ignoreDlcEntitlements);
	}

	// Token: 0x0600A064 RID: 41060 RVA: 0x003C96C9 File Offset: 0x003C78C9
	public static T LoadAsset<T>(AssetReference assetReference, bool _ignoreDlcEntitlements = false) where T : global::UnityEngine.Object
	{
		return LoadManager.LoadAssetFromAddressables<T>(assetReference, null, null, false, true, _ignoreDlcEntitlements).Asset;
	}

	// Token: 0x0600A065 RID: 41061 RVA: 0x003C96DB File Offset: 0x003C78DB
	public static void UnloadAsset(DataLoader.DataPathIdentifier _srcIdentifier, global::UnityEngine.Object _obj)
	{
		if (_srcIdentifier.IsBundle)
		{
			Resources.UnloadUnusedAssets();
			return;
		}
		Resources.UnloadAsset(_obj);
		if (_srcIdentifier.Location == DataLoader.DataPathIdentifier.AssetLocation.Addressable)
		{
			LoadManager.ReleaseAddressable<global::UnityEngine.Object>(_obj);
		}
	}

	// Token: 0x0600A066 RID: 41062 RVA: 0x003C9702 File Offset: 0x003C7902
	public static void UnloadAsset(string _uri, global::UnityEngine.Object _obj)
	{
		DataLoader.UnloadAsset(DataLoader.ParseDataPathIdentifier(_uri), _obj);
	}

	// Token: 0x0600A067 RID: 41063 RVA: 0x003C9710 File Offset: 0x003C7910
	public static void PreloadBundle(DataLoader.DataPathIdentifier _identifier)
	{
		if (_identifier.IsBundle)
		{
			AssetBundleManager.Instance.LoadAssetBundle(_identifier.BundlePath, _identifier.FromMod);
		}
	}

	// Token: 0x0600A068 RID: 41064 RVA: 0x003C9731 File Offset: 0x003C7931
	public static void PreloadBundle(string _uri)
	{
		DataLoader.PreloadBundle(DataLoader.ParseDataPathIdentifier(_uri));
	}

	// Token: 0x020013FA RID: 5114
	public struct DataPathIdentifier
	{
		// Token: 0x1700131E RID: 4894
		// (get) Token: 0x0600A069 RID: 41065 RVA: 0x003C973E File Offset: 0x003C793E
		public bool IsBundle
		{
			get
			{
				return this.Location == DataLoader.DataPathIdentifier.AssetLocation.Bundle;
			}
		}

		// Token: 0x0600A06A RID: 41066 RVA: 0x003C9749 File Offset: 0x003C7949
		public DataPathIdentifier(string _assetName, DataLoader.DataPathIdentifier.AssetLocation _location = DataLoader.DataPathIdentifier.AssetLocation.Resources, bool _fromMod = false)
		{
			this.BundlePath = null;
			this.AssetName = _assetName;
			this.Location = _location;
			this.FromMod = _fromMod;
		}

		// Token: 0x0600A06B RID: 41067 RVA: 0x003C9767 File Offset: 0x003C7967
		public DataPathIdentifier(string _assetName, string _bundlePath, bool _fromMod = false)
		{
			this.BundlePath = _bundlePath;
			this.AssetName = _assetName;
			this.Location = DataLoader.DataPathIdentifier.AssetLocation.Bundle;
			this.FromMod = _fromMod;
		}

		// Token: 0x04007970 RID: 31088
		public readonly DataLoader.DataPathIdentifier.AssetLocation Location;

		// Token: 0x04007971 RID: 31089
		public readonly string BundlePath;

		// Token: 0x04007972 RID: 31090
		public readonly string AssetName;

		// Token: 0x04007973 RID: 31091
		public readonly bool FromMod;

		// Token: 0x020013FB RID: 5115
		public enum AssetLocation
		{
			// Token: 0x04007975 RID: 31093
			Resources,
			// Token: 0x04007976 RID: 31094
			Bundle,
			// Token: 0x04007977 RID: 31095
			Addressable
		}
	}
}
