using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

internal class CalendarEditingControl : DateTimePicker, IDataGridViewEditingControl
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private DataGridView dataGridViewControl;

	private bool valueIsChanged;

	private int rowIndexNum;

	public object EditingControlFormattedValue
	{
		get
		{
			return Value.ToShortDateString();
		}
		set
		{
			if (value is string)
			{
				Value = DateTime.Parse(Conversions.ToString(value));
			}
		}
	}

	public int EditingControlRowIndex
	{
		get
		{
			return rowIndexNum;
		}
		set
		{
			rowIndexNum = value;
		}
	}

	public bool RepositionEditingControlOnValueChange => false;

	public DataGridView EditingControlDataGridView
	{
		get
		{
			return dataGridViewControl;
		}
		set
		{
			dataGridViewControl = value;
		}
	}

	public bool EditingControlValueChanged
	{
		get
		{
			return valueIsChanged;
		}
		set
		{
			valueIsChanged = value;
		}
	}

	public Cursor EditingControlCursor => base.Cursor;

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	public CalendarEditingControl()
	{
		__ENCAddToList(this);
		valueIsChanged = false;
		Format = DateTimePickerFormat.Short;
	}

	public object GetEditingControlFormattedValue(DataGridViewDataErrorContexts context)
	{
		return Value.ToShortDateString();
	}

	object IDataGridViewEditingControl.GetEditingControlFormattedValue(DataGridViewDataErrorContexts context)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetEditingControlFormattedValue
		return this.GetEditingControlFormattedValue(context);
	}

	public void ApplyCellStyleToEditingControl(DataGridViewCellStyle dataGridViewCellStyle)
	{
		Font = dataGridViewCellStyle.Font;
		CalendarForeColor = dataGridViewCellStyle.ForeColor;
		CalendarMonthBackground = dataGridViewCellStyle.BackColor;
	}

	void IDataGridViewEditingControl.ApplyCellStyleToEditingControl(DataGridViewCellStyle dataGridViewCellStyle)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyCellStyleToEditingControl
		this.ApplyCellStyleToEditingControl(dataGridViewCellStyle);
	}

	public bool EditingControlWantsInputKey(Keys key, bool dataGridViewWantsInputKey)
	{
		switch ((int)(key & Keys.KeyCode))
		{
		case 33:
		case 34:
		case 35:
		case 36:
		case 37:
		case 38:
		case 39:
		case 40:
			return true;
		default:
			return false;
		}
	}

	bool IDataGridViewEditingControl.EditingControlWantsInputKey(Keys key, bool dataGridViewWantsInputKey)
	{
		//ILSpy generated this explicit interface implementation from .override directive in EditingControlWantsInputKey
		return this.EditingControlWantsInputKey(key, dataGridViewWantsInputKey);
	}

	public void PrepareEditingControlForEdit(bool selectAll)
	{
	}

	void IDataGridViewEditingControl.PrepareEditingControlForEdit(bool selectAll)
	{
		//ILSpy generated this explicit interface implementation from .override directive in PrepareEditingControlForEdit
		this.PrepareEditingControlForEdit(selectAll);
	}

	protected override void OnValueChanged(EventArgs eventargs)
	{
		valueIsChanged = true;
		EditingControlDataGridView.NotifyCurrentCellDirty(dirty: true);
		base.OnValueChanged(eventargs);
	}
}
