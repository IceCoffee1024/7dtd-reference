using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UnityEngine;

// Token: 0x020012D4 RID: 4820
public class UIAtlasFromFolder
{
	// Token: 0x06009890 RID: 39056 RVA: 0x00399BEB File Offset: 0x00397DEB
	public static IEnumerator CreateUiAtlasFromFolder(string _folder, Shader _shader, Action<UIAtlas> _resultHandler)
	{
		MicroStopwatch coRoutineSw = new MicroStopwatch(true);
		string[] files = null;
		try
		{
			files = SdDirectory.GetFiles(_folder);
		}
		catch (Exception ex)
		{
			Log.Exception(ex, "Failed to get files from " + _folder, "Game.NGUI", new SdtdErrorCodes?(SdtdErrorCodes.DirectoryError));
		}
		if (files != null)
		{
			Dictionary<string, Texture2D> icons = new Dictionary<string, Texture2D>();
			int num;
			for (int i = 0; i < files.Length; i = num + 1)
			{
				string text = files[i];
				try
				{
					if (text.EndsWith(".png", StringComparison.OrdinalIgnoreCase) || text.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
					{
						Texture2D texture2D = new Texture2D(1, 1, TextureFormat.ARGB32, false);
						texture2D.name = "ModMgrAtlas";
						if (texture2D.LoadImage(SdFile.ReadAllBytes(text)))
						{
							string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
							icons[fileNameWithoutExtension] = texture2D;
						}
						else
						{
							global::UnityEngine.Object.Destroy(texture2D);
						}
					}
					else if (text.EndsWith(".tga", StringComparison.OrdinalIgnoreCase))
					{
						Texture2D texture2D2 = TGALoader.LoadTGA(text, false);
						texture2D2.name = "ModMgrAtlas";
						string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(text);
						icons[fileNameWithoutExtension2] = texture2D2;
					}
				}
				catch (Exception ex2)
				{
					Log.Exception(ex2, "Adding file " + text + " failed:", "Game.NGUI", new SdtdErrorCodes?(SdtdErrorCodes.TextureLoadError));
				}
				if (coRoutineSw.ElapsedMilliseconds > (long)Constants.cMaxLoadTimePerFrameMillis)
				{
					yield return null;
					coRoutineSw.ResetAndRestart();
				}
				num = i;
			}
			if (icons.Count == 0)
			{
				yield break;
			}
			Dictionary<string, UISpriteData> dictionary = UIAtlasFromFolder.loadSpriteSettings(_folder + "/settings.xml");
			UIAtlas uiatlas = UIAtlasFromFolder.createUiAtlasFromTextures(Path.GetFileName(_folder), icons, dictionary, _shader, _folder + "/..", true);
			try
			{
				foreach (KeyValuePair<string, Texture2D> keyValuePair in icons)
				{
					global::UnityEngine.Object.Destroy(keyValuePair.Value);
				}
			}
			catch (Exception ex3)
			{
				Log.Exception(ex3, "Failed to destroy texture2D", "Game.NGUI", new SdtdErrorCodes?(SdtdErrorCodes.TextureDestroyError));
			}
			_resultHandler(uiatlas);
			icons = null;
		}
		yield break;
	}

	// Token: 0x06009891 RID: 39057 RVA: 0x00399C08 File Offset: 0x00397E08
	public static UIAtlas createUiAtlasFromTextures(string _name, Dictionary<string, Texture2D> _textures, Dictionary<string, UISpriteData> _customSpriteSettings, Shader _shader, string _dumpFolder = null, bool _applyAndUnreadable = true)
	{
		string[] array = new string[_textures.Count];
		Texture2D[] array2 = new Texture2D[_textures.Count];
		int num = 0;
		foreach (KeyValuePair<string, Texture2D> keyValuePair in _textures)
		{
			array[num] = keyValuePair.Key;
			array2[num] = keyValuePair.Value;
			num++;
		}
		MicroStopwatch microStopwatch = new MicroStopwatch(true);
		Texture2D texture2D = new Texture2D(1, 1, TextureFormat.ARGB32, false);
		Rect[] array3 = texture2D.PackTextures(array2, 2, 8192);
		if (!string.IsNullOrEmpty(_dumpFolder) && GameUtils.GetLaunchArgument("exportcustomatlases") != null)
		{
			SdFile.WriteAllBytes(_dumpFolder + "/" + _name + "_atlas.png", texture2D.EncodeToPNG());
		}
		if (_applyAndUnreadable)
		{
			texture2D.Compress(true);
			texture2D.Apply(false, true);
		}
		Log.Out(string.Format("UIAtlas {0}: Pack took {1} us", _name, microStopwatch.ElapsedMicroseconds));
		int width = texture2D.width;
		int height = texture2D.height;
		List<UISpriteData> list = new List<UISpriteData>(_textures.Count);
		for (int i = 0; i < _textures.Count; i++)
		{
			UISpriteData uispriteData = new UISpriteData
			{
				name = array[i]
			};
			Rect rect = NGUIMath.ConvertToPixels(array3[i], width, height, true);
			uispriteData.SetRect((int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height);
			UISpriteData uispriteData2;
			if (_customSpriteSettings != null && _customSpriteSettings.TryGetValue(array[i], out uispriteData2))
			{
				uispriteData.borderTop = uispriteData2.borderTop;
				uispriteData.borderBottom = uispriteData2.borderBottom;
				uispriteData.borderLeft = uispriteData2.borderLeft;
				uispriteData.borderRight = uispriteData2.borderRight;
			}
			list.Add(uispriteData);
		}
		UIAtlas uiatlas = new GameObject(_name).AddComponent<UIAtlas>();
		uiatlas.spriteList = list;
		uiatlas.spriteMaterial = new Material(_shader);
		uiatlas.pixelSize = 1f;
		uiatlas.spriteMaterial.mainTexture = texture2D;
		return uiatlas;
	}

	// Token: 0x06009892 RID: 39058 RVA: 0x00399E18 File Offset: 0x00398018
	[PublicizedFrom(EAccessModifier.Private)]
	public static Dictionary<string, UISpriteData> loadSpriteSettings(string _filename)
	{
		if (!SdFile.Exists(_filename))
		{
			return null;
		}
		Dictionary<string, UISpriteData> dictionary = new CaseInsensitiveStringDictionary<UISpriteData>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.SdLoad(_filename);
		foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
		{
			XmlNode xmlNode = (XmlNode)obj;
			if (xmlNode.NodeType == XmlNodeType.Element && xmlNode.Name.EqualsCaseInsensitive("sprite"))
			{
				XmlElement xmlElement = (XmlElement)xmlNode;
				if (xmlElement.HasAttribute("name"))
				{
					string attribute = xmlElement.GetAttribute("name");
					UISpriteData uispriteData = new UISpriteData();
					if (xmlElement.HasAttribute("borderleft"))
					{
						uispriteData.borderLeft = int.Parse(xmlElement.GetAttribute("borderleft"));
					}
					if (xmlElement.HasAttribute("borderright"))
					{
						uispriteData.borderRight = int.Parse(xmlElement.GetAttribute("borderright"));
					}
					if (xmlElement.HasAttribute("bordertop"))
					{
						uispriteData.borderTop = int.Parse(xmlElement.GetAttribute("bordertop"));
					}
					if (xmlElement.HasAttribute("borderbottom"))
					{
						uispriteData.borderBottom = int.Parse(xmlElement.GetAttribute("borderbottom"));
					}
					dictionary.Add(attribute, uispriteData);
				}
			}
		}
		return dictionary;
	}
}
