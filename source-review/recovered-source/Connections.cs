using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Mono.Data.Sqlite;
using SimpleFileBrowser;
using UnityEngine;
using UnityEngine.UI;

public class Connections : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static OnCancel _003C_003E9__13_1;

		public static OnCancel _003C_003E9__14_1;

		public static Func<object, string> _003C_003E9__20_0;

		internal void _003COpenDBFile_003Eb__13_1()
		{
		}

		internal void _003CDowloadImage_003Eb__14_1()
		{
		}

		internal string _003CSave_Click_003Eb__20_0(object value)
		{
			return value.ToString().Replace(',', '.');
		}
	}

	private SqliteConnection SQLiteConn;

	private string dbPath = "Null";

	[NonSerialized]
	public DataTable dTable = new DataTable();

	public Image imageComponent;

	public Image imageComponent2;

	public Dropdown tableNameDD;

	[NonSerialized]
	public List<string> TableNameArr = new List<string>();

	public string NameTableImage;

	private VisualTableCode visualTableCode;

	private HorizontalScrollView horizontalScrollView;

	private ButtonInEdit buttonInEdit;

	private ButtonInLoad buttonInLoad;

	[SerializeField]
	private bool found;

	[SerializeField]
	private bool found2;

	[SerializeField]
	private bool found3;

	private void Awake()
	{
		visualTableCode = ((Component)this).GetComponent<VisualTableCode>();
		horizontalScrollView = ((Component)this).GetComponent<HorizontalScrollView>();
		buttonInEdit = ((Component)this).GetComponent<ButtonInEdit>();
		buttonInLoad = ((Component)this).GetComponent<ButtonInLoad>();
	}

	public void OpenDBFile()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		FileBrowser.SetFilters(true, new Filter[1]
		{
			new Filter("Файлы базы данных", new string[2] { ".db", ".sqlite" })
		});
		FileBrowser.SetDefaultFilter(".sqlite");
		FileBrowser.AddQuickLink("Пользователи", "C:\\Пользователи", (Sprite)null);
		OnSuccess val = (string[] paths) =>
		{
			dbPath = paths[0];
			ConnectSQLDB();
		};
		OnCancel val2 = _003C_003Ec._003C_003E9__13_1;
		if (val2 == null)
		{
			OnCancel val3 = () =>
			{
			};
			_003C_003Ec._003C_003E9__13_1 = val3;
			val2 = val3;
		}
		FileBrowser.ShowLoadDialog(val, val2, (PickMode)0, false, "C:\\", (string)null, "Select File", "Select");
	}

	public void DowloadImage()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		FileBrowser.SetFilters(true, new Filter[1]
		{
			new Filter("Изображение", new string[3] { ".png", ".jpg", "jpeg" })
		});
		FileBrowser.SetDefaultFilter(".png");
		FileBrowser.AddQuickLink("Пользователи", "C:\\Пользователи", (Sprite)null);
		OnSuccess val = (string[] paths) =>
		{
			LoaderImage(paths[0]);
		};
		OnCancel val2 = _003C_003Ec._003C_003E9__14_1;
		if (val2 == null)
		{
			OnCancel val3 = () =>
			{
			};
			_003C_003Ec._003C_003E9__14_1 = val3;
			val2 = val3;
		}
		FileBrowser.ShowLoadDialog(val, val2, (PickMode)0, false, "C:\\", (string)null, "Select Image", "Select");
	}

	private void ConnectSQLDB()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		if (dbPath != "Null")
		{
			string text = dbPath.Substring(dbPath.LastIndexOf('\\') + 1);
			horizontalScrollView.AddPrefabInList(text, "");
			try
			{
				SQLiteConn = new SqliteConnection("Data Source=" + dbPath);
				((DbConnection)(object)SQLiteConn).Open();
				horizontalScrollView.AddPrefabInContentStatus("База данных \"" + text + "\" открыта.");
				LoaderImageDowload();
				ReadSQLDB();
				return;
			}
			catch
			{
				return;
			}
		}
		horizontalScrollView.AddPrefabInContentStatus("Ошибка подключения!");
	}

	private void ReadSQLDB()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		visualTableCode.CloseTable();
		SqliteDataReader val = new SqliteCommand("SELECT name FROM sqlite_master WHERE type='table' ORDER BY name;", SQLiteConn).ExecuteReader();
		TableNameArr.Clear();
		while (((DbDataReader)(object)val).Read())
		{
			if (!(((DbDataReader)(object)val)[0].ToString() == NameTableImage))
			{
				TableNameArr.Add(((DbDataReader)(object)val)[0].ToString());
			}
		}
		tableNameDD.ClearOptions();
		tableNameDD.AddOptions(TableNameArr);
		FindAInTable();
		Check();
		horizontalScrollView.AddPrefabInContentStatus("Все таблицы в базе данных были прочитаны.");
		visualTableCode.maxBaseNumber = 0f;
	}

	public void ReadTableInSQL(string nameTableOpen)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		dTable = new DataTable();
		((DbDataAdapter)new SqliteDataAdapter("SELECT * FROM [" + nameTableOpen + "] order by 1", SQLiteConn)).Fill(dTable);
		visualTableCode.PrintVisualDataTable(dTable);
		horizontalScrollView.AddPrefabInContentStatus("Таблица \"" + nameTableOpen + "\" была открыта.");
	}

	private void LoaderImageDowload()
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Expected Obj, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		byte[] array = null;
		imageComponent.sprite = null;
		imageComponent.sprite = null;
		((Graphic)imageComponent).SetNativeSize();
		List<string> list = new List<string> { "Изображение", "Image", "ImageData", "ImageTable", "Значения" };
		List<string> list2 = new List<string> { "ImageData", "Изображение", "Image", "Схема" };
		foreach (string item in list)
		{
			foreach (string item2 in list2)
			{
				SqliteCommand val = new SqliteCommand("SELECT " + item2 + " FROM " + item + " WHERE " + item2 + " IS NOT NULL", SQLiteConn);
				try
				{
					SqliteDataReader val2 = val.ExecuteReader();
					if (((DbDataReader)(object)val2).Read())
					{
						if (array == null || tableNameDD.options.Count != 0)
						{
							array = (byte[])((DbDataReader)(object)val2)[item2];
							NameTableImage = item;
							break;
						}
						horizontalScrollView.AddPrefabInContentStatus("Найдено несколько изображений.");
					}
				}
				catch
				{
				}
			}
		}
		if (array != null)
		{
			horizontalScrollView.AddPrefabInContentStatus("Изображение распознано.");
			Texture2D val3 = new Texture2D(2, 2);
			ImageConversion.LoadImage(val3, array);
			imageComponent.sprite = Sprite.Create(val3, new Rect(0f, 0f, (float)((Texture)val3).width, (float)((Texture)val3).height), new Vector2(0.5f, 0.5f));
			imageComponent2.sprite = Sprite.Create(val3, new Rect(0f, 0f, (float)((Texture)val3).width, (float)((Texture)val3).height), new Vector2(0.5f, 0.5f));
		}
		else
		{
			horizontalScrollView.AddPrefabInContentStatus("Изображение не было найдено в базе данных. Подключите изображение самостоятельно.");
		}
	}

	private void LoaderImage(string pathImage)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (File.Exists(pathImage))
		{
			byte[] array = File.ReadAllBytes(pathImage);
			Texture2D val = new Texture2D(2, 2);
			if (ImageConversion.LoadImage(val, array))
			{
				imageComponent.sprite = Sprite.Create(val, new Rect(0f, 0f, (float)((Texture)val).width, (float)((Texture)val).height), new Vector2(0.5f, 0.5f));
				imageComponent2.sprite = Sprite.Create(val, new Rect(0f, 0f, (float)((Texture)val).width, (float)((Texture)val).height), new Vector2(0.5f, 0.5f));
				horizontalScrollView.AddPrefabInContentStatus("Изображение распознано.");
			}
		}
		else
		{
			horizontalScrollView.AddPrefabInContentStatus("Ошибка распознавания изображения.");
		}
	}

	public void Save_Click()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		if (visualTableCode.dTable == null || buttonInEdit.tableNameDD.options.Count == 0 || buttonInEdit.contentColl.transform.childCount == 0)
		{
			return;
		}
		DataTable dataTable = visualTableCode.dTable;
		string text = buttonInEdit.textNameTable.text;
		Debug.Log((object)("Deleting from table: " + text));
		((DbCommand)new SqliteCommand("DELETE FROM [" + text + "];", SQLiteConn)).ExecuteNonQuery();
		foreach (DataRow row in dataTable.Rows)
		{
			string text2 = string.Join("','", row.ItemArray.Select((object value) => value.ToString().Replace(',', '.')));
			((DbCommand)new SqliteCommand("INSERT INTO [" + text + "] VALUES ('" + text2 + "');", SQLiteConn)).ExecuteNonQuery();
		}
	}

	private void FindAInTable()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected Obj, but got Unknown
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Expected Obj, but got Unknown
		TableNameArr.Add(NameTableImage);
		string text = "A";
		string text2 = "E";
		string text3 = "Количество блоков";
		foreach (string item in TableNameArr)
		{
			SqliteDataReader val = new SqliteCommand("PRAGMA table_info([" + item + "]);", SQLiteConn).ExecuteReader();
			try
			{
				while (((DbDataReader)(object)val).Read())
				{
					string a = ((DbDataReader)(object)val)["name"].ToString();
					if (string.Equals(a, text, StringComparison.OrdinalIgnoreCase))
					{
						object obj = ((DbCommand)new SqliteCommand("SELECT [" + text + "] FROM [" + item + "] LIMIT 1;", SQLiteConn)).ExecuteScalar();
						if (obj != null && float.TryParse(obj.ToString(), out var result))
						{
							buttonInLoad.A = result;
							buttonInLoad.inputFieldA.text = result.ToString();
							horizontalScrollView.AddPrefabInContentStatus("Коэффициент А загружен.");
							found = true;
							if (result > 0f && result < 1f)
							{
								buttonInLoad.ErrorValueA.SetActive(false);
							}
						}
					}
					if (string.Equals(a, text2, StringComparison.OrdinalIgnoreCase))
					{
						object obj2 = ((DbCommand)new SqliteCommand("SELECT [" + text2 + "] FROM [" + item + "] LIMIT 1;", SQLiteConn)).ExecuteScalar();
						if (obj2 != null && float.TryParse(obj2.ToString(), out var result2))
						{
							buttonInLoad.E = result2;
							buttonInLoad.inputFieldE.text = result2.ToString();
							if (result2 > 0f)
							{
								buttonInLoad.ErrorValueE.SetActive(false);
							}
							horizontalScrollView.AddPrefabInContentStatus("Коэффициент E загружен.");
							found2 = true;
						}
					}
					if (!string.Equals(a, text3, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					object obj3 = ((DbCommand)new SqliteCommand("SELECT [" + text3 + "] FROM [" + item + "] LIMIT 1;", SQLiteConn)).ExecuteScalar();
					if (obj3 != null && int.TryParse(obj3.ToString(), out var result3))
					{
						buttonInLoad.CountBlocks = result3;
						buttonInLoad.inputFieldCountBlocks.text = result3.ToString();
						horizontalScrollView.AddPrefabInContentStatus("Значение количества блоков загружено.");
						found3 = true;
						if (result3 > 0 && result3 <= 6)
						{
							buttonInLoad.ErrorBlocks.SetActive(false);
						}
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (found && found2 && found3)
			{
				break;
			}
		}
	}

	private void Check()
	{
		if (!found)
		{
			horizontalScrollView.AddPrefabInContentStatus("Коэффициент А не был найден в таблицах базы данных. Введите значение коэффициента А вручную.");
		}
		if (!found2)
		{
			horizontalScrollView.AddPrefabInContentStatus("Коэффициент Е не был найден в таблицах базы данных. Введите значение коэффициента Е вручную.");
		}
		if (!found3)
		{
			horizontalScrollView.AddPrefabInContentStatus("Значение количества блоков не было найдено в таблицах базы данных. Введите значение количества блоков вручную.");
		}
	}
}
