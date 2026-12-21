using System.Data;
using UnityEngine;
using UnityEngine.UI;

public class Lvl1 : MonoBehaviour
{
	public bool ChanginLVL;

	public GameObject CloseTable1;

	public GameObject CloseTable2;

	public GameObject CloseTable3;

	public Dropdown TypeZMA;

	public RectTransform ContentTableAndGraphs1;

	public GameObject GrapthZMA;

	public Dropdown M_Or_A_DD;

	public Dropdown SignM_Or_A_dd;

	public RectTransform ContentTableAndGraphs2;

	public GameObject GrapthПрогноз;

	public RectTransform ContentTableAndGraphs3;

	private ValueInDEC valueInDEC;

	private ButtonInLoad buttonInLoad;

	private HorizontalScrollView horizontalScrollView;

	private Graphs graphs;

	private void Start()
	{
		buttonInLoad = ((Component)this).GetComponent<ButtonInLoad>();
		valueInDEC = ((Component)this).GetComponent<ValueInDEC>();
		horizontalScrollView = ((Component)this).GetComponent<HorizontalScrollView>();
		graphs = ((Component)this).GetComponent<Graphs>();
	}

	public void ShowTableZMA()
	{
		CloseTableZ();
		CloseTable1.SetActive(true);
		valueInDEC.TypeTable();
		DataTable dataTable = new DataTable();
		string text = TypeZMA.options[TypeZMA.value].text;
		switch (text)
		{
		case "z, M, a":
			text = "";
			break;
		case "z+, M+, a+":
			text = "+";
			break;
		case "z-, M-, a-":
			text = "-";
			break;
		}
		valueInDEC.FullValueInTable(dataTable, "tableZ", text, 1f);
		valueInDEC.FullValueInTable(dataTable, "M", text, 1f);
		valueInDEC.FullValueInTable(dataTable, "a", text, 1f);
		valueInDEC.FullValueInTable(dataTable, "onlyM", text, buttonInLoad.A);
		valueInDEC.FullValueInTable(dataTable, "onlya", text, buttonInLoad.A);
		DataRowCollection rows = dataTable.Rows;
		rows[rows.Count - 1][0] = "Прогноз" + text;
		valueInDEC.PrintVisualTableText(dataTable, ContentTableAndGraphs1);
	}

	public void ShowGraphZMA()
	{
		CloseTableZ();
		valueInDEC.TypeTable();
		GrapthZMA.SetActive(true);
		CloseTable1.SetActive(true);
		graphs.ChooseGraph("Bubble", 1);
	}

	public void ShowTableSmoothMA()
	{
		CloseTableПрогноз();
		CloseTable2.SetActive(true);
		valueInDEC.TypeTable();
		DataTable dataTable = new DataTable();
		string text = M_Or_A_DD.options[M_Or_A_DD.value].text;
		string text2 = SignM_Or_A_dd.options[SignM_Or_A_dd.value].text;
		if (text2 == "real")
		{
			text2 = "";
		}
		valueInDEC.FullValueInTable(dataTable, "Эпохаcol", text, 0f);
		valueInDEC.FullValueInTable(dataTable, "smooth" + text, text2, 1f);
		valueInDEC.FullValueInTable(dataTable, "smooth" + text, text2, 0.1f);
		valueInDEC.FullValueInTable(dataTable, "smooth" + text, text2, 0.4f);
		valueInDEC.FullValueInTable(dataTable, "smooth" + text, text2, 0.7f);
		valueInDEC.FullValueInTable(dataTable, "smooth" + text, text2, 0.9f);
		dataTable.Columns[0].ColumnName += text2;
		DataRowCollection rows = dataTable.Rows;
		rows[rows.Count - 1][0] = "Прогноз" + text2;
		valueInDEC.PrintVisualTableText(dataTable, ContentTableAndGraphs2);
	}

	public void ShowGraphПрогноз()
	{
		CloseTableПрогноз();
		valueInDEC.TypeTable();
		GrapthПрогноз.SetActive(true);
		CloseTable2.SetActive(true);
		graphs.ChooseGraph("Прогноз", 1);
	}

	public void ShowTable1DEC()
	{
		CloseTable3.SetActive(true);
		valueInDEC.TypeTable();
		DataTable dataTable = new DataTable();
		valueInDEC.FullValueInTable(dataTable, "Эпохаcol", "M", 0f);
		valueInDEC.FullValueInTable(dataTable, "smoothM", "+", buttonInLoad.A);
		valueInDEC.FullValueInTable(dataTable, "smoothM", "", buttonInLoad.A);
		valueInDEC.FullValueInTable(dataTable, "smoothM", "-", buttonInLoad.A);
		valueInDEC.FullValueInTable(dataTable, "r", "NULL", buttonInLoad.A);
		valueInDEC.FullValueInTable(dataTable, "L", "NULL", buttonInLoad.A);
		DataRowCollection rows = dataTable.Rows;
		rows[rows.Count - 1][0] = "Прогноз";
		valueInDEC.PrintVisualTableText(dataTable, ContentTableAndGraphs3);
		CheckSituation(dataTable);
	}

	public void CheckSituation(DataTable table)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (DataRow row in table.Rows)
		{
			if (row["Состояние"].ToString() == "АВАРИЙНОЕ")
			{
				num++;
			}
			if (row["Состояние"].ToString() == "ПредАВАРИЙНОЕ")
			{
				num2++;
			}
			if (row["Состояние"].ToString() == "Стабильное")
			{
				num3++;
			}
		}
		if (GameObject.Find("Dropdown 2LvlDec").GetComponent<Dropdown>().value == 1)
		{
			horizontalScrollView.FullDecsriptionLvl(2, "При выполнении второго уровня декомпозиции было найдено: ");
			horizontalScrollView.FullDecsriptionLvl(2, $"Стабильных состояний: {num3}.");
			horizontalScrollView.FullDecsriptionLvl(2, $"Предаварийных состояний: {num2}.");
			horizontalScrollView.FullDecsriptionLvl(2, $"Аварийных состояний: {num}.");
			if (num > 0 || num2 > 0)
			{
				horizontalScrollView.FullDecsriptionLvl(2, "Рекомендован переход на третий уровень декомпозиции.");
			}
			else
			{
				horizontalScrollView.FullDecsriptionLvl(2, "Блок объекта находится в стабильном состоянии.");
			}
		}
		if (GameObject.Find("Dropdown 4LvlDec").GetComponent<Dropdown>().value == 3)
		{
			horizontalScrollView.FullDecsriptionLvl(4, "При выполнении четвертого уровня декомпозиции было найдено: ");
			horizontalScrollView.FullDecsriptionLvl(4, $"Стабильных состояний: {num3}.");
			horizontalScrollView.FullDecsriptionLvl(4, $"Предаварийных состояний: {num2}.");
			horizontalScrollView.FullDecsriptionLvl(4, $"Аварийных состояний: {num}.");
			horizontalScrollView.FullDecsriptionLvl(4, "Выполнение декомпозиции завершено.");
			return;
		}
		horizontalScrollView.FullDecsriptionLvl(1, "При выполнении первого уровня декомпозиции было найдено: ");
		horizontalScrollView.FullDecsriptionLvl(1, $"Стабильных состояний: {num3}.");
		horizontalScrollView.FullDecsriptionLvl(1, $"Предаварийных состояний: {num2}.");
		horizontalScrollView.FullDecsriptionLvl(1, $"Аварийных состояний: {num}.");
		if (num > 0 || num2 > 0)
		{
			horizontalScrollView.FullDecsriptionLvl(1, "Рекомендован переход на второй уровень декомпозиции.");
		}
		else
		{
			horizontalScrollView.FullDecsriptionLvl(1, "Объект находится в стабильном состоянии.");
		}
	}

	public void CloseAllTableLVL()
	{
		CloseTableZ();
		CloseTableПрогноз();
		CloseTable1DEC();
	}

	public void CloseTableZ()
	{
		CloseTableOrGraph(ContentTableAndGraphs1, GrapthZMA, null, CloseTable1);
	}

	public void CloseTableПрогноз()
	{
		CloseTableOrGraph(ContentTableAndGraphs2, GrapthПрогноз, null, CloseTable2);
	}

	public void CloseTable1DEC()
	{
		CloseTableOrGraph(ContentTableAndGraphs3, null, horizontalScrollView._contentDescription1lvl, CloseTable3);
	}

	public void CloseTableOrGraph(RectTransform _contentTable, GameObject _graph = null, Transform _contentDiscriptionLVL = null, GameObject _closeButton = null)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_contentTable != (Object)null && ((Component)_contentTable).transform.childCount > 0)
		{
			foreach (Transform item in (Transform)_contentTable)
			{
				Object.Destroy((Object)(object)((Component)item).gameObject);
			}
		}
		if ((Object)(object)_graph != (Object)null && _graph.activeSelf)
		{
			_graph.SetActive(false);
		}
		if ((Object)(object)_contentDiscriptionLVL != (Object)null && ((Component)_contentDiscriptionLVL).transform.childCount == 5)
		{
			foreach (Transform item2 in _contentDiscriptionLVL)
			{
				Object.Destroy((Object)(object)((Component)item2).gameObject);
			}
		}
		_closeButton.SetActive(false);
	}
}
