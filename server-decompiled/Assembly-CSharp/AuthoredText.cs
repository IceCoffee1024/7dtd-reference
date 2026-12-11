using System;
using System.IO;

// Token: 0x02000C72 RID: 3186
public class AuthoredText
{
	// Token: 0x170009EC RID: 2540
	// (get) Token: 0x06006072 RID: 24690 RVA: 0x0026676F File Offset: 0x0026496F
	// (set) Token: 0x06006073 RID: 24691 RVA: 0x00266777 File Offset: 0x00264977
	public string Text
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x170009ED RID: 2541
	// (get) Token: 0x06006074 RID: 24692 RVA: 0x00266780 File Offset: 0x00264980
	// (set) Token: 0x06006075 RID: 24693 RVA: 0x00266788 File Offset: 0x00264988
	public PlatformUserIdentifierAbs Author
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x06006076 RID: 24694 RVA: 0x00266791 File Offset: 0x00264991
	public AuthoredText()
	{
		this.Update(string.Empty, null);
	}

	// Token: 0x06006077 RID: 24695 RVA: 0x002667A5 File Offset: 0x002649A5
	public AuthoredText(string _text, PlatformUserIdentifierAbs _author)
	{
		this.Update(_text, _author);
	}

	// Token: 0x06006078 RID: 24696 RVA: 0x002667B5 File Offset: 0x002649B5
	public void Update(string _text, PlatformUserIdentifierAbs _author)
	{
		this.Author = _author;
		this.Text = _text;
	}

	// Token: 0x06006079 RID: 24697 RVA: 0x002667C8 File Offset: 0x002649C8
	public static AuthoredText FromStream(BinaryReader _reader)
	{
		if (_reader == null)
		{
			return null;
		}
		if (!_reader.ReadBoolean())
		{
			return null;
		}
		string text = _reader.ReadString();
		PlatformUserIdentifierAbs platformUserIdentifierAbs = PlatformUserIdentifierAbs.FromStream(_reader, false, false);
		AuthoredText authoredText = new AuthoredText();
		authoredText.Update(text, platformUserIdentifierAbs);
		return authoredText;
	}

	// Token: 0x0600607A RID: 24698 RVA: 0x00266801 File Offset: 0x00264A01
	public static void ToStream(AuthoredText _instance, BinaryWriter _writer)
	{
		if (_writer == null)
		{
			return;
		}
		if (_instance == null)
		{
			_writer.Write(0);
			return;
		}
		_writer.Write(1);
		_writer.Write(_instance.Text);
		_instance.Author.ToStream(_writer, false);
	}

	// Token: 0x0600607B RID: 24699 RVA: 0x00266832 File Offset: 0x00264A32
	public AuthoredText Clone()
	{
		return new AuthoredText(this.Text, this.Author);
	}
}
