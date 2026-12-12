using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

public class CalendarCell : DataGridViewTextBoxCell
{
	public override Type EditType => typeof(CalendarEditingControl);

	public override Type ValueType => typeof(DateTime);

	public CalendarCell()
	{
		Style.Format = "d";
	}

	public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
	{
		base.InitializeEditingControl(rowIndex, RuntimeHelpers.GetObjectValue(initialFormattedValue), dataGridViewCellStyle);
		CalendarEditingControl calendarEditingControl = (CalendarEditingControl)DataGridView.EditingControl;
		if (Value != DBNull.Value && Value != null)
		{
			calendarEditingControl.Value = Conversions.ToDate(Value);
		}
	}
}
