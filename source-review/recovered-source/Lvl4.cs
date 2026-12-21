using System.Collections.Generic;
using System.Data;
using UnityEngine;
using UnityEngine.UI;

public class Lvl4 : MonoBehaviour
{
	public Dropdown PointsDD1;

	public Dropdown PointsDD2;

	public Dropdown PointsDD3;

	public GameObject CloseTable1;

	public GameObject CloseTable2;

	public GameObject CloseTable3;

	public RectTransform ContentTableAndGraphs1_4;

	public GameObject GrapthZ1_4;

	public RectTransform ContentTableAndGraphs2_4;

	public GameObject GrapthПрогноз2_4;

	public RectTransform ContentTableAndGraphs3_4LVL;

	private ButtonInLoad buttonInLoad;

	private ValueInDEC valueInDEC;

	private Graphs graphs;

	private Lvl1 lvl1;

	private HorizontalScrollView horizontalScrollView;

	private void Start()
	{
		buttonInLoad = ((Component)this).GetComponent<ButtonInLoad>();
		valueInDEC = ((Component)this).GetComponent<ValueInDEC>();
		graphs = ((Component)this).GetComponent<Graphs>();
		lvl1 = ((Component)this).GetComponent<Lvl1>();
		horizontalScrollView = ((Component)this).GetComponent<HorizontalScrollView>();
		GrapthZ1_4.SetActive(false);
		GrapthПрогноз2_4.SetActive(false);
	}

	public void SpisokPoints()
	{
		List<string> list = new List<string>();
		for (int i = 1; i <= buttonInLoad.CountDetectors; i++)
		{
			list.Add(i.ToString());
		}
		PointsDD1.ClearOptions();
		PointsDD2.ClearOptions();
		PointsDD3.ClearOptions();
		PointsDD1.AddOptions(list);
		PointsDD2.AddOptions(list);
		PointsDD3.AddOptions(list);
	}

	public void ShowTableZ4LVL()
	{
		CloseTableZ4LVL();
		CloseTable1.SetActive(true);
		valueInDEC.ZTable(PointsDD1.value + 1);
		DataTable dataTable = new DataTable();
		valueInDEC.FullValueInTable(dataTable, "tableZ", "", 1f);
		valueInDEC.FullValueInTable(dataTable, "onlyM", "z", buttonInLoad.A);
		dataTable.Columns[1].ColumnName = "Z point " + (PointsDD1.value + 1);
		DataRowCollection rows = dataTable.Rows;
		rows[rows.Count - 1][0] = "Прогноз";
		valueInDEC.PrintVisualTableText(dataTable, ContentTableAndGraphs1_4);
	}

	public void CloseTableZ4LVL()
	{
		lvl1.CloseTableOrGraph(ContentTableAndGraphs1_4, GrapthZ1_4, null, CloseTable1);
	}

	public void ShowGraph4LVL()
	{
		CloseTableZ4LVL();
		CloseTable1.SetActive(true);
		GrapthZ1_4.SetActive(true);
		graphs.ChooseGraph("Zки", 4);
	}

	public void CloseTableПрогноз4LVL()
	{
		lvl1.CloseTableOrGraph(ContentTableAndGraphs2_4, GrapthПрогноз2_4, null, CloseTable2);
	}

	public void ShowПрогнозTable4LVL()
	{
		CloseTableПрогноз4LVL();
		CloseTable2.SetActive(true);
		valueInDEC.ZTable(PointsDD2.value + 1);
		DataTable dataTable = new DataTable();
		valueInDEC.FullValueInTable(dataTable, "Эпохаcol", "M", 0f);
		valueInDEC.FullValueInTable(dataTable, "smoothM", "z" + (PointsDD2.value + 1), 1f);
		valueInDEC.FullValueInTable(dataTable, "smoothM", "z" + (PointsDD2.value + 1), 0.1f);
		valueInDEC.FullValueInTable(dataTable, "smoothM", "z" + (PointsDD2.value + 1), 0.4f);
		valueInDEC.FullValueInTable(dataTable, "smoothM", "z" + (PointsDD2.value + 1), 0.7f);
		valueInDEC.FullValueInTable(dataTable, "smoothM", "z" + (PointsDD2.value + 1), 0.9f);
		DataRowCollection rows = dataTable.Rows;
		rows[rows.Count - 1][0] = "Прогноз";
		valueInDEC.PrintVisualTableText(dataTable, ContentTableAndGraphs2_4);
	}

	public void ShowGraphПрогноз4LVL()
	{
		CloseTableПрогноз4LVL();
		valueInDEC.ZTable(PointsDD2.value + 1);
		GrapthПрогноз2_4.SetActive(true);
		CloseTable2.SetActive(true);
		graphs.ChooseGraph("Прогноз", 4);
	}

	public void ShowTable4DEC()
	{
		CloseTable3.SetActive(true);
		valueInDEC.ZTable(PointsDD3.value + 1);
		DataTable dataTable = new DataTable();
		valueInDEC.FullValueInTable(dataTable, "tableZ", "", 1f);
		valueInDEC.FullValueInTable(dataTable, "onlyM", "z", buttonInLoad.A);
		dataTable.Columns[1].ColumnName = "Z point " + (PointsDD3.value + 1);
		DataRowCollection rows = dataTable.Rows;
		rows[rows.Count - 1][0] = "Прогноз";
		valueInDEC.FullValueInTable(dataTable, "delta4", "z", 1f);
		valueInDEC.PrintVisualTableText(dataTable, ContentTableAndGraphs3_4LVL);
		lvl1.CheckSituation(dataTable);
	}

	public void CloseTable4DEC()
	{
		lvl1.CloseTableOrGraph(ContentTableAndGraphs3_4LVL, null, horizontalScrollView._contentDescription4lvl, CloseTable3);
	}

	public void CloseAllTableLVL4()
	{
		CloseTableZ4LVL();
		CloseTableПрогноз4LVL();
		CloseTable4DEC();
	}
}
