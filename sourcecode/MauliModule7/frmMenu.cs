using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using MauliModule7.My;
using Microsoft.Office.Interop.Excel;
using Microsoft.Office.Interop.Word;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;

namespace MauliModule7;

[DesignerGenerated]
public class frmMenu : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("ToolTip")]
	private ToolTip _ToolTip;

	[AccessedThroughProperty("MS")]
	private MenuStrip _MS;

	[AccessedThroughProperty("MasterToolStripMenuItem")]
	private ToolStripMenuItem _MasterToolStripMenuItem;

	[AccessedThroughProperty("GroupToolStripMenuItem")]
	private ToolStripMenuItem _GroupToolStripMenuItem;

	[AccessedThroughProperty("AccountToolStripMenuItem")]
	private ToolStripMenuItem _AccountToolStripMenuItem;

	[AccessedThroughProperty("TransactionToolStripMenuItem")]
	private ToolStripMenuItem _TransactionToolStripMenuItem;

	[AccessedThroughProperty("UtilityToolStripMenuItem")]
	private ToolStripMenuItem _UtilityToolStripMenuItem;

	[AccessedThroughProperty("ExitToolStripMenuItem")]
	private ToolStripMenuItem _ExitToolStripMenuItem;

	[AccessedThroughProperty("MemberToolStripMenuItem")]
	private ToolStripMenuItem _MemberToolStripMenuItem;

	[AccessedThroughProperty("MemberBillingToolStripMenuItem")]
	private ToolStripMenuItem _MemberBillingToolStripMenuItem;

	[AccessedThroughProperty("PaymentToolStripMenuItem")]
	private ToolStripMenuItem _PaymentToolStripMenuItem;

	[AccessedThroughProperty("MemberReceiptToolStripMenuItem")]
	private ToolStripMenuItem _MemberReceiptToolStripMenuItem;

	[AccessedThroughProperty("MemberBillToolStripMenuItem")]
	private ToolStripMenuItem _MemberBillToolStripMenuItem;

	[AccessedThroughProperty("ReceiptToolStripMenuItem")]
	private ToolStripMenuItem _ReceiptToolStripMenuItem;

	[AccessedThroughProperty("JournalToolStripMenuItem")]
	private ToolStripMenuItem _JournalToolStripMenuItem;

	[AccessedThroughProperty("SocietyToolStripMenuItem")]
	private ToolStripMenuItem _SocietyToolStripMenuItem;

	[AccessedThroughProperty("BillSettingToolStripMenuItem")]
	private ToolStripMenuItem _BillSettingToolStripMenuItem;

	[AccessedThroughProperty("ContraToolStripMenuItem1")]
	private ToolStripMenuItem _ContraToolStripMenuItem1;

	[AccessedThroughProperty("OpeningBankRecoToolStripMenuItem")]
	private ToolStripMenuItem _OpeningBankRecoToolStripMenuItem;

	[AccessedThroughProperty("RenumberToolStripMenuItem")]
	private ToolStripMenuItem _RenumberToolStripMenuItem;

	[AccessedThroughProperty("MemberAdjustmentToolStripMenuItem1")]
	private ToolStripMenuItem _MemberAdjustmentToolStripMenuItem1;

	[AccessedThroughProperty("MemberDebitNoteToolStripMenuItem1")]
	private ToolStripMenuItem _MemberDebitNoteToolStripMenuItem1;

	[AccessedThroughProperty("MemberCreditNoteToolStripMenuItem1")]
	private ToolStripMenuItem _MemberCreditNoteToolStripMenuItem1;

	[AccessedThroughProperty("BankRecoToolStripMenuItem")]
	private ToolStripMenuItem _BankRecoToolStripMenuItem;

	[AccessedThroughProperty("ZerowiseToolStripMenuItem")]
	private ToolStripMenuItem _ZerowiseToolStripMenuItem;

	[AccessedThroughProperty("CalculateToolStripMenuItem")]
	private ToolStripMenuItem _CalculateToolStripMenuItem;

	[AccessedThroughProperty("TranferToolStripMenuItem")]
	private ToolStripMenuItem _TranferToolStripMenuItem;

	[AccessedThroughProperty("ToolStripSeparator2")]
	private ToolStripSeparator _ToolStripSeparator2;

	[AccessedThroughProperty("ToolStripSeparator3")]
	private ToolStripSeparator _ToolStripSeparator3;

	[AccessedThroughProperty("ToolStripMenuItem2")]
	private ToolStripMenuItem _ToolStripMenuItem2;

	[AccessedThroughProperty("ToolStripMenuItem3")]
	private ToolStripMenuItem _ToolStripMenuItem3;

	[AccessedThroughProperty("MemberAccountToolStripMenuItem")]
	private ToolStripMenuItem _MemberAccountToolStripMenuItem;

	[AccessedThroughProperty("OutstandingListToolStripMenuItem")]
	private ToolStripMenuItem _OutstandingListToolStripMenuItem;

	[AccessedThroughProperty("TrialBalanceToolStripMenuItem3")]
	private ToolStripMenuItem _TrialBalanceToolStripMenuItem3;

	[AccessedThroughProperty("ReceiptPaymentAcToolStripMenuItem1")]
	private ToolStripMenuItem _ReceiptPaymentAcToolStripMenuItem1;

	[AccessedThroughProperty("IncomeExpenditureAcToolStripMenuItem")]
	private ToolStripMenuItem _IncomeExpenditureAcToolStripMenuItem;

	[AccessedThroughProperty("BalanceSheetToolStripMenuItem2")]
	private ToolStripMenuItem _BalanceSheetToolStripMenuItem2;

	[AccessedThroughProperty("BillToolStripMenuItem1")]
	private ToolStripMenuItem _BillToolStripMenuItem1;

	[AccessedThroughProperty("ReceiptToolStripMenuItem3")]
	private ToolStripMenuItem _ReceiptToolStripMenuItem3;

	[AccessedThroughProperty("DebitNoteToolStripMenuItem")]
	private ToolStripMenuItem _DebitNoteToolStripMenuItem;

	[AccessedThroughProperty("CreditNoteToolStripMenuItem")]
	private ToolStripMenuItem _CreditNoteToolStripMenuItem;

	[AccessedThroughProperty("ToolStripMenuItem5")]
	private ToolStripMenuItem _ToolStripMenuItem5;

	[AccessedThroughProperty("ReceiptVoucherToolStripMenuItem1")]
	private ToolStripMenuItem _ReceiptVoucherToolStripMenuItem1;

	[AccessedThroughProperty("PaymentVoucherToolStripMenuItem1")]
	private ToolStripMenuItem _PaymentVoucherToolStripMenuItem1;

	[AccessedThroughProperty("ContraVoucherToolStripMenuItem1")]
	private ToolStripMenuItem _ContraVoucherToolStripMenuItem1;

	[AccessedThroughProperty("TS")]
	private ToolStrip _TS;

	[AccessedThroughProperty("ToolStripButton1")]
	private ToolStripButton _ToolStripButton1;

	[AccessedThroughProperty("ToolStripSeparator17")]
	private ToolStripSeparator _ToolStripSeparator17;

	[AccessedThroughProperty("ToolStripSeparator5")]
	private ToolStripSeparator _ToolStripSeparator5;

	[AccessedThroughProperty("ToolStripButton7")]
	private ToolStripButton _ToolStripButton7;

	[AccessedThroughProperty("ToolStripButton5")]
	private ToolStripButton _ToolStripButton5;

	[AccessedThroughProperty("ToolStripButton4")]
	private ToolStripButton _ToolStripButton4;

	[AccessedThroughProperty("ToolStripButton8")]
	private ToolStripButton _ToolStripButton8;

	[AccessedThroughProperty("ToolStripButton14")]
	private ToolStripButton _ToolStripButton14;

	[AccessedThroughProperty("ToolStripButton11")]
	private ToolStripButton _ToolStripButton11;

	[AccessedThroughProperty("ToolStripButton2")]
	private ToolStripButton _ToolStripButton2;

	[AccessedThroughProperty("ToolStripButton10")]
	private ToolStripButton _ToolStripButton10;

	[AccessedThroughProperty("ToolStripButton9")]
	private ToolStripButton _ToolStripButton9;

	[AccessedThroughProperty("ToolStripButton6")]
	private ToolStripButton _ToolStripButton6;

	[AccessedThroughProperty("ToolStripButton3")]
	private ToolStripButton _ToolStripButton3;

	[AccessedThroughProperty("ToolStripButton12")]
	private ToolStripButton _ToolStripButton12;

	[AccessedThroughProperty("ToolStripSeparator6")]
	private ToolStripSeparator _ToolStripSeparator6;

	[AccessedThroughProperty("ToolStripButton13")]
	private ToolStripButton _ToolStripButton13;

	[AccessedThroughProperty("ToolStripButton15")]
	private ToolStripButton _ToolStripButton15;

	[AccessedThroughProperty("ToolStripButton16")]
	private ToolStripButton _ToolStripButton16;

	[AccessedThroughProperty("ToolStripButton17")]
	private ToolStripButton _ToolStripButton17;

	[AccessedThroughProperty("ToolStripSeparator7")]
	private ToolStripSeparator _ToolStripSeparator7;

	[AccessedThroughProperty("ToolStripButton18")]
	private ToolStripButton _ToolStripButton18;

	[AccessedThroughProperty("EmailToolStripMenuItem")]
	private ToolStripMenuItem _EmailToolStripMenuItem;

	[AccessedThroughProperty("ScheduleToolStripMenuItem1")]
	private ToolStripMenuItem _ScheduleToolStripMenuItem1;

	[AccessedThroughProperty("ToolStripSeparator1")]
	private ToolStripSeparator _ToolStripSeparator1;

	[AccessedThroughProperty("BillMasterToolStripMenuItem")]
	private ToolStripMenuItem _BillMasterToolStripMenuItem;

	[AccessedThroughProperty("ToolStripSeparator8")]
	private ToolStripSeparator _ToolStripSeparator8;

	[AccessedThroughProperty("ToolStripSeparator9")]
	private ToolStripSeparator _ToolStripSeparator9;

	[AccessedThroughProperty("YearCfToolStripMenuItem")]
	private ToolStripMenuItem _YearCfToolStripMenuItem;

	[AccessedThroughProperty("StatusStrip1")]
	private StatusStrip _StatusStrip1;

	[AccessedThroughProperty("lblTS1")]
	private ToolStripStatusLabel _lblTS1;

	[AccessedThroughProperty("DayWiseInterestCalculateToolStripMenuItem")]
	private ToolStripMenuItem _DayWiseInterestCalculateToolStripMenuItem;

	[AccessedThroughProperty("GroupReceiptPaymentAcToolStripMenuItem")]
	private ToolStripMenuItem _GroupReceiptPaymentAcToolStripMenuItem;

	[AccessedThroughProperty("EmailSettingToolStripMenuItem")]
	private ToolStripMenuItem _EmailSettingToolStripMenuItem;

	[AccessedThroughProperty("DefultGroupSettingToolStripMenuItem")]
	private ToolStripMenuItem _DefultGroupSettingToolStripMenuItem;

	[AccessedThroughProperty("QuickNoteToolStripMenuItem")]
	private ToolStripMenuItem _QuickNoteToolStripMenuItem;

	[AccessedThroughProperty("ExportTestToolStripMenuItem")]
	private ToolStripMenuItem _ExportTestToolStripMenuItem;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("CashBankBookToolStripMenuItem")]
	private ToolStripMenuItem _CashBankBookToolStripMenuItem;

	[AccessedThroughProperty("RebuildToolStripMenuItem")]
	private ToolStripMenuItem _RebuildToolStripMenuItem;

	[AccessedThroughProperty("ToolStripSeparator10")]
	private ToolStripSeparator _ToolStripSeparator10;

	[AccessedThroughProperty("BillRegisterToolStripMenuItem")]
	private ToolStripMenuItem _BillRegisterToolStripMenuItem;

	[AccessedThroughProperty("ReceiptRegisterToolStripMenuItem")]
	private ToolStripMenuItem _ReceiptRegisterToolStripMenuItem;

	[AccessedThroughProperty("DebitNoteRegisterToolStripMenuItem")]
	private ToolStripMenuItem _DebitNoteRegisterToolStripMenuItem;

	[AccessedThroughProperty("CreditNoteRegisterToolStripMenuItem")]
	private ToolStripMenuItem _CreditNoteRegisterToolStripMenuItem;

	[AccessedThroughProperty("AdjustmentRegisterToolStripMenuItem")]
	private ToolStripMenuItem _AdjustmentRegisterToolStripMenuItem;

	[AccessedThroughProperty("ToolStripSeparator11")]
	private ToolStripSeparator _ToolStripSeparator11;

	[AccessedThroughProperty("DataSheetToolStripMenuItem1")]
	private ToolStripMenuItem _DataSheetToolStripMenuItem1;

	[AccessedThroughProperty("BankDepositListToolStripMenuItem1")]
	private ToolStripMenuItem _BankDepositListToolStripMenuItem1;

	[AccessedThroughProperty("AccountLedgerToolStripMenuItem")]
	private ToolStripMenuItem _AccountLedgerToolStripMenuItem;

	[AccessedThroughProperty("ReceiptRegiToolStripMenuItem")]
	private ToolStripMenuItem _ReceiptRegiToolStripMenuItem;

	[AccessedThroughProperty("PaymentRegisterToolStripMenuItem")]
	private ToolStripMenuItem _PaymentRegisterToolStripMenuItem;

	[AccessedThroughProperty("ContraRegisterToolStripMenuItem")]
	private ToolStripMenuItem _ContraRegisterToolStripMenuItem;

	[AccessedThroughProperty("JournalRegisterToolStripMenuItem")]
	private ToolStripMenuItem _JournalRegisterToolStripMenuItem;

	[AccessedThroughProperty("ToolStripMenuItem1")]
	private ToolStripMenuItem _ToolStripMenuItem1;

	[AccessedThroughProperty("ToolStripSeparator4")]
	private ToolStripSeparator _ToolStripSeparator4;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("ToolStripButton19")]
	private ToolStripButton _ToolStripButton19;

	[AccessedThroughProperty("ChangeYearToolStripMenuItem")]
	private ToolStripMenuItem _ChangeYearToolStripMenuItem;

	[AccessedThroughProperty("ToolStripMenuItem4")]
	private ToolStripMenuItem _ToolStripMenuItem4;

	[AccessedThroughProperty("ToolStripMenuItem6")]
	private ToolStripMenuItem _ToolStripMenuItem6;

	[AccessedThroughProperty("ToolStripMenuItem7")]
	private ToolStripMenuItem _ToolStripMenuItem7;

	[AccessedThroughProperty("VendorToolStripMenuItem")]
	private ToolStripMenuItem _VendorToolStripMenuItem;

	[AccessedThroughProperty("ServantToolStripMenuItem")]
	private ToolStripMenuItem _ServantToolStripMenuItem;

	[AccessedThroughProperty("FToolStripMenuItem")]
	private ToolStripMenuItem _FToolStripMenuItem;

	[AccessedThroughProperty("MultiReceiptToolStripMenuItem")]
	private ToolStripMenuItem _MultiReceiptToolStripMenuItem;

	[AccessedThroughProperty("MULToolStripMenuItem")]
	private ToolStripMenuItem _MULToolStripMenuItem;

	[AccessedThroughProperty("ToolStripSeparator12")]
	private ToolStripSeparator _ToolStripSeparator12;

	[AccessedThroughProperty("ToolStripMenuItem8")]
	private ToolStripMenuItem _ToolStripMenuItem8;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("CalculatorToolStripMenuItem")]
	private ToolStripMenuItem _CalculatorToolStripMenuItem;

	[AccessedThroughProperty("YearBfToolStripMenuItem")]
	private ToolStripMenuItem _YearBfToolStripMenuItem;

	[AccessedThroughProperty("NewTtanTypeToolStripMenuItem")]
	private ToolStripMenuItem _NewTtanTypeToolStripMenuItem;

	[AccessedThroughProperty("StatutoryToolStripMenuItem")]
	private ToolStripMenuItem _StatutoryToolStripMenuItem;

	[AccessedThroughProperty("MasterToolStripMenuItem1")]
	private ToolStripMenuItem _MasterToolStripMenuItem1;

	[AccessedThroughProperty("JRegisterToolStripMenuItem")]
	private ToolStripMenuItem _JRegisterToolStripMenuItem;

	[AccessedThroughProperty("ShareRegisterToolStripMenuItem")]
	private ToolStripMenuItem _ShareRegisterToolStripMenuItem;

	[AccessedThroughProperty("IRegisterToolStripMenuItem")]
	private ToolStripMenuItem _IRegisterToolStripMenuItem;

	[AccessedThroughProperty("IRegisterToolStripMenuItem1")]
	private ToolStripMenuItem _IRegisterToolStripMenuItem1;

	[AccessedThroughProperty("PropertyRegisterToolStripMenuItem")]
	private ToolStripMenuItem _PropertyRegisterToolStripMenuItem;

	[AccessedThroughProperty("SocietyStatMasterToolStripMenuItem")]
	private ToolStripMenuItem _SocietyStatMasterToolStripMenuItem;

	[AccessedThroughProperty("ToolStripSeparator13")]
	private ToolStripSeparator _ToolStripSeparator13;

	[AccessedThroughProperty("ToolStripSeparator14")]
	private ToolStripSeparator _ToolStripSeparator14;

	[AccessedThroughProperty("SinkingFundLedgerToolStripMenuItem")]
	private ToolStripMenuItem _SinkingFundLedgerToolStripMenuItem;

	[AccessedThroughProperty("InvestmentRegisterToolStripMenuItem")]
	private ToolStripMenuItem _InvestmentRegisterToolStripMenuItem;

	[AccessedThroughProperty("ToolStripMenuItem9")]
	private ToolStripMenuItem _ToolStripMenuItem9;

	[AccessedThroughProperty("AboutUsToolStripMenuItem")]
	private ToolStripMenuItem _AboutUsToolStripMenuItem;

	[AccessedThroughProperty("ToolStripSeparator15")]
	private ToolStripSeparator _ToolStripSeparator15;

	[AccessedThroughProperty("AuditFormNo28ToolStripMenuItem")]
	private ToolStripMenuItem _AuditFormNo28ToolStripMenuItem;

	[AccessedThroughProperty("AuditFormNo1ToolStripMenuItem")]
	private ToolStripMenuItem _AuditFormNo1ToolStripMenuItem;

	[AccessedThroughProperty("AuditGeneralRemarkToolStripMenuItem")]
	private ToolStripMenuItem _AuditGeneralRemarkToolStripMenuItem;

	[AccessedThroughProperty("AuditOFormToolStripMenuItem")]
	private ToolStripMenuItem _AuditOFormToolStripMenuItem;

	[AccessedThroughProperty("ToolStripSeparator16")]
	private ToolStripSeparator _ToolStripSeparator16;

	[AccessedThroughProperty("ByeLawsToolStripMenuItem")]
	private ToolStripMenuItem _ByeLawsToolStripMenuItem;

	[AccessedThroughProperty("CaclulatorToolStripMenuItem")]
	private ToolStripMenuItem _CaclulatorToolStripMenuItem;

	[AccessedThroughProperty("JRegisterToolStripMenuItem1")]
	private ToolStripMenuItem _JRegisterToolStripMenuItem1;

	[AccessedThroughProperty("ShareRegisterToolStripMenuItem1")]
	private ToolStripMenuItem _ShareRegisterToolStripMenuItem1;

	[AccessedThroughProperty("NominationRegisterToolStripMenuItem")]
	private ToolStripMenuItem _NominationRegisterToolStripMenuItem;

	[AccessedThroughProperty("IRegisterToolStripMenuItem2")]
	private ToolStripMenuItem _IRegisterToolStripMenuItem2;

	[AccessedThroughProperty("PropertyRegisterToolStripMenuItem1")]
	private ToolStripMenuItem _PropertyRegisterToolStripMenuItem1;

	[AccessedThroughProperty("InvestmentRegisterToolStripMenuItem1")]
	private ToolStripMenuItem _InvestmentRegisterToolStripMenuItem1;

	[AccessedThroughProperty("SinkingFundLedgerToolStripMenuItem1")]
	private ToolStripMenuItem _SinkingFundLedgerToolStripMenuItem1;

	[AccessedThroughProperty("NominationFormToolStripMenuItem")]
	private ToolStripMenuItem _NominationFormToolStripMenuItem;

	[AccessedThroughProperty("FlatTransferDocumentToolStripMenuItem")]
	private ToolStripMenuItem _FlatTransferDocumentToolStripMenuItem;

	[AccessedThroughProperty("ShareCertificateToolStripMenuItem")]
	private ToolStripMenuItem _ShareCertificateToolStripMenuItem;

	[AccessedThroughProperty("MemberDetailFormToolStripMenuItem")]
	private ToolStripMenuItem _MemberDetailFormToolStripMenuItem;

	[AccessedThroughProperty("SocietyDetailFormToolStripMenuItem")]
	private ToolStripMenuItem _SocietyDetailFormToolStripMenuItem;

	[AccessedThroughProperty("OtherFormatsToolStripMenuItem")]
	private ToolStripMenuItem _OtherFormatsToolStripMenuItem;

	[AccessedThroughProperty("ToolStripMenuItem10")]
	private ToolStripMenuItem _ToolStripMenuItem10;

	[AccessedThroughProperty("CommitteeMasterToolStripMenuItem")]
	private ToolStripMenuItem _CommitteeMasterToolStripMenuItem;

	[AccessedThroughProperty("CheckDifferenceToolStripMenuItem")]
	private ToolStripMenuItem _CheckDifferenceToolStripMenuItem;

	[AccessedThroughProperty("OpeningBalancesToolStripMenuItem")]
	private ToolStripMenuItem _OpeningBalancesToolStripMenuItem;

	[AccessedThroughProperty("IToolStripMenuItem")]
	private ToolStripMenuItem _IToolStripMenuItem;

	[AccessedThroughProperty("MultiJRegisterToolStripMenuItem")]
	private ToolStripMenuItem _MultiJRegisterToolStripMenuItem;

	[AccessedThroughProperty("ShareRegisterMultiUpdateToolStripMenuItem")]
	private ToolStripMenuItem _ShareRegisterMultiUpdateToolStripMenuItem;

	[AccessedThroughProperty("IRegisterMulitUpdateToolStripMenuItem")]
	private ToolStripMenuItem _IRegisterMulitUpdateToolStripMenuItem;

	[AccessedThroughProperty("TransferFlatToolStripMenuItem")]
	private ToolStripMenuItem _TransferFlatToolStripMenuItem;

	[AccessedThroughProperty("MemberListToolStripMenuItem")]
	private ToolStripMenuItem _MemberListToolStripMenuItem;

	[AccessedThroughProperty("ElectionListToolStripMenuItem")]
	private ToolStripMenuItem _ElectionListToolStripMenuItem;

	[AccessedThroughProperty("ToolStripMenuItem11")]
	private ToolStripMenuItem _ToolStripMenuItem11;

	[AccessedThroughProperty("ToolStripSeparator18")]
	private ToolStripSeparator _ToolStripSeparator18;

	[AccessedThroughProperty("BillToolStripMenuItem")]
	private ToolStripMenuItem _BillToolStripMenuItem;

	[AccessedThroughProperty("ReceiptToolStripMenuItem1")]
	private ToolStripMenuItem _ReceiptToolStripMenuItem1;

	[AccessedThroughProperty("MemberAccountToolStripMenuItem1")]
	private ToolStripMenuItem _MemberAccountToolStripMenuItem1;

	[AccessedThroughProperty("MemberRegisterToolStripMenuItem")]
	private ToolStripMenuItem _MemberRegisterToolStripMenuItem;

	[AccessedThroughProperty("OutstandingListToolStripMenuItem1")]
	private ToolStripMenuItem _OutstandingListToolStripMenuItem1;

	[AccessedThroughProperty("WithoutAttachmentToolStripMenuItem")]
	private ToolStripMenuItem _WithoutAttachmentToolStripMenuItem;

	[AccessedThroughProperty("MemberMasterFromExcelToolStripMenuItem")]
	private ToolStripMenuItem _MemberMasterFromExcelToolStripMenuItem;

	[AccessedThroughProperty("BankListFromOtherSocietyToolStripMenuItem")]
	private ToolStripMenuItem _BankListFromOtherSocietyToolStripMenuItem;

	[AccessedThroughProperty("PersonListFromOtherSocietyToolStripMenuItem")]
	private ToolStripMenuItem _PersonListFromOtherSocietyToolStripMenuItem;

	[AccessedThroughProperty("ToolStripMenuItem12")]
	private ToolStripMenuItem _ToolStripMenuItem12;

	[AccessedThroughProperty("GroupAccountMasterFromOtherSoceityToolStripMenuItem")]
	private ToolStripMenuItem _GroupAccountMasterFromOtherSoceityToolStripMenuItem;

	[AccessedThroughProperty("MemberOpeningBalanceBifurcationToolStripMenuItem")]
	private ToolStripMenuItem _MemberOpeningBalanceBifurcationToolStripMenuItem;

	[AccessedThroughProperty("SocietyMasterReceiptRemarkToolStripMenuItem")]
	private ToolStripMenuItem _SocietyMasterReceiptRemarkToolStripMenuItem;

	[AccessedThroughProperty("SetBillPrintingOptionToolStripMenuItem")]
	private ToolStripMenuItem _SetBillPrintingOptionToolStripMenuItem;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("HalfPageToolStripMenuItem")]
	private ToolStripMenuItem _HalfPageToolStripMenuItem;

	[AccessedThroughProperty("FullPage14HeadToolStripMenuItem")]
	private ToolStripMenuItem _FullPage14HeadToolStripMenuItem;

	[AccessedThroughProperty("FullPage21HeadToolStripMenuItem")]
	private ToolStripMenuItem _FullPage21HeadToolStripMenuItem;

	[AccessedThroughProperty("HalfPageToolStripMenuItem1")]
	private ToolStripMenuItem _HalfPageToolStripMenuItem1;

	[AccessedThroughProperty("FullPage14HeadToolStripMenuItem1")]
	private ToolStripMenuItem _FullPage14HeadToolStripMenuItem1;

	[AccessedThroughProperty("FullPage21HeadToolStripMenuItem1")]
	private ToolStripMenuItem _FullPage21HeadToolStripMenuItem1;

	[AccessedThroughProperty("GSTMasterToolStripMenuItem")]
	private ToolStripMenuItem _GSTMasterToolStripMenuItem;

	[AccessedThroughProperty("GSTCalculateToolStripMenuItem")]
	private ToolStripMenuItem _GSTCalculateToolStripMenuItem;

	[AccessedThroughProperty("HalfPageGSTVerticalDoubleBillToolStripMenuItem")]
	private ToolStripMenuItem _HalfPageGSTVerticalDoubleBillToolStripMenuItem;

	[AccessedThroughProperty("ListToolStripMenuItem")]
	private ToolStripMenuItem _ListToolStripMenuItem;

	[AccessedThroughProperty("FormToolStripMenuItem")]
	private ToolStripMenuItem _FormToolStripMenuItem;

	[AccessedThroughProperty("OtherInfoToolStripMenuItem")]
	private ToolStripMenuItem _OtherInfoToolStripMenuItem;

	[AccessedThroughProperty("MemberReceiptFromExcelToolStripMenuItem")]
	private ToolStripMenuItem _MemberReceiptFromExcelToolStripMenuItem;

	[AccessedThroughProperty("A4ToolStripMenuItem")]
	private ToolStripMenuItem _A4ToolStripMenuItem;

	[AccessedThroughProperty("LegalPaperToolStripMenuItem")]
	private ToolStripMenuItem _LegalPaperToolStripMenuItem;

	[AccessedThroughProperty("A4PaperToolStripMenuItem")]
	private ToolStripMenuItem _A4PaperToolStripMenuItem;

	[AccessedThroughProperty("LegalPaperToolStripMenuItem1")]
	private ToolStripMenuItem _LegalPaperToolStripMenuItem1;

	[AccessedThroughProperty("A4PaperToolStripMenuItem1")]
	private ToolStripMenuItem _A4PaperToolStripMenuItem1;

	[AccessedThroughProperty("LegalPaperToolStripMenuItem2")]
	private ToolStripMenuItem _LegalPaperToolStripMenuItem2;

	[AccessedThroughProperty("A4PaperToolStripMenuItem2")]
	private ToolStripMenuItem _A4PaperToolStripMenuItem2;

	[AccessedThroughProperty("LegalPaperToolStripMenuItem3")]
	private ToolStripMenuItem _LegalPaperToolStripMenuItem3;

	[AccessedThroughProperty("ToolStripMenuItem13")]
	private ToolStripMenuItem _ToolStripMenuItem13;

	[AccessedThroughProperty("ToolStripMenuItem16")]
	private ToolStripMenuItem _ToolStripMenuItem16;

	[AccessedThroughProperty("PaymentFromExcelToolStripMenuItem")]
	private ToolStripMenuItem _PaymentFromExcelToolStripMenuItem;

	[AccessedThroughProperty("MemberConfirmationToolStripMenuItem")]
	private ToolStripMenuItem _MemberConfirmationToolStripMenuItem;

	[AccessedThroughProperty("ToolStripSeparator21")]
	private ToolStripSeparator _ToolStripSeparator21;

	[AccessedThroughProperty("ToolStripButton20")]
	private ToolStripButton _ToolStripButton20;

	[AccessedThroughProperty("ToolStripLabel1")]
	private ToolStripLabel _ToolStripLabel1;

	[AccessedThroughProperty("ToolStripButton21")]
	private ToolStripButton _ToolStripButton21;

	[AccessedThroughProperty("ToolStripButton22")]
	private ToolStripButton _ToolStripButton22;

	[AccessedThroughProperty("ToolStripButton23")]
	private ToolStripButton _ToolStripButton23;

	[AccessedThroughProperty("ToolStripButton24")]
	private ToolStripButton _ToolStripButton24;

	[AccessedThroughProperty("IncomeExpenditureAcMarathiToolStripMenuItem")]
	private ToolStripMenuItem _IncomeExpenditureAcMarathiToolStripMenuItem;

	[AccessedThroughProperty("BalanceSheetMarathiToolStripMenuItem")]
	private ToolStripMenuItem _BalanceSheetMarathiToolStripMenuItem;

	[AccessedThroughProperty("ToolStripMenuItem18")]
	private ToolStripMenuItem _ToolStripMenuItem18;

	[AccessedThroughProperty("BillFormatToolStripMenuItem")]
	private ToolStripMenuItem _BillFormatToolStripMenuItem;

	[AccessedThroughProperty("ReceiptToolStripMenuItem2")]
	private ToolStripMenuItem _ReceiptToolStripMenuItem2;

	[AccessedThroughProperty("MemberAccountToolStripMenuItem2")]
	private ToolStripMenuItem _MemberAccountToolStripMenuItem2;

	[AccessedThroughProperty("MemberRegisterToolStripMenuItem1")]
	private ToolStripMenuItem _MemberRegisterToolStripMenuItem1;

	[AccessedThroughProperty("OutstandingReminderToolStripMenuItem")]
	private ToolStripMenuItem _OutstandingReminderToolStripMenuItem;

	[AccessedThroughProperty("MessageToolStripMenuItem")]
	private ToolStripMenuItem _MessageToolStripMenuItem;

	[AccessedThroughProperty("BalanceConfirmationLetterToolStripMenuItem")]
	private ToolStripMenuItem _BalanceConfirmationLetterToolStripMenuItem;

	[AccessedThroughProperty("ToolStripMenuItem19")]
	private ToolStripMenuItem _ToolStripMenuItem19;

	[AccessedThroughProperty("HalfPageVerticalMarathiToolStripMenuItem2")]
	private ToolStripMenuItem _HalfPageVerticalMarathiToolStripMenuItem2;

	[AccessedThroughProperty("MessageWithPdfToolStripMenuItem")]
	private ToolStripMenuItem _MessageWithPdfToolStripMenuItem;

	[AccessedThroughProperty("MessageWithPdfToolStripMenuItem1")]
	private ToolStripMenuItem _MessageWithPdfToolStripMenuItem1;

	[AccessedThroughProperty("SelectedBillingMasterToolStripMenuItem")]
	private ToolStripMenuItem _SelectedBillingMasterToolStripMenuItem;

	[AccessedThroughProperty("JournalVoucherToolStripMenuItem")]
	private ToolStripMenuItem _JournalVoucherToolStripMenuItem;

	[AccessedThroughProperty("SocietyMasterReceiptRemarkToolStripMenuItem1")]
	private ToolStripMenuItem _SocietyMasterReceiptRemarkToolStripMenuItem1;

	[AccessedThroughProperty("ReceiptFromExcelToolStripMenuItem")]
	private ToolStripMenuItem _ReceiptFromExcelToolStripMenuItem;

	[AccessedThroughProperty("FundRegisterToolStripMenuItem")]
	private ToolStripMenuItem _FundRegisterToolStripMenuItem;

	[AccessedThroughProperty("OutstandingLetterToolStripMenuItem")]
	private ToolStripMenuItem _OutstandingLetterToolStripMenuItem;

	[AccessedThroughProperty("ToolStripMenuItem20")]
	private ToolStripMenuItem _ToolStripMenuItem20;

	[AccessedThroughProperty("ToolStripMenuItem21")]
	private ToolStripMenuItem _ToolStripMenuItem21;

	[AccessedThroughProperty("NormalToolStripMenuItem")]
	private ToolStripMenuItem _NormalToolStripMenuItem;

	[AccessedThroughProperty("BillRegisgerWithReceiptToolStripMenuItem")]
	private ToolStripMenuItem _BillRegisgerWithReceiptToolStripMenuItem;

	[AccessedThroughProperty("GSTBillRegisterToolStripMenuItem1")]
	private ToolStripMenuItem _GSTBillRegisterToolStripMenuItem1;

	[AccessedThroughProperty("FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem")]
	private ToolStripMenuItem _FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem;

	[AccessedThroughProperty("PToolStripMenuItem")]
	private ToolStripMenuItem _PToolStripMenuItem;

	[AccessedThroughProperty("AllToolStripMenuItem")]
	private ToolStripMenuItem _AllToolStripMenuItem;

	[AccessedThroughProperty("OkToolStripMenuItem")]
	private ToolStripMenuItem _OkToolStripMenuItem;

	[AccessedThroughProperty("CheckToolStripMenuItem")]
	private ToolStripMenuItem _CheckToolStripMenuItem;

	[AccessedThroughProperty("VoucherCheckReportToolStripMenuItem")]
	private ToolStripMenuItem _VoucherCheckReportToolStripMenuItem;

	[AccessedThroughProperty("CodeWiseToolStripMenuItem")]
	private ToolStripMenuItem _CodeWiseToolStripMenuItem;

	[AccessedThroughProperty("GroupWiseToolStripMenuItem")]
	private ToolStripMenuItem _GroupWiseToolStripMenuItem;

	[AccessedThroughProperty("BooksOfAccountToolStripMenuItem")]
	private ToolStripMenuItem _BooksOfAccountToolStripMenuItem;

	[AccessedThroughProperty("BooksOfAccountTableFromOtherSocietyToolStripMenuItem")]
	private ToolStripMenuItem _BooksOfAccountTableFromOtherSocietyToolStripMenuItem;

	[AccessedThroughProperty("WhatsNewIn202425ToolStripMenuItem")]
	private ToolStripMenuItem _WhatsNewIn202425ToolStripMenuItem;

	internal virtual ToolTip ToolTip
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip = value;
		}
	}

	internal virtual MenuStrip MS
	{
		[DebuggerNonUserCode]
		get
		{
			return _MS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MS = value;
		}
	}

	internal virtual ToolStripMenuItem MasterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MasterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MasterToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem GroupToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GroupToolStripMenuItem_Click;
			if (_GroupToolStripMenuItem != null)
			{
				_GroupToolStripMenuItem.Click -= value2;
			}
			_GroupToolStripMenuItem = value;
			if (_GroupToolStripMenuItem != null)
			{
				_GroupToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem AccountToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _AccountToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AccountToolStripMenuItem_Click;
			if (_AccountToolStripMenuItem != null)
			{
				_AccountToolStripMenuItem.Click -= value2;
			}
			_AccountToolStripMenuItem = value;
			if (_AccountToolStripMenuItem != null)
			{
				_AccountToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem TransactionToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _TransactionToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TransactionToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem UtilityToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _UtilityToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UtilityToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem ExitToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ExitToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ExitToolStripMenuItem_Click;
			if (_ExitToolStripMenuItem != null)
			{
				_ExitToolStripMenuItem.Click -= value2;
			}
			_ExitToolStripMenuItem = value;
			if (_ExitToolStripMenuItem != null)
			{
				_ExitToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberToolStripMenuItem_Click;
			if (_MemberToolStripMenuItem != null)
			{
				_MemberToolStripMenuItem.Click -= value2;
			}
			_MemberToolStripMenuItem = value;
			if (_MemberToolStripMenuItem != null)
			{
				_MemberToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberBillingToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberBillingToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberBillingToolStripMenuItem_Click;
			if (_MemberBillingToolStripMenuItem != null)
			{
				_MemberBillingToolStripMenuItem.Click -= value2;
			}
			_MemberBillingToolStripMenuItem = value;
			if (_MemberBillingToolStripMenuItem != null)
			{
				_MemberBillingToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem PaymentToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _PaymentToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = PaymentToolStripMenuItem_Click;
			if (_PaymentToolStripMenuItem != null)
			{
				_PaymentToolStripMenuItem.Click -= value2;
			}
			_PaymentToolStripMenuItem = value;
			if (_PaymentToolStripMenuItem != null)
			{
				_PaymentToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberReceiptToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberReceiptToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberReceiptToolStripMenuItem_Click;
			if (_MemberReceiptToolStripMenuItem != null)
			{
				_MemberReceiptToolStripMenuItem.Click -= value2;
			}
			_MemberReceiptToolStripMenuItem = value;
			if (_MemberReceiptToolStripMenuItem != null)
			{
				_MemberReceiptToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberBillToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberBillToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberBillToolStripMenuItem_Click;
			if (_MemberBillToolStripMenuItem != null)
			{
				_MemberBillToolStripMenuItem.Click -= value2;
			}
			_MemberBillToolStripMenuItem = value;
			if (_MemberBillToolStripMenuItem != null)
			{
				_MemberBillToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ReceiptToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ReceiptToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ReceiptToolStripMenuItem_Click;
			if (_ReceiptToolStripMenuItem != null)
			{
				_ReceiptToolStripMenuItem.Click -= value2;
			}
			_ReceiptToolStripMenuItem = value;
			if (_ReceiptToolStripMenuItem != null)
			{
				_ReceiptToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem JournalToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _JournalToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = JournalToolStripMenuItem_Click;
			if (_JournalToolStripMenuItem != null)
			{
				_JournalToolStripMenuItem.Click -= value2;
			}
			_JournalToolStripMenuItem = value;
			if (_JournalToolStripMenuItem != null)
			{
				_JournalToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem SocietyToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _SocietyToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = SocietyToolStripMenuItem_Click;
			if (_SocietyToolStripMenuItem != null)
			{
				_SocietyToolStripMenuItem.Click -= value2;
			}
			_SocietyToolStripMenuItem = value;
			if (_SocietyToolStripMenuItem != null)
			{
				_SocietyToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem BillSettingToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _BillSettingToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BillSettingToolStripMenuItem_Click;
			if (_BillSettingToolStripMenuItem != null)
			{
				_BillSettingToolStripMenuItem.Click -= value2;
			}
			_BillSettingToolStripMenuItem = value;
			if (_BillSettingToolStripMenuItem != null)
			{
				_BillSettingToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ContraToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ContraToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ContraToolStripMenuItem1_Click;
			if (_ContraToolStripMenuItem1 != null)
			{
				_ContraToolStripMenuItem1.Click -= value2;
			}
			_ContraToolStripMenuItem1 = value;
			if (_ContraToolStripMenuItem1 != null)
			{
				_ContraToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem OpeningBankRecoToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpeningBankRecoToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OpeningBankRecoToolStripMenuItem_Click;
			if (_OpeningBankRecoToolStripMenuItem != null)
			{
				_OpeningBankRecoToolStripMenuItem.Click -= value2;
			}
			_OpeningBankRecoToolStripMenuItem = value;
			if (_OpeningBankRecoToolStripMenuItem != null)
			{
				_OpeningBankRecoToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem RenumberToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _RenumberToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RenumberToolStripMenuItem_Click;
			if (_RenumberToolStripMenuItem != null)
			{
				_RenumberToolStripMenuItem.Click -= value2;
			}
			_RenumberToolStripMenuItem = value;
			if (_RenumberToolStripMenuItem != null)
			{
				_RenumberToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberAdjustmentToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberAdjustmentToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberAdjustmentToolStripMenuItem1_Click;
			if (_MemberAdjustmentToolStripMenuItem1 != null)
			{
				_MemberAdjustmentToolStripMenuItem1.Click -= value2;
			}
			_MemberAdjustmentToolStripMenuItem1 = value;
			if (_MemberAdjustmentToolStripMenuItem1 != null)
			{
				_MemberAdjustmentToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberDebitNoteToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberDebitNoteToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberDebitNoteToolStripMenuItem1_Click;
			if (_MemberDebitNoteToolStripMenuItem1 != null)
			{
				_MemberDebitNoteToolStripMenuItem1.Click -= value2;
			}
			_MemberDebitNoteToolStripMenuItem1 = value;
			if (_MemberDebitNoteToolStripMenuItem1 != null)
			{
				_MemberDebitNoteToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberCreditNoteToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberCreditNoteToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberCreditNoteToolStripMenuItem1_Click;
			if (_MemberCreditNoteToolStripMenuItem1 != null)
			{
				_MemberCreditNoteToolStripMenuItem1.Click -= value2;
			}
			_MemberCreditNoteToolStripMenuItem1 = value;
			if (_MemberCreditNoteToolStripMenuItem1 != null)
			{
				_MemberCreditNoteToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem BankRecoToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _BankRecoToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BankRecoToolStripMenuItem_Click;
			if (_BankRecoToolStripMenuItem != null)
			{
				_BankRecoToolStripMenuItem.Click -= value2;
			}
			_BankRecoToolStripMenuItem = value;
			if (_BankRecoToolStripMenuItem != null)
			{
				_BankRecoToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ZerowiseToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ZerowiseToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ZerowiseToolStripMenuItem_Click;
			if (_ZerowiseToolStripMenuItem != null)
			{
				_ZerowiseToolStripMenuItem.Click -= value2;
			}
			_ZerowiseToolStripMenuItem = value;
			if (_ZerowiseToolStripMenuItem != null)
			{
				_ZerowiseToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem CalculateToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _CalculateToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CalculateToolStripMenuItem_Click;
			if (_CalculateToolStripMenuItem != null)
			{
				_CalculateToolStripMenuItem.Click -= value2;
			}
			_CalculateToolStripMenuItem = value;
			if (_CalculateToolStripMenuItem != null)
			{
				_CalculateToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem TranferToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _TranferToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TranferToolStripMenuItem_Click;
			if (_TranferToolStripMenuItem != null)
			{
				_TranferToolStripMenuItem.Click -= value2;
			}
			_TranferToolStripMenuItem = value;
			if (_TranferToolStripMenuItem != null)
			{
				_TranferToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator2 = value;
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator3
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator3 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripMenuItem2_Click;
			if (_ToolStripMenuItem2 != null)
			{
				_ToolStripMenuItem2.Click -= value2;
			}
			_ToolStripMenuItem2 = value;
			if (_ToolStripMenuItem2 != null)
			{
				_ToolStripMenuItem2.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem3
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem3 = value;
		}
	}

	internal virtual ToolStripMenuItem MemberAccountToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberAccountToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberAccountToolStripMenuItem_Click;
			if (_MemberAccountToolStripMenuItem != null)
			{
				_MemberAccountToolStripMenuItem.Click -= value2;
			}
			_MemberAccountToolStripMenuItem = value;
			if (_MemberAccountToolStripMenuItem != null)
			{
				_MemberAccountToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem OutstandingListToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _OutstandingListToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OutstandingListToolStripMenuItem_Click;
			if (_OutstandingListToolStripMenuItem != null)
			{
				_OutstandingListToolStripMenuItem.Click -= value2;
			}
			_OutstandingListToolStripMenuItem = value;
			if (_OutstandingListToolStripMenuItem != null)
			{
				_OutstandingListToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem TrialBalanceToolStripMenuItem3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TrialBalanceToolStripMenuItem3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TrialBalanceToolStripMenuItem3_Click;
			if (_TrialBalanceToolStripMenuItem3 != null)
			{
				_TrialBalanceToolStripMenuItem3.Click -= value2;
			}
			_TrialBalanceToolStripMenuItem3 = value;
			if (_TrialBalanceToolStripMenuItem3 != null)
			{
				_TrialBalanceToolStripMenuItem3.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ReceiptPaymentAcToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ReceiptPaymentAcToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ReceiptPaymentAcToolStripMenuItem1_Click;
			if (_ReceiptPaymentAcToolStripMenuItem1 != null)
			{
				_ReceiptPaymentAcToolStripMenuItem1.Click -= value2;
			}
			_ReceiptPaymentAcToolStripMenuItem1 = value;
			if (_ReceiptPaymentAcToolStripMenuItem1 != null)
			{
				_ReceiptPaymentAcToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem IncomeExpenditureAcToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _IncomeExpenditureAcToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = IncomeExpenditureAcToolStripMenuItem_Click;
			if (_IncomeExpenditureAcToolStripMenuItem != null)
			{
				_IncomeExpenditureAcToolStripMenuItem.Click -= value2;
			}
			_IncomeExpenditureAcToolStripMenuItem = value;
			if (_IncomeExpenditureAcToolStripMenuItem != null)
			{
				_IncomeExpenditureAcToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem BalanceSheetToolStripMenuItem2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BalanceSheetToolStripMenuItem2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BalanceSheetToolStripMenuItem2_Click;
			if (_BalanceSheetToolStripMenuItem2 != null)
			{
				_BalanceSheetToolStripMenuItem2.Click -= value2;
			}
			_BalanceSheetToolStripMenuItem2 = value;
			if (_BalanceSheetToolStripMenuItem2 != null)
			{
				_BalanceSheetToolStripMenuItem2.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem BillToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BillToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BillToolStripMenuItem1_Click;
			if (_BillToolStripMenuItem1 != null)
			{
				_BillToolStripMenuItem1.Click -= value2;
			}
			_BillToolStripMenuItem1 = value;
			if (_BillToolStripMenuItem1 != null)
			{
				_BillToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ReceiptToolStripMenuItem3
	{
		[DebuggerNonUserCode]
		get
		{
			return _ReceiptToolStripMenuItem3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ReceiptToolStripMenuItem3_Click;
			if (_ReceiptToolStripMenuItem3 != null)
			{
				_ReceiptToolStripMenuItem3.Click -= value2;
			}
			_ReceiptToolStripMenuItem3 = value;
			if (_ReceiptToolStripMenuItem3 != null)
			{
				_ReceiptToolStripMenuItem3.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem DebitNoteToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _DebitNoteToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = DebitNoteToolStripMenuItem_Click;
			if (_DebitNoteToolStripMenuItem != null)
			{
				_DebitNoteToolStripMenuItem.Click -= value2;
			}
			_DebitNoteToolStripMenuItem = value;
			if (_DebitNoteToolStripMenuItem != null)
			{
				_DebitNoteToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem CreditNoteToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _CreditNoteToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CreditNoteToolStripMenuItem_Click;
			if (_CreditNoteToolStripMenuItem != null)
			{
				_CreditNoteToolStripMenuItem.Click -= value2;
			}
			_CreditNoteToolStripMenuItem = value;
			if (_CreditNoteToolStripMenuItem != null)
			{
				_CreditNoteToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem5
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem5 = value;
		}
	}

	internal virtual ToolStripMenuItem ReceiptVoucherToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ReceiptVoucherToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ReceiptVoucherToolStripMenuItem1_Click;
			if (_ReceiptVoucherToolStripMenuItem1 != null)
			{
				_ReceiptVoucherToolStripMenuItem1.Click -= value2;
			}
			_ReceiptVoucherToolStripMenuItem1 = value;
			if (_ReceiptVoucherToolStripMenuItem1 != null)
			{
				_ReceiptVoucherToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem PaymentVoucherToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PaymentVoucherToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = PaymentVoucherToolStripMenuItem1_Click;
			if (_PaymentVoucherToolStripMenuItem1 != null)
			{
				_PaymentVoucherToolStripMenuItem1.Click -= value2;
			}
			_PaymentVoucherToolStripMenuItem1 = value;
			if (_PaymentVoucherToolStripMenuItem1 != null)
			{
				_PaymentVoucherToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ContraVoucherToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ContraVoucherToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ContraVoucherToolStripMenuItem1_Click;
			if (_ContraVoucherToolStripMenuItem1 != null)
			{
				_ContraVoucherToolStripMenuItem1.Click -= value2;
			}
			_ContraVoucherToolStripMenuItem1 = value;
			if (_ContraVoucherToolStripMenuItem1 != null)
			{
				_ContraVoucherToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStrip TS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TS = value;
		}
	}

	internal virtual ToolStripButton ToolStripButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton1_Click;
			if (_ToolStripButton1 != null)
			{
				_ToolStripButton1.Click -= value2;
			}
			_ToolStripButton1 = value;
			if (_ToolStripButton1 != null)
			{
				_ToolStripButton1.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator17
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator17 = value;
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator5
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator5 = value;
		}
	}

	internal virtual ToolStripButton ToolStripButton7
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton7_Click;
			if (_ToolStripButton7 != null)
			{
				_ToolStripButton7.Click -= value2;
			}
			_ToolStripButton7 = value;
			if (_ToolStripButton7 != null)
			{
				_ToolStripButton7.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton ToolStripButton5
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton5_Click;
			if (_ToolStripButton5 != null)
			{
				_ToolStripButton5.Click -= value2;
			}
			_ToolStripButton5 = value;
			if (_ToolStripButton5 != null)
			{
				_ToolStripButton5.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton ToolStripButton4
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton4_Click;
			if (_ToolStripButton4 != null)
			{
				_ToolStripButton4.Click -= value2;
			}
			_ToolStripButton4 = value;
			if (_ToolStripButton4 != null)
			{
				_ToolStripButton4.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton ToolStripButton8
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton8_Click;
			if (_ToolStripButton8 != null)
			{
				_ToolStripButton8.Click -= value2;
			}
			_ToolStripButton8 = value;
			if (_ToolStripButton8 != null)
			{
				_ToolStripButton8.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton ToolStripButton14
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton14_Click;
			if (_ToolStripButton14 != null)
			{
				_ToolStripButton14.Click -= value2;
			}
			_ToolStripButton14 = value;
			if (_ToolStripButton14 != null)
			{
				_ToolStripButton14.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton ToolStripButton11
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton11_Click;
			if (_ToolStripButton11 != null)
			{
				_ToolStripButton11.Click -= value2;
			}
			_ToolStripButton11 = value;
			if (_ToolStripButton11 != null)
			{
				_ToolStripButton11.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton ToolStripButton2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton2_Click;
			if (_ToolStripButton2 != null)
			{
				_ToolStripButton2.Click -= value2;
			}
			_ToolStripButton2 = value;
			if (_ToolStripButton2 != null)
			{
				_ToolStripButton2.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton ToolStripButton10
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton10_Click;
			if (_ToolStripButton10 != null)
			{
				_ToolStripButton10.Click -= value2;
			}
			_ToolStripButton10 = value;
			if (_ToolStripButton10 != null)
			{
				_ToolStripButton10.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton ToolStripButton9
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton9_Click;
			if (_ToolStripButton9 != null)
			{
				_ToolStripButton9.Click -= value2;
			}
			_ToolStripButton9 = value;
			if (_ToolStripButton9 != null)
			{
				_ToolStripButton9.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton ToolStripButton6
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton6_Click;
			if (_ToolStripButton6 != null)
			{
				_ToolStripButton6.Click -= value2;
			}
			_ToolStripButton6 = value;
			if (_ToolStripButton6 != null)
			{
				_ToolStripButton6.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton ToolStripButton3
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton3_Click;
			if (_ToolStripButton3 != null)
			{
				_ToolStripButton3.Click -= value2;
			}
			_ToolStripButton3 = value;
			if (_ToolStripButton3 != null)
			{
				_ToolStripButton3.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton ToolStripButton12
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton12_Click;
			if (_ToolStripButton12 != null)
			{
				_ToolStripButton12.Click -= value2;
			}
			_ToolStripButton12 = value;
			if (_ToolStripButton12 != null)
			{
				_ToolStripButton12.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator6
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator6 = value;
		}
	}

	internal virtual ToolStripButton ToolStripButton13
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton13_Click;
			if (_ToolStripButton13 != null)
			{
				_ToolStripButton13.Click -= value2;
			}
			_ToolStripButton13 = value;
			if (_ToolStripButton13 != null)
			{
				_ToolStripButton13.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton ToolStripButton15
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton15_Click;
			if (_ToolStripButton15 != null)
			{
				_ToolStripButton15.Click -= value2;
			}
			_ToolStripButton15 = value;
			if (_ToolStripButton15 != null)
			{
				_ToolStripButton15.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton ToolStripButton16
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton16_Click;
			if (_ToolStripButton16 != null)
			{
				_ToolStripButton16.Click -= value2;
			}
			_ToolStripButton16 = value;
			if (_ToolStripButton16 != null)
			{
				_ToolStripButton16.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton ToolStripButton17
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton17_Click;
			if (_ToolStripButton17 != null)
			{
				_ToolStripButton17.Click -= value2;
			}
			_ToolStripButton17 = value;
			if (_ToolStripButton17 != null)
			{
				_ToolStripButton17.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator7
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator7 = value;
		}
	}

	internal virtual ToolStripButton ToolStripButton18
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton18_Click;
			if (_ToolStripButton18 != null)
			{
				_ToolStripButton18.Click -= value2;
			}
			_ToolStripButton18 = value;
			if (_ToolStripButton18 != null)
			{
				_ToolStripButton18.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem EmailToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _EmailToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = EmailToolStripMenuItem_Click;
			if (_EmailToolStripMenuItem != null)
			{
				_EmailToolStripMenuItem.Click -= value2;
			}
			_EmailToolStripMenuItem = value;
			if (_EmailToolStripMenuItem != null)
			{
				_EmailToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ScheduleToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ScheduleToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ScheduleToolStripMenuItem1_Click;
			if (_ScheduleToolStripMenuItem1 != null)
			{
				_ScheduleToolStripMenuItem1.Click -= value2;
			}
			_ScheduleToolStripMenuItem1 = value;
			if (_ScheduleToolStripMenuItem1 != null)
			{
				_ScheduleToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator1 = value;
		}
	}

	internal virtual ToolStripMenuItem BillMasterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _BillMasterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BillMasterToolStripMenuItem_Click;
			if (_BillMasterToolStripMenuItem != null)
			{
				_BillMasterToolStripMenuItem.Click -= value2;
			}
			_BillMasterToolStripMenuItem = value;
			if (_BillMasterToolStripMenuItem != null)
			{
				_BillMasterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator8
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator8 = value;
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator9
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator9 = value;
		}
	}

	internal virtual ToolStripMenuItem YearCfToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _YearCfToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = YearCfToolStripMenuItem_Click;
			if (_YearCfToolStripMenuItem != null)
			{
				_YearCfToolStripMenuItem.Click -= value2;
			}
			_YearCfToolStripMenuItem = value;
			if (_YearCfToolStripMenuItem != null)
			{
				_YearCfToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual StatusStrip StatusStrip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _StatusStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_StatusStrip1 = value;
		}
	}

	internal virtual ToolStripStatusLabel lblTS1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTS1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTS1 = value;
		}
	}

	internal virtual ToolStripMenuItem DayWiseInterestCalculateToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _DayWiseInterestCalculateToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = DayWiseInterestCalculateToolStripMenuItem_Click;
			if (_DayWiseInterestCalculateToolStripMenuItem != null)
			{
				_DayWiseInterestCalculateToolStripMenuItem.Click -= value2;
			}
			_DayWiseInterestCalculateToolStripMenuItem = value;
			if (_DayWiseInterestCalculateToolStripMenuItem != null)
			{
				_DayWiseInterestCalculateToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem GroupReceiptPaymentAcToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupReceiptPaymentAcToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GroupReceiptPaymentAcToolStripMenuItem_Click;
			if (_GroupReceiptPaymentAcToolStripMenuItem != null)
			{
				_GroupReceiptPaymentAcToolStripMenuItem.Click -= value2;
			}
			_GroupReceiptPaymentAcToolStripMenuItem = value;
			if (_GroupReceiptPaymentAcToolStripMenuItem != null)
			{
				_GroupReceiptPaymentAcToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem EmailSettingToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _EmailSettingToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = EmailSettingToolStripMenuItem_Click;
			if (_EmailSettingToolStripMenuItem != null)
			{
				_EmailSettingToolStripMenuItem.Click -= value2;
			}
			_EmailSettingToolStripMenuItem = value;
			if (_EmailSettingToolStripMenuItem != null)
			{
				_EmailSettingToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem DefultGroupSettingToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _DefultGroupSettingToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = DefultGroupSettingToolStripMenuItem_Click;
			if (_DefultGroupSettingToolStripMenuItem != null)
			{
				_DefultGroupSettingToolStripMenuItem.Click -= value2;
			}
			_DefultGroupSettingToolStripMenuItem = value;
			if (_DefultGroupSettingToolStripMenuItem != null)
			{
				_DefultGroupSettingToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem QuickNoteToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _QuickNoteToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = QuickNoteToolStripMenuItem_Click;
			if (_QuickNoteToolStripMenuItem != null)
			{
				_QuickNoteToolStripMenuItem.Click -= value2;
			}
			_QuickNoteToolStripMenuItem = value;
			if (_QuickNoteToolStripMenuItem != null)
			{
				_QuickNoteToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ExportTestToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ExportTestToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ExportTestToolStripMenuItem = value;
		}
	}

	internal virtual DataGridView DataGridView1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView1 = value;
		}
	}

	internal virtual ToolStripMenuItem CashBankBookToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _CashBankBookToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CashBankBookToolStripMenuItem_Click;
			if (_CashBankBookToolStripMenuItem != null)
			{
				_CashBankBookToolStripMenuItem.Click -= value2;
			}
			_CashBankBookToolStripMenuItem = value;
			if (_CashBankBookToolStripMenuItem != null)
			{
				_CashBankBookToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem RebuildToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _RebuildToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RebuildToolStripMenuItem_Click;
			if (_RebuildToolStripMenuItem != null)
			{
				_RebuildToolStripMenuItem.Click -= value2;
			}
			_RebuildToolStripMenuItem = value;
			if (_RebuildToolStripMenuItem != null)
			{
				_RebuildToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator10
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator10 = value;
		}
	}

	internal virtual ToolStripMenuItem BillRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _BillRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BillRegisterToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem ReceiptRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ReceiptRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ReceiptRegisterToolStripMenuItem_Click;
			if (_ReceiptRegisterToolStripMenuItem != null)
			{
				_ReceiptRegisterToolStripMenuItem.Click -= value2;
			}
			_ReceiptRegisterToolStripMenuItem = value;
			if (_ReceiptRegisterToolStripMenuItem != null)
			{
				_ReceiptRegisterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem DebitNoteRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _DebitNoteRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = DebitNoteRegisterToolStripMenuItem_Click;
			if (_DebitNoteRegisterToolStripMenuItem != null)
			{
				_DebitNoteRegisterToolStripMenuItem.Click -= value2;
			}
			_DebitNoteRegisterToolStripMenuItem = value;
			if (_DebitNoteRegisterToolStripMenuItem != null)
			{
				_DebitNoteRegisterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem CreditNoteRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _CreditNoteRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CreditNoteRegisterToolStripMenuItem_Click;
			if (_CreditNoteRegisterToolStripMenuItem != null)
			{
				_CreditNoteRegisterToolStripMenuItem.Click -= value2;
			}
			_CreditNoteRegisterToolStripMenuItem = value;
			if (_CreditNoteRegisterToolStripMenuItem != null)
			{
				_CreditNoteRegisterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem AdjustmentRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _AdjustmentRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AdjustmentRegisterToolStripMenuItem_Click;
			if (_AdjustmentRegisterToolStripMenuItem != null)
			{
				_AdjustmentRegisterToolStripMenuItem.Click -= value2;
			}
			_AdjustmentRegisterToolStripMenuItem = value;
			if (_AdjustmentRegisterToolStripMenuItem != null)
			{
				_AdjustmentRegisterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator11
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator11 = value;
		}
	}

	internal virtual ToolStripMenuItem DataSheetToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataSheetToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = DataSheetToolStripMenuItem1_Click;
			if (_DataSheetToolStripMenuItem1 != null)
			{
				_DataSheetToolStripMenuItem1.Click -= value2;
			}
			_DataSheetToolStripMenuItem1 = value;
			if (_DataSheetToolStripMenuItem1 != null)
			{
				_DataSheetToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem BankDepositListToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BankDepositListToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BankDepositListToolStripMenuItem1_Click;
			if (_BankDepositListToolStripMenuItem1 != null)
			{
				_BankDepositListToolStripMenuItem1.Click -= value2;
			}
			_BankDepositListToolStripMenuItem1 = value;
			if (_BankDepositListToolStripMenuItem1 != null)
			{
				_BankDepositListToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem AccountLedgerToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _AccountLedgerToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AccountLedgerToolStripMenuItem_Click;
			if (_AccountLedgerToolStripMenuItem != null)
			{
				_AccountLedgerToolStripMenuItem.Click -= value2;
			}
			_AccountLedgerToolStripMenuItem = value;
			if (_AccountLedgerToolStripMenuItem != null)
			{
				_AccountLedgerToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ReceiptRegiToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ReceiptRegiToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ReceiptRegiToolStripMenuItem_Click;
			if (_ReceiptRegiToolStripMenuItem != null)
			{
				_ReceiptRegiToolStripMenuItem.Click -= value2;
			}
			_ReceiptRegiToolStripMenuItem = value;
			if (_ReceiptRegiToolStripMenuItem != null)
			{
				_ReceiptRegiToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem PaymentRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _PaymentRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = PaymentRegisterToolStripMenuItem_Click;
			if (_PaymentRegisterToolStripMenuItem != null)
			{
				_PaymentRegisterToolStripMenuItem.Click -= value2;
			}
			_PaymentRegisterToolStripMenuItem = value;
			if (_PaymentRegisterToolStripMenuItem != null)
			{
				_PaymentRegisterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ContraRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ContraRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ContraRegisterToolStripMenuItem_Click;
			if (_ContraRegisterToolStripMenuItem != null)
			{
				_ContraRegisterToolStripMenuItem.Click -= value2;
			}
			_ContraRegisterToolStripMenuItem = value;
			if (_ContraRegisterToolStripMenuItem != null)
			{
				_ContraRegisterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem JournalRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _JournalRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = JournalRegisterToolStripMenuItem_Click;
			if (_JournalRegisterToolStripMenuItem != null)
			{
				_JournalRegisterToolStripMenuItem.Click -= value2;
			}
			_JournalRegisterToolStripMenuItem = value;
			if (_JournalRegisterToolStripMenuItem != null)
			{
				_JournalRegisterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripMenuItem1_Click;
			if (_ToolStripMenuItem1 != null)
			{
				_ToolStripMenuItem1.Click -= value2;
			}
			_ToolStripMenuItem1 = value;
			if (_ToolStripMenuItem1 != null)
			{
				_ToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator4
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator4 = value;
		}
	}

	internal virtual DataGridView DataGridView3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView3 = value;
		}
	}

	internal virtual ToolStripButton ToolStripButton19
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton19_Click;
			if (_ToolStripButton19 != null)
			{
				_ToolStripButton19.Click -= value2;
			}
			_ToolStripButton19 = value;
			if (_ToolStripButton19 != null)
			{
				_ToolStripButton19.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ChangeYearToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChangeYearToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ChangeYearToolStripMenuItem_Click;
			if (_ChangeYearToolStripMenuItem != null)
			{
				_ChangeYearToolStripMenuItem.Click -= value2;
			}
			_ChangeYearToolStripMenuItem = value;
			if (_ChangeYearToolStripMenuItem != null)
			{
				_ChangeYearToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem4
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripMenuItem4_Click;
			if (_ToolStripMenuItem4 != null)
			{
				_ToolStripMenuItem4.Click -= value2;
			}
			_ToolStripMenuItem4 = value;
			if (_ToolStripMenuItem4 != null)
			{
				_ToolStripMenuItem4.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem6
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripMenuItem6_Click;
			if (_ToolStripMenuItem6 != null)
			{
				_ToolStripMenuItem6.Click -= value2;
			}
			_ToolStripMenuItem6 = value;
			if (_ToolStripMenuItem6 != null)
			{
				_ToolStripMenuItem6.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem7
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripMenuItem7_Click;
			if (_ToolStripMenuItem7 != null)
			{
				_ToolStripMenuItem7.Click -= value2;
			}
			_ToolStripMenuItem7 = value;
			if (_ToolStripMenuItem7 != null)
			{
				_ToolStripMenuItem7.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem VendorToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _VendorToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = VendorToolStripMenuItem_Click;
			if (_VendorToolStripMenuItem != null)
			{
				_VendorToolStripMenuItem.Click -= value2;
			}
			_VendorToolStripMenuItem = value;
			if (_VendorToolStripMenuItem != null)
			{
				_VendorToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ServantToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ServantToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ServantToolStripMenuItem_Click;
			if (_ServantToolStripMenuItem != null)
			{
				_ServantToolStripMenuItem.Click -= value2;
			}
			_ServantToolStripMenuItem = value;
			if (_ServantToolStripMenuItem != null)
			{
				_ServantToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem FToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _FToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = FToolStripMenuItem_Click;
			if (_FToolStripMenuItem != null)
			{
				_FToolStripMenuItem.Click -= value2;
			}
			_FToolStripMenuItem = value;
			if (_FToolStripMenuItem != null)
			{
				_FToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MultiReceiptToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MultiReceiptToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MultiReceiptToolStripMenuItem_Click;
			if (_MultiReceiptToolStripMenuItem != null)
			{
				_MultiReceiptToolStripMenuItem.Click -= value2;
			}
			_MultiReceiptToolStripMenuItem = value;
			if (_MultiReceiptToolStripMenuItem != null)
			{
				_MultiReceiptToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MULToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MULToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MULToolStripMenuItem_Click;
			if (_MULToolStripMenuItem != null)
			{
				_MULToolStripMenuItem.Click -= value2;
			}
			_MULToolStripMenuItem = value;
			if (_MULToolStripMenuItem != null)
			{
				_MULToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator12
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator12 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem8
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripMenuItem8_Click;
			if (_ToolStripMenuItem8 != null)
			{
				_ToolStripMenuItem8.Click -= value2;
			}
			_ToolStripMenuItem8 = value;
			if (_ToolStripMenuItem8 != null)
			{
				_ToolStripMenuItem8.Click += value2;
			}
		}
	}

	internal virtual ToolStripSplitButton ToolStripSplitButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSplitButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSplitButton1 = value;
		}
	}

	internal virtual ToolStripMenuItem CalculatorToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _CalculatorToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CalculatorToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem YearBfToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _YearBfToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = YearBfToolStripMenuItem_Click;
			if (_YearBfToolStripMenuItem != null)
			{
				_YearBfToolStripMenuItem.Click -= value2;
			}
			_YearBfToolStripMenuItem = value;
			if (_YearBfToolStripMenuItem != null)
			{
				_YearBfToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem NewTtanTypeToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _NewTtanTypeToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = NewTtanTypeToolStripMenuItem_Click;
			if (_NewTtanTypeToolStripMenuItem != null)
			{
				_NewTtanTypeToolStripMenuItem.Click -= value2;
			}
			_NewTtanTypeToolStripMenuItem = value;
			if (_NewTtanTypeToolStripMenuItem != null)
			{
				_NewTtanTypeToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem StatutoryToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _StatutoryToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_StatutoryToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem MasterToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _MasterToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MasterToolStripMenuItem1_Click;
			if (_MasterToolStripMenuItem1 != null)
			{
				_MasterToolStripMenuItem1.Click -= value2;
			}
			_MasterToolStripMenuItem1 = value;
			if (_MasterToolStripMenuItem1 != null)
			{
				_MasterToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem JRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _JRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = JRegisterToolStripMenuItem_Click;
			if (_JRegisterToolStripMenuItem != null)
			{
				_JRegisterToolStripMenuItem.Click -= value2;
			}
			_JRegisterToolStripMenuItem = value;
			if (_JRegisterToolStripMenuItem != null)
			{
				_JRegisterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ShareRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ShareRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ShareRegisterToolStripMenuItem_Click;
			if (_ShareRegisterToolStripMenuItem != null)
			{
				_ShareRegisterToolStripMenuItem.Click -= value2;
			}
			_ShareRegisterToolStripMenuItem = value;
			if (_ShareRegisterToolStripMenuItem != null)
			{
				_ShareRegisterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem IRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _IRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = IRegisterToolStripMenuItem_Click;
			if (_IRegisterToolStripMenuItem != null)
			{
				_IRegisterToolStripMenuItem.Click -= value2;
			}
			_IRegisterToolStripMenuItem = value;
			if (_IRegisterToolStripMenuItem != null)
			{
				_IRegisterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem IRegisterToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _IRegisterToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = IRegisterToolStripMenuItem1_Click;
			if (_IRegisterToolStripMenuItem1 != null)
			{
				_IRegisterToolStripMenuItem1.Click -= value2;
			}
			_IRegisterToolStripMenuItem1 = value;
			if (_IRegisterToolStripMenuItem1 != null)
			{
				_IRegisterToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem PropertyRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _PropertyRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = PropertyRegisterToolStripMenuItem_Click;
			if (_PropertyRegisterToolStripMenuItem != null)
			{
				_PropertyRegisterToolStripMenuItem.Click -= value2;
			}
			_PropertyRegisterToolStripMenuItem = value;
			if (_PropertyRegisterToolStripMenuItem != null)
			{
				_PropertyRegisterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem SocietyStatMasterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _SocietyStatMasterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = SocietyStatMasterToolStripMenuItem_Click;
			if (_SocietyStatMasterToolStripMenuItem != null)
			{
				_SocietyStatMasterToolStripMenuItem.Click -= value2;
			}
			_SocietyStatMasterToolStripMenuItem = value;
			if (_SocietyStatMasterToolStripMenuItem != null)
			{
				_SocietyStatMasterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator13
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator13 = value;
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator14
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator14 = value;
		}
	}

	internal virtual ToolStripMenuItem SinkingFundLedgerToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _SinkingFundLedgerToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = SinkingFundLedgerToolStripMenuItem_Click;
			if (_SinkingFundLedgerToolStripMenuItem != null)
			{
				_SinkingFundLedgerToolStripMenuItem.Click -= value2;
			}
			_SinkingFundLedgerToolStripMenuItem = value;
			if (_SinkingFundLedgerToolStripMenuItem != null)
			{
				_SinkingFundLedgerToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem InvestmentRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _InvestmentRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = InvestmentRegisterToolStripMenuItem_Click;
			if (_InvestmentRegisterToolStripMenuItem != null)
			{
				_InvestmentRegisterToolStripMenuItem.Click -= value2;
			}
			_InvestmentRegisterToolStripMenuItem = value;
			if (_InvestmentRegisterToolStripMenuItem != null)
			{
				_InvestmentRegisterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem9
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripMenuItem9_Click;
			if (_ToolStripMenuItem9 != null)
			{
				_ToolStripMenuItem9.Click -= value2;
			}
			_ToolStripMenuItem9 = value;
			if (_ToolStripMenuItem9 != null)
			{
				_ToolStripMenuItem9.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem AboutUsToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _AboutUsToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AboutUsToolStripMenuItem_Click;
			if (_AboutUsToolStripMenuItem != null)
			{
				_AboutUsToolStripMenuItem.Click -= value2;
			}
			_AboutUsToolStripMenuItem = value;
			if (_AboutUsToolStripMenuItem != null)
			{
				_AboutUsToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator15
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator15 = value;
		}
	}

	internal virtual ToolStripMenuItem AuditFormNo28ToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _AuditFormNo28ToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AuditFormNo28ToolStripMenuItem_Click;
			if (_AuditFormNo28ToolStripMenuItem != null)
			{
				_AuditFormNo28ToolStripMenuItem.Click -= value2;
			}
			_AuditFormNo28ToolStripMenuItem = value;
			if (_AuditFormNo28ToolStripMenuItem != null)
			{
				_AuditFormNo28ToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem AuditFormNo1ToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _AuditFormNo1ToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AuditFormNo1ToolStripMenuItem_Click;
			if (_AuditFormNo1ToolStripMenuItem != null)
			{
				_AuditFormNo1ToolStripMenuItem.Click -= value2;
			}
			_AuditFormNo1ToolStripMenuItem = value;
			if (_AuditFormNo1ToolStripMenuItem != null)
			{
				_AuditFormNo1ToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem AuditGeneralRemarkToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _AuditGeneralRemarkToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AuditGeneralRemarkToolStripMenuItem_Click;
			if (_AuditGeneralRemarkToolStripMenuItem != null)
			{
				_AuditGeneralRemarkToolStripMenuItem.Click -= value2;
			}
			_AuditGeneralRemarkToolStripMenuItem = value;
			if (_AuditGeneralRemarkToolStripMenuItem != null)
			{
				_AuditGeneralRemarkToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem AuditOFormToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _AuditOFormToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AuditOFormToolStripMenuItem_Click;
			if (_AuditOFormToolStripMenuItem != null)
			{
				_AuditOFormToolStripMenuItem.Click -= value2;
			}
			_AuditOFormToolStripMenuItem = value;
			if (_AuditOFormToolStripMenuItem != null)
			{
				_AuditOFormToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator16
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator16 = value;
		}
	}

	internal virtual ToolStripMenuItem ByeLawsToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ByeLawsToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ByeLawsToolStripMenuItem_Click;
			if (_ByeLawsToolStripMenuItem != null)
			{
				_ByeLawsToolStripMenuItem.Click -= value2;
			}
			_ByeLawsToolStripMenuItem = value;
			if (_ByeLawsToolStripMenuItem != null)
			{
				_ByeLawsToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem CaclulatorToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _CaclulatorToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CaclulatorToolStripMenuItem_Click;
			if (_CaclulatorToolStripMenuItem != null)
			{
				_CaclulatorToolStripMenuItem.Click -= value2;
			}
			_CaclulatorToolStripMenuItem = value;
			if (_CaclulatorToolStripMenuItem != null)
			{
				_CaclulatorToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem JRegisterToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _JRegisterToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_JRegisterToolStripMenuItem1 = value;
		}
	}

	internal virtual ToolStripMenuItem ShareRegisterToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ShareRegisterToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ShareRegisterToolStripMenuItem1 = value;
		}
	}

	internal virtual ToolStripMenuItem NominationRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _NominationRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_NominationRegisterToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem IRegisterToolStripMenuItem2
	{
		[DebuggerNonUserCode]
		get
		{
			return _IRegisterToolStripMenuItem2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_IRegisterToolStripMenuItem2 = value;
		}
	}

	internal virtual ToolStripMenuItem PropertyRegisterToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PropertyRegisterToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = PropertyRegisterToolStripMenuItem1_Click;
			if (_PropertyRegisterToolStripMenuItem1 != null)
			{
				_PropertyRegisterToolStripMenuItem1.Click -= value2;
			}
			_PropertyRegisterToolStripMenuItem1 = value;
			if (_PropertyRegisterToolStripMenuItem1 != null)
			{
				_PropertyRegisterToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem InvestmentRegisterToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _InvestmentRegisterToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = InvestmentRegisterToolStripMenuItem1_Click;
			if (_InvestmentRegisterToolStripMenuItem1 != null)
			{
				_InvestmentRegisterToolStripMenuItem1.Click -= value2;
			}
			_InvestmentRegisterToolStripMenuItem1 = value;
			if (_InvestmentRegisterToolStripMenuItem1 != null)
			{
				_InvestmentRegisterToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem SinkingFundLedgerToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _SinkingFundLedgerToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = SinkingFundLedgerToolStripMenuItem1_Click;
			if (_SinkingFundLedgerToolStripMenuItem1 != null)
			{
				_SinkingFundLedgerToolStripMenuItem1.Click -= value2;
			}
			_SinkingFundLedgerToolStripMenuItem1 = value;
			if (_SinkingFundLedgerToolStripMenuItem1 != null)
			{
				_SinkingFundLedgerToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem NominationFormToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _NominationFormToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = NominationFormToolStripMenuItem_Click;
			if (_NominationFormToolStripMenuItem != null)
			{
				_NominationFormToolStripMenuItem.Click -= value2;
			}
			_NominationFormToolStripMenuItem = value;
			if (_NominationFormToolStripMenuItem != null)
			{
				_NominationFormToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem FlatTransferDocumentToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlatTransferDocumentToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = FlatTransferDocumentToolStripMenuItem_Click;
			if (_FlatTransferDocumentToolStripMenuItem != null)
			{
				_FlatTransferDocumentToolStripMenuItem.Click -= value2;
			}
			_FlatTransferDocumentToolStripMenuItem = value;
			if (_FlatTransferDocumentToolStripMenuItem != null)
			{
				_FlatTransferDocumentToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ShareCertificateToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ShareCertificateToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ShareCertificateToolStripMenuItem_Click;
			if (_ShareCertificateToolStripMenuItem != null)
			{
				_ShareCertificateToolStripMenuItem.Click -= value2;
			}
			_ShareCertificateToolStripMenuItem = value;
			if (_ShareCertificateToolStripMenuItem != null)
			{
				_ShareCertificateToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberDetailFormToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberDetailFormToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberDetailFormToolStripMenuItem_Click;
			if (_MemberDetailFormToolStripMenuItem != null)
			{
				_MemberDetailFormToolStripMenuItem.Click -= value2;
			}
			_MemberDetailFormToolStripMenuItem = value;
			if (_MemberDetailFormToolStripMenuItem != null)
			{
				_MemberDetailFormToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem SocietyDetailFormToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _SocietyDetailFormToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = SocietyDetailFormToolStripMenuItem_Click;
			if (_SocietyDetailFormToolStripMenuItem != null)
			{
				_SocietyDetailFormToolStripMenuItem.Click -= value2;
			}
			_SocietyDetailFormToolStripMenuItem = value;
			if (_SocietyDetailFormToolStripMenuItem != null)
			{
				_SocietyDetailFormToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem OtherFormatsToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _OtherFormatsToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OtherFormatsToolStripMenuItem_Click;
			if (_OtherFormatsToolStripMenuItem != null)
			{
				_OtherFormatsToolStripMenuItem.Click -= value2;
			}
			_OtherFormatsToolStripMenuItem = value;
			if (_OtherFormatsToolStripMenuItem != null)
			{
				_OtherFormatsToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem10
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripMenuItem10_Click;
			if (_ToolStripMenuItem10 != null)
			{
				_ToolStripMenuItem10.Click -= value2;
			}
			_ToolStripMenuItem10 = value;
			if (_ToolStripMenuItem10 != null)
			{
				_ToolStripMenuItem10.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem CommitteeMasterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _CommitteeMasterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CommitteeMasterToolStripMenuItem_Click;
			if (_CommitteeMasterToolStripMenuItem != null)
			{
				_CommitteeMasterToolStripMenuItem.Click -= value2;
			}
			_CommitteeMasterToolStripMenuItem = value;
			if (_CommitteeMasterToolStripMenuItem != null)
			{
				_CommitteeMasterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem CheckDifferenceToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckDifferenceToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckDifferenceToolStripMenuItem_Click;
			if (_CheckDifferenceToolStripMenuItem != null)
			{
				_CheckDifferenceToolStripMenuItem.Click -= value2;
			}
			_CheckDifferenceToolStripMenuItem = value;
			if (_CheckDifferenceToolStripMenuItem != null)
			{
				_CheckDifferenceToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem OpeningBalancesToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpeningBalancesToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OpeningBalancesToolStripMenuItem_Click;
			if (_OpeningBalancesToolStripMenuItem != null)
			{
				_OpeningBalancesToolStripMenuItem.Click -= value2;
			}
			_OpeningBalancesToolStripMenuItem = value;
			if (_OpeningBalancesToolStripMenuItem != null)
			{
				_OpeningBalancesToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem IToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _IToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = IToolStripMenuItem_Click;
			if (_IToolStripMenuItem != null)
			{
				_IToolStripMenuItem.Click -= value2;
			}
			_IToolStripMenuItem = value;
			if (_IToolStripMenuItem != null)
			{
				_IToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MultiJRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MultiJRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MultiJRegisterToolStripMenuItem_Click;
			if (_MultiJRegisterToolStripMenuItem != null)
			{
				_MultiJRegisterToolStripMenuItem.Click -= value2;
			}
			_MultiJRegisterToolStripMenuItem = value;
			if (_MultiJRegisterToolStripMenuItem != null)
			{
				_MultiJRegisterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ShareRegisterMultiUpdateToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ShareRegisterMultiUpdateToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ShareRegisterMultiUpdateToolStripMenuItem_Click;
			if (_ShareRegisterMultiUpdateToolStripMenuItem != null)
			{
				_ShareRegisterMultiUpdateToolStripMenuItem.Click -= value2;
			}
			_ShareRegisterMultiUpdateToolStripMenuItem = value;
			if (_ShareRegisterMultiUpdateToolStripMenuItem != null)
			{
				_ShareRegisterMultiUpdateToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem IRegisterMulitUpdateToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _IRegisterMulitUpdateToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = IRegisterMulitUpdateToolStripMenuItem_Click;
			if (_IRegisterMulitUpdateToolStripMenuItem != null)
			{
				_IRegisterMulitUpdateToolStripMenuItem.Click -= value2;
			}
			_IRegisterMulitUpdateToolStripMenuItem = value;
			if (_IRegisterMulitUpdateToolStripMenuItem != null)
			{
				_IRegisterMulitUpdateToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem TransferFlatToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _TransferFlatToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TransferFlatToolStripMenuItem_Click;
			if (_TransferFlatToolStripMenuItem != null)
			{
				_TransferFlatToolStripMenuItem.Click -= value2;
			}
			_TransferFlatToolStripMenuItem = value;
			if (_TransferFlatToolStripMenuItem != null)
			{
				_TransferFlatToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberListToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberListToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberListToolStripMenuItem_Click;
			if (_MemberListToolStripMenuItem != null)
			{
				_MemberListToolStripMenuItem.Click -= value2;
			}
			_MemberListToolStripMenuItem = value;
			if (_MemberListToolStripMenuItem != null)
			{
				_MemberListToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ElectionListToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ElectionListToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ElectionListToolStripMenuItem_Click;
			if (_ElectionListToolStripMenuItem != null)
			{
				_ElectionListToolStripMenuItem.Click -= value2;
			}
			_ElectionListToolStripMenuItem = value;
			if (_ElectionListToolStripMenuItem != null)
			{
				_ElectionListToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem11
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripMenuItem11_Click;
			if (_ToolStripMenuItem11 != null)
			{
				_ToolStripMenuItem11.Click -= value2;
			}
			_ToolStripMenuItem11 = value;
			if (_ToolStripMenuItem11 != null)
			{
				_ToolStripMenuItem11.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator18
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator18 = value;
		}
	}

	internal virtual ToolStripMenuItem BillToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _BillToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BillToolStripMenuItem_Click;
			if (_BillToolStripMenuItem != null)
			{
				_BillToolStripMenuItem.Click -= value2;
			}
			_BillToolStripMenuItem = value;
			if (_BillToolStripMenuItem != null)
			{
				_BillToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ReceiptToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ReceiptToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ReceiptToolStripMenuItem1_Click;
			if (_ReceiptToolStripMenuItem1 != null)
			{
				_ReceiptToolStripMenuItem1.Click -= value2;
			}
			_ReceiptToolStripMenuItem1 = value;
			if (_ReceiptToolStripMenuItem1 != null)
			{
				_ReceiptToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberAccountToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberAccountToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberAccountToolStripMenuItem1_Click;
			if (_MemberAccountToolStripMenuItem1 != null)
			{
				_MemberAccountToolStripMenuItem1.Click -= value2;
			}
			_MemberAccountToolStripMenuItem1 = value;
			if (_MemberAccountToolStripMenuItem1 != null)
			{
				_MemberAccountToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberRegisterToolStripMenuItem_Click;
			if (_MemberRegisterToolStripMenuItem != null)
			{
				_MemberRegisterToolStripMenuItem.Click -= value2;
			}
			_MemberRegisterToolStripMenuItem = value;
			if (_MemberRegisterToolStripMenuItem != null)
			{
				_MemberRegisterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem OutstandingListToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OutstandingListToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OutstandingListToolStripMenuItem1_Click;
			if (_OutstandingListToolStripMenuItem1 != null)
			{
				_OutstandingListToolStripMenuItem1.Click -= value2;
			}
			_OutstandingListToolStripMenuItem1 = value;
			if (_OutstandingListToolStripMenuItem1 != null)
			{
				_OutstandingListToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem WithoutAttachmentToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _WithoutAttachmentToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = WithoutAttachmentToolStripMenuItem_Click;
			if (_WithoutAttachmentToolStripMenuItem != null)
			{
				_WithoutAttachmentToolStripMenuItem.Click -= value2;
			}
			_WithoutAttachmentToolStripMenuItem = value;
			if (_WithoutAttachmentToolStripMenuItem != null)
			{
				_WithoutAttachmentToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberMasterFromExcelToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberMasterFromExcelToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberMasterFromExcelToolStripMenuItem_Click;
			if (_MemberMasterFromExcelToolStripMenuItem != null)
			{
				_MemberMasterFromExcelToolStripMenuItem.Click -= value2;
			}
			_MemberMasterFromExcelToolStripMenuItem = value;
			if (_MemberMasterFromExcelToolStripMenuItem != null)
			{
				_MemberMasterFromExcelToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem BankListFromOtherSocietyToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _BankListFromOtherSocietyToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BankListFromOtherSocietyToolStripMenuItem_Click;
			if (_BankListFromOtherSocietyToolStripMenuItem != null)
			{
				_BankListFromOtherSocietyToolStripMenuItem.Click -= value2;
			}
			_BankListFromOtherSocietyToolStripMenuItem = value;
			if (_BankListFromOtherSocietyToolStripMenuItem != null)
			{
				_BankListFromOtherSocietyToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem PersonListFromOtherSocietyToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _PersonListFromOtherSocietyToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = PersonListFromOtherSocietyToolStripMenuItem_Click;
			if (_PersonListFromOtherSocietyToolStripMenuItem != null)
			{
				_PersonListFromOtherSocietyToolStripMenuItem.Click -= value2;
			}
			_PersonListFromOtherSocietyToolStripMenuItem = value;
			if (_PersonListFromOtherSocietyToolStripMenuItem != null)
			{
				_PersonListFromOtherSocietyToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem12
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripMenuItem12_Click;
			if (_ToolStripMenuItem12 != null)
			{
				_ToolStripMenuItem12.Click -= value2;
			}
			_ToolStripMenuItem12 = value;
			if (_ToolStripMenuItem12 != null)
			{
				_ToolStripMenuItem12.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem GroupAccountMasterFromOtherSoceityToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupAccountMasterFromOtherSoceityToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GroupAccountMasterFromOtherSoceityToolStripMenuItem_Click;
			if (_GroupAccountMasterFromOtherSoceityToolStripMenuItem != null)
			{
				_GroupAccountMasterFromOtherSoceityToolStripMenuItem.Click -= value2;
			}
			_GroupAccountMasterFromOtherSoceityToolStripMenuItem = value;
			if (_GroupAccountMasterFromOtherSoceityToolStripMenuItem != null)
			{
				_GroupAccountMasterFromOtherSoceityToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberOpeningBalanceBifurcationToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberOpeningBalanceBifurcationToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberOpeningBalanceBifurcationToolStripMenuItem_Click;
			if (_MemberOpeningBalanceBifurcationToolStripMenuItem != null)
			{
				_MemberOpeningBalanceBifurcationToolStripMenuItem.Click -= value2;
			}
			_MemberOpeningBalanceBifurcationToolStripMenuItem = value;
			if (_MemberOpeningBalanceBifurcationToolStripMenuItem != null)
			{
				_MemberOpeningBalanceBifurcationToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem SocietyMasterReceiptRemarkToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _SocietyMasterReceiptRemarkToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = SocietyMasterReceiptRemarkToolStripMenuItem_Click;
			if (_SocietyMasterReceiptRemarkToolStripMenuItem != null)
			{
				_SocietyMasterReceiptRemarkToolStripMenuItem.Click -= value2;
			}
			_SocietyMasterReceiptRemarkToolStripMenuItem = value;
			if (_SocietyMasterReceiptRemarkToolStripMenuItem != null)
			{
				_SocietyMasterReceiptRemarkToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem SetBillPrintingOptionToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _SetBillPrintingOptionToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = SetBillPrintingOptionToolStripMenuItem_Click;
			if (_SetBillPrintingOptionToolStripMenuItem != null)
			{
				_SetBillPrintingOptionToolStripMenuItem.Click -= value2;
			}
			_SetBillPrintingOptionToolStripMenuItem = value;
			if (_SetBillPrintingOptionToolStripMenuItem != null)
			{
				_SetBillPrintingOptionToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual DataGridView DataGridView2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView2 = value;
		}
	}

	internal virtual ToolStripMenuItem HalfPageToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _HalfPageToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = HalfPageToolStripMenuItem_Click;
			if (_HalfPageToolStripMenuItem != null)
			{
				_HalfPageToolStripMenuItem.Click -= value2;
			}
			_HalfPageToolStripMenuItem = value;
			if (_HalfPageToolStripMenuItem != null)
			{
				_HalfPageToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem FullPage14HeadToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _FullPage14HeadToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = FullPage14HeadToolStripMenuItem_Click;
			if (_FullPage14HeadToolStripMenuItem != null)
			{
				_FullPage14HeadToolStripMenuItem.Click -= value2;
			}
			_FullPage14HeadToolStripMenuItem = value;
			if (_FullPage14HeadToolStripMenuItem != null)
			{
				_FullPage14HeadToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem FullPage21HeadToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _FullPage21HeadToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = FullPage21HeadToolStripMenuItem_Click;
			if (_FullPage21HeadToolStripMenuItem != null)
			{
				_FullPage21HeadToolStripMenuItem.Click -= value2;
			}
			_FullPage21HeadToolStripMenuItem = value;
			if (_FullPage21HeadToolStripMenuItem != null)
			{
				_FullPage21HeadToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem HalfPageToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _HalfPageToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = HalfPageToolStripMenuItem1_Click;
			if (_HalfPageToolStripMenuItem1 != null)
			{
				_HalfPageToolStripMenuItem1.Click -= value2;
			}
			_HalfPageToolStripMenuItem1 = value;
			if (_HalfPageToolStripMenuItem1 != null)
			{
				_HalfPageToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem FullPage14HeadToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FullPage14HeadToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = FullPage14HeadToolStripMenuItem1_Click;
			if (_FullPage14HeadToolStripMenuItem1 != null)
			{
				_FullPage14HeadToolStripMenuItem1.Click -= value2;
			}
			_FullPage14HeadToolStripMenuItem1 = value;
			if (_FullPage14HeadToolStripMenuItem1 != null)
			{
				_FullPage14HeadToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem FullPage21HeadToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FullPage21HeadToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = FullPage21HeadToolStripMenuItem1_Click;
			if (_FullPage21HeadToolStripMenuItem1 != null)
			{
				_FullPage21HeadToolStripMenuItem1.Click -= value2;
			}
			_FullPage21HeadToolStripMenuItem1 = value;
			if (_FullPage21HeadToolStripMenuItem1 != null)
			{
				_FullPage21HeadToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem GSTMasterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _GSTMasterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GSTMasterToolStripMenuItem_Click;
			if (_GSTMasterToolStripMenuItem != null)
			{
				_GSTMasterToolStripMenuItem.Click -= value2;
			}
			_GSTMasterToolStripMenuItem = value;
			if (_GSTMasterToolStripMenuItem != null)
			{
				_GSTMasterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem GSTCalculateToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _GSTCalculateToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GSTCalculateToolStripMenuItem_Click;
			if (_GSTCalculateToolStripMenuItem != null)
			{
				_GSTCalculateToolStripMenuItem.Click -= value2;
			}
			_GSTCalculateToolStripMenuItem = value;
			if (_GSTCalculateToolStripMenuItem != null)
			{
				_GSTCalculateToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem HalfPageGSTVerticalDoubleBillToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _HalfPageGSTVerticalDoubleBillToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = HalfPageGSTVerticalDoubleBillToolStripMenuItem_Click;
			if (_HalfPageGSTVerticalDoubleBillToolStripMenuItem != null)
			{
				_HalfPageGSTVerticalDoubleBillToolStripMenuItem.Click -= value2;
			}
			_HalfPageGSTVerticalDoubleBillToolStripMenuItem = value;
			if (_HalfPageGSTVerticalDoubleBillToolStripMenuItem != null)
			{
				_HalfPageGSTVerticalDoubleBillToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ListToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ListToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ListToolStripMenuItem_Click;
			if (_ListToolStripMenuItem != null)
			{
				_ListToolStripMenuItem.Click -= value2;
			}
			_ListToolStripMenuItem = value;
			if (_ListToolStripMenuItem != null)
			{
				_ListToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem FormToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _FormToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = FormToolStripMenuItem_Click;
			if (_FormToolStripMenuItem != null)
			{
				_FormToolStripMenuItem.Click -= value2;
			}
			_FormToolStripMenuItem = value;
			if (_FormToolStripMenuItem != null)
			{
				_FormToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem OtherInfoToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _OtherInfoToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OtherInfoToolStripMenuItem_Click;
			if (_OtherInfoToolStripMenuItem != null)
			{
				_OtherInfoToolStripMenuItem.Click -= value2;
			}
			_OtherInfoToolStripMenuItem = value;
			if (_OtherInfoToolStripMenuItem != null)
			{
				_OtherInfoToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberReceiptFromExcelToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberReceiptFromExcelToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberReceiptFromExcelToolStripMenuItem_Click;
			if (_MemberReceiptFromExcelToolStripMenuItem != null)
			{
				_MemberReceiptFromExcelToolStripMenuItem.Click -= value2;
			}
			_MemberReceiptFromExcelToolStripMenuItem = value;
			if (_MemberReceiptFromExcelToolStripMenuItem != null)
			{
				_MemberReceiptFromExcelToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem A4ToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _A4ToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = A4ToolStripMenuItem_Click;
			if (_A4ToolStripMenuItem != null)
			{
				_A4ToolStripMenuItem.Click -= value2;
			}
			_A4ToolStripMenuItem = value;
			if (_A4ToolStripMenuItem != null)
			{
				_A4ToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem LegalPaperToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _LegalPaperToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = LegalPaperToolStripMenuItem_Click;
			if (_LegalPaperToolStripMenuItem != null)
			{
				_LegalPaperToolStripMenuItem.Click -= value2;
			}
			_LegalPaperToolStripMenuItem = value;
			if (_LegalPaperToolStripMenuItem != null)
			{
				_LegalPaperToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem A4PaperToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _A4PaperToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = A4PaperToolStripMenuItem_Click;
			if (_A4PaperToolStripMenuItem != null)
			{
				_A4PaperToolStripMenuItem.Click -= value2;
			}
			_A4PaperToolStripMenuItem = value;
			if (_A4PaperToolStripMenuItem != null)
			{
				_A4PaperToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem LegalPaperToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _LegalPaperToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = LegalPaperToolStripMenuItem1_Click;
			if (_LegalPaperToolStripMenuItem1 != null)
			{
				_LegalPaperToolStripMenuItem1.Click -= value2;
			}
			_LegalPaperToolStripMenuItem1 = value;
			if (_LegalPaperToolStripMenuItem1 != null)
			{
				_LegalPaperToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem A4PaperToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _A4PaperToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = A4PaperToolStripMenuItem1_Click;
			if (_A4PaperToolStripMenuItem1 != null)
			{
				_A4PaperToolStripMenuItem1.Click -= value2;
			}
			_A4PaperToolStripMenuItem1 = value;
			if (_A4PaperToolStripMenuItem1 != null)
			{
				_A4PaperToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem LegalPaperToolStripMenuItem2
	{
		[DebuggerNonUserCode]
		get
		{
			return _LegalPaperToolStripMenuItem2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = LegalPaperToolStripMenuItem2_Click;
			if (_LegalPaperToolStripMenuItem2 != null)
			{
				_LegalPaperToolStripMenuItem2.Click -= value2;
			}
			_LegalPaperToolStripMenuItem2 = value;
			if (_LegalPaperToolStripMenuItem2 != null)
			{
				_LegalPaperToolStripMenuItem2.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem A4PaperToolStripMenuItem2
	{
		[DebuggerNonUserCode]
		get
		{
			return _A4PaperToolStripMenuItem2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = A4PaperToolStripMenuItem2_Click;
			if (_A4PaperToolStripMenuItem2 != null)
			{
				_A4PaperToolStripMenuItem2.Click -= value2;
			}
			_A4PaperToolStripMenuItem2 = value;
			if (_A4PaperToolStripMenuItem2 != null)
			{
				_A4PaperToolStripMenuItem2.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem LegalPaperToolStripMenuItem3
	{
		[DebuggerNonUserCode]
		get
		{
			return _LegalPaperToolStripMenuItem3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = LegalPaperToolStripMenuItem3_Click;
			if (_LegalPaperToolStripMenuItem3 != null)
			{
				_LegalPaperToolStripMenuItem3.Click -= value2;
			}
			_LegalPaperToolStripMenuItem3 = value;
			if (_LegalPaperToolStripMenuItem3 != null)
			{
				_LegalPaperToolStripMenuItem3.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem13
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripMenuItem13_Click_1;
			if (_ToolStripMenuItem13 != null)
			{
				_ToolStripMenuItem13.Click -= value2;
			}
			_ToolStripMenuItem13 = value;
			if (_ToolStripMenuItem13 != null)
			{
				_ToolStripMenuItem13.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem16
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripMenuItem16_Click;
			if (_ToolStripMenuItem16 != null)
			{
				_ToolStripMenuItem16.Click -= value2;
			}
			_ToolStripMenuItem16 = value;
			if (_ToolStripMenuItem16 != null)
			{
				_ToolStripMenuItem16.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem PaymentFromExcelToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _PaymentFromExcelToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = PaymentFromExcelToolStripMenuItem_Click;
			if (_PaymentFromExcelToolStripMenuItem != null)
			{
				_PaymentFromExcelToolStripMenuItem.Click -= value2;
			}
			_PaymentFromExcelToolStripMenuItem = value;
			if (_PaymentFromExcelToolStripMenuItem != null)
			{
				_PaymentFromExcelToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberConfirmationToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberConfirmationToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberConfirmationToolStripMenuItem_Click;
			if (_MemberConfirmationToolStripMenuItem != null)
			{
				_MemberConfirmationToolStripMenuItem.Click -= value2;
			}
			_MemberConfirmationToolStripMenuItem = value;
			if (_MemberConfirmationToolStripMenuItem != null)
			{
				_MemberConfirmationToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator21
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator21 = value;
		}
	}

	internal virtual ToolStripButton ToolStripButton20
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton20_Click;
			if (_ToolStripButton20 != null)
			{
				_ToolStripButton20.Click -= value2;
			}
			_ToolStripButton20 = value;
			if (_ToolStripButton20 != null)
			{
				_ToolStripButton20.Click += value2;
			}
		}
	}

	internal virtual ToolStripLabel ToolStripLabel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripLabel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripLabel1 = value;
		}
	}

	internal virtual ToolStripButton ToolStripButton21
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripButton21 = value;
		}
	}

	internal virtual ToolStripButton ToolStripButton22
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripButton22_Click;
			if (_ToolStripButton22 != null)
			{
				_ToolStripButton22.Click -= value2;
			}
			_ToolStripButton22 = value;
			if (_ToolStripButton22 != null)
			{
				_ToolStripButton22.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton ToolStripButton23
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripButton23 = value;
		}
	}

	internal virtual ToolStripButton ToolStripButton24
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripButton24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripButton24 = value;
		}
	}

	internal virtual ToolStripMenuItem IncomeExpenditureAcMarathiToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _IncomeExpenditureAcMarathiToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = IncomeExpenditureAcMarathiToolStripMenuItem_Click;
			if (_IncomeExpenditureAcMarathiToolStripMenuItem != null)
			{
				_IncomeExpenditureAcMarathiToolStripMenuItem.Click -= value2;
			}
			_IncomeExpenditureAcMarathiToolStripMenuItem = value;
			if (_IncomeExpenditureAcMarathiToolStripMenuItem != null)
			{
				_IncomeExpenditureAcMarathiToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem BalanceSheetMarathiToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _BalanceSheetMarathiToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BalanceSheetMarathiToolStripMenuItem_Click;
			if (_BalanceSheetMarathiToolStripMenuItem != null)
			{
				_BalanceSheetMarathiToolStripMenuItem.Click -= value2;
			}
			_BalanceSheetMarathiToolStripMenuItem = value;
			if (_BalanceSheetMarathiToolStripMenuItem != null)
			{
				_BalanceSheetMarathiToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem18
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem18 = value;
		}
	}

	internal virtual ToolStripMenuItem BillFormatToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _BillFormatToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BillFormatToolStripMenuItem_Click;
			if (_BillFormatToolStripMenuItem != null)
			{
				_BillFormatToolStripMenuItem.Click -= value2;
			}
			_BillFormatToolStripMenuItem = value;
			if (_BillFormatToolStripMenuItem != null)
			{
				_BillFormatToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ReceiptToolStripMenuItem2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ReceiptToolStripMenuItem2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ReceiptToolStripMenuItem2_Click;
			if (_ReceiptToolStripMenuItem2 != null)
			{
				_ReceiptToolStripMenuItem2.Click -= value2;
			}
			_ReceiptToolStripMenuItem2 = value;
			if (_ReceiptToolStripMenuItem2 != null)
			{
				_ReceiptToolStripMenuItem2.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberAccountToolStripMenuItem2
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberAccountToolStripMenuItem2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberAccountToolStripMenuItem2_Click;
			if (_MemberAccountToolStripMenuItem2 != null)
			{
				_MemberAccountToolStripMenuItem2.Click -= value2;
			}
			_MemberAccountToolStripMenuItem2 = value;
			if (_MemberAccountToolStripMenuItem2 != null)
			{
				_MemberAccountToolStripMenuItem2.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MemberRegisterToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _MemberRegisterToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MemberRegisterToolStripMenuItem1_Click;
			if (_MemberRegisterToolStripMenuItem1 != null)
			{
				_MemberRegisterToolStripMenuItem1.Click -= value2;
			}
			_MemberRegisterToolStripMenuItem1 = value;
			if (_MemberRegisterToolStripMenuItem1 != null)
			{
				_MemberRegisterToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem OutstandingReminderToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _OutstandingReminderToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OutstandingReminderToolStripMenuItem_Click;
			if (_OutstandingReminderToolStripMenuItem != null)
			{
				_OutstandingReminderToolStripMenuItem.Click -= value2;
			}
			_OutstandingReminderToolStripMenuItem = value;
			if (_OutstandingReminderToolStripMenuItem != null)
			{
				_OutstandingReminderToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MessageToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MessageToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MessageToolStripMenuItem_Click;
			if (_MessageToolStripMenuItem != null)
			{
				_MessageToolStripMenuItem.Click -= value2;
			}
			_MessageToolStripMenuItem = value;
			if (_MessageToolStripMenuItem != null)
			{
				_MessageToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem BalanceConfirmationLetterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _BalanceConfirmationLetterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BalanceConfirmationLetterToolStripMenuItem_Click;
			if (_BalanceConfirmationLetterToolStripMenuItem != null)
			{
				_BalanceConfirmationLetterToolStripMenuItem.Click -= value2;
			}
			_BalanceConfirmationLetterToolStripMenuItem = value;
			if (_BalanceConfirmationLetterToolStripMenuItem != null)
			{
				_BalanceConfirmationLetterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem19
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripMenuItem19_Click;
			if (_ToolStripMenuItem19 != null)
			{
				_ToolStripMenuItem19.Click -= value2;
			}
			_ToolStripMenuItem19 = value;
			if (_ToolStripMenuItem19 != null)
			{
				_ToolStripMenuItem19.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem HalfPageVerticalMarathiToolStripMenuItem2
	{
		[DebuggerNonUserCode]
		get
		{
			return _HalfPageVerticalMarathiToolStripMenuItem2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_HalfPageVerticalMarathiToolStripMenuItem2 = value;
		}
	}

	internal virtual ToolStripMenuItem MessageWithPdfToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _MessageWithPdfToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MessageWithPdfToolStripMenuItem_Click;
			if (_MessageWithPdfToolStripMenuItem != null)
			{
				_MessageWithPdfToolStripMenuItem.Click -= value2;
			}
			_MessageWithPdfToolStripMenuItem = value;
			if (_MessageWithPdfToolStripMenuItem != null)
			{
				_MessageWithPdfToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem MessageWithPdfToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _MessageWithPdfToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MessageWithPdfToolStripMenuItem1_Click;
			if (_MessageWithPdfToolStripMenuItem1 != null)
			{
				_MessageWithPdfToolStripMenuItem1.Click -= value2;
			}
			_MessageWithPdfToolStripMenuItem1 = value;
			if (_MessageWithPdfToolStripMenuItem1 != null)
			{
				_MessageWithPdfToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem SelectedBillingMasterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _SelectedBillingMasterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = SelectedBillingMasterToolStripMenuItem_Click;
			if (_SelectedBillingMasterToolStripMenuItem != null)
			{
				_SelectedBillingMasterToolStripMenuItem.Click -= value2;
			}
			_SelectedBillingMasterToolStripMenuItem = value;
			if (_SelectedBillingMasterToolStripMenuItem != null)
			{
				_SelectedBillingMasterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem JournalVoucherToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _JournalVoucherToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = JournalVoucherToolStripMenuItem_Click;
			if (_JournalVoucherToolStripMenuItem != null)
			{
				_JournalVoucherToolStripMenuItem.Click -= value2;
			}
			_JournalVoucherToolStripMenuItem = value;
			if (_JournalVoucherToolStripMenuItem != null)
			{
				_JournalVoucherToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem SocietyMasterReceiptRemarkToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _SocietyMasterReceiptRemarkToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = SocietyMasterReceiptRemarkToolStripMenuItem1_Click;
			if (_SocietyMasterReceiptRemarkToolStripMenuItem1 != null)
			{
				_SocietyMasterReceiptRemarkToolStripMenuItem1.Click -= value2;
			}
			_SocietyMasterReceiptRemarkToolStripMenuItem1 = value;
			if (_SocietyMasterReceiptRemarkToolStripMenuItem1 != null)
			{
				_SocietyMasterReceiptRemarkToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ReceiptFromExcelToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ReceiptFromExcelToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ReceiptFromExcelToolStripMenuItem_Click;
			if (_ReceiptFromExcelToolStripMenuItem != null)
			{
				_ReceiptFromExcelToolStripMenuItem.Click -= value2;
			}
			_ReceiptFromExcelToolStripMenuItem = value;
			if (_ReceiptFromExcelToolStripMenuItem != null)
			{
				_ReceiptFromExcelToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem FundRegisterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _FundRegisterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = FundRegisterToolStripMenuItem_Click;
			if (_FundRegisterToolStripMenuItem != null)
			{
				_FundRegisterToolStripMenuItem.Click -= value2;
			}
			_FundRegisterToolStripMenuItem = value;
			if (_FundRegisterToolStripMenuItem != null)
			{
				_FundRegisterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem OutstandingLetterToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _OutstandingLetterToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OutstandingLetterToolStripMenuItem_Click;
			if (_OutstandingLetterToolStripMenuItem != null)
			{
				_OutstandingLetterToolStripMenuItem.Click -= value2;
			}
			_OutstandingLetterToolStripMenuItem = value;
			if (_OutstandingLetterToolStripMenuItem != null)
			{
				_OutstandingLetterToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem20
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripMenuItem20_Click;
			if (_ToolStripMenuItem20 != null)
			{
				_ToolStripMenuItem20.Click -= value2;
			}
			_ToolStripMenuItem20 = value;
			if (_ToolStripMenuItem20 != null)
			{
				_ToolStripMenuItem20.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem21
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripMenuItem21_Click;
			if (_ToolStripMenuItem21 != null)
			{
				_ToolStripMenuItem21.Click -= value2;
			}
			_ToolStripMenuItem21 = value;
			if (_ToolStripMenuItem21 != null)
			{
				_ToolStripMenuItem21.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem NormalToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _NormalToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = NormalToolStripMenuItem_Click;
			if (_NormalToolStripMenuItem != null)
			{
				_NormalToolStripMenuItem.Click -= value2;
			}
			_NormalToolStripMenuItem = value;
			if (_NormalToolStripMenuItem != null)
			{
				_NormalToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem BillRegisgerWithReceiptToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _BillRegisgerWithReceiptToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BillRegisgerWithReceiptToolStripMenuItem_Click;
			if (_BillRegisgerWithReceiptToolStripMenuItem != null)
			{
				_BillRegisgerWithReceiptToolStripMenuItem.Click -= value2;
			}
			_BillRegisgerWithReceiptToolStripMenuItem = value;
			if (_BillRegisgerWithReceiptToolStripMenuItem != null)
			{
				_BillRegisgerWithReceiptToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem GSTBillRegisterToolStripMenuItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GSTBillRegisterToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GSTBillRegisterToolStripMenuItem1_Click;
			if (_GSTBillRegisterToolStripMenuItem1 != null)
			{
				_GSTBillRegisterToolStripMenuItem1.Click -= value2;
			}
			_GSTBillRegisterToolStripMenuItem1 = value;
			if (_GSTBillRegisterToolStripMenuItem1 != null)
			{
				_GSTBillRegisterToolStripMenuItem1.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem_Click;
			if (_FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem != null)
			{
				_FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem.Click -= value2;
			}
			_FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem = value;
			if (_FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem != null)
			{
				_FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem PToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _PToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem AllToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _AllToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AllToolStripMenuItem_Click;
			if (_AllToolStripMenuItem != null)
			{
				_AllToolStripMenuItem.Click -= value2;
			}
			_AllToolStripMenuItem = value;
			if (_AllToolStripMenuItem != null)
			{
				_AllToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem OkToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _OkToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OkToolStripMenuItem_Click;
			if (_OkToolStripMenuItem != null)
			{
				_OkToolStripMenuItem.Click -= value2;
			}
			_OkToolStripMenuItem = value;
			if (_OkToolStripMenuItem != null)
			{
				_OkToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem CheckToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckToolStripMenuItem_Click;
			if (_CheckToolStripMenuItem != null)
			{
				_CheckToolStripMenuItem.Click -= value2;
			}
			_CheckToolStripMenuItem = value;
			if (_CheckToolStripMenuItem != null)
			{
				_CheckToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem VoucherCheckReportToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _VoucherCheckReportToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = VoucherCheckReportToolStripMenuItem_Click;
			if (_VoucherCheckReportToolStripMenuItem != null)
			{
				_VoucherCheckReportToolStripMenuItem.Click -= value2;
			}
			_VoucherCheckReportToolStripMenuItem = value;
			if (_VoucherCheckReportToolStripMenuItem != null)
			{
				_VoucherCheckReportToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem CodeWiseToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _CodeWiseToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CodeWiseToolStripMenuItem_Click;
			if (_CodeWiseToolStripMenuItem != null)
			{
				_CodeWiseToolStripMenuItem.Click -= value2;
			}
			_CodeWiseToolStripMenuItem = value;
			if (_CodeWiseToolStripMenuItem != null)
			{
				_CodeWiseToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem GroupWiseToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupWiseToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GroupWiseToolStripMenuItem_Click;
			if (_GroupWiseToolStripMenuItem != null)
			{
				_GroupWiseToolStripMenuItem.Click -= value2;
			}
			_GroupWiseToolStripMenuItem = value;
			if (_GroupWiseToolStripMenuItem != null)
			{
				_GroupWiseToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem BooksOfAccountToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _BooksOfAccountToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BooksOfAccountToolStripMenuItem_Click;
			if (_BooksOfAccountToolStripMenuItem != null)
			{
				_BooksOfAccountToolStripMenuItem.Click -= value2;
			}
			_BooksOfAccountToolStripMenuItem = value;
			if (_BooksOfAccountToolStripMenuItem != null)
			{
				_BooksOfAccountToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem BooksOfAccountTableFromOtherSocietyToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _BooksOfAccountTableFromOtherSocietyToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BooksOfAccountTableFromOtherSocietyToolStripMenuItem_Click;
			if (_BooksOfAccountTableFromOtherSocietyToolStripMenuItem != null)
			{
				_BooksOfAccountTableFromOtherSocietyToolStripMenuItem.Click -= value2;
			}
			_BooksOfAccountTableFromOtherSocietyToolStripMenuItem = value;
			if (_BooksOfAccountTableFromOtherSocietyToolStripMenuItem != null)
			{
				_BooksOfAccountTableFromOtherSocietyToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem WhatsNewIn202425ToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _WhatsNewIn202425ToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = WhatsNewIn202425ToolStripMenuItem_Click;
			if (_WhatsNewIn202425ToolStripMenuItem != null)
			{
				_WhatsNewIn202425ToolStripMenuItem.Click -= value2;
			}
			_WhatsNewIn202425ToolStripMenuItem = value;
			if (_WhatsNewIn202425ToolStripMenuItem != null)
			{
				_WhatsNewIn202425ToolStripMenuItem.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmMenu()
	{
		base.KeyDown += frmMenu_KeyDown;
		base.Load += frmMenu_Load;
		__ENCAddToList(this);
		InitializeComponent();
	}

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

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmMenu));
		this.ToolTip = new System.Windows.Forms.ToolTip(this.components);
		this.MS = new System.Windows.Forms.MenuStrip();
		this.MasterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.SocietyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.GroupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem8 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
		this.AccountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberBillingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem13 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
		this.OpeningBankRecoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.OpeningBalancesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberOpeningBalanceBifurcationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.SocietyMasterReceiptRemarkToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.SetBillPrintingOptionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.GSTMasterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.SelectedBillingMasterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.SocietyMasterReceiptRemarkToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.TransactionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberBillToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberReceiptToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberDebitNoteToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberCreditNoteToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberAdjustmentToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem20 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
		this.ReceiptToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.PaymentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ContraToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.JournalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
		this.MultiReceiptToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MULToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSeparator12 = new System.Windows.Forms.ToolStripSeparator();
		this.BankRecoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.QuickNoteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.PToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.AllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.OkToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.CheckToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.BillToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.HalfPageGSTVerticalDoubleBillToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ReceiptToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
		this.DebitNoteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HalfPageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FullPage14HeadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FullPage21HeadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.CreditNoteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HalfPageToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.FullPage14HeadToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.FullPage21HeadToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem10 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.OutstandingListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberAccountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem7 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSeparator10 = new System.Windows.Forms.ToolStripSeparator();
		this.BillRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.NormalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.BillRegisgerWithReceiptToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.GSTBillRegisterToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.ReceiptRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.DebitNoteRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.CreditNoteRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.AdjustmentRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem21 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSeparator11 = new System.Windows.Forms.ToolStripSeparator();
		this.DataSheetToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.BankDepositListToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.FundRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
		this.CashBankBookToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.AccountLedgerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.CodeWiseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.GroupWiseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.TrialBalanceToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
		this.IncomeExpenditureAcToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.BalanceSheetToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.ScheduleToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.GroupReceiptPaymentAcToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ReceiptPaymentAcToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
		this.ReceiptRegiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.PaymentRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ContraRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.JournalRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.IncomeExpenditureAcMarathiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.BalanceSheetMarathiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.VoucherCheckReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
		this.ReceiptVoucherToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.PaymentVoucherToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.ContraVoucherToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.JournalVoucherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.BooksOfAccountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.WhatsNewIn202425ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.UtilityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ZerowiseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.CalculateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem18 = new System.Windows.Forms.ToolStripMenuItem();
		this.BillFormatToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HalfPageVerticalMarathiToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.ReceiptToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberAccountToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberRegisterToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.OutstandingReminderToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MessageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.BalanceConfirmationLetterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MessageWithPdfToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.EmailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.BillToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ReceiptToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberAccountToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.OutstandingListToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.OutstandingLetterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.WithoutAttachmentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberConfirmationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MessageWithPdfToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.DayWiseInterestCalculateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.BillSettingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.TranferToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.RenumberToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.BillMasterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.YearBfToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.IToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.GroupAccountMasterFromOtherSoceityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.BankListFromOtherSocietyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.PersonListFromOtherSocietyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem12 = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberMasterFromExcelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberReceiptFromExcelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.PaymentFromExcelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ReceiptFromExcelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.BooksOfAccountTableFromOtherSocietyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ExportTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.EmailSettingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem19 = new System.Windows.Forms.ToolStripMenuItem();
		this.DefultGroupSettingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.RebuildToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.CheckDifferenceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.YearCfToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.NewTtanTypeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ChangeYearToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.CaclulatorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.GSTCalculateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem16 = new System.Windows.Forms.ToolStripMenuItem();
		this.ExitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.VendorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ServantToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.CommitteeMasterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.OtherInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.StatutoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.SocietyStatMasterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MasterToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem9 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSeparator13 = new System.Windows.Forms.ToolStripSeparator();
		this.JRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ShareRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.IRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.IRegisterToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSeparator14 = new System.Windows.Forms.ToolStripSeparator();
		this.PropertyRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.SinkingFundLedgerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.InvestmentRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSeparator15 = new System.Windows.Forms.ToolStripSeparator();
		this.AuditFormNo28ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.AuditFormNo1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.AuditGeneralRemarkToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.AuditOFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSeparator16 = new System.Windows.Forms.ToolStripSeparator();
		this.ByeLawsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MultiJRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ShareRegisterMultiUpdateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.IRegisterMulitUpdateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.TransferFlatToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSeparator18 = new System.Windows.Forms.ToolStripSeparator();
		this.MemberListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ElectionListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem11 = new System.Windows.Forms.ToolStripMenuItem();
		this.CalculatorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.JRegisterToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.A4ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.LegalPaperToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ShareRegisterToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.A4PaperToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.LegalPaperToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.NominationRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.A4PaperToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.LegalPaperToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.IRegisterToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.A4PaperToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.LegalPaperToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
		this.PropertyRegisterToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.InvestmentRegisterToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.SinkingFundLedgerToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.NominationFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FlatTransferDocumentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ShareCertificateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MemberDetailFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.SocietyDetailFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.OtherFormatsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.AboutUsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.TS = new System.Windows.Forms.ToolStrip();
		this.ToolStripButton14 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripButton11 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripButton1 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripSeparator17 = new System.Windows.Forms.ToolStripSeparator();
		this.ToolStripButton7 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripButton5 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripButton4 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripButton8 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripButton2 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
		this.ToolStripButton10 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripButton9 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripButton6 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripButton3 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
		this.ToolStripButton19 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripButton13 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripButton15 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripButton16 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripButton17 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
		this.ToolStripButton18 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripButton12 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripSeparator21 = new System.Windows.Forms.ToolStripSeparator();
		this.ToolStripButton20 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripButton22 = new System.Windows.Forms.ToolStripButton();
		this.StatusStrip1 = new System.Windows.Forms.StatusStrip();
		this.lblTS1 = new System.Windows.Forms.ToolStripStatusLabel();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.ToolStripButton21 = new System.Windows.Forms.ToolStripButton();
		this.ToolStripButton24 = new System.Windows.Forms.ToolStripButton();
		this.MS.SuspendLayout();
		this.TS.SuspendLayout();
		this.StatusStrip1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.SuspendLayout();
		this.MS.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.MenuStrip mS = this.MS;
		System.Windows.Forms.Padding gripMargin = new System.Windows.Forms.Padding(0);
		mS.GripMargin = gripMargin;
		this.MS.Items.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.MasterToolStripMenuItem, this.TransactionToolStripMenuItem, this.ToolStripMenuItem2, this.ToolStripMenuItem3, this.ToolStripMenuItem5, this.UtilityToolStripMenuItem, this.ExitToolStripMenuItem, this.StatutoryToolStripMenuItem, this.CalculatorToolStripMenuItem, this.AboutUsToolStripMenuItem });
		System.Windows.Forms.MenuStrip mS2 = this.MS;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		mS2.Location = location;
		System.Windows.Forms.MenuStrip mS3 = this.MS;
		gripMargin = new System.Windows.Forms.Padding(3);
		mS3.Margin = gripMargin;
		this.MS.Name = "MS";
		System.Windows.Forms.MenuStrip mS4 = this.MS;
		System.Drawing.Size size = new System.Drawing.Size(1024, 30);
		mS4.Size = size;
		this.MS.TabIndex = 5;
		this.MS.Text = "MenuStrip";
		this.MasterToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[17]
		{
			this.SocietyToolStripMenuItem, this.GroupToolStripMenuItem, this.ToolStripMenuItem8, this.ToolStripSeparator8, this.AccountToolStripMenuItem, this.MemberToolStripMenuItem, this.MemberBillingToolStripMenuItem, this.ToolStripMenuItem13, this.ToolStripSeparator9, this.OpeningBankRecoToolStripMenuItem,
			this.OpeningBalancesToolStripMenuItem, this.MemberOpeningBalanceBifurcationToolStripMenuItem, this.SocietyMasterReceiptRemarkToolStripMenuItem, this.SetBillPrintingOptionToolStripMenuItem, this.GSTMasterToolStripMenuItem, this.SelectedBillingMasterToolStripMenuItem, this.SocietyMasterReceiptRemarkToolStripMenuItem1
		});
		this.MasterToolStripMenuItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.ToolStripMenuItem masterToolStripMenuItem = this.MasterToolStripMenuItem;
		gripMargin = new System.Windows.Forms.Padding(3);
		masterToolStripMenuItem.Margin = gripMargin;
		this.MasterToolStripMenuItem.Name = "MasterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem masterToolStripMenuItem2 = this.MasterToolStripMenuItem;
		gripMargin = new System.Windows.Forms.Padding(10, 0, 10, 0);
		masterToolStripMenuItem2.Padding = gripMargin;
		System.Windows.Forms.ToolStripMenuItem masterToolStripMenuItem3 = this.MasterToolStripMenuItem;
		size = new System.Drawing.Size(73, 20);
		masterToolStripMenuItem3.Size = size;
		this.MasterToolStripMenuItem.Text = "&Master";
		this.SocietyToolStripMenuItem.Name = "SocietyToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem societyToolStripMenuItem = this.SocietyToolStripMenuItem;
		size = new System.Drawing.Size(339, 22);
		societyToolStripMenuItem.Size = size;
		this.SocietyToolStripMenuItem.Text = "Society  Master";
		this.GroupToolStripMenuItem.Name = "GroupToolStripMenuItem";
		this.GroupToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.G | System.Windows.Forms.Keys.Control;
		System.Windows.Forms.ToolStripMenuItem groupToolStripMenuItem = this.GroupToolStripMenuItem;
		size = new System.Drawing.Size(339, 22);
		groupToolStripMenuItem.Size = size;
		this.GroupToolStripMenuItem.Text = "Group Master";
		this.ToolStripMenuItem8.Name = "ToolStripMenuItem8";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.ToolStripMenuItem8;
		size = new System.Drawing.Size(339, 22);
		toolStripMenuItem.Size = size;
		this.ToolStripMenuItem8.Text = "Sub Group Master";
		this.ToolStripMenuItem8.Visible = false;
		this.ToolStripSeparator8.Name = "ToolStripSeparator8";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator = this.ToolStripSeparator8;
		size = new System.Drawing.Size(336, 6);
		toolStripSeparator.Size = size;
		this.AccountToolStripMenuItem.Name = "AccountToolStripMenuItem";
		this.AccountToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.A | System.Windows.Forms.Keys.Control;
		System.Windows.Forms.ToolStripMenuItem accountToolStripMenuItem = this.AccountToolStripMenuItem;
		size = new System.Drawing.Size(339, 22);
		accountToolStripMenuItem.Size = size;
		this.AccountToolStripMenuItem.Text = "Account Master";
		this.MemberToolStripMenuItem.Name = "MemberToolStripMenuItem";
		this.MemberToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.M | System.Windows.Forms.Keys.Control;
		System.Windows.Forms.ToolStripMenuItem memberToolStripMenuItem = this.MemberToolStripMenuItem;
		size = new System.Drawing.Size(339, 22);
		memberToolStripMenuItem.Size = size;
		this.MemberToolStripMenuItem.Text = "Member Master";
		this.MemberBillingToolStripMenuItem.Name = "MemberBillingToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem memberBillingToolStripMenuItem = this.MemberBillingToolStripMenuItem;
		size = new System.Drawing.Size(339, 22);
		memberBillingToolStripMenuItem.Size = size;
		this.MemberBillingToolStripMenuItem.Text = "Billing Master";
		this.ToolStripMenuItem13.Name = "ToolStripMenuItem13";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.ToolStripMenuItem13;
		size = new System.Drawing.Size(339, 22);
		toolStripMenuItem2.Size = size;
		this.ToolStripMenuItem13.Text = "Area Master";
		this.ToolStripSeparator9.Name = "ToolStripSeparator9";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator2 = this.ToolStripSeparator9;
		size = new System.Drawing.Size(336, 6);
		toolStripSeparator2.Size = size;
		this.OpeningBankRecoToolStripMenuItem.Name = "OpeningBankRecoToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem openingBankRecoToolStripMenuItem = this.OpeningBankRecoToolStripMenuItem;
		size = new System.Drawing.Size(339, 22);
		openingBankRecoToolStripMenuItem.Size = size;
		this.OpeningBankRecoToolStripMenuItem.Text = "Opening Bank Reco";
		this.OpeningBalancesToolStripMenuItem.Name = "OpeningBalancesToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem openingBalancesToolStripMenuItem = this.OpeningBalancesToolStripMenuItem;
		size = new System.Drawing.Size(339, 22);
		openingBalancesToolStripMenuItem.Size = size;
		this.OpeningBalancesToolStripMenuItem.Text = "Opening Balances";
		this.MemberOpeningBalanceBifurcationToolStripMenuItem.Name = "MemberOpeningBalanceBifurcationToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem memberOpeningBalanceBifurcationToolStripMenuItem = this.MemberOpeningBalanceBifurcationToolStripMenuItem;
		size = new System.Drawing.Size(339, 22);
		memberOpeningBalanceBifurcationToolStripMenuItem.Size = size;
		this.MemberOpeningBalanceBifurcationToolStripMenuItem.Text = "Member Opening Balance (Bifurcation)";
		this.SocietyMasterReceiptRemarkToolStripMenuItem.Name = "SocietyMasterReceiptRemarkToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem societyMasterReceiptRemarkToolStripMenuItem = this.SocietyMasterReceiptRemarkToolStripMenuItem;
		size = new System.Drawing.Size(339, 22);
		societyMasterReceiptRemarkToolStripMenuItem.Size = size;
		this.SocietyMasterReceiptRemarkToolStripMenuItem.Text = "Society Master Receipt Remark (Bifurcation)";
		this.SetBillPrintingOptionToolStripMenuItem.Name = "SetBillPrintingOptionToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem setBillPrintingOptionToolStripMenuItem = this.SetBillPrintingOptionToolStripMenuItem;
		size = new System.Drawing.Size(339, 22);
		setBillPrintingOptionToolStripMenuItem.Size = size;
		this.SetBillPrintingOptionToolStripMenuItem.Text = "Set Bill Printing Option";
		this.GSTMasterToolStripMenuItem.Name = "GSTMasterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem gSTMasterToolStripMenuItem = this.GSTMasterToolStripMenuItem;
		size = new System.Drawing.Size(339, 22);
		gSTMasterToolStripMenuItem.Size = size;
		this.GSTMasterToolStripMenuItem.Text = "GST Master";
		this.SelectedBillingMasterToolStripMenuItem.Name = "SelectedBillingMasterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem selectedBillingMasterToolStripMenuItem = this.SelectedBillingMasterToolStripMenuItem;
		size = new System.Drawing.Size(339, 22);
		selectedBillingMasterToolStripMenuItem.Size = size;
		this.SelectedBillingMasterToolStripMenuItem.Text = "Selected Billing Master";
		this.SelectedBillingMasterToolStripMenuItem.Visible = false;
		this.SocietyMasterReceiptRemarkToolStripMenuItem1.Name = "SocietyMasterReceiptRemarkToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem societyMasterReceiptRemarkToolStripMenuItem2 = this.SocietyMasterReceiptRemarkToolStripMenuItem1;
		size = new System.Drawing.Size(339, 22);
		societyMasterReceiptRemarkToolStripMenuItem2.Size = size;
		this.SocietyMasterReceiptRemarkToolStripMenuItem1.Text = "Society Master Receipt Remark";
		this.TransactionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[18]
		{
			this.MemberBillToolStripMenuItem, this.MemberReceiptToolStripMenuItem, this.MemberDebitNoteToolStripMenuItem1, this.MemberCreditNoteToolStripMenuItem1, this.MemberAdjustmentToolStripMenuItem1, this.ToolStripMenuItem20, this.ToolStripSeparator2, this.ReceiptToolStripMenuItem, this.PaymentToolStripMenuItem, this.ContraToolStripMenuItem1,
			this.JournalToolStripMenuItem, this.ToolStripSeparator3, this.MultiReceiptToolStripMenuItem, this.MULToolStripMenuItem, this.ToolStripSeparator12, this.BankRecoToolStripMenuItem, this.QuickNoteToolStripMenuItem, this.PToolStripMenuItem
		});
		this.TransactionToolStripMenuItem.Name = "TransactionToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem transactionToolStripMenuItem = this.TransactionToolStripMenuItem;
		size = new System.Drawing.Size(91, 26);
		transactionToolStripMenuItem.Size = size;
		this.TransactionToolStripMenuItem.Text = "&Transaction";
		this.MemberBillToolStripMenuItem.Name = "MemberBillToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem memberBillToolStripMenuItem = this.MemberBillToolStripMenuItem;
		size = new System.Drawing.Size(272, 22);
		memberBillToolStripMenuItem.Size = size;
		this.MemberBillToolStripMenuItem.Text = "Member Bill";
		this.MemberReceiptToolStripMenuItem.Name = "MemberReceiptToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem memberReceiptToolStripMenuItem = this.MemberReceiptToolStripMenuItem;
		size = new System.Drawing.Size(272, 22);
		memberReceiptToolStripMenuItem.Size = size;
		this.MemberReceiptToolStripMenuItem.Text = "Member Receipt";
		this.MemberDebitNoteToolStripMenuItem1.Name = "MemberDebitNoteToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem memberDebitNoteToolStripMenuItem = this.MemberDebitNoteToolStripMenuItem1;
		size = new System.Drawing.Size(272, 22);
		memberDebitNoteToolStripMenuItem.Size = size;
		this.MemberDebitNoteToolStripMenuItem1.Text = "Member Debit Note";
		this.MemberCreditNoteToolStripMenuItem1.Name = "MemberCreditNoteToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem memberCreditNoteToolStripMenuItem = this.MemberCreditNoteToolStripMenuItem1;
		size = new System.Drawing.Size(272, 22);
		memberCreditNoteToolStripMenuItem.Size = size;
		this.MemberCreditNoteToolStripMenuItem1.Text = "Member Credit Note";
		this.MemberAdjustmentToolStripMenuItem1.Name = "MemberAdjustmentToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem memberAdjustmentToolStripMenuItem = this.MemberAdjustmentToolStripMenuItem1;
		size = new System.Drawing.Size(272, 22);
		memberAdjustmentToolStripMenuItem.Size = size;
		this.MemberAdjustmentToolStripMenuItem1.Text = "Member Adjustment (Chq.Return)";
		this.ToolStripMenuItem20.Name = "ToolStripMenuItem20";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.ToolStripMenuItem20;
		size = new System.Drawing.Size(272, 22);
		toolStripMenuItem3.Size = size;
		this.ToolStripMenuItem20.Text = "Member Journal";
		this.ToolStripSeparator2.Name = "ToolStripSeparator2";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator3 = this.ToolStripSeparator2;
		size = new System.Drawing.Size(269, 6);
		toolStripSeparator3.Size = size;
		this.ReceiptToolStripMenuItem.Name = "ReceiptToolStripMenuItem";
		this.ReceiptToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.I | System.Windows.Forms.Keys.Control;
		System.Windows.Forms.ToolStripMenuItem receiptToolStripMenuItem = this.ReceiptToolStripMenuItem;
		size = new System.Drawing.Size(272, 22);
		receiptToolStripMenuItem.Size = size;
		this.ReceiptToolStripMenuItem.Text = "Receipt";
		this.PaymentToolStripMenuItem.Name = "PaymentToolStripMenuItem";
		this.PaymentToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.P | System.Windows.Forms.Keys.Control;
		System.Windows.Forms.ToolStripMenuItem paymentToolStripMenuItem = this.PaymentToolStripMenuItem;
		size = new System.Drawing.Size(272, 22);
		paymentToolStripMenuItem.Size = size;
		this.PaymentToolStripMenuItem.Text = "Payment";
		this.ContraToolStripMenuItem1.Name = "ContraToolStripMenuItem1";
		this.ContraToolStripMenuItem1.ShortcutKeys = System.Windows.Forms.Keys.C | System.Windows.Forms.Keys.Control;
		System.Windows.Forms.ToolStripMenuItem contraToolStripMenuItem = this.ContraToolStripMenuItem1;
		size = new System.Drawing.Size(272, 22);
		contraToolStripMenuItem.Size = size;
		this.ContraToolStripMenuItem1.Text = "Contra";
		this.JournalToolStripMenuItem.Name = "JournalToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem journalToolStripMenuItem = this.JournalToolStripMenuItem;
		size = new System.Drawing.Size(272, 22);
		journalToolStripMenuItem.Size = size;
		this.JournalToolStripMenuItem.Text = "Journal";
		this.ToolStripSeparator3.Name = "ToolStripSeparator3";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator4 = this.ToolStripSeparator3;
		size = new System.Drawing.Size(269, 6);
		toolStripSeparator4.Size = size;
		this.MultiReceiptToolStripMenuItem.Name = "MultiReceiptToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem multiReceiptToolStripMenuItem = this.MultiReceiptToolStripMenuItem;
		size = new System.Drawing.Size(272, 22);
		multiReceiptToolStripMenuItem.Size = size;
		this.MultiReceiptToolStripMenuItem.Text = "Multi Receipt ( Flat Wise )";
		this.MULToolStripMenuItem.Name = "MULToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem mULToolStripMenuItem = this.MULToolStripMenuItem;
		size = new System.Drawing.Size(272, 22);
		mULToolStripMenuItem.Size = size;
		this.MULToolStripMenuItem.Text = "Multi Receipt  ( Blank )";
		this.ToolStripSeparator12.Name = "ToolStripSeparator12";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator5 = this.ToolStripSeparator12;
		size = new System.Drawing.Size(269, 6);
		toolStripSeparator5.Size = size;
		this.BankRecoToolStripMenuItem.Name = "BankRecoToolStripMenuItem";
		this.BankRecoToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.K | System.Windows.Forms.Keys.Control;
		System.Windows.Forms.ToolStripMenuItem bankRecoToolStripMenuItem = this.BankRecoToolStripMenuItem;
		size = new System.Drawing.Size(272, 22);
		bankRecoToolStripMenuItem.Size = size;
		this.BankRecoToolStripMenuItem.Text = "Bank Reco";
		this.QuickNoteToolStripMenuItem.Name = "QuickNoteToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem quickNoteToolStripMenuItem = this.QuickNoteToolStripMenuItem;
		size = new System.Drawing.Size(272, 22);
		quickNoteToolStripMenuItem.Size = size;
		this.QuickNoteToolStripMenuItem.Text = "Quick Note";
		this.PToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.AllToolStripMenuItem, this.OkToolStripMenuItem, this.CheckToolStripMenuItem });
		this.PToolStripMenuItem.Name = "PToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem pToolStripMenuItem = this.PToolStripMenuItem;
		size = new System.Drawing.Size(272, 22);
		pToolStripMenuItem.Size = size;
		this.PToolStripMenuItem.Text = "Voucher Check";
		this.AllToolStripMenuItem.Name = "AllToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem allToolStripMenuItem = this.AllToolStripMenuItem;
		size = new System.Drawing.Size(131, 22);
		allToolStripMenuItem.Size = size;
		this.AllToolStripMenuItem.Text = "All";
		this.OkToolStripMenuItem.Name = "OkToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem okToolStripMenuItem = this.OkToolStripMenuItem;
		size = new System.Drawing.Size(131, 22);
		okToolStripMenuItem.Size = size;
		this.OkToolStripMenuItem.Text = "UnCheck";
		this.CheckToolStripMenuItem.Name = "CheckToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem checkToolStripMenuItem = this.CheckToolStripMenuItem;
		size = new System.Drawing.Size(131, 22);
		checkToolStripMenuItem.Size = size;
		this.CheckToolStripMenuItem.Text = "Check";
		this.ToolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[22]
		{
			this.BillToolStripMenuItem1, this.ReceiptToolStripMenuItem3, this.DebitNoteToolStripMenuItem, this.CreditNoteToolStripMenuItem, this.ToolStripMenuItem10, this.ToolStripSeparator1, this.OutstandingListToolStripMenuItem, this.MemberAccountToolStripMenuItem, this.ToolStripMenuItem1, this.ToolStripMenuItem7,
			this.ToolStripMenuItem4, this.ToolStripSeparator10, this.BillRegisterToolStripMenuItem, this.ReceiptRegisterToolStripMenuItem, this.DebitNoteRegisterToolStripMenuItem, this.CreditNoteRegisterToolStripMenuItem, this.AdjustmentRegisterToolStripMenuItem, this.ToolStripMenuItem21, this.ToolStripSeparator11, this.DataSheetToolStripMenuItem1,
			this.BankDepositListToolStripMenuItem1, this.FundRegisterToolStripMenuItem
		});
		this.ToolStripMenuItem2.Name = "ToolStripMenuItem2";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4 = this.ToolStripMenuItem2;
		size = new System.Drawing.Size(114, 26);
		toolStripMenuItem4.Size = size;
		this.ToolStripMenuItem2.Text = "Member &Report";
		this.BillToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.HalfPageGSTVerticalDoubleBillToolStripMenuItem, this.FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem });
		this.BillToolStripMenuItem1.Name = "BillToolStripMenuItem1";
		this.BillToolStripMenuItem1.ShortcutKeys = System.Windows.Forms.Keys.B | System.Windows.Forms.Keys.Control;
		System.Windows.Forms.ToolStripMenuItem billToolStripMenuItem = this.BillToolStripMenuItem1;
		size = new System.Drawing.Size(239, 22);
		billToolStripMenuItem.Size = size;
		this.BillToolStripMenuItem1.Text = "Bill Format";
		this.HalfPageGSTVerticalDoubleBillToolStripMenuItem.Name = "HalfPageGSTVerticalDoubleBillToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem halfPageGSTVerticalDoubleBillToolStripMenuItem = this.HalfPageGSTVerticalDoubleBillToolStripMenuItem;
		size = new System.Drawing.Size(315, 22);
		halfPageGSTVerticalDoubleBillToolStripMenuItem.Size = size;
		this.HalfPageGSTVerticalDoubleBillToolStripMenuItem.Text = "13.Half Page - GST Vertical Double (Bill)";
		this.HalfPageGSTVerticalDoubleBillToolStripMenuItem.Visible = false;
		this.FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem.Name = "FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem fullPage21HeadBillWithReceiptFormat2ToolStripMenuItem = this.FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem;
		size = new System.Drawing.Size(315, 22);
		fullPage21HeadBillWithReceiptFormat2ToolStripMenuItem.Size = size;
		this.FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem.Text = "A01. Deepak Kadam";
		this.FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem.Visible = false;
		this.ReceiptToolStripMenuItem3.Name = "ReceiptToolStripMenuItem3";
		this.ReceiptToolStripMenuItem3.ShortcutKeys = System.Windows.Forms.Keys.T | System.Windows.Forms.Keys.Control;
		System.Windows.Forms.ToolStripMenuItem receiptToolStripMenuItem2 = this.ReceiptToolStripMenuItem3;
		size = new System.Drawing.Size(239, 22);
		receiptToolStripMenuItem2.Size = size;
		this.ReceiptToolStripMenuItem3.Text = "Receipt";
		this.DebitNoteToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.HalfPageToolStripMenuItem, this.FullPage14HeadToolStripMenuItem, this.FullPage21HeadToolStripMenuItem });
		this.DebitNoteToolStripMenuItem.Name = "DebitNoteToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem debitNoteToolStripMenuItem = this.DebitNoteToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		debitNoteToolStripMenuItem.Size = size;
		this.DebitNoteToolStripMenuItem.Text = "Debit Note";
		this.HalfPageToolStripMenuItem.Name = "HalfPageToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem halfPageToolStripMenuItem = this.HalfPageToolStripMenuItem;
		size = new System.Drawing.Size(200, 22);
		halfPageToolStripMenuItem.Size = size;
		this.HalfPageToolStripMenuItem.Text = "1. Half Page";
		this.FullPage14HeadToolStripMenuItem.Name = "FullPage14HeadToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem fullPage14HeadToolStripMenuItem = this.FullPage14HeadToolStripMenuItem;
		size = new System.Drawing.Size(200, 22);
		fullPage14HeadToolStripMenuItem.Size = size;
		this.FullPage14HeadToolStripMenuItem.Text = "2. Full Page 14 Head";
		this.FullPage21HeadToolStripMenuItem.Name = "FullPage21HeadToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem fullPage21HeadToolStripMenuItem = this.FullPage21HeadToolStripMenuItem;
		size = new System.Drawing.Size(200, 22);
		fullPage21HeadToolStripMenuItem.Size = size;
		this.FullPage21HeadToolStripMenuItem.Text = "3. Full Page 21 Head";
		this.CreditNoteToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.HalfPageToolStripMenuItem1, this.FullPage14HeadToolStripMenuItem1, this.FullPage21HeadToolStripMenuItem1 });
		this.CreditNoteToolStripMenuItem.Name = "CreditNoteToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem creditNoteToolStripMenuItem = this.CreditNoteToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		creditNoteToolStripMenuItem.Size = size;
		this.CreditNoteToolStripMenuItem.Text = "Credit Note";
		this.HalfPageToolStripMenuItem1.Name = "HalfPageToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem halfPageToolStripMenuItem2 = this.HalfPageToolStripMenuItem1;
		size = new System.Drawing.Size(200, 22);
		halfPageToolStripMenuItem2.Size = size;
		this.HalfPageToolStripMenuItem1.Text = "1. Half Page";
		this.FullPage14HeadToolStripMenuItem1.Name = "FullPage14HeadToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem fullPage14HeadToolStripMenuItem2 = this.FullPage14HeadToolStripMenuItem1;
		size = new System.Drawing.Size(200, 22);
		fullPage14HeadToolStripMenuItem2.Size = size;
		this.FullPage14HeadToolStripMenuItem1.Text = "2. Full Page 14 Head";
		this.FullPage21HeadToolStripMenuItem1.Name = "FullPage21HeadToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem fullPage21HeadToolStripMenuItem2 = this.FullPage21HeadToolStripMenuItem1;
		size = new System.Drawing.Size(200, 22);
		fullPage21HeadToolStripMenuItem2.Size = size;
		this.FullPage21HeadToolStripMenuItem1.Text = "3. Full Page 21 Head";
		this.ToolStripMenuItem10.Name = "ToolStripMenuItem10";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5 = this.ToolStripMenuItem10;
		size = new System.Drawing.Size(239, 22);
		toolStripMenuItem5.Size = size;
		this.ToolStripMenuItem10.Text = "Adjustment";
		this.ToolStripSeparator1.Name = "ToolStripSeparator1";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator6 = this.ToolStripSeparator1;
		size = new System.Drawing.Size(236, 6);
		toolStripSeparator6.Size = size;
		this.OutstandingListToolStripMenuItem.Name = "OutstandingListToolStripMenuItem";
		this.OutstandingListToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.O | System.Windows.Forms.Keys.Control;
		System.Windows.Forms.ToolStripMenuItem outstandingListToolStripMenuItem = this.OutstandingListToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		outstandingListToolStripMenuItem.Size = size;
		this.OutstandingListToolStripMenuItem.Text = "Outstanding List";
		this.MemberAccountToolStripMenuItem.Name = "MemberAccountToolStripMenuItem";
		this.MemberAccountToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.E | System.Windows.Forms.Keys.Control;
		System.Windows.Forms.ToolStripMenuItem memberAccountToolStripMenuItem = this.MemberAccountToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		memberAccountToolStripMenuItem.Size = size;
		this.MemberAccountToolStripMenuItem.Text = "Member Account";
		this.ToolStripMenuItem1.Name = "ToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6 = this.ToolStripMenuItem1;
		size = new System.Drawing.Size(239, 22);
		toolStripMenuItem6.Size = size;
		this.ToolStripMenuItem1.Text = "Member Register";
		this.ToolStripMenuItem7.Name = "ToolStripMenuItem7";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7 = this.ToolStripMenuItem7;
		size = new System.Drawing.Size(239, 22);
		toolStripMenuItem7.Size = size;
		this.ToolStripMenuItem7.Text = "Member Control Account";
		this.ToolStripMenuItem4.Name = "ToolStripMenuItem4";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8 = this.ToolStripMenuItem4;
		size = new System.Drawing.Size(239, 22);
		toolStripMenuItem8.Size = size;
		this.ToolStripMenuItem4.Text = "Balance Confirmation Letter";
		this.ToolStripSeparator10.Name = "ToolStripSeparator10";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator7 = this.ToolStripSeparator10;
		size = new System.Drawing.Size(236, 6);
		toolStripSeparator7.Size = size;
		this.BillRegisterToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.NormalToolStripMenuItem, this.BillRegisgerWithReceiptToolStripMenuItem, this.GSTBillRegisterToolStripMenuItem1 });
		this.BillRegisterToolStripMenuItem.Name = "BillRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem billRegisterToolStripMenuItem = this.BillRegisterToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		billRegisterToolStripMenuItem.Size = size;
		this.BillRegisterToolStripMenuItem.Text = "Bill Register";
		this.NormalToolStripMenuItem.Name = "NormalToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem normalToolStripMenuItem = this.NormalToolStripMenuItem;
		size = new System.Drawing.Size(228, 22);
		normalToolStripMenuItem.Size = size;
		this.NormalToolStripMenuItem.Text = "Normal";
		this.BillRegisgerWithReceiptToolStripMenuItem.Name = "BillRegisgerWithReceiptToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem billRegisgerWithReceiptToolStripMenuItem = this.BillRegisgerWithReceiptToolStripMenuItem;
		size = new System.Drawing.Size(228, 22);
		billRegisgerWithReceiptToolStripMenuItem.Size = size;
		this.BillRegisgerWithReceiptToolStripMenuItem.Text = "Bill Regisger with Receipt";
		this.GSTBillRegisterToolStripMenuItem1.Name = "GSTBillRegisterToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem gSTBillRegisterToolStripMenuItem = this.GSTBillRegisterToolStripMenuItem1;
		size = new System.Drawing.Size(228, 22);
		gSTBillRegisterToolStripMenuItem.Size = size;
		this.GSTBillRegisterToolStripMenuItem1.Text = "GST Bill Register";
		this.ReceiptRegisterToolStripMenuItem.Name = "ReceiptRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem receiptRegisterToolStripMenuItem = this.ReceiptRegisterToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		receiptRegisterToolStripMenuItem.Size = size;
		this.ReceiptRegisterToolStripMenuItem.Text = "Receipt Register";
		this.DebitNoteRegisterToolStripMenuItem.Name = "DebitNoteRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem debitNoteRegisterToolStripMenuItem = this.DebitNoteRegisterToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		debitNoteRegisterToolStripMenuItem.Size = size;
		this.DebitNoteRegisterToolStripMenuItem.Text = "Debit Note Register";
		this.CreditNoteRegisterToolStripMenuItem.Name = "CreditNoteRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem creditNoteRegisterToolStripMenuItem = this.CreditNoteRegisterToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		creditNoteRegisterToolStripMenuItem.Size = size;
		this.CreditNoteRegisterToolStripMenuItem.Text = "Credit Note Register";
		this.AdjustmentRegisterToolStripMenuItem.Name = "AdjustmentRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem adjustmentRegisterToolStripMenuItem = this.AdjustmentRegisterToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		adjustmentRegisterToolStripMenuItem.Size = size;
		this.AdjustmentRegisterToolStripMenuItem.Text = "Adjustment Register";
		this.ToolStripMenuItem21.Name = "ToolStripMenuItem21";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem9 = this.ToolStripMenuItem21;
		size = new System.Drawing.Size(239, 22);
		toolStripMenuItem9.Size = size;
		this.ToolStripMenuItem21.Text = "Member JV Register";
		this.ToolStripSeparator11.Name = "ToolStripSeparator11";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator8 = this.ToolStripSeparator11;
		size = new System.Drawing.Size(236, 6);
		toolStripSeparator8.Size = size;
		this.DataSheetToolStripMenuItem1.Name = "DataSheetToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem dataSheetToolStripMenuItem = this.DataSheetToolStripMenuItem1;
		size = new System.Drawing.Size(239, 22);
		dataSheetToolStripMenuItem.Size = size;
		this.DataSheetToolStripMenuItem1.Text = "Data Sheet";
		this.BankDepositListToolStripMenuItem1.Name = "BankDepositListToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem bankDepositListToolStripMenuItem = this.BankDepositListToolStripMenuItem1;
		size = new System.Drawing.Size(239, 22);
		bankDepositListToolStripMenuItem.Size = size;
		this.BankDepositListToolStripMenuItem1.Text = "Bank Deposit List";
		this.FundRegisterToolStripMenuItem.Name = "FundRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem fundRegisterToolStripMenuItem = this.FundRegisterToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		fundRegisterToolStripMenuItem.Size = size;
		this.FundRegisterToolStripMenuItem.Text = "Fund Register";
		this.ToolStripMenuItem3.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[17]
		{
			this.CashBankBookToolStripMenuItem, this.AccountLedgerToolStripMenuItem, this.TrialBalanceToolStripMenuItem3, this.IncomeExpenditureAcToolStripMenuItem, this.BalanceSheetToolStripMenuItem2, this.ScheduleToolStripMenuItem1, this.GroupReceiptPaymentAcToolStripMenuItem, this.ReceiptPaymentAcToolStripMenuItem1, this.ToolStripMenuItem6, this.ToolStripSeparator4,
			this.ReceiptRegiToolStripMenuItem, this.PaymentRegisterToolStripMenuItem, this.ContraRegisterToolStripMenuItem, this.JournalRegisterToolStripMenuItem, this.IncomeExpenditureAcMarathiToolStripMenuItem, this.BalanceSheetMarathiToolStripMenuItem, this.VoucherCheckReportToolStripMenuItem
		});
		this.ToolStripMenuItem3.Name = "ToolStripMenuItem3";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem10 = this.ToolStripMenuItem3;
		size = new System.Drawing.Size(112, 26);
		toolStripMenuItem10.Size = size;
		this.ToolStripMenuItem3.Text = "&Account Report";
		this.CashBankBookToolStripMenuItem.Name = "CashBankBookToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem cashBankBookToolStripMenuItem = this.CashBankBookToolStripMenuItem;
		size = new System.Drawing.Size(295, 22);
		cashBankBookToolStripMenuItem.Size = size;
		this.CashBankBookToolStripMenuItem.Text = "Cash / Bank Book";
		this.AccountLedgerToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.CodeWiseToolStripMenuItem, this.GroupWiseToolStripMenuItem });
		this.AccountLedgerToolStripMenuItem.Name = "AccountLedgerToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem accountLedgerToolStripMenuItem = this.AccountLedgerToolStripMenuItem;
		size = new System.Drawing.Size(295, 22);
		accountLedgerToolStripMenuItem.Size = size;
		this.AccountLedgerToolStripMenuItem.Text = "Account Ledger";
		this.CodeWiseToolStripMenuItem.Name = "CodeWiseToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem codeWiseToolStripMenuItem = this.CodeWiseToolStripMenuItem;
		size = new System.Drawing.Size(144, 22);
		codeWiseToolStripMenuItem.Size = size;
		this.CodeWiseToolStripMenuItem.Text = "CodeWise";
		this.GroupWiseToolStripMenuItem.Name = "GroupWiseToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem groupWiseToolStripMenuItem = this.GroupWiseToolStripMenuItem;
		size = new System.Drawing.Size(144, 22);
		groupWiseToolStripMenuItem.Size = size;
		this.GroupWiseToolStripMenuItem.Text = "GroupWise";
		this.TrialBalanceToolStripMenuItem3.Name = "TrialBalanceToolStripMenuItem3";
		System.Windows.Forms.ToolStripMenuItem trialBalanceToolStripMenuItem = this.TrialBalanceToolStripMenuItem3;
		size = new System.Drawing.Size(295, 22);
		trialBalanceToolStripMenuItem.Size = size;
		this.TrialBalanceToolStripMenuItem3.Text = "Trial Balance";
		this.IncomeExpenditureAcToolStripMenuItem.Name = "IncomeExpenditureAcToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem incomeExpenditureAcToolStripMenuItem = this.IncomeExpenditureAcToolStripMenuItem;
		size = new System.Drawing.Size(295, 22);
		incomeExpenditureAcToolStripMenuItem.Size = size;
		this.IncomeExpenditureAcToolStripMenuItem.Text = "Income && Expenditure A/c.";
		this.BalanceSheetToolStripMenuItem2.Name = "BalanceSheetToolStripMenuItem2";
		System.Windows.Forms.ToolStripMenuItem balanceSheetToolStripMenuItem = this.BalanceSheetToolStripMenuItem2;
		size = new System.Drawing.Size(295, 22);
		balanceSheetToolStripMenuItem.Size = size;
		this.BalanceSheetToolStripMenuItem2.Text = "Balance Sheet";
		this.ScheduleToolStripMenuItem1.Name = "ScheduleToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem scheduleToolStripMenuItem = this.ScheduleToolStripMenuItem1;
		size = new System.Drawing.Size(295, 22);
		scheduleToolStripMenuItem.Size = size;
		this.ScheduleToolStripMenuItem1.Text = "Schedule";
		this.GroupReceiptPaymentAcToolStripMenuItem.Name = "GroupReceiptPaymentAcToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem groupReceiptPaymentAcToolStripMenuItem = this.GroupReceiptPaymentAcToolStripMenuItem;
		size = new System.Drawing.Size(295, 22);
		groupReceiptPaymentAcToolStripMenuItem.Size = size;
		this.GroupReceiptPaymentAcToolStripMenuItem.Text = "Receipt && Payment A/c. - Groupwise";
		this.ReceiptPaymentAcToolStripMenuItem1.Name = "ReceiptPaymentAcToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem receiptPaymentAcToolStripMenuItem = this.ReceiptPaymentAcToolStripMenuItem1;
		size = new System.Drawing.Size(295, 22);
		receiptPaymentAcToolStripMenuItem.Size = size;
		this.ReceiptPaymentAcToolStripMenuItem1.Text = "Receipt && Payment A/c. - Accoutwise";
		this.ToolStripMenuItem6.Name = "ToolStripMenuItem6";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem11 = this.ToolStripMenuItem6;
		size = new System.Drawing.Size(295, 22);
		toolStripMenuItem11.Size = size;
		this.ToolStripMenuItem6.Text = "Monthly Report";
		this.ToolStripSeparator4.Name = "ToolStripSeparator4";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator9 = this.ToolStripSeparator4;
		size = new System.Drawing.Size(292, 6);
		toolStripSeparator9.Size = size;
		this.ReceiptRegiToolStripMenuItem.Name = "ReceiptRegiToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem receiptRegiToolStripMenuItem = this.ReceiptRegiToolStripMenuItem;
		size = new System.Drawing.Size(295, 22);
		receiptRegiToolStripMenuItem.Size = size;
		this.ReceiptRegiToolStripMenuItem.Text = "Receipt Register";
		this.PaymentRegisterToolStripMenuItem.Name = "PaymentRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem paymentRegisterToolStripMenuItem = this.PaymentRegisterToolStripMenuItem;
		size = new System.Drawing.Size(295, 22);
		paymentRegisterToolStripMenuItem.Size = size;
		this.PaymentRegisterToolStripMenuItem.Text = "Payment Register";
		this.ContraRegisterToolStripMenuItem.Name = "ContraRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem contraRegisterToolStripMenuItem = this.ContraRegisterToolStripMenuItem;
		size = new System.Drawing.Size(295, 22);
		contraRegisterToolStripMenuItem.Size = size;
		this.ContraRegisterToolStripMenuItem.Text = "Contra Register";
		this.JournalRegisterToolStripMenuItem.Name = "JournalRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem journalRegisterToolStripMenuItem = this.JournalRegisterToolStripMenuItem;
		size = new System.Drawing.Size(295, 22);
		journalRegisterToolStripMenuItem.Size = size;
		this.JournalRegisterToolStripMenuItem.Text = "Journal Register";
		this.IncomeExpenditureAcMarathiToolStripMenuItem.Name = "IncomeExpenditureAcMarathiToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem incomeExpenditureAcMarathiToolStripMenuItem = this.IncomeExpenditureAcMarathiToolStripMenuItem;
		size = new System.Drawing.Size(295, 22);
		incomeExpenditureAcMarathiToolStripMenuItem.Size = size;
		this.IncomeExpenditureAcMarathiToolStripMenuItem.Text = "Income && Expenditure A/c. - Marathi";
		this.BalanceSheetMarathiToolStripMenuItem.Name = "BalanceSheetMarathiToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem balanceSheetMarathiToolStripMenuItem = this.BalanceSheetMarathiToolStripMenuItem;
		size = new System.Drawing.Size(295, 22);
		balanceSheetMarathiToolStripMenuItem.Size = size;
		this.BalanceSheetMarathiToolStripMenuItem.Text = "Balance Sheet - Marathi";
		this.VoucherCheckReportToolStripMenuItem.Name = "VoucherCheckReportToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem voucherCheckReportToolStripMenuItem = this.VoucherCheckReportToolStripMenuItem;
		size = new System.Drawing.Size(295, 22);
		voucherCheckReportToolStripMenuItem.Size = size;
		this.VoucherCheckReportToolStripMenuItem.Text = "Voucher Check Report";
		this.ToolStripMenuItem5.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[6] { this.ReceiptVoucherToolStripMenuItem1, this.PaymentVoucherToolStripMenuItem1, this.ContraVoucherToolStripMenuItem1, this.JournalVoucherToolStripMenuItem, this.BooksOfAccountToolStripMenuItem, this.WhatsNewIn202425ToolStripMenuItem });
		this.ToolStripMenuItem5.Name = "ToolStripMenuItem5";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem12 = this.ToolStripMenuItem5;
		size = new System.Drawing.Size(124, 26);
		toolStripMenuItem12.Size = size;
		this.ToolStripMenuItem5.Text = "A&dditional Report";
		this.ReceiptVoucherToolStripMenuItem1.Name = "ReceiptVoucherToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem receiptVoucherToolStripMenuItem = this.ReceiptVoucherToolStripMenuItem1;
		size = new System.Drawing.Size(205, 22);
		receiptVoucherToolStripMenuItem.Size = size;
		this.ReceiptVoucherToolStripMenuItem1.Text = "Receipt Voucher";
		this.PaymentVoucherToolStripMenuItem1.Name = "PaymentVoucherToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem paymentVoucherToolStripMenuItem = this.PaymentVoucherToolStripMenuItem1;
		size = new System.Drawing.Size(205, 22);
		paymentVoucherToolStripMenuItem.Size = size;
		this.PaymentVoucherToolStripMenuItem1.Text = "Payment Voucher";
		this.ContraVoucherToolStripMenuItem1.Name = "ContraVoucherToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem contraVoucherToolStripMenuItem = this.ContraVoucherToolStripMenuItem1;
		size = new System.Drawing.Size(205, 22);
		contraVoucherToolStripMenuItem.Size = size;
		this.ContraVoucherToolStripMenuItem1.Text = "Contra Voucher";
		this.JournalVoucherToolStripMenuItem.Name = "JournalVoucherToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem journalVoucherToolStripMenuItem = this.JournalVoucherToolStripMenuItem;
		size = new System.Drawing.Size(205, 22);
		journalVoucherToolStripMenuItem.Size = size;
		this.JournalVoucherToolStripMenuItem.Text = "Journal Voucher";
		this.BooksOfAccountToolStripMenuItem.Name = "BooksOfAccountToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem booksOfAccountToolStripMenuItem = this.BooksOfAccountToolStripMenuItem;
		size = new System.Drawing.Size(205, 22);
		booksOfAccountToolStripMenuItem.Size = size;
		this.BooksOfAccountToolStripMenuItem.Text = "Mauli Report";
		this.WhatsNewIn202425ToolStripMenuItem.Name = "WhatsNewIn202425ToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem whatsNewIn202425ToolStripMenuItem = this.WhatsNewIn202425ToolStripMenuItem;
		size = new System.Drawing.Size(205, 22);
		whatsNewIn202425ToolStripMenuItem.Size = size;
		this.WhatsNewIn202425ToolStripMenuItem.Text = "Whats New in 2024.25";
		this.UtilityToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[23]
		{
			this.ZerowiseToolStripMenuItem, this.CalculateToolStripMenuItem, this.ToolStripMenuItem18, this.EmailToolStripMenuItem, this.DayWiseInterestCalculateToolStripMenuItem, this.BillSettingToolStripMenuItem, this.TranferToolStripMenuItem, this.RenumberToolStripMenuItem, this.BillMasterToolStripMenuItem, this.YearBfToolStripMenuItem,
			this.IToolStripMenuItem, this.ExportTestToolStripMenuItem, this.EmailSettingToolStripMenuItem, this.ToolStripMenuItem19, this.DefultGroupSettingToolStripMenuItem, this.RebuildToolStripMenuItem, this.CheckDifferenceToolStripMenuItem, this.YearCfToolStripMenuItem, this.NewTtanTypeToolStripMenuItem, this.ChangeYearToolStripMenuItem,
			this.CaclulatorToolStripMenuItem, this.GSTCalculateToolStripMenuItem, this.ToolStripMenuItem16
		});
		this.UtilityToolStripMenuItem.Name = "UtilityToolStripMenuItem";
		this.UtilityToolStripMenuItem.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.ToolStripMenuItem utilityToolStripMenuItem = this.UtilityToolStripMenuItem;
		size = new System.Drawing.Size(52, 26);
		utilityToolStripMenuItem.Size = size;
		this.UtilityToolStripMenuItem.Text = "&Utility";
		this.ZerowiseToolStripMenuItem.Name = "ZerowiseToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem zerowiseToolStripMenuItem = this.ZerowiseToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		zerowiseToolStripMenuItem.Size = size;
		this.ZerowiseToolStripMenuItem.Text = "Interest Zerowise";
		this.CalculateToolStripMenuItem.Name = "CalculateToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem calculateToolStripMenuItem = this.CalculateToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		calculateToolStripMenuItem.Size = size;
		this.CalculateToolStripMenuItem.Text = "Interest Calculate";
		this.ToolStripMenuItem18.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[8] { this.BillFormatToolStripMenuItem, this.ReceiptToolStripMenuItem2, this.MemberAccountToolStripMenuItem2, this.MemberRegisterToolStripMenuItem1, this.OutstandingReminderToolStripMenuItem, this.MessageToolStripMenuItem, this.BalanceConfirmationLetterToolStripMenuItem, this.MessageWithPdfToolStripMenuItem1 });
		this.ToolStripMenuItem18.Enabled = false;
		this.ToolStripMenuItem18.Name = "ToolStripMenuItem18";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem13 = this.ToolStripMenuItem18;
		size = new System.Drawing.Size(237, 22);
		toolStripMenuItem13.Size = size;
		this.ToolStripMenuItem18.Text = "Send Whatsup";
		this.BillFormatToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.HalfPageVerticalMarathiToolStripMenuItem2 });
		this.BillFormatToolStripMenuItem.Enabled = false;
		this.BillFormatToolStripMenuItem.Name = "BillFormatToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem billFormatToolStripMenuItem = this.BillFormatToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		billFormatToolStripMenuItem.Size = size;
		this.BillFormatToolStripMenuItem.Text = "Bill Format";
		this.HalfPageVerticalMarathiToolStripMenuItem2.Enabled = false;
		this.HalfPageVerticalMarathiToolStripMenuItem2.Name = "HalfPageVerticalMarathiToolStripMenuItem2";
		System.Windows.Forms.ToolStripMenuItem halfPageVerticalMarathiToolStripMenuItem = this.HalfPageVerticalMarathiToolStripMenuItem2;
		size = new System.Drawing.Size(264, 22);
		halfPageVerticalMarathiToolStripMenuItem.Size = size;
		this.HalfPageVerticalMarathiToolStripMenuItem2.Text = "11. Half Page - vertical (Marathi)";
		this.HalfPageVerticalMarathiToolStripMenuItem2.Visible = false;
		this.ReceiptToolStripMenuItem2.Enabled = false;
		this.ReceiptToolStripMenuItem2.Name = "ReceiptToolStripMenuItem2";
		System.Windows.Forms.ToolStripMenuItem receiptToolStripMenuItem3 = this.ReceiptToolStripMenuItem2;
		size = new System.Drawing.Size(239, 22);
		receiptToolStripMenuItem3.Size = size;
		this.ReceiptToolStripMenuItem2.Text = "Receipt";
		this.MemberAccountToolStripMenuItem2.Enabled = false;
		this.MemberAccountToolStripMenuItem2.Name = "MemberAccountToolStripMenuItem2";
		System.Windows.Forms.ToolStripMenuItem memberAccountToolStripMenuItem2 = this.MemberAccountToolStripMenuItem2;
		size = new System.Drawing.Size(239, 22);
		memberAccountToolStripMenuItem2.Size = size;
		this.MemberAccountToolStripMenuItem2.Text = "Member Account";
		this.MemberRegisterToolStripMenuItem1.Enabled = false;
		this.MemberRegisterToolStripMenuItem1.Name = "MemberRegisterToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem memberRegisterToolStripMenuItem = this.MemberRegisterToolStripMenuItem1;
		size = new System.Drawing.Size(239, 22);
		memberRegisterToolStripMenuItem.Size = size;
		this.MemberRegisterToolStripMenuItem1.Text = "Member Register";
		this.OutstandingReminderToolStripMenuItem.Enabled = false;
		this.OutstandingReminderToolStripMenuItem.Name = "OutstandingReminderToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem outstandingReminderToolStripMenuItem = this.OutstandingReminderToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		outstandingReminderToolStripMenuItem.Size = size;
		this.OutstandingReminderToolStripMenuItem.Text = "Outstanding Reminder";
		this.MessageToolStripMenuItem.Enabled = false;
		this.MessageToolStripMenuItem.Name = "MessageToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem messageToolStripMenuItem = this.MessageToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		messageToolStripMenuItem.Size = size;
		this.MessageToolStripMenuItem.Text = "Message";
		this.BalanceConfirmationLetterToolStripMenuItem.Enabled = false;
		this.BalanceConfirmationLetterToolStripMenuItem.Name = "BalanceConfirmationLetterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem balanceConfirmationLetterToolStripMenuItem = this.BalanceConfirmationLetterToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		balanceConfirmationLetterToolStripMenuItem.Size = size;
		this.BalanceConfirmationLetterToolStripMenuItem.Text = "Balance Confirmation Letter";
		this.MessageWithPdfToolStripMenuItem1.Enabled = false;
		this.MessageWithPdfToolStripMenuItem1.Name = "MessageWithPdfToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem messageWithPdfToolStripMenuItem = this.MessageWithPdfToolStripMenuItem1;
		size = new System.Drawing.Size(239, 22);
		messageWithPdfToolStripMenuItem.Size = size;
		this.MessageWithPdfToolStripMenuItem1.Text = "Message with Pdf";
		this.EmailToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[9] { this.BillToolStripMenuItem, this.ReceiptToolStripMenuItem1, this.MemberAccountToolStripMenuItem1, this.MemberRegisterToolStripMenuItem, this.OutstandingListToolStripMenuItem1, this.OutstandingLetterToolStripMenuItem, this.WithoutAttachmentToolStripMenuItem, this.MemberConfirmationToolStripMenuItem, this.MessageWithPdfToolStripMenuItem });
		this.EmailToolStripMenuItem.Name = "EmailToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem emailToolStripMenuItem = this.EmailToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		emailToolStripMenuItem.Size = size;
		this.EmailToolStripMenuItem.Text = "Send Email";
		this.BillToolStripMenuItem.Name = "BillToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem billToolStripMenuItem2 = this.BillToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		billToolStripMenuItem2.Size = size;
		this.BillToolStripMenuItem.Text = "Bill Format";
		this.ReceiptToolStripMenuItem1.Name = "ReceiptToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem receiptToolStripMenuItem4 = this.ReceiptToolStripMenuItem1;
		size = new System.Drawing.Size(239, 22);
		receiptToolStripMenuItem4.Size = size;
		this.ReceiptToolStripMenuItem1.Text = "Receipt";
		this.MemberAccountToolStripMenuItem1.Name = "MemberAccountToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem memberAccountToolStripMenuItem3 = this.MemberAccountToolStripMenuItem1;
		size = new System.Drawing.Size(239, 22);
		memberAccountToolStripMenuItem3.Size = size;
		this.MemberAccountToolStripMenuItem1.Text = "Member Account";
		this.MemberRegisterToolStripMenuItem.Name = "MemberRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem memberRegisterToolStripMenuItem2 = this.MemberRegisterToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		memberRegisterToolStripMenuItem2.Size = size;
		this.MemberRegisterToolStripMenuItem.Text = "Member Register";
		this.OutstandingListToolStripMenuItem1.Name = "OutstandingListToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem outstandingListToolStripMenuItem2 = this.OutstandingListToolStripMenuItem1;
		size = new System.Drawing.Size(239, 22);
		outstandingListToolStripMenuItem2.Size = size;
		this.OutstandingListToolStripMenuItem1.Text = "Outstanding Reminder";
		this.OutstandingLetterToolStripMenuItem.Name = "OutstandingLetterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem outstandingLetterToolStripMenuItem = this.OutstandingLetterToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		outstandingLetterToolStripMenuItem.Size = size;
		this.OutstandingLetterToolStripMenuItem.Text = "Outstanding Letter";
		this.WithoutAttachmentToolStripMenuItem.Name = "WithoutAttachmentToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem withoutAttachmentToolStripMenuItem = this.WithoutAttachmentToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		withoutAttachmentToolStripMenuItem.Size = size;
		this.WithoutAttachmentToolStripMenuItem.Text = "Message";
		this.MemberConfirmationToolStripMenuItem.Name = "MemberConfirmationToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem memberConfirmationToolStripMenuItem = this.MemberConfirmationToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		memberConfirmationToolStripMenuItem.Size = size;
		this.MemberConfirmationToolStripMenuItem.Text = "Balance Confirmation Letter";
		this.MessageWithPdfToolStripMenuItem.Name = "MessageWithPdfToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem messageWithPdfToolStripMenuItem2 = this.MessageWithPdfToolStripMenuItem;
		size = new System.Drawing.Size(239, 22);
		messageWithPdfToolStripMenuItem2.Size = size;
		this.MessageWithPdfToolStripMenuItem.Text = "Message with Pdf";
		this.DayWiseInterestCalculateToolStripMenuItem.Name = "DayWiseInterestCalculateToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem dayWiseInterestCalculateToolStripMenuItem = this.DayWiseInterestCalculateToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		dayWiseInterestCalculateToolStripMenuItem.Size = size;
		this.DayWiseInterestCalculateToolStripMenuItem.Text = "DayWise Interest Calculate";
		this.BillSettingToolStripMenuItem.Name = "BillSettingToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem billSettingToolStripMenuItem = this.BillSettingToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		billSettingToolStripMenuItem.Size = size;
		this.BillSettingToolStripMenuItem.Text = "Bill Setting";
		this.TranferToolStripMenuItem.Name = "TranferToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem tranferToolStripMenuItem = this.TranferToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		tranferToolStripMenuItem.Size = size;
		this.TranferToolStripMenuItem.Text = "Tranfer";
		this.RenumberToolStripMenuItem.Name = "RenumberToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem renumberToolStripMenuItem = this.RenumberToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		renumberToolStripMenuItem.Size = size;
		this.RenumberToolStripMenuItem.Text = "Renumber";
		this.BillMasterToolStripMenuItem.Name = "BillMasterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem billMasterToolStripMenuItem = this.BillMasterToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		billMasterToolStripMenuItem.Size = size;
		this.BillMasterToolStripMenuItem.Text = "Bill Master";
		this.YearBfToolStripMenuItem.Name = "YearBfToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem yearBfToolStripMenuItem = this.YearBfToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		yearBfToolStripMenuItem.Size = size;
		this.YearBfToolStripMenuItem.Text = "Last Year B/f";
		this.IToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[9] { this.GroupAccountMasterFromOtherSoceityToolStripMenuItem, this.BankListFromOtherSocietyToolStripMenuItem, this.PersonListFromOtherSocietyToolStripMenuItem, this.ToolStripMenuItem12, this.MemberMasterFromExcelToolStripMenuItem, this.MemberReceiptFromExcelToolStripMenuItem, this.PaymentFromExcelToolStripMenuItem, this.ReceiptFromExcelToolStripMenuItem, this.BooksOfAccountTableFromOtherSocietyToolStripMenuItem });
		this.IToolStripMenuItem.Name = "IToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem iToolStripMenuItem = this.IToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		iToolStripMenuItem.Size = size;
		this.IToolStripMenuItem.Text = "Import Master Data";
		this.GroupAccountMasterFromOtherSoceityToolStripMenuItem.Name = "GroupAccountMasterFromOtherSoceityToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem groupAccountMasterFromOtherSoceityToolStripMenuItem = this.GroupAccountMasterFromOtherSoceityToolStripMenuItem;
		size = new System.Drawing.Size(332, 22);
		groupAccountMasterFromOtherSoceityToolStripMenuItem.Size = size;
		this.GroupAccountMasterFromOtherSoceityToolStripMenuItem.Text = "Group && Account Master from Other Soceity";
		this.BankListFromOtherSocietyToolStripMenuItem.Name = "BankListFromOtherSocietyToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem bankListFromOtherSocietyToolStripMenuItem = this.BankListFromOtherSocietyToolStripMenuItem;
		size = new System.Drawing.Size(332, 22);
		bankListFromOtherSocietyToolStripMenuItem.Size = size;
		this.BankListFromOtherSocietyToolStripMenuItem.Text = "Bank List from Other Society";
		this.PersonListFromOtherSocietyToolStripMenuItem.Name = "PersonListFromOtherSocietyToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem personListFromOtherSocietyToolStripMenuItem = this.PersonListFromOtherSocietyToolStripMenuItem;
		size = new System.Drawing.Size(332, 22);
		personListFromOtherSocietyToolStripMenuItem.Size = size;
		this.PersonListFromOtherSocietyToolStripMenuItem.Text = "Person List from Other Society";
		this.ToolStripMenuItem12.Name = "ToolStripMenuItem12";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem14 = this.ToolStripMenuItem12;
		size = new System.Drawing.Size(332, 22);
		toolStripMenuItem14.Size = size;
		this.ToolStripMenuItem12.Text = "Particular List from Other Society";
		this.MemberMasterFromExcelToolStripMenuItem.Name = "MemberMasterFromExcelToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem memberMasterFromExcelToolStripMenuItem = this.MemberMasterFromExcelToolStripMenuItem;
		size = new System.Drawing.Size(332, 22);
		memberMasterFromExcelToolStripMenuItem.Size = size;
		this.MemberMasterFromExcelToolStripMenuItem.Text = "Member Master from Excel";
		this.MemberReceiptFromExcelToolStripMenuItem.Name = "MemberReceiptFromExcelToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem memberReceiptFromExcelToolStripMenuItem = this.MemberReceiptFromExcelToolStripMenuItem;
		size = new System.Drawing.Size(332, 22);
		memberReceiptFromExcelToolStripMenuItem.Size = size;
		this.MemberReceiptFromExcelToolStripMenuItem.Text = "Member Receipt from Excel";
		this.PaymentFromExcelToolStripMenuItem.Name = "PaymentFromExcelToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem paymentFromExcelToolStripMenuItem = this.PaymentFromExcelToolStripMenuItem;
		size = new System.Drawing.Size(332, 22);
		paymentFromExcelToolStripMenuItem.Size = size;
		this.PaymentFromExcelToolStripMenuItem.Text = "Payment From Excel";
		this.ReceiptFromExcelToolStripMenuItem.Name = "ReceiptFromExcelToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem receiptFromExcelToolStripMenuItem = this.ReceiptFromExcelToolStripMenuItem;
		size = new System.Drawing.Size(332, 22);
		receiptFromExcelToolStripMenuItem.Size = size;
		this.ReceiptFromExcelToolStripMenuItem.Text = "Receipt (Other than Member) From Excel";
		this.BooksOfAccountTableFromOtherSocietyToolStripMenuItem.Name = "BooksOfAccountTableFromOtherSocietyToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem booksOfAccountTableFromOtherSocietyToolStripMenuItem = this.BooksOfAccountTableFromOtherSocietyToolStripMenuItem;
		size = new System.Drawing.Size(332, 22);
		booksOfAccountTableFromOtherSocietyToolStripMenuItem.Size = size;
		this.BooksOfAccountTableFromOtherSocietyToolStripMenuItem.Text = "Books of Account Table from Other Society";
		this.ExportTestToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.ListToolStripMenuItem, this.FormToolStripMenuItem });
		this.ExportTestToolStripMenuItem.Name = "ExportTestToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem exportTestToolStripMenuItem = this.ExportTestToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		exportTestToolStripMenuItem.Size = size;
		this.ExportTestToolStripMenuItem.Text = "Export Member Master";
		this.ListToolStripMenuItem.Name = "ListToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem listToolStripMenuItem = this.ListToolStripMenuItem;
		size = new System.Drawing.Size(107, 22);
		listToolStripMenuItem.Size = size;
		this.ListToolStripMenuItem.Text = "List";
		this.FormToolStripMenuItem.Name = "FormToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem formToolStripMenuItem = this.FormToolStripMenuItem;
		size = new System.Drawing.Size(107, 22);
		formToolStripMenuItem.Size = size;
		this.FormToolStripMenuItem.Text = "Form";
		this.EmailSettingToolStripMenuItem.Name = "EmailSettingToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem emailSettingToolStripMenuItem = this.EmailSettingToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		emailSettingToolStripMenuItem.Size = size;
		this.EmailSettingToolStripMenuItem.Text = "Email Setting";
		this.ToolStripMenuItem19.Enabled = false;
		this.ToolStripMenuItem19.Name = "ToolStripMenuItem19";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem15 = this.ToolStripMenuItem19;
		size = new System.Drawing.Size(237, 22);
		toolStripMenuItem15.Size = size;
		this.ToolStripMenuItem19.Text = "Whatsup Setting";
		this.DefultGroupSettingToolStripMenuItem.Name = "DefultGroupSettingToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem defultGroupSettingToolStripMenuItem = this.DefultGroupSettingToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		defultGroupSettingToolStripMenuItem.Size = size;
		this.DefultGroupSettingToolStripMenuItem.Text = "Defult Group Setting";
		this.RebuildToolStripMenuItem.Name = "RebuildToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem rebuildToolStripMenuItem = this.RebuildToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		rebuildToolStripMenuItem.Size = size;
		this.RebuildToolStripMenuItem.Text = "Rebuild";
		this.CheckDifferenceToolStripMenuItem.Name = "CheckDifferenceToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem checkDifferenceToolStripMenuItem = this.CheckDifferenceToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		checkDifferenceToolStripMenuItem.Size = size;
		this.CheckDifferenceToolStripMenuItem.Text = "Check Difference";
		this.YearCfToolStripMenuItem.Name = "YearCfToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem yearCfToolStripMenuItem = this.YearCfToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		yearCfToolStripMenuItem.Size = size;
		this.YearCfToolStripMenuItem.Text = "New Year C/f ";
		this.NewTtanTypeToolStripMenuItem.Name = "NewTtanTypeToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem newTtanTypeToolStripMenuItem = this.NewTtanTypeToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		newTtanTypeToolStripMenuItem.Size = size;
		this.NewTtanTypeToolStripMenuItem.Text = "New Ttan Type";
		this.ChangeYearToolStripMenuItem.Name = "ChangeYearToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem changeYearToolStripMenuItem = this.ChangeYearToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		changeYearToolStripMenuItem.Size = size;
		this.ChangeYearToolStripMenuItem.Text = "Select Year";
		this.CaclulatorToolStripMenuItem.Name = "CaclulatorToolStripMenuItem";
		this.CaclulatorToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.C | System.Windows.Forms.Keys.Alt;
		System.Windows.Forms.ToolStripMenuItem caclulatorToolStripMenuItem = this.CaclulatorToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		caclulatorToolStripMenuItem.Size = size;
		this.CaclulatorToolStripMenuItem.Text = "Calculator";
		this.GSTCalculateToolStripMenuItem.Name = "GSTCalculateToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem gSTCalculateToolStripMenuItem = this.GSTCalculateToolStripMenuItem;
		size = new System.Drawing.Size(237, 22);
		gSTCalculateToolStripMenuItem.Size = size;
		this.GSTCalculateToolStripMenuItem.Text = "GST Calculate";
		this.ToolStripMenuItem16.Name = "ToolStripMenuItem16";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem16 = this.ToolStripMenuItem16;
		size = new System.Drawing.Size(237, 22);
		toolStripMenuItem16.Size = size;
		this.ToolStripMenuItem16.Text = "Year Extension";
		this.ExitToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.VendorToolStripMenuItem, this.ServantToolStripMenuItem, this.FToolStripMenuItem, this.CommitteeMasterToolStripMenuItem, this.OtherInfoToolStripMenuItem });
		this.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem = this.ExitToolStripMenuItem;
		size = new System.Drawing.Size(96, 26);
		exitToolStripMenuItem.Size = size;
		this.ExitToolStripMenuItem.Text = "&Other Master";
		this.VendorToolStripMenuItem.Name = "VendorToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem vendorToolStripMenuItem = this.VendorToolStripMenuItem;
		size = new System.Drawing.Size(184, 22);
		vendorToolStripMenuItem.Size = size;
		this.VendorToolStripMenuItem.Text = "Vendor";
		this.ServantToolStripMenuItem.Name = "ServantToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem servantToolStripMenuItem = this.ServantToolStripMenuItem;
		size = new System.Drawing.Size(184, 22);
		servantToolStripMenuItem.Size = size;
		this.ServantToolStripMenuItem.Text = "Servant";
		this.FToolStripMenuItem.Name = "FToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem fToolStripMenuItem = this.FToolStripMenuItem;
		size = new System.Drawing.Size(184, 22);
		fToolStripMenuItem.Size = size;
		this.FToolStripMenuItem.Text = "Fixed Deposit";
		this.CommitteeMasterToolStripMenuItem.Name = "CommitteeMasterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem committeeMasterToolStripMenuItem = this.CommitteeMasterToolStripMenuItem;
		size = new System.Drawing.Size(184, 22);
		committeeMasterToolStripMenuItem.Size = size;
		this.CommitteeMasterToolStripMenuItem.Text = "Committee Master";
		this.OtherInfoToolStripMenuItem.Name = "OtherInfoToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem otherInfoToolStripMenuItem = this.OtherInfoToolStripMenuItem;
		size = new System.Drawing.Size(184, 22);
		otherInfoToolStripMenuItem.Size = size;
		this.OtherInfoToolStripMenuItem.Text = "Other Info";
		this.StatutoryToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[27]
		{
			this.SocietyStatMasterToolStripMenuItem, this.MasterToolStripMenuItem1, this.ToolStripMenuItem9, this.ToolStripSeparator13, this.JRegisterToolStripMenuItem, this.ShareRegisterToolStripMenuItem, this.IRegisterToolStripMenuItem, this.IRegisterToolStripMenuItem1, this.ToolStripSeparator14, this.PropertyRegisterToolStripMenuItem,
			this.SinkingFundLedgerToolStripMenuItem, this.InvestmentRegisterToolStripMenuItem, this.ToolStripSeparator15, this.AuditFormNo28ToolStripMenuItem, this.AuditFormNo1ToolStripMenuItem, this.AuditGeneralRemarkToolStripMenuItem, this.AuditOFormToolStripMenuItem, this.ToolStripSeparator16, this.ByeLawsToolStripMenuItem, this.MultiJRegisterToolStripMenuItem,
			this.ShareRegisterMultiUpdateToolStripMenuItem, this.IRegisterMulitUpdateToolStripMenuItem, this.TransferFlatToolStripMenuItem, this.ToolStripSeparator18, this.MemberListToolStripMenuItem, this.ElectionListToolStripMenuItem, this.ToolStripMenuItem11
		});
		this.StatutoryToolStripMenuItem.Name = "StatutoryToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem statutoryToolStripMenuItem = this.StatutoryToolStripMenuItem;
		size = new System.Drawing.Size(72, 26);
		statutoryToolStripMenuItem.Size = size;
		this.StatutoryToolStripMenuItem.Text = "&Statutory";
		this.StatutoryToolStripMenuItem.Visible = false;
		this.SocietyStatMasterToolStripMenuItem.Name = "SocietyStatMasterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem societyStatMasterToolStripMenuItem = this.SocietyStatMasterToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		societyStatMasterToolStripMenuItem.Size = size;
		this.SocietyStatMasterToolStripMenuItem.Text = "Society Stat Master";
		this.MasterToolStripMenuItem1.Name = "MasterToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem masterToolStripMenuItem4 = this.MasterToolStripMenuItem1;
		size = new System.Drawing.Size(252, 22);
		masterToolStripMenuItem4.Size = size;
		this.MasterToolStripMenuItem1.Text = "Member Stat Master";
		this.ToolStripMenuItem9.Name = "ToolStripMenuItem9";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem17 = this.ToolStripMenuItem9;
		size = new System.Drawing.Size(252, 22);
		toolStripMenuItem17.Size = size;
		this.ToolStripMenuItem9.Text = "Import Master from Account";
		this.ToolStripSeparator13.Name = "ToolStripSeparator13";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator10 = this.ToolStripSeparator13;
		size = new System.Drawing.Size(249, 6);
		toolStripSeparator10.Size = size;
		this.JRegisterToolStripMenuItem.Name = "JRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem jRegisterToolStripMenuItem = this.JRegisterToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		jRegisterToolStripMenuItem.Size = size;
		this.JRegisterToolStripMenuItem.Text = "J Register";
		this.ShareRegisterToolStripMenuItem.Name = "ShareRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem shareRegisterToolStripMenuItem = this.ShareRegisterToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		shareRegisterToolStripMenuItem.Size = size;
		this.ShareRegisterToolStripMenuItem.Text = "Share Register";
		this.IRegisterToolStripMenuItem.Name = "IRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem iRegisterToolStripMenuItem = this.IRegisterToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		iRegisterToolStripMenuItem.Size = size;
		this.IRegisterToolStripMenuItem.Text = "Nomination Register";
		this.IRegisterToolStripMenuItem1.Name = "IRegisterToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem iRegisterToolStripMenuItem2 = this.IRegisterToolStripMenuItem1;
		size = new System.Drawing.Size(252, 22);
		iRegisterToolStripMenuItem2.Size = size;
		this.IRegisterToolStripMenuItem1.Text = "I Register";
		this.ToolStripSeparator14.Name = "ToolStripSeparator14";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator11 = this.ToolStripSeparator14;
		size = new System.Drawing.Size(249, 6);
		toolStripSeparator11.Size = size;
		this.PropertyRegisterToolStripMenuItem.Name = "PropertyRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem propertyRegisterToolStripMenuItem = this.PropertyRegisterToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		propertyRegisterToolStripMenuItem.Size = size;
		this.PropertyRegisterToolStripMenuItem.Text = "Property Register";
		this.SinkingFundLedgerToolStripMenuItem.Name = "SinkingFundLedgerToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem sinkingFundLedgerToolStripMenuItem = this.SinkingFundLedgerToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		sinkingFundLedgerToolStripMenuItem.Size = size;
		this.SinkingFundLedgerToolStripMenuItem.Text = "Sinking Fund Ledger";
		this.InvestmentRegisterToolStripMenuItem.Name = "InvestmentRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem investmentRegisterToolStripMenuItem = this.InvestmentRegisterToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		investmentRegisterToolStripMenuItem.Size = size;
		this.InvestmentRegisterToolStripMenuItem.Text = "Investment Register";
		this.ToolStripSeparator15.Name = "ToolStripSeparator15";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator12 = this.ToolStripSeparator15;
		size = new System.Drawing.Size(249, 6);
		toolStripSeparator12.Size = size;
		this.AuditFormNo28ToolStripMenuItem.Name = "AuditFormNo28ToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem auditFormNo28ToolStripMenuItem = this.AuditFormNo28ToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		auditFormNo28ToolStripMenuItem.Size = size;
		this.AuditFormNo28ToolStripMenuItem.Text = "Audit Form No.28";
		this.AuditFormNo1ToolStripMenuItem.Name = "AuditFormNo1ToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem auditFormNo1ToolStripMenuItem = this.AuditFormNo1ToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		auditFormNo1ToolStripMenuItem.Size = size;
		this.AuditFormNo1ToolStripMenuItem.Text = "Audit Form No. 1";
		this.AuditGeneralRemarkToolStripMenuItem.Name = "AuditGeneralRemarkToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem auditGeneralRemarkToolStripMenuItem = this.AuditGeneralRemarkToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		auditGeneralRemarkToolStripMenuItem.Size = size;
		this.AuditGeneralRemarkToolStripMenuItem.Text = "Audit General Remark";
		this.AuditOFormToolStripMenuItem.Name = "AuditOFormToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem auditOFormToolStripMenuItem = this.AuditOFormToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		auditOFormToolStripMenuItem.Size = size;
		this.AuditOFormToolStripMenuItem.Text = "Audit Rectification \"O\" Form";
		this.ToolStripSeparator16.Name = "ToolStripSeparator16";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator13 = this.ToolStripSeparator16;
		size = new System.Drawing.Size(249, 6);
		toolStripSeparator13.Size = size;
		this.ByeLawsToolStripMenuItem.Name = "ByeLawsToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem byeLawsToolStripMenuItem = this.ByeLawsToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		byeLawsToolStripMenuItem.Size = size;
		this.ByeLawsToolStripMenuItem.Text = "Bye Laws";
		this.MultiJRegisterToolStripMenuItem.Name = "MultiJRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem multiJRegisterToolStripMenuItem = this.MultiJRegisterToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		multiJRegisterToolStripMenuItem.Size = size;
		this.MultiJRegisterToolStripMenuItem.Text = "J Register (Multi Update)";
		this.ShareRegisterMultiUpdateToolStripMenuItem.Name = "ShareRegisterMultiUpdateToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem shareRegisterMultiUpdateToolStripMenuItem = this.ShareRegisterMultiUpdateToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		shareRegisterMultiUpdateToolStripMenuItem.Size = size;
		this.ShareRegisterMultiUpdateToolStripMenuItem.Text = "Share Register (Multi Update)";
		this.IRegisterMulitUpdateToolStripMenuItem.Name = "IRegisterMulitUpdateToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem iRegisterMulitUpdateToolStripMenuItem = this.IRegisterMulitUpdateToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		iRegisterMulitUpdateToolStripMenuItem.Size = size;
		this.IRegisterMulitUpdateToolStripMenuItem.Text = "I Register (Mulit Update)";
		this.TransferFlatToolStripMenuItem.Name = "TransferFlatToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem transferFlatToolStripMenuItem = this.TransferFlatToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		transferFlatToolStripMenuItem.Size = size;
		this.TransferFlatToolStripMenuItem.Text = "Transfer Flat";
		this.ToolStripSeparator18.Name = "ToolStripSeparator18";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator14 = this.ToolStripSeparator18;
		size = new System.Drawing.Size(249, 6);
		toolStripSeparator14.Size = size;
		this.MemberListToolStripMenuItem.Name = "MemberListToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem memberListToolStripMenuItem = this.MemberListToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		memberListToolStripMenuItem.Size = size;
		this.MemberListToolStripMenuItem.Text = "Member List";
		this.ElectionListToolStripMenuItem.Name = "ElectionListToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem electionListToolStripMenuItem = this.ElectionListToolStripMenuItem;
		size = new System.Drawing.Size(252, 22);
		electionListToolStripMenuItem.Size = size;
		this.ElectionListToolStripMenuItem.Text = "Election List";
		this.ToolStripMenuItem11.Name = "ToolStripMenuItem11";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem18 = this.ToolStripMenuItem11;
		size = new System.Drawing.Size(252, 22);
		toolStripMenuItem18.Size = size;
		this.ToolStripMenuItem11.Text = "Transfer List";
		this.CalculatorToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[13]
		{
			this.JRegisterToolStripMenuItem1, this.ShareRegisterToolStripMenuItem1, this.NominationRegisterToolStripMenuItem, this.IRegisterToolStripMenuItem2, this.PropertyRegisterToolStripMenuItem1, this.InvestmentRegisterToolStripMenuItem1, this.SinkingFundLedgerToolStripMenuItem1, this.NominationFormToolStripMenuItem, this.FlatTransferDocumentToolStripMenuItem, this.ShareCertificateToolStripMenuItem,
			this.MemberDetailFormToolStripMenuItem, this.SocietyDetailFormToolStripMenuItem, this.OtherFormatsToolStripMenuItem
		});
		this.CalculatorToolStripMenuItem.Name = "CalculatorToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem calculatorToolStripMenuItem = this.CalculatorToolStripMenuItem;
		size = new System.Drawing.Size(154, 26);
		calculatorToolStripMenuItem.Size = size;
		this.CalculatorToolStripMenuItem.Text = "Statutory &Blank Format";
		this.CalculatorToolStripMenuItem.Visible = false;
		this.JRegisterToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.A4ToolStripMenuItem, this.LegalPaperToolStripMenuItem });
		this.JRegisterToolStripMenuItem1.Name = "JRegisterToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem jRegisterToolStripMenuItem2 = this.JRegisterToolStripMenuItem1;
		size = new System.Drawing.Size(215, 22);
		jRegisterToolStripMenuItem2.Size = size;
		this.JRegisterToolStripMenuItem1.Text = "J Register";
		this.A4ToolStripMenuItem.Name = "A4ToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem a4ToolStripMenuItem = this.A4ToolStripMenuItem;
		size = new System.Drawing.Size(150, 22);
		a4ToolStripMenuItem.Size = size;
		this.A4ToolStripMenuItem.Text = "A4 Paper";
		this.LegalPaperToolStripMenuItem.Name = "LegalPaperToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem legalPaperToolStripMenuItem = this.LegalPaperToolStripMenuItem;
		size = new System.Drawing.Size(150, 22);
		legalPaperToolStripMenuItem.Size = size;
		this.LegalPaperToolStripMenuItem.Text = "Legal Paper";
		this.ShareRegisterToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.A4PaperToolStripMenuItem, this.LegalPaperToolStripMenuItem1 });
		this.ShareRegisterToolStripMenuItem1.Name = "ShareRegisterToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem shareRegisterToolStripMenuItem2 = this.ShareRegisterToolStripMenuItem1;
		size = new System.Drawing.Size(215, 22);
		shareRegisterToolStripMenuItem2.Size = size;
		this.ShareRegisterToolStripMenuItem1.Text = "Share Register";
		this.A4PaperToolStripMenuItem.Name = "A4PaperToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem a4PaperToolStripMenuItem = this.A4PaperToolStripMenuItem;
		size = new System.Drawing.Size(150, 22);
		a4PaperToolStripMenuItem.Size = size;
		this.A4PaperToolStripMenuItem.Text = "A4 Paper";
		this.LegalPaperToolStripMenuItem1.Name = "LegalPaperToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem legalPaperToolStripMenuItem2 = this.LegalPaperToolStripMenuItem1;
		size = new System.Drawing.Size(150, 22);
		legalPaperToolStripMenuItem2.Size = size;
		this.LegalPaperToolStripMenuItem1.Text = "Legal Paper";
		this.NominationRegisterToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.A4PaperToolStripMenuItem1, this.LegalPaperToolStripMenuItem2 });
		this.NominationRegisterToolStripMenuItem.Name = "NominationRegisterToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem nominationRegisterToolStripMenuItem = this.NominationRegisterToolStripMenuItem;
		size = new System.Drawing.Size(215, 22);
		nominationRegisterToolStripMenuItem.Size = size;
		this.NominationRegisterToolStripMenuItem.Text = "Nomination Register";
		this.A4PaperToolStripMenuItem1.Name = "A4PaperToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem a4PaperToolStripMenuItem2 = this.A4PaperToolStripMenuItem1;
		size = new System.Drawing.Size(150, 22);
		a4PaperToolStripMenuItem2.Size = size;
		this.A4PaperToolStripMenuItem1.Text = "A4 Paper";
		this.LegalPaperToolStripMenuItem2.Name = "LegalPaperToolStripMenuItem2";
		System.Windows.Forms.ToolStripMenuItem legalPaperToolStripMenuItem3 = this.LegalPaperToolStripMenuItem2;
		size = new System.Drawing.Size(150, 22);
		legalPaperToolStripMenuItem3.Size = size;
		this.LegalPaperToolStripMenuItem2.Text = "Legal Paper";
		this.IRegisterToolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.A4PaperToolStripMenuItem2, this.LegalPaperToolStripMenuItem3 });
		this.IRegisterToolStripMenuItem2.Name = "IRegisterToolStripMenuItem2";
		System.Windows.Forms.ToolStripMenuItem iRegisterToolStripMenuItem3 = this.IRegisterToolStripMenuItem2;
		size = new System.Drawing.Size(215, 22);
		iRegisterToolStripMenuItem3.Size = size;
		this.IRegisterToolStripMenuItem2.Text = "I Register";
		this.A4PaperToolStripMenuItem2.Name = "A4PaperToolStripMenuItem2";
		System.Windows.Forms.ToolStripMenuItem a4PaperToolStripMenuItem3 = this.A4PaperToolStripMenuItem2;
		size = new System.Drawing.Size(150, 22);
		a4PaperToolStripMenuItem3.Size = size;
		this.A4PaperToolStripMenuItem2.Text = "A4 Paper";
		this.LegalPaperToolStripMenuItem3.Name = "LegalPaperToolStripMenuItem3";
		System.Windows.Forms.ToolStripMenuItem legalPaperToolStripMenuItem4 = this.LegalPaperToolStripMenuItem3;
		size = new System.Drawing.Size(150, 22);
		legalPaperToolStripMenuItem4.Size = size;
		this.LegalPaperToolStripMenuItem3.Text = "Legal Paper";
		this.PropertyRegisterToolStripMenuItem1.Name = "PropertyRegisterToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem propertyRegisterToolStripMenuItem2 = this.PropertyRegisterToolStripMenuItem1;
		size = new System.Drawing.Size(215, 22);
		propertyRegisterToolStripMenuItem2.Size = size;
		this.PropertyRegisterToolStripMenuItem1.Text = "Property Register";
		this.InvestmentRegisterToolStripMenuItem1.Name = "InvestmentRegisterToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem investmentRegisterToolStripMenuItem2 = this.InvestmentRegisterToolStripMenuItem1;
		size = new System.Drawing.Size(215, 22);
		investmentRegisterToolStripMenuItem2.Size = size;
		this.InvestmentRegisterToolStripMenuItem1.Text = "Investment Register";
		this.SinkingFundLedgerToolStripMenuItem1.Name = "SinkingFundLedgerToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem sinkingFundLedgerToolStripMenuItem2 = this.SinkingFundLedgerToolStripMenuItem1;
		size = new System.Drawing.Size(215, 22);
		sinkingFundLedgerToolStripMenuItem2.Size = size;
		this.SinkingFundLedgerToolStripMenuItem1.Text = "Sinking Fund Ledger";
		this.NominationFormToolStripMenuItem.Name = "NominationFormToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem nominationFormToolStripMenuItem = this.NominationFormToolStripMenuItem;
		size = new System.Drawing.Size(215, 22);
		nominationFormToolStripMenuItem.Size = size;
		this.NominationFormToolStripMenuItem.Text = "Nomination Form";
		this.FlatTransferDocumentToolStripMenuItem.Name = "FlatTransferDocumentToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem flatTransferDocumentToolStripMenuItem = this.FlatTransferDocumentToolStripMenuItem;
		size = new System.Drawing.Size(215, 22);
		flatTransferDocumentToolStripMenuItem.Size = size;
		this.FlatTransferDocumentToolStripMenuItem.Text = "Flat Transfer Document";
		this.ShareCertificateToolStripMenuItem.Name = "ShareCertificateToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem shareCertificateToolStripMenuItem = this.ShareCertificateToolStripMenuItem;
		size = new System.Drawing.Size(215, 22);
		shareCertificateToolStripMenuItem.Size = size;
		this.ShareCertificateToolStripMenuItem.Text = "Share Certificate";
		this.MemberDetailFormToolStripMenuItem.Name = "MemberDetailFormToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem memberDetailFormToolStripMenuItem = this.MemberDetailFormToolStripMenuItem;
		size = new System.Drawing.Size(215, 22);
		memberDetailFormToolStripMenuItem.Size = size;
		this.MemberDetailFormToolStripMenuItem.Text = "Member Detail Form";
		this.SocietyDetailFormToolStripMenuItem.Name = "SocietyDetailFormToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem societyDetailFormToolStripMenuItem = this.SocietyDetailFormToolStripMenuItem;
		size = new System.Drawing.Size(215, 22);
		societyDetailFormToolStripMenuItem.Size = size;
		this.SocietyDetailFormToolStripMenuItem.Text = "Society Detail Form";
		this.OtherFormatsToolStripMenuItem.Name = "OtherFormatsToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem otherFormatsToolStripMenuItem = this.OtherFormatsToolStripMenuItem;
		size = new System.Drawing.Size(215, 22);
		otherFormatsToolStripMenuItem.Size = size;
		this.OtherFormatsToolStripMenuItem.Text = "Other Formats";
		this.AboutUsToolStripMenuItem.Name = "AboutUsToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem aboutUsToolStripMenuItem = this.AboutUsToolStripMenuItem;
		size = new System.Drawing.Size(116, 26);
		aboutUsToolStripMenuItem.Size = size;
		this.AboutUsToolStripMenuItem.Text = "Registration Info";
		this.TS.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TS.Items.AddRange(new System.Windows.Forms.ToolStripItem[26]
		{
			this.ToolStripButton14, this.ToolStripButton11, this.ToolStripButton1, this.ToolStripSeparator17, this.ToolStripButton7, this.ToolStripButton5, this.ToolStripButton4, this.ToolStripButton8, this.ToolStripButton2, this.ToolStripSeparator5,
			this.ToolStripButton10, this.ToolStripButton9, this.ToolStripButton6, this.ToolStripButton3, this.ToolStripSeparator6, this.ToolStripButton19, this.ToolStripButton13, this.ToolStripButton15, this.ToolStripButton16, this.ToolStripButton17,
			this.ToolStripSeparator7, this.ToolStripButton18, this.ToolStripButton12, this.ToolStripSeparator21, this.ToolStripButton20, this.ToolStripButton22
		});
		System.Windows.Forms.ToolStrip tS = this.TS;
		location = new System.Drawing.Point(0, 30);
		tS.Location = location;
		this.TS.Name = "TS";
		this.TS.ShowItemToolTips = false;
		System.Windows.Forms.ToolStrip tS2 = this.TS;
		size = new System.Drawing.Size(1024, 37);
		tS2.Size = size;
		this.TS.TabIndex = 9;
		this.TS.Text = "ToolStrip2";
		this.ToolStripButton14.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton14.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton14.Image");
		this.ToolStripButton14.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton14.Name = "ToolStripButton14";
		System.Windows.Forms.ToolStripButton toolStripButton = this.ToolStripButton14;
		size = new System.Drawing.Size(54, 34);
		toolStripButton.Size = size;
		this.ToolStripButton14.Text = " Group ";
		this.ToolStripButton14.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal;
		this.ToolStripButton14.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripButton11.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton11.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton11.Image");
		this.ToolStripButton11.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton11.Name = "ToolStripButton11";
		System.Windows.Forms.ToolStripButton toolStripButton2 = this.ToolStripButton11;
		size = new System.Drawing.Size(56, 34);
		toolStripButton2.Size = size;
		this.ToolStripButton11.Text = "Account";
		this.ToolStripButton11.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripButton1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton1.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton1.Image");
		this.ToolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton1.Name = "ToolStripButton1";
		System.Windows.Forms.ToolStripButton toolStripButton3 = this.ToolStripButton1;
		size = new System.Drawing.Size(57, 34);
		toolStripButton3.Size = size;
		this.ToolStripButton1.Text = "Member";
		this.ToolStripButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripSeparator17.Name = "ToolStripSeparator17";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator15 = this.ToolStripSeparator17;
		size = new System.Drawing.Size(6, 37);
		toolStripSeparator15.Size = size;
		this.ToolStripButton7.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton7.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton7.Image");
		this.ToolStripButton7.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton7.Name = "ToolStripButton7";
		System.Windows.Forms.ToolStripButton toolStripButton4 = this.ToolStripButton7;
		size = new System.Drawing.Size(67, 34);
		toolStripButton4.Size = size;
		this.ToolStripButton7.Text = "Mem.Rcpt";
		this.ToolStripButton7.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripButton5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton5.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton5.Image");
		this.ToolStripButton5.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton5.Name = "ToolStripButton5";
		System.Windows.Forms.ToolStripButton toolStripButton5 = this.ToolStripButton5;
		size = new System.Drawing.Size(61, 34);
		toolStripButton5.Size = size;
		this.ToolStripButton5.Text = "Payment";
		this.ToolStripButton5.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripButton4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton4.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton4.Image");
		this.ToolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton4.Name = "ToolStripButton4";
		System.Windows.Forms.ToolStripButton toolStripButton6 = this.ToolStripButton4;
		size = new System.Drawing.Size(53, 34);
		toolStripButton6.Size = size;
		this.ToolStripButton4.Text = "Receipt";
		this.ToolStripButton4.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripButton8.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton8.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton8.Image");
		this.ToolStripButton8.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton8.Name = "ToolStripButton8";
		System.Windows.Forms.ToolStripButton toolStripButton7 = this.ToolStripButton8;
		size = new System.Drawing.Size(50, 34);
		toolStripButton7.Size = size;
		this.ToolStripButton8.Text = "Contra";
		this.ToolStripButton8.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripButton2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton2.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton2.Image");
		this.ToolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton2.Name = "ToolStripButton2";
		System.Windows.Forms.ToolStripButton toolStripButton8 = this.ToolStripButton2;
		size = new System.Drawing.Size(72, 34);
		toolStripButton8.Size = size;
		this.ToolStripButton2.Text = "Bank Reco";
		this.ToolStripButton2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripSeparator5.Name = "ToolStripSeparator5";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator16 = this.ToolStripSeparator5;
		size = new System.Drawing.Size(6, 37);
		toolStripSeparator16.Size = size;
		this.ToolStripButton10.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton10.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton10.Image");
		this.ToolStripButton10.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton10.Name = "ToolStripButton10";
		System.Windows.Forms.ToolStripButton toolStripButton9 = this.ToolStripButton10;
		size = new System.Drawing.Size(63, 34);
		toolStripButton9.Size = size;
		this.ToolStripButton10.Text = "Mem. Bill";
		this.ToolStripButton10.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripButton9.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton9.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton9.Image");
		this.ToolStripButton9.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton9.Name = "ToolStripButton9";
		System.Windows.Forms.ToolStripButton toolStripButton10 = this.ToolStripButton9;
		size = new System.Drawing.Size(67, 34);
		toolStripButton10.Size = size;
		this.ToolStripButton9.Text = "Mem.Rcpt";
		this.ToolStripButton9.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripButton6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton6.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton6.Image");
		this.ToolStripButton6.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton6.Name = "ToolStripButton6";
		System.Windows.Forms.ToolStripButton toolStripButton11 = this.ToolStripButton6;
		size = new System.Drawing.Size(62, 34);
		toolStripButton11.Size = size;
		this.ToolStripButton6.Text = "Mem.O/s";
		this.ToolStripButton6.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripButton3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton3.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton3.Image");
		this.ToolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton3.Name = "ToolStripButton3";
		System.Windows.Forms.ToolStripButton toolStripButton12 = this.ToolStripButton3;
		size = new System.Drawing.Size(65, 34);
		toolStripButton12.Size = size;
		this.ToolStripButton3.Text = "Mem A/c.";
		this.ToolStripButton3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripSeparator6.Name = "ToolStripSeparator6";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator17 = this.ToolStripSeparator6;
		size = new System.Drawing.Size(6, 37);
		toolStripSeparator17.Size = size;
		this.ToolStripButton19.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton19.Image");
		this.ToolStripButton19.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton19.Name = "ToolStripButton19";
		System.Windows.Forms.ToolStripButton toolStripButton13 = this.ToolStripButton19;
		size = new System.Drawing.Size(79, 34);
		toolStripButton13.Size = size;
		this.ToolStripButton19.Text = "Cash/Bank";
		this.ToolStripButton19.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripButton13.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton13.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton13.Image");
		this.ToolStripButton13.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton13.Name = "ToolStripButton13";
		System.Windows.Forms.ToolStripButton toolStripButton14 = this.ToolStripButton13;
		size = new System.Drawing.Size(50, 34);
		toolStripButton14.Size = size;
		this.ToolStripButton13.Text = "Ledger";
		this.ToolStripButton13.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripButton13.ToolTipText = "Ctrl + L";
		this.ToolStripButton15.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton15.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton15.Image");
		this.ToolStripButton15.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton15.Name = "ToolStripButton15";
		System.Windows.Forms.ToolStripButton toolStripButton15 = this.ToolStripButton15;
		size = new System.Drawing.Size(61, 34);
		toolStripButton15.Size = size;
		this.ToolStripButton15.Text = "Trial Bal.";
		this.ToolStripButton15.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripButton15.ToolTipText = "Ctrl + T";
		this.ToolStripButton16.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton16.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton16.Image");
		this.ToolStripButton16.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton16.Name = "ToolStripButton16";
		System.Windows.Forms.ToolStripButton toolStripButton16 = this.ToolStripButton16;
		size = new System.Drawing.Size(39, 34);
		toolStripButton16.Size = size;
		this.ToolStripButton16.Text = "I && E";
		this.ToolStripButton16.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripButton17.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton17.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton17.Image");
		this.ToolStripButton17.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton17.Name = "ToolStripButton17";
		System.Windows.Forms.ToolStripButton toolStripButton17 = this.ToolStripButton17;
		size = new System.Drawing.Size(56, 33);
		toolStripButton17.Size = size;
		this.ToolStripButton17.Text = "B.Sheet";
		this.ToolStripButton17.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripSeparator7.Name = "ToolStripSeparator7";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator18 = this.ToolStripSeparator7;
		size = new System.Drawing.Size(6, 53);
		toolStripSeparator18.Size = size;
		this.ToolStripButton18.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton18.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton18.Image");
		this.ToolStripButton18.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton18.Name = "ToolStripButton18";
		System.Windows.Forms.ToolStripButton toolStripButton18 = this.ToolStripButton18;
		size = new System.Drawing.Size(75, 33);
		toolStripButton18.Size = size;
		this.ToolStripButton18.Text = "Data Sheet";
		this.ToolStripButton18.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripButton12.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton12.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton12.Image");
		this.ToolStripButton12.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton12.Name = "ToolStripButton12";
		System.Windows.Forms.ToolStripButton toolStripButton19 = this.ToolStripButton12;
		size = new System.Drawing.Size(78, 33);
		toolStripButton19.Size = size;
		this.ToolStripButton12.Text = "Cheque List";
		this.ToolStripButton12.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripSeparator21.Name = "ToolStripSeparator21";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator19 = this.ToolStripSeparator21;
		size = new System.Drawing.Size(6, 6);
		toolStripSeparator19.Size = size;
		this.ToolStripButton20.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolStripButton20.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton20.Image");
		this.ToolStripButton20.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton20.Name = "ToolStripButton20";
		System.Windows.Forms.ToolStripButton toolStripButton20 = this.ToolStripButton20;
		size = new System.Drawing.Size(75, 33);
		toolStripButton20.Size = size;
		this.ToolStripButton20.Text = "Select Year";
		this.ToolStripButton20.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.ToolStripButton20.ToolTipText = "Select Year";
		this.ToolStripButton22.Image = (System.Drawing.Image)resources.GetObject("ToolStripButton22.Image");
		this.ToolStripButton22.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripButton22.Name = "ToolStripButton22";
		System.Windows.Forms.ToolStripButton toolStripButton21 = this.ToolStripButton22;
		size = new System.Drawing.Size(80, 34);
		toolStripButton21.Size = size;
		this.ToolStripButton22.Text = "Mem.Detail";
		this.ToolStripButton22.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
		this.StatusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.lblTS1, this.ToolStripSplitButton1 });
		System.Windows.Forms.StatusStrip statusStrip = this.StatusStrip1;
		location = new System.Drawing.Point(0, 444);
		statusStrip.Location = location;
		this.StatusStrip1.Name = "StatusStrip1";
		System.Windows.Forms.StatusStrip statusStrip2 = this.StatusStrip1;
		size = new System.Drawing.Size(1024, 22);
		statusStrip2.Size = size;
		this.StatusStrip1.TabIndex = 11;
		this.StatusStrip1.Text = "StatusStrip1";
		this.lblTS1.BackColor = System.Drawing.SystemColors.Control;
		this.lblTS1.Name = "lblTS1";
		System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel = this.lblTS1;
		size = new System.Drawing.Size(396, 17);
		toolStripStatusLabel.Size = size;
		this.lblTS1.Text = "MAULI SOFTWARE - 9869045370 / 9969507742                     Version : 2024.25";
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.Image = (System.Drawing.Image)resources.GetObject("ToolStripSplitButton1.Image");
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(32, 20);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(652, 116);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(230, 277);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 13;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView3;
		location = new System.Drawing.Point(400, 116);
		dataGridView3.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView3;
		size = new System.Drawing.Size(236, 280);
		dataGridView4.Size = size;
		this.DataGridView3.TabIndex = 15;
		this.DataGridView3.Visible = false;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView2;
		location = new System.Drawing.Point(142, 115);
		dataGridView5.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView2;
		size = new System.Drawing.Size(236, 280);
		dataGridView6.Size = size;
		this.DataGridView2.TabIndex = 17;
		this.DataGridView2.Visible = false;
		this.ToolStripButton21.Name = "ToolStripButton21";
		System.Windows.Forms.ToolStripButton toolStripButton22 = this.ToolStripButton21;
		size = new System.Drawing.Size(23, 23);
		toolStripButton22.Size = size;
		this.ToolStripButton24.Name = "ToolStripButton24";
		System.Windows.Forms.ToolStripButton toolStripButton23 = this.ToolStripButton24;
		size = new System.Drawing.Size(23, 23);
		toolStripButton23.Size = size;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		size = new System.Drawing.Size(1024, 466);
		this.ClientSize = size;
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.DataGridView3);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.StatusStrip1);
		this.Controls.Add(this.TS);
		this.Controls.Add(this.MS);
		this.DoubleBuffered = true;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.IsMdiContainer = true;
		this.KeyPreview = true;
		this.Name = "frmMenu";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.MS.ResumeLayout(false);
		this.MS.PerformLayout();
		this.TS.ResumeLayout(false);
		this.TS.PerformLayout();
		this.StatusStrip1.ResumeLayout(false);
		this.StatusStrip1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
	{
	}

	private void GroupToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmGroup.ShowDialog();
			MyProject.Forms.frmGroup = null;
		}
	}

	private void AccountToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "M";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			MyProject.Forms.frmAccount.lblAccountType.Text = "All";
			MyProject.Forms.frmAccount.ShowDialog();
			MyProject.Forms.frmAccount = null;
		}
	}

	private void MemberToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "M";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			MyProject.Forms.frmMember.ShowDialog();
			MyProject.Forms.frmMember = null;
		}
	}

	private void MemberBillingToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmMemberBillMasterSelect.lblType.Text = "1";
			MyProject.Forms.frmMemberBillMasterSelect.lblHeading.Text = " Member Bill Master ";
			MyProject.Forms.frmMemberBillMasterSelect.ShowDialog();
		}
	}

	private void PaymentToolStripMenuItem_Click(object sender, EventArgs e)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "3", false) == 0)
		{
			return;
		}
		Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
		if (MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.RowCount >= 1)
		{
			if (MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.RowCount >= 1)
			{
				MyProject.Forms.frmPayment.lblTrType.Text = "Pymt";
				MyProject.Forms.frmPayment.Text = "Payment Voucher List";
				MyProject.Forms.frmPayment.ShowDialog();
				MyProject.Forms.frmPayment = null;
			}
			else
			{
				Interaction.MsgBox((object)"First create General Account", (MsgBoxStyle)0, (object)null);
			}
		}
		else
		{
			Interaction.MsgBox((object)"First create Cash /Bank Account", (MsgBoxStyle)0, (object)null);
		}
	}

	private void MemberReceiptToolStripMenuItem_Click(object sender, EventArgs e)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
			if (MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount >= 1)
			{
				MyProject.Forms.frmMemReceipt.lblTrType.Text = "MRct";
				MyProject.Forms.frmMemReceipt.Text = "Member Receipt List";
				MyProject.Forms.frmMemReceipt.ShowDialog();
				MyProject.Forms.frmMemReceipt = null;
			}
			else
			{
				Interaction.MsgBox((object)"First create Member Account", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void MemberBillToolStripMenuItem_Click(object sender, EventArgs e)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
			if (MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount >= 1)
			{
				MyProject.Forms.frmMemBilling.lblTrType.Text = "MBil";
				MyProject.Forms.frmMemBilling.Text = "Member Bill List";
				MyProject.Forms.frmMemBilling.ShowDialog();
			}
			else
			{
				Interaction.MsgBox((object)"First create Member Account", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void ReceiptToolStripMenuItem_Click(object sender, EventArgs e)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "3", false) == 0)
		{
			return;
		}
		Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
		if (MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.RowCount >= 1)
		{
			if (MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.RowCount >= 1)
			{
				MyProject.Forms.frmPayment.lblTrType.Text = "Rcpt";
				MyProject.Forms.frmPayment.Text = "Receipt Voucher List";
				MyProject.Forms.frmPayment.ShowDialog();
				MyProject.Forms.frmPayment = null;
			}
			else
			{
				Interaction.MsgBox((object)"First create General Account", (MsgBoxStyle)0, (object)null);
			}
		}
		else
		{
			Interaction.MsgBox((object)"First create Cash /Bank Account", (MsgBoxStyle)0, (object)null);
		}
	}

	private void JournalToolStripMenuItem_Click(object sender, EventArgs e)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
			if (MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.RowCount >= 1)
			{
				MyProject.Forms.frmPayment.lblTrType.Text = "Jrnl";
				MyProject.Forms.frmPayment.Text = "Journal Voucher List";
				MyProject.Forms.frmPayment.ShowDialog();
			}
			else
			{
				Interaction.MsgBox((object)"First create General Account", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void SocietyToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmSocietyMaster.ShowDialog();
			MyProject.Forms.frmSocietyMaster = null;
		}
	}

	private void BillSettingToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmBillSetting.ShowDialog();
			MyProject.Forms.frmBillSetting = null;
		}
	}

	private void GroupToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportGroupList.ShowDialog();
		MyProject.Forms.frmReportGroupList = null;
	}

	private void AccountToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmreportAccountList.ShowDialog();
		MyProject.Forms.frmreportAccountList = null;
	}

	private void ContraToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
			if (MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.RowCount >= 1)
			{
				MyProject.Forms.frmPayment.lblTrType.Text = "Ctra";
				MyProject.Forms.frmPayment.Text = "Contra Voucher List";
				MyProject.Forms.frmPayment.ShowDialog();
				MyProject.Forms.frmPayment = null;
			}
			else
			{
				Interaction.MsgBox((object)"First create Cash /Bank Account", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void OpeningBankRecoToolStripMenuItem_Click(object sender, EventArgs e)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
			if (MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.RowCount >= 1)
			{
				MyProject.Forms.frmPayment.lblTrType.Text = "OpBR";
				MyProject.Forms.frmPayment.Text = "Opening Bank Reco. Voucher List";
				MyProject.Forms.frmPayment.ShowDialog();
			}
			else
			{
				Interaction.MsgBox((object)"First create Cash /Bank Account", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void RenumberToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmRenumber.ShowDialog();
			MyProject.Forms.frmRenumber = null;
		}
	}

	private void MemberAdjustmentToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
			if (MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount >= 1)
			{
				MyProject.Forms.frmMemReceipt.lblTrType.Text = "MAdj";
				MyProject.Forms.frmMemReceipt.Text = "Member Adjustment List";
				MyProject.Forms.frmMemReceipt.ShowDialog();
				MyProject.Forms.frmMemReceipt = null;
			}
			else
			{
				Interaction.MsgBox((object)"First create Member Account", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void MemberDebitNoteToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
			if (MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount >= 1)
			{
				MyProject.Forms.frmMemBilling.lblTrType.Text = "MDbn";
				MyProject.Forms.frmMemBilling.Text = "Member Debit Note List";
				MyProject.Forms.frmMemBilling.ShowDialog();
				MyProject.Forms.frmMemBilling = null;
			}
			else
			{
				Interaction.MsgBox((object)"First create Member Account", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void MemberCreditNoteToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
			if (MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount >= 1)
			{
				MyProject.Forms.frmMemBilling.lblTrType.Text = "MCrn";
				MyProject.Forms.frmMemBilling.Text = "Member Credit Note List";
				MyProject.Forms.frmMemBilling.ShowDialog();
				MyProject.Forms.frmMemBilling = null;
			}
			else
			{
				Interaction.MsgBox((object)"First create Member Account", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void BankRecoToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0 && Operators.CompareString(Constant.loginLevel, "4", false) != 0)
		{
			MyProject.Forms.frmBankReco.ShowDialog();
			MyProject.Forms.frmBankReco = null;
		}
	}

	private void ZerowiseToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmZerowise.ShowDialog();
			MyProject.Forms.frmZerowise = null;
		}
	}

	private void CalculateToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmCalculate.ShowDialog();
			MyProject.Forms.frmCalculate = null;
		}
	}

	private void TranferToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmTransfer.ShowDialog();
			MyProject.Forms.frmTransfer = null;
		}
	}

	private void ToolStripButton14_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmGroup.ShowDialog();
			MyProject.Forms.frmGroup = null;
		}
	}

	private void ToolStripButton11_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "M";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			MyProject.Forms.frmAccount.lblAccountType.Text = "All";
			MyProject.Forms.frmAccount.ShowDialog();
			MyProject.Forms.frmAccount = null;
		}
	}

	private void ToolStripButton1_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "M";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			MyProject.Forms.frmMember.ShowDialog();
			MyProject.Forms.frmMember = null;
		}
	}

	private void ToolStripButton7_Click(object sender, EventArgs e)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
			if (MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount >= 1)
			{
				MyProject.Forms.frmMemReceipt.lblTrType.Text = "MRct";
				MyProject.Forms.frmMemReceipt.Text = "Member Receipt List";
				MyProject.Forms.frmMemReceipt.ShowDialog();
				MyProject.Forms.frmMemReceipt = null;
			}
			else
			{
				Interaction.MsgBox((object)"First create Member Account", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void ToolStripButton5_Click(object sender, EventArgs e)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "3", false) == 0)
		{
			return;
		}
		Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
		if (MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.RowCount >= 1)
		{
			if (MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.RowCount >= 1)
			{
				MyProject.Forms.frmPayment.lblTrType.Text = "Pymt";
				MyProject.Forms.frmPayment.Text = "Payment Voucher List";
				MyProject.Forms.frmPayment.ShowDialog();
				MyProject.Forms.frmPayment = null;
			}
			else
			{
				Interaction.MsgBox((object)"First create General Account", (MsgBoxStyle)0, (object)null);
			}
		}
		else
		{
			Interaction.MsgBox((object)"First create Cash /Bank Account", (MsgBoxStyle)0, (object)null);
		}
	}

	private void ToolStripButton4_Click(object sender, EventArgs e)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "3", false) == 0)
		{
			return;
		}
		Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
		if (MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.RowCount >= 1)
		{
			if (MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.RowCount >= 1)
			{
				MyProject.Forms.frmPayment.lblTrType.Text = "Rcpt";
				MyProject.Forms.frmPayment.Text = "Receipt Voucher List";
				MyProject.Forms.frmPayment.ShowDialog();
				MyProject.Forms.frmPayment = null;
			}
			else
			{
				Interaction.MsgBox((object)"First create General Account", (MsgBoxStyle)0, (object)null);
			}
		}
		else
		{
			Interaction.MsgBox((object)"First create Cash /Bank Account", (MsgBoxStyle)0, (object)null);
		}
	}

	private void ToolStripButton8_Click(object sender, EventArgs e)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
			if (MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.RowCount >= 1)
			{
				MyProject.Forms.frmPayment.lblTrType.Text = "Ctra";
				MyProject.Forms.frmPayment.Text = "Contra Voucher List";
				MyProject.Forms.frmPayment.ShowDialog();
				MyProject.Forms.frmPayment = null;
			}
			else
			{
				Interaction.MsgBox((object)"First create Cash /Bank Account", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void ToolStripButton2_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmBankReco.ShowDialog();
			MyProject.Forms.frmBankReco = null;
		}
	}

	private void ToolStripButton9_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberReceiptPrint.lblType.Text = "MRct";
		MyProject.Forms.frmReportMemberReceiptPrint.ShowDialog();
		MyProject.Forms.frmReportMemberReceiptPrint = null;
	}

	private void ToolStripButton10_Click(object sender, EventArgs e)
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
		System.Data.DataTable dataTable = new System.Data.DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "1. Half Page (Bill)", false) == 0)
		{
			MyProject.Forms.frmReportBillFullPage.lblType.Text = "MBil";
			MyProject.Forms.frmReportBillFullPage.rb3.Checked = true;
			MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillFullPage.ShowDialog();
			MyProject.Forms.frmReportBillFullPage = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "2. Half Page Vertical (Bill)", false) == 0)
		{
			MyProject.Forms.frmReportBillFullPage.lblType.Text = "MBil";
			MyProject.Forms.frmReportBillFullPage.rb5.Checked = true;
			MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillFullPage.ShowDialog();
			MyProject.Forms.frmReportBillFullPage = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "3. Half Page Vertical Double (Bill)", false) == 0)
		{
			MyProject.Forms.frmReportBillFullPage.lblType.Text = "MBil";
			MyProject.Forms.frmReportBillFullPage.rb6.Checked = true;
			MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillFullPage.ShowDialog();
			MyProject.Forms.frmReportBillFullPage = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "4. Full Page (Bill)", false) == 0)
		{
			MyProject.Forms.frmReportBillFullPage.lblType.Text = "MBil";
			MyProject.Forms.frmReportBillFullPage.rb10.Checked = true;
			MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillFullPage.ShowDialog();
			MyProject.Forms.frmReportBillFullPage = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "5. Full Page New (Bill)", false) == 0)
		{
			MyProject.Forms.frmReportBillFullPage.lblType.Text = "MBil";
			MyProject.Forms.frmReportBillFullPage.rb11.Checked = true;
			MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillFullPage.ShowDialog();
			MyProject.Forms.frmReportBillFullPage = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "6. Half Page (Bill with Receipt)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb3.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "7. Full Page - 21 Head (Bill with Receipt)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb6.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "8. Full Page - 14 Head New (Bill with Receipt)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb5.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "9. Full Page - 14 Head Old (Bill with Receipt)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb4.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "10. Full Page - 21 Head New (Bill with Receipt)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb9.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "11.Full Page - GST (Bill with Receipt)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb7.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "12.Full Page - GST1 (Bill with Receipt)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb8.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "11. Half Page - vertical (Marathi)", false) == 0)
		{
			MyProject.Forms.frmReportBillFullPage.lblType.Text = "MBil";
			MyProject.Forms.frmReportBillFullPage.rb12.Checked = true;
			MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "द\u0947यक";
			MyProject.Forms.frmReportBillFullPage.ShowDialog();
			MyProject.Forms.frmReportBillFullPage = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "12. Full Page - 21 Head New (Bill with Receipt)(Marathi)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb12.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "द\u0947यक";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "13.Full Page - GST (Bill with Receipt)(With address)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb13.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "11.Full Page - 21 Head (Bill with Receipt) Format-1", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb10.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.txtPrintReceiptName.Text = "N";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
	}

	private void ToolStripButton6_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberOutstandingNew.ShowDialog();
		MyProject.Forms.frmReportMemberOutstandingNew = null;
	}

	private void ToolStripButton3_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberAccountNew.ShowDialog();
		MyProject.Forms.frmReportMemberAccountNew = null;
	}

	private void ToolStripButton13_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportAccountLedgerNew.ShowDialog();
		MyProject.Forms.frmReportAccountLedgerNew = null;
	}

	private void ToolStripButton15_Click(object sender, EventArgs e)
	{
		MyProject.Forms.FrmReportTrialBalance.ShowDialog();
		MyProject.Forms.FrmReportTrialBalance = null;
	}

	private void ToolStripButton16_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportIncomeExpenditure.ShowDialog();
		MyProject.Forms.frmReportIncomeExpenditure = null;
	}

	private void ToolStripButton17_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportBalanceSheet.ShowDialog();
		MyProject.Forms.frmReportBalanceSheet = null;
	}

	private void ToolStripButton18_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberBillRegisterNew.lblType.Text = "MBil";
		MyProject.Forms.frmReportMemberBillRegisterNew.cmbReportType.Text = "Data Sheet";
		MyProject.Forms.frmReportMemberBillRegisterNew.ShowDialog();
		MyProject.Forms.frmReportMemberBillRegisterNew = null;
	}

	private void ToolStripButton12_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportPVRegister.lblType.Text = "MRct";
		MyProject.Forms.frmReportPVRegister.cmbReportType.Text = "Cheque Deposit List";
		MyProject.Forms.frmReportPVRegister.ShowDialog();
		MyProject.Forms.frmReportPVRegister = null;
	}

	private void MemberAccountToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberAccountNew.ShowDialog();
		MyProject.Forms.frmReportMemberAccountNew = null;
	}

	private void OutstandingListToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberOutstandingNew.ShowDialog();
		MyProject.Forms.frmReportMemberOutstandingNew = null;
	}

	private void TrialBalanceToolStripMenuItem3_Click(object sender, EventArgs e)
	{
		MyProject.Forms.FrmReportTrialBalance.ShowDialog();
		MyProject.Forms.FrmReportTrialBalance = null;
	}

	private void ReceiptToolStripMenuItem3_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberReceiptPrint.lblType.Text = "MRct";
		MyProject.Forms.frmReportMemberReceiptPrint.lblReportType.Text = "0";
		MyProject.Forms.frmReportMemberReceiptPrint.ShowDialog();
		MyProject.Forms.frmReportMemberReceiptPrint = null;
	}

	private void BalanceSheetToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportBalanceSheet.ShowDialog();
		MyProject.Forms.frmReportBalanceSheet = null;
	}

	private void BillToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
		System.Data.DataTable dataTable = new System.Data.DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "1. Half Page (Bill)", false) == 0)
		{
			MyProject.Forms.frmReportBillFullPage.lblType.Text = "MBil";
			MyProject.Forms.frmReportBillFullPage.rb3.Checked = true;
			MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillFullPage.Text = "1. Half Page (Bill)";
			MyProject.Forms.frmReportBillFullPage.ShowDialog();
			MyProject.Forms.frmReportBillFullPage = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "2. Half Page Vertical (Bill)", false) == 0)
		{
			MyProject.Forms.frmReportBillFullPage.lblType.Text = "MBil";
			MyProject.Forms.frmReportBillFullPage.rb5.Checked = true;
			MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillFullPage.Text = "2. Half Page Vertical (Bill)";
			MyProject.Forms.frmReportBillFullPage.ShowDialog();
			MyProject.Forms.frmReportBillFullPage = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "3. Half Page Vertical Double (Bill)", false) == 0)
		{
			MyProject.Forms.frmReportBillFullPage.lblType.Text = "MBil";
			MyProject.Forms.frmReportBillFullPage.rb6.Checked = true;
			MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillFullPage.Text = "3. Half Page Vertical Double (Bill)";
			MyProject.Forms.frmReportBillFullPage.ShowDialog();
			MyProject.Forms.frmReportBillFullPage = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "4. Full Page (Bill)", false) == 0)
		{
			MyProject.Forms.frmReportBillFullPage.lblType.Text = "MBil";
			MyProject.Forms.frmReportBillFullPage.rb10.Checked = true;
			MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillFullPage.Text = "4. Full Page (Bill)";
			MyProject.Forms.frmReportBillFullPage.ShowDialog();
			MyProject.Forms.frmReportBillFullPage = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "5. Full Page New (Bill)", false) == 0)
		{
			MyProject.Forms.frmReportBillFullPage.lblType.Text = "MBil";
			MyProject.Forms.frmReportBillFullPage.rb11.Checked = true;
			MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillFullPage.Text = "5. Full Page New (Bill)";
			MyProject.Forms.frmReportBillFullPage.ShowDialog();
			MyProject.Forms.frmReportBillFullPage = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "6. Half Page (Bill with Receipt)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb3.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.Text = "6. Half Page (Bill with Receipt)";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "7. Full Page - 21 Head (Bill with Receipt)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb6.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.Text = "7. Full Page - 21 Head (Bill with Receipt)";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "8. Full Page - 14 Head New (Bill with Receipt)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb5.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.Text = "8. Full Page - 14 Head New (Bill with Receipt)";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "9. Full Page - 14 Head Old (Bill with Receipt)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb4.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.Text = "9. Full Page - 14 Head Old (Bill with Receipt)";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "10. Full Page - 21 Head New (Bill with Receipt)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb9.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.Text = "10. Full Page - 21 Head New (Bill with Receipt)";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "11.Full Page - 21 Head (Bill with Receipt) Format-1", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb10.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.txtPrintReceiptName.Text = "N";
			MyProject.Forms.frmReportBillWithReceipt.Text = "11.Full Page - 21 Head (Bill with Receipt) Format-1";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "12.Full Page - 21 Head (Bill with Receipt) Format-2", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb14.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.txtPrintReceiptName.Text = "N";
			MyProject.Forms.frmReportBillWithReceipt.Text = "12.Full Page - 21 Head (Bill with Receipt) Format-2";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "G01.Full Page - GST (Bill with Receipt)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb7.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.Text = "G01.Full Page - GST (Bill with Receipt)";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "G02.Full Page - GST1 (Bill with Receipt)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb8.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.Text = "G02.Full Page - GST1 (Bill with Receipt)";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "G03.Full Page - GST (Bill with Receipt)(With address)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb13.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
			MyProject.Forms.frmReportBillWithReceipt.Text = "G03.Full Page - GST (Bill with Receipt)(With address)";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "M01. Half Page - vertical (Marathi)", false) == 0)
		{
			MyProject.Forms.frmReportBillFullPage.lblType.Text = "MBil";
			MyProject.Forms.frmReportBillFullPage.rb12.Checked = true;
			MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "द\u0947यक";
			MyProject.Forms.frmReportBillFullPage.Text = "M01. Half Page - vertical (Marathi)";
			MyProject.Forms.frmReportBillFullPage.ShowDialog();
			MyProject.Forms.frmReportBillFullPage = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "M02. Full Page - 21 Head New (Bill with Receipt)(Marathi)", false) == 0)
		{
			MyProject.Forms.frmReportBillWithReceipt.rb12.Checked = true;
			MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "द\u0947यक";
			MyProject.Forms.frmReportBillWithReceipt.Text = "M02. Full Page - 21 Head New (Bill with Receipt)(Marathi)";
			MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
			MyProject.Forms.frmReportBillWithReceipt = null;
		}
	}

	private void EmailToolStripMenuItem_Click(object sender, EventArgs e)
	{
	}

	private void IncomeExpenditureAcToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportIncomeExpenditure.ShowDialog();
		MyProject.Forms.frmReportIncomeExpenditure = null;
	}

	private void ScheduleToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportSchedule.ShowDialog();
		MyProject.Forms.frmReportSchedule = null;
	}

	private void MemberBillToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportBillDetail.lblType.Text = "MBil";
		MyProject.Forms.frmReportBillDetail.ShowDialog();
		MyProject.Forms.frmReportBillDetail = null;
	}

	private void MemberDebitNoteToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportBillDetail.lblType.Text = "MDbn";
		MyProject.Forms.frmReportBillDetail.ShowDialog();
		MyProject.Forms.frmReportBillDetail = null;
	}

	private void MemberCreditNoteToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportBillDetail.lblType.Text = "MCrn";
		MyProject.Forms.frmReportBillDetail.ShowDialog();
		MyProject.Forms.frmReportBillDetail = null;
	}

	private void frmMenu_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape && MS.Visible)
		{
			MyProject.Forms.frmCloseConfirm.lblStatus.Text = "0";
			MyProject.Forms.frmCloseConfirm.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.frmCloseConfirm.lblStatus.Text, "1", false) == 0)
			{
				Close();
			}
		}
	}

	private void frmMenu_Load(object sender, EventArgs e)
	{
		DataGridView1.Visible = false;
		TS.Visible = false;
		MS.Visible = false;
		MyProject.Forms.LoginForm1.MdiParent = this;
		MyProject.Forms.LoginForm1.Show();
		MyProject.Forms.frmBillMasterOnOff.cmbBillMasterOnOff.Text = "Off";
	}

	private void BillMasterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmBillMasterOnOff.ShowDialog();
		}
	}

	private void ReceiptPaymentAcToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportReceiptPayment.ShowDialog();
	}

	private void YearCfToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmYearcf.ShowDialog();
		}
	}

	private void BillWithReceiptToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
		MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
		MyProject.Forms.frmReportBillWithReceipt = null;
	}

	private void DebitNoteToolStripMenuItem_Click(object sender, EventArgs e)
	{
	}

	private void CreditNoteToolStripMenuItem_Click(object sender, EventArgs e)
	{
	}

	private void DayWiseInterestCalculateToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmCalculateDayWise.ShowDialog();
		MyProject.Forms.frmCalculateDayWise = null;
	}

	private void GroupReceiptPaymentAcToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportReceiptPaymentGroup.ShowDialog();
		MyProject.Forms.frmReportReceiptPaymentGroup = null;
	}

	private void EmailSettingToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmEmailSetting.ShowDialog();
			MyProject.Forms.frmEmailSetting = null;
		}
	}

	private void PaymentVoucherToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportPayment.lblType.Text = "Pymt";
		MyProject.Forms.frmReportPayment.ShowDialog();
	}

	private void ReceiptVoucherToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportPayment.lblType.Text = "Rcpt";
		MyProject.Forms.frmReportPayment.ShowDialog();
	}

	private void ContraVoucherToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportPayment.lblType.Text = "Ctra";
		MyProject.Forms.frmReportPayment.ShowDialog();
	}

	private void DefultGroupSettingToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmDefaultGroupSetting.ShowDialog();
			MyProject.Forms.frmDefaultGroupSetting = null;
		}
	}

	private void QuickNoteToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "4", false) != 0)
		{
			string text = Constant.socDataPath + "\\societyInfo.txt";
			if (File.Exists(text))
			{
				Process.Start(text);
			}
		}
	}

	private void CashBankBookToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportAccountCashBank.ShowDialog();
		MyProject.Forms.frmReportAccountCashBank = null;
	}

	private void RebuildToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmRebuild.ShowDialog();
			MyProject.Forms.frmRebuild = null;
		}
	}

	private void AccountLedgerToolStripMenuItem_Click(object sender, EventArgs e)
	{
	}

	private void DebitNoteRegisterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberBillRegisterNew.lblType.Text = "MDbn";
		MyProject.Forms.frmReportMemberBillRegisterNew.ShowDialog();
		MyProject.Forms.frmReportMemberBillRegisterNew = null;
	}

	private void CreditNoteRegisterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberBillRegisterNew.lblType.Text = "MCrn";
		MyProject.Forms.frmReportMemberBillRegisterNew.ShowDialog();
		MyProject.Forms.frmReportMemberBillRegisterNew = null;
	}

	private void DataSheetToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberBillRegisterNew.lblType.Text = "MBil";
		MyProject.Forms.frmReportMemberBillRegisterNew.cmbReportType.Text = "Data Sheet";
		MyProject.Forms.frmReportMemberBillRegisterNew.ShowDialog();
		MyProject.Forms.frmReportMemberBillRegisterNew = null;
	}

	private void BankDepositListToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportPVRegister.lblType.Text = "MRct";
		MyProject.Forms.frmReportPVRegister.cmbReportType.Text = "Cheque Deposit List";
		MyProject.Forms.frmReportPVRegister.ShowDialog();
		MyProject.Forms.frmReportPVRegister = null;
	}

	private void ReceiptRegisterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportPVRegister.lblType.Text = "MRct";
		MyProject.Forms.frmReportPVRegister.ShowDialog();
		MyProject.Forms.frmReportPVRegister = null;
	}

	private void AdjustmentRegisterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportPVRegister.lblType.Text = "MAdj";
		MyProject.Forms.frmReportPVRegister.ShowDialog();
		MyProject.Forms.frmReportPVRegister = null;
	}

	private void ReceiptRegiToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportPVRegister.lblType.Text = "Rcpt";
		MyProject.Forms.frmReportPVRegister.ShowDialog();
	}

	private void PaymentRegisterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportPVRegister.lblType.Text = "Pymt";
		MyProject.Forms.frmReportPVRegister.ShowDialog();
	}

	private void ContraRegisterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportPVRegister.lblType.Text = "Ctra";
		MyProject.Forms.frmReportPVRegister.ShowDialog();
	}

	private void JournalRegisterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportPVRegister.lblType.Text = "Jrnl";
		MyProject.Forms.frmReportPVRegister.ShowDialog();
	}

	private void ToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberMemberRegisterNew.ShowDialog();
		MyProject.Forms.frmReportMemberMemberRegisterNew = null;
	}

	private void ToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId order by SocBillSetting.AccIndex asc", selectConnection);
		System.Data.DataTable dataTable = new System.Data.DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
	}

	private void ToolStripButton19_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportAccountCashBank.ShowDialog();
		MyProject.Forms.frmReportAccountCashBank = null;
	}

	private void ChangeYearToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmSocSelectionChange.ShowDialog();
		MyProject.Forms.frmSocSelectionChange = null;
	}

	private void ToolStripMenuItem4_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberConfirmationNew.ShowDialog();
		MyProject.Forms.frmReportMemberConfirmationNew = null;
	}

	private void ToolStripMenuItem6_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMonthly.ShowDialog();
		MyProject.Forms.frmReportMonthly = null;
	}

	private void ToolStripMenuItem7_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberControlAccount.ShowDialog();
		MyProject.Forms.frmReportMemberControlAccount = null;
	}

	private void VendorToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
		MyProject.Forms.frmVendor.lblTrType.Text = "Vendor";
		MyProject.Forms.frmVendor.Text = "Vendor List";
		MyProject.Forms.frmVendor.ShowDialog();
		MyProject.Forms.frmVendor = null;
	}

	private void ServantToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if ((Operators.CompareString(Constant.loginLevel, "1", false) == 0) | (Operators.CompareString(Constant.loginLevel, "2", false) == 0))
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
			MyProject.Forms.frmVendor.lblTrType.Text = "Servant";
			MyProject.Forms.frmVendor.Text = "Servant List";
			MyProject.Forms.frmVendor.ShowDialog();
			MyProject.Forms.frmVendor = null;
		}
	}

	private void FToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if ((Operators.CompareString(Constant.loginLevel, "1", false) == 0) | (Operators.CompareString(Constant.loginLevel, "2", false) == 0))
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
			MyProject.Forms.frmVendor.lblTrType.Text = "FDR";
			MyProject.Forms.frmVendor.Text = "Fixed Deposit List";
			MyProject.Forms.frmVendor.ShowDialog();
			MyProject.Forms.frmVendor = null;
		}
	}

	private void MultiReceiptToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmMultiReceiptMemberSelect1.lblType.Text = "Format1";
			MyProject.Forms.frmMultiReceiptMemberSelect1.ShowDialog();
			MyProject.Forms.frmMultiReceiptMemberSelect1 = null;
		}
	}

	private void MULToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmMultiReceiptMemberSelect1.lblType.Text = "Format2";
			MyProject.Forms.frmMultiReceiptMemberSelect1.ShowDialog();
			MyProject.Forms.frmMultiReceiptMemberSelect1 = null;
		}
	}

	private void ToolStripMenuItem8_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmSubGroup.ShowDialog();
			MyProject.Forms.frmSubGroup = null;
		}
	}

	private void YearBfToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmYearBf.ShowDialog();
		}
	}

	private void NewTtanTypeToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmTranType.ShowDialog();
			MyProject.Forms.frmTranType = null;
		}
	}

	private void SocietyStatMasterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmStatSocietyDetail.ShowDialog();
			MyProject.Forms.frmStatSocietyDetail = null;
		}
	}

	private void MasterToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmStatMemberList.ShowDialog();
			MyProject.Forms.frmStatMemberList = null;
		}
	}

	private void JRegisterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmStatJList.ShowDialog();
			MyProject.Forms.frmStatJList = null;
		}
	}

	private void ShareRegisterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmStatSList.ShowDialog();
			MyProject.Forms.frmStatSList = null;
		}
	}

	private void IRegisterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmStatNList.ShowDialog();
			MyProject.Forms.frmStatNList = null;
		}
	}

	private void IRegisterToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmStatIList.ShowDialog();
			MyProject.Forms.frmStatIList = null;
		}
	}

	private void PropertyRegisterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmStatPList.ShowDialog();
			MyProject.Forms.frmStatPList = null;
		}
	}

	private void SinkingFundLedgerToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmStatSIList.ShowDialog();
			MyProject.Forms.frmStatSIList = null;
		}
	}

	private void InvestmentRegisterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmStatINList.ShowDialog();
			MyProject.Forms.frmStatINList = null;
		}
	}

	private void AboutUsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmAboutUs.ShowDialog();
		MyProject.Forms.frmAboutUs = null;
	}

	private void AuditFormNo28ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		string text = Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + "_F28.doc";
		if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text))
		{
			File.Copy(Constant.CnString2 + "\\Data\\Byelaws\\AuditForm28.doc", text, overwrite: true);
		}
		Microsoft.Office.Interop.Word.Application application = new Microsoft.Office.Interop.Word.ApplicationClass();
		Document document = new DocumentClass();
		Documents documents = application.Documents;
		object FileName = text;
		object ConfirmConversions = Missing.Value;
		object ReadOnly = Missing.Value;
		object AddToRecentFiles = Missing.Value;
		object PasswordDocument = Missing.Value;
		object PasswordTemplate = Missing.Value;
		object Revert = Missing.Value;
		object WritePasswordDocument = Missing.Value;
		object WritePasswordTemplate = Missing.Value;
		object Format = Missing.Value;
		object Encoding = Missing.Value;
		object Visible = Missing.Value;
		object OpenAndRepair = Missing.Value;
		object DocumentDirection = Missing.Value;
		object NoEncodingDialog = Missing.Value;
		object XMLTransform = Missing.Value;
		Document document2 = documents.Open(ref FileName, ref ConfirmConversions, ref ReadOnly, ref AddToRecentFiles, ref PasswordDocument, ref PasswordTemplate, ref Revert, ref WritePasswordDocument, ref WritePasswordTemplate, ref Format, ref Encoding, ref Visible, ref OpenAndRepair, ref DocumentDirection, ref NoEncodingDialog, ref XMLTransform);
		text = Conversions.ToString(FileName);
		document = document2;
		application.Visible = true;
	}

	private void AuditFormNo1ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		string text = Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + "_F1.doc";
		if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text))
		{
			File.Copy(Constant.CnString2 + "\\Data\\Byelaws\\AuditForm1.doc", text, overwrite: true);
		}
		Microsoft.Office.Interop.Word.Application application = new Microsoft.Office.Interop.Word.ApplicationClass();
		Document document = new DocumentClass();
		Documents documents = application.Documents;
		object FileName = text;
		object ConfirmConversions = Missing.Value;
		object ReadOnly = Missing.Value;
		object AddToRecentFiles = Missing.Value;
		object PasswordDocument = Missing.Value;
		object PasswordTemplate = Missing.Value;
		object Revert = Missing.Value;
		object WritePasswordDocument = Missing.Value;
		object WritePasswordTemplate = Missing.Value;
		object Format = Missing.Value;
		object Encoding = Missing.Value;
		object Visible = Missing.Value;
		object OpenAndRepair = Missing.Value;
		object DocumentDirection = Missing.Value;
		object NoEncodingDialog = Missing.Value;
		object XMLTransform = Missing.Value;
		Document document2 = documents.Open(ref FileName, ref ConfirmConversions, ref ReadOnly, ref AddToRecentFiles, ref PasswordDocument, ref PasswordTemplate, ref Revert, ref WritePasswordDocument, ref WritePasswordTemplate, ref Format, ref Encoding, ref Visible, ref OpenAndRepair, ref DocumentDirection, ref NoEncodingDialog, ref XMLTransform);
		text = Conversions.ToString(FileName);
		document = document2;
		application.Visible = true;
		application = null;
	}

	private void AuditGeneralRemarkToolStripMenuItem_Click(object sender, EventArgs e)
	{
		string text = Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + "_GR.doc";
		if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text))
		{
			File.Copy(Constant.CnString2 + "\\Data\\Byelaws\\General_Remark.doc", text, overwrite: true);
		}
		Microsoft.Office.Interop.Word.Application application = new Microsoft.Office.Interop.Word.ApplicationClass();
		Document document = new DocumentClass();
		Documents documents = application.Documents;
		object FileName = text;
		object ConfirmConversions = Missing.Value;
		object ReadOnly = Missing.Value;
		object AddToRecentFiles = Missing.Value;
		object PasswordDocument = Missing.Value;
		object PasswordTemplate = Missing.Value;
		object Revert = Missing.Value;
		object WritePasswordDocument = Missing.Value;
		object WritePasswordTemplate = Missing.Value;
		object Format = Missing.Value;
		object Encoding = Missing.Value;
		object Visible = Missing.Value;
		object OpenAndRepair = Missing.Value;
		object DocumentDirection = Missing.Value;
		object NoEncodingDialog = Missing.Value;
		object XMLTransform = Missing.Value;
		Document document2 = documents.Open(ref FileName, ref ConfirmConversions, ref ReadOnly, ref AddToRecentFiles, ref PasswordDocument, ref PasswordTemplate, ref Revert, ref WritePasswordDocument, ref WritePasswordTemplate, ref Format, ref Encoding, ref Visible, ref OpenAndRepair, ref DocumentDirection, ref NoEncodingDialog, ref XMLTransform);
		text = Conversions.ToString(FileName);
		document = document2;
		application.Visible = true;
	}

	private void AuditOFormToolStripMenuItem_Click(object sender, EventArgs e)
	{
		string text = Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + "_O.doc";
		if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text))
		{
			File.Copy(Constant.CnString2 + "\\Data\\Byelaws\\FormO.doc", text, overwrite: true);
		}
		Microsoft.Office.Interop.Word.Application application = new Microsoft.Office.Interop.Word.ApplicationClass();
		Document document = new DocumentClass();
		Documents documents = application.Documents;
		object FileName = text;
		object ConfirmConversions = Missing.Value;
		object ReadOnly = Missing.Value;
		object AddToRecentFiles = Missing.Value;
		object PasswordDocument = Missing.Value;
		object PasswordTemplate = Missing.Value;
		object Revert = Missing.Value;
		object WritePasswordDocument = Missing.Value;
		object WritePasswordTemplate = Missing.Value;
		object Format = Missing.Value;
		object Encoding = Missing.Value;
		object Visible = Missing.Value;
		object OpenAndRepair = Missing.Value;
		object DocumentDirection = Missing.Value;
		object NoEncodingDialog = Missing.Value;
		object XMLTransform = Missing.Value;
		Document document2 = documents.Open(ref FileName, ref ConfirmConversions, ref ReadOnly, ref AddToRecentFiles, ref PasswordDocument, ref PasswordTemplate, ref Revert, ref WritePasswordDocument, ref WritePasswordTemplate, ref Format, ref Encoding, ref Visible, ref OpenAndRepair, ref DocumentDirection, ref NoEncodingDialog, ref XMLTransform);
		text = Conversions.ToString(FileName);
		document = document2;
		application.Visible = true;
	}

	private void ByeLawsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Process.Start(Constant.CnString2 + "\\Data\\Byelaws\\NewByeLaw.pdf");
	}

	private void ToolStripMenuItem9_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmImportStatMaster.ShowDialog();
		MyProject.Forms.frmImportStatMaster = null;
	}

	private void CaclulatorToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void PropertyRegisterToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		PregisterBlank pregisterBlank = new PregisterBlank();
		frmCRShow frmCRShow2 = new frmCRShow();
		((ReportDocument)pregisterBlank).SetParameterValue("societyname", (object)Constant.societyname);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = pregisterBlank;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}

	private void InvestmentRegisterToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		InvRegisterBlank invRegisterBlank = new InvRegisterBlank();
		frmCRShow frmCRShow2 = new frmCRShow();
		((ReportDocument)invRegisterBlank).SetParameterValue("societyname", (object)Constant.societyname);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = invRegisterBlank;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}

	private void SinkingFundLedgerToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		SILedgerBlank sILedgerBlank = new SILedgerBlank();
		frmCRShow frmCRShow2 = new frmCRShow();
		((ReportDocument)sILedgerBlank).SetParameterValue("societyname", (object)Constant.societyname);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = sILedgerBlank;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}

	private void NominationFormToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Microsoft.Office.Interop.Word.Application application = new Microsoft.Office.Interop.Word.ApplicationClass();
		Document document = new DocumentClass();
		Documents documents = application.Documents;
		object Template = Constant.CnString2.Trim() + "\\Data\\Byelaws\\14.doc";
		object NewTemplate = Missing.Value;
		object DocumentType = Missing.Value;
		object Visible = Missing.Value;
		document = documents.Add(ref Template, ref NewTemplate, ref DocumentType, ref Visible);
		application.Visible = true;
	}

	private void FlatTransferDocumentToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Microsoft.Office.Interop.Word.Application application = new Microsoft.Office.Interop.Word.ApplicationClass();
		Document document = new DocumentClass();
		Documents documents = application.Documents;
		object FileName = Constant.CnString2.Trim() + "\\Data\\Byelaws\\List_Transfer.doc";
		object ConfirmConversions = Missing.Value;
		object ReadOnly = Missing.Value;
		object AddToRecentFiles = Missing.Value;
		object PasswordDocument = Missing.Value;
		object PasswordTemplate = Missing.Value;
		object Revert = Missing.Value;
		object WritePasswordDocument = Missing.Value;
		object WritePasswordTemplate = Missing.Value;
		object Format = Missing.Value;
		object Encoding = Missing.Value;
		object Visible = Missing.Value;
		object OpenAndRepair = Missing.Value;
		object DocumentDirection = Missing.Value;
		object NoEncodingDialog = Missing.Value;
		object XMLTransform = Missing.Value;
		document = documents.Open(ref FileName, ref ConfirmConversions, ref ReadOnly, ref AddToRecentFiles, ref PasswordDocument, ref PasswordTemplate, ref Revert, ref WritePasswordDocument, ref WritePasswordTemplate, ref Format, ref Encoding, ref Visible, ref OpenAndRepair, ref DocumentDirection, ref NoEncodingDialog, ref XMLTransform);
		application.Visible = true;
	}

	private void ShareCertificateToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Microsoft.Office.Interop.Word.Application application = new Microsoft.Office.Interop.Word.ApplicationClass();
		Document document = new DocumentClass();
		Documents documents = application.Documents;
		object Template = Constant.CnString2.Trim() + "\\Data\\Byelaws\\1.doc";
		object NewTemplate = Missing.Value;
		object DocumentType = Missing.Value;
		object Visible = Missing.Value;
		document = documents.Add(ref Template, ref NewTemplate, ref DocumentType, ref Visible);
		application.Visible = true;
	}

	private void MemberDetailFormToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Microsoft.Office.Interop.Word.Application application = new Microsoft.Office.Interop.Word.ApplicationClass();
		Document document = new DocumentClass();
		Documents documents = application.Documents;
		object Template = Constant.CnString2.Trim() + "\\Data\\Byelaws\\Members_Details.doc";
		object NewTemplate = Missing.Value;
		object DocumentType = Missing.Value;
		object Visible = Missing.Value;
		document = documents.Add(ref Template, ref NewTemplate, ref DocumentType, ref Visible);
		application.Visible = true;
	}

	private void SocietyDetailFormToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Microsoft.Office.Interop.Word.Application application = new Microsoft.Office.Interop.Word.ApplicationClass();
		Document document = new DocumentClass();
		Documents documents = application.Documents;
		object Template = Constant.CnString2.Trim() + "\\Data\\Byelaws\\Society_Details.doc";
		object NewTemplate = Missing.Value;
		object DocumentType = Missing.Value;
		object Visible = Missing.Value;
		document = documents.Add(ref Template, ref NewTemplate, ref DocumentType, ref Visible);
		application.Visible = true;
	}

	private void OtherFormatsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Microsoft.Office.Interop.Excel.Application application = new Microsoft.Office.Interop.Excel.ApplicationClass();
		Workbook workbook = application.Workbooks.Open(Constant.CnString2.Trim() + "\\Data\\OtherReports\\Other_Report_Index.xlsx", Missing.Value, true, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		application.Visible = true;
	}

	private void ToolStripMenuItem10_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberAdjustmentPrint.lblType.Text = "MAdj";
		MyProject.Forms.frmReportMemberAdjustmentPrint.ShowDialog();
		MyProject.Forms.frmReportMemberAdjustmentPrint = null;
	}

	private void CommitteeMasterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmCommittee.ShowDialog();
		MyProject.Forms.frmCommittee = null;
	}

	private void CheckDifferenceToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmCheckDiff.ShowDialog();
		MyProject.Forms.frmCheckDiff = null;
	}

	private void OpeningBalancesToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmOpeningBalance.ShowDialog();
			MyProject.Forms.frmOpeningBalance = null;
		}
	}

	private void IToolStripMenuItem_Click(object sender, EventArgs e)
	{
	}

	private void MultiJRegisterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		JLISTMulti jLISTMulti = new JLISTMulti();
		jLISTMulti.ShowDialog();
	}

	private void ShareRegisterMultiUpdateToolStripMenuItem_Click(object sender, EventArgs e)
	{
		SLISTMultiple sLISTMultiple = new SLISTMultiple();
		sLISTMultiple.ShowDialog();
	}

	private void IRegisterMulitUpdateToolStripMenuItem_Click(object sender, EventArgs e)
	{
		ILISTMultiple iLISTMultiple = new ILISTMultiple();
		iLISTMultiple.ShowDialog();
		iLISTMultiple = null;
	}

	private void TransferFlatToolStripMenuItem_Click(object sender, EventArgs e)
	{
		frmFlatTransfer frmFlatTransfer2 = new frmFlatTransfer();
		frmFlatTransfer2.ShowDialog();
		frmFlatTransfer2 = null;
	}

	private void MemberListToolStripMenuItem_Click(object sender, EventArgs e)
	{
		frmMemberListReport frmMemberListReport2 = new frmMemberListReport();
		frmMemberListReport2.ShowDialog();
		frmMemberListReport2 = null;
	}

	private void ElectionListToolStripMenuItem_Click(object sender, EventArgs e)
	{
		frmMemberElectionListReport frmMemberElectionListReport2 = new frmMemberElectionListReport();
		frmMemberElectionListReport2.ShowDialog();
		frmMemberElectionListReport2 = null;
	}

	private void ToolStripMenuItem11_Click(object sender, EventArgs e)
	{
		frmMemberListTransferReport frmMemberListTransferReport2 = new frmMemberListTransferReport();
		frmMemberListTransferReport2.ShowDialog();
		frmMemberListTransferReport2 = null;
	}

	private void MemberAccountToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Member Account";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
	}

	private void WithoutAttachmentToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Blank Mail";
			MyProject.Forms.frmEmailMemberAccount.txtBodyOs.Text = "";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
	}

	private void ReceiptToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Receipt";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
	}

	private void BillToolStripMenuItem_Click(object sender, EventArgs e)
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
		System.Data.DataTable dataTable = new System.Data.DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "1. Half Page (Bill)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill";
			MyProject.Forms.frmEmailMemberAccount.rb3.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.Text = "1. Half Page (Bill)";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "2. Half Page Vertical (Bill)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill";
			MyProject.Forms.frmEmailMemberAccount.rb5.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.Text = "2. Half Page Vertical (Bill)";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "3. Half Page Vertical Double (Bill)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill";
			MyProject.Forms.frmEmailMemberAccount.rb6.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.Text = "3. Half Page Vertical Double (Bill)";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "4. Full Page (Bill)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill";
			MyProject.Forms.frmEmailMemberAccount.rb10.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.Text = "4. Full Page (Bill)";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "5. Full Page New (Bill)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill";
			MyProject.Forms.frmEmailMemberAccount.rb11.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.Text = "5. Full Page New (Bill)";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "6. Half Page (Bill with Receipt)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmEmailMemberAccount.rb3.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.Text = "6. Half Page (Bill with Receipt)";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "7. Full Page - 21 Head (Bill with Receipt)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmEmailMemberAccount.rb9.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.Text = "7. Full Page - 21 Head (Bill with Receipt)";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "8. Full Page - 14 Head New (Bill with Receipt)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmEmailMemberAccount.rb11.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.Text = "8. Full Page - 14 Head New (Bill with Receipt)";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "9. Full Page - 14 Head Old (Bill with Receipt)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmEmailMemberAccount.rb4.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.Text = "9. Full Page - 14 Head Old (Bill with Receipt)";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "10. Full Page - 21 Head New (Bill with Receipt)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmEmailMemberAccount.rb12.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.Text = "10. Full Page - 21 Head New (Bill with Receipt)";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "11.Full Page - 21 Head (Bill with Receipt) Format-1", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmEmailMemberAccount.rb17.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.Text = "11.Full Page - 21 Head (Bill with Receipt) Format-1";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "12.Full Page - 21 Head (Bill with Receipt) Format-2", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmEmailMemberAccount.rb18.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.Text = "12.Full Page - 21 Head (Bill with Receipt) Format-2";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "G01.Full Page - GST (Bill with Receipt)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmEmailMemberAccount.rb7.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.Text = "G01.Full Page - GST (Bill with Receipt)";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "G02.Full Page - GST1 (Bill with Receipt)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmEmailMemberAccount.rb8.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.Text = "G02.Full Page - GST1 (Bill with Receipt)";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "G03.Full Page - GST (Bill with Receipt)(With address)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmEmailMemberAccount.rb16.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.Text = "G03.Full Page - GST (Bill with Receipt)(With address)";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "M01. Half Page - vertical (Marathi)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill";
			MyProject.Forms.frmEmailMemberAccount.rb13.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.txtBillHeading.Text = "द\u0947यक";
			MyProject.Forms.frmEmailMemberAccount.Text = "M01. Half Page - vertical (Marathi)";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "M02. Full Page - 21 Head New (Bill with Receipt)(Marathi)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmEmailMemberAccount.rb15.Checked = true;
			MyProject.Forms.frmEmailMemberAccount.txtBillHeading.Text = "द\u0947यक";
			MyProject.Forms.frmEmailMemberAccount.Text = "M02. Full Page - 21 Head New (Bill with Receipt)(Marathi)";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
	}

	private void OutstandingListToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Member Outstanding";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
	}

	private void MemberRegisterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Member Register";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
	}

	private void MemberMasterFromExcelToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if ((Operators.CompareString(Constant.loginLevel, "1", false) == 0) | (Operators.CompareString(Constant.loginLevel, "2", false) == 0))
		{
			MyProject.Forms.frmImportMemberMaster.ShowDialog();
			MyProject.Forms.frmImportMemberMaster = null;
		}
	}

	private void BankListFromOtherSocietyToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmImportBankList.lblType.Text = "Bank";
		MyProject.Forms.frmImportBankList.ShowDialog();
		MyProject.Forms.frmImportBankList = null;
	}

	private void PersonListFromOtherSocietyToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmImportBankList.lblType.Text = "Person";
		MyProject.Forms.frmImportBankList.ShowDialog();
		MyProject.Forms.frmImportBankList = null;
	}

	private void ToolStripMenuItem12_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmImportBankList.lblType.Text = "Particular";
		MyProject.Forms.frmImportBankList.ShowDialog();
		MyProject.Forms.frmImportBankList = null;
	}

	private void GroupAccountMasterFromOtherSoceityToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmImportBankList.lblType.Text = "Account";
			MyProject.Forms.frmImportBankList.ShowDialog();
			MyProject.Forms.frmImportBankList = null;
		}
	}

	private void MemberOpeningBalanceBifurcationToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmMemberBillMasterSelect.lblType.Text = "2";
			MyProject.Forms.frmMemberBillMasterSelect.lblHeading.Text = " Member Opening Balance ";
			MyProject.Forms.frmMemberBillMasterSelect.ShowDialog();
		}
	}

	private void ToolStripMenuItem13_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberReceiptPrint.lblType.Text = "MRct";
		MyProject.Forms.frmReportMemberReceiptPrint.lblReportType.Text = "1";
		MyProject.Forms.frmReportMemberReceiptPrint.ShowDialog();
		MyProject.Forms.frmReportMemberReceiptPrint = null;
	}

	private void SocietyMasterReceiptRemarkToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmSocietyMasterReceipt.ShowDialog();
			MyProject.Forms.frmSocietyMaster = null;
		}
	}

	private void SetBillPrintingOptionToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmSocietyMasterBillPrintSet.ShowDialog();
			MyProject.Forms.frmSocietyMaster = null;
		}
	}

	private void HalfPageToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportBillFullPage.lblType.Text = "MDbn";
		MyProject.Forms.frmReportBillFullPage.rb3.Checked = true;
		MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "DEBIT NOTE";
		MyProject.Forms.frmReportBillFullPage.ShowDialog();
		MyProject.Forms.frmReportBillFullPage = null;
	}

	private void FullPage14HeadToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportBillFullPage.lblType.Text = "MDbn";
		MyProject.Forms.frmReportBillFullPage.rb10.Checked = true;
		MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "DEBIT NOTE";
		MyProject.Forms.frmReportBillFullPage.ShowDialog();
		MyProject.Forms.frmReportBillFullPage = null;
	}

	private void FullPage21HeadToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportBillFullPage.lblType.Text = "MDbn";
		MyProject.Forms.frmReportBillFullPage.rb11.Checked = true;
		MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "DEBIT NOTE";
		MyProject.Forms.frmReportBillFullPage.ShowDialog();
		MyProject.Forms.frmReportBillFullPage = null;
	}

	private void FullPage14HeadToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportBillFullPage.lblType.Text = "MCrn";
		MyProject.Forms.frmReportBillFullPage.rb10.Checked = true;
		MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "CREDIT NOTE";
		MyProject.Forms.frmReportBillFullPage.ShowDialog();
		MyProject.Forms.frmReportBillFullPage = null;
	}

	private void HalfPageToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportBillFullPage.lblType.Text = "MCrn";
		MyProject.Forms.frmReportBillFullPage.rb3.Checked = true;
		MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "CREDIT NOTE";
		MyProject.Forms.frmReportBillFullPage.ShowDialog();
		MyProject.Forms.frmReportBillFullPage = null;
	}

	private void FullPage21HeadToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportBillFullPage.lblType.Text = "MCrn";
		MyProject.Forms.frmReportBillFullPage.rb11.Checked = true;
		MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "CREDIT NOTE";
		MyProject.Forms.frmReportBillFullPage.ShowDialog();
		MyProject.Forms.frmReportBillFullPage = null;
	}

	private void GSTMasterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmSocietyMasterGST.ShowDialog();
			MyProject.Forms.frmSocietyMaster = null;
		}
	}

	private void GSTCalculateToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmGSTCalculate.ShowDialog();
			MyProject.Forms.frmGSTCalculate = null;
		}
	}

	private void HalfPageGSTVerticalDoubleBillToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportBillFullPage.lblType.Text = "MBil";
		MyProject.Forms.frmReportBillFullPage.rb7.Checked = true;
		MyProject.Forms.frmReportBillFullPage.txtBillHeading.Text = "BILL";
		MyProject.Forms.frmReportBillFullPage.ShowDialog();
		MyProject.Forms.frmReportBillFullPage = null;
	}

	private void ListToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmMemberExportList.btnExport.Visible = true;
		MyProject.Forms.frmMemberExportList.btnPreviewForm.Visible = false;
		MyProject.Forms.frmMemberExportList.ShowDialog();
		MyProject.Forms.frmMemberExportList = null;
	}

	private void FormToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmMemberExportList.btnExport.Visible = false;
		MyProject.Forms.frmMemberExportList.btnPreviewForm.Visible = true;
		MyProject.Forms.frmMemberExportList.ShowDialog();
		MyProject.Forms.frmMemberExportList = null;
	}

	private void OtherInfoToolStripMenuItem_Click(object sender, EventArgs e)
	{
		string text = Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + "_OtherRemark.doc";
		Microsoft.Office.Interop.Word.Application application = new Microsoft.Office.Interop.Word.ApplicationClass();
		Document document = new DocumentClass();
		object XMLTransform;
		object NoEncodingDialog;
		object DocumentDirection;
		object OpenAndRepair;
		object Visible;
		object Encoding;
		object Format;
		object WritePasswordTemplate;
		object WritePasswordDocument;
		object Revert;
		object PasswordTemplate;
		object PasswordDocument;
		object AddToRecentFiles;
		object ReadOnly;
		object ConfirmConversions;
		object FileName;
		if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text))
		{
			File.Copy(Constant.CnString2 + "\\Data\\Society_Other_Remark.doc", text, overwrite: true);
			Documents documents = application.Documents;
			FileName = text;
			ConfirmConversions = Missing.Value;
			ReadOnly = Missing.Value;
			AddToRecentFiles = Missing.Value;
			PasswordDocument = Missing.Value;
			PasswordTemplate = Missing.Value;
			Revert = Missing.Value;
			WritePasswordDocument = Missing.Value;
			WritePasswordTemplate = Missing.Value;
			Format = Missing.Value;
			Encoding = Missing.Value;
			Visible = Missing.Value;
			OpenAndRepair = Missing.Value;
			DocumentDirection = Missing.Value;
			NoEncodingDialog = Missing.Value;
			XMLTransform = Missing.Value;
			Document document2 = documents.Open(ref FileName, ref ConfirmConversions, ref ReadOnly, ref AddToRecentFiles, ref PasswordDocument, ref PasswordTemplate, ref Revert, ref WritePasswordDocument, ref WritePasswordTemplate, ref Format, ref Encoding, ref Visible, ref OpenAndRepair, ref DocumentDirection, ref NoEncodingDialog, ref XMLTransform);
			text = Conversions.ToString(FileName);
			document = document2;
			Tables tables = document.Tables;
			Bookmarks bookmarks = document.Bookmarks;
			XMLTransform = "\\endofdoc";
			Microsoft.Office.Interop.Word.Range range = bookmarks[ref XMLTransform].Range;
			NoEncodingDialog = Missing.Value;
			DocumentDirection = Missing.Value;
			Table table = tables.Add(range, 3, 3, ref NoEncodingDialog, ref DocumentDirection);
			table.Range.ParagraphFormat.SpaceAfter = 6f;
			table.Cell(1, 1).Range.Text = Constant.societyname;
			Documents documents2 = application.Documents;
			XMLTransform = WdSaveOptions.wdSaveChanges;
			NoEncodingDialog = Missing.Value;
			DocumentDirection = Missing.Value;
			documents2.Close(ref XMLTransform, ref NoEncodingDialog, ref DocumentDirection);
		}
		Documents documents3 = application.Documents;
		XMLTransform = text;
		NoEncodingDialog = Missing.Value;
		DocumentDirection = Missing.Value;
		OpenAndRepair = Missing.Value;
		Visible = Missing.Value;
		Encoding = Missing.Value;
		Format = Missing.Value;
		WritePasswordTemplate = Missing.Value;
		WritePasswordDocument = Missing.Value;
		Revert = Missing.Value;
		PasswordTemplate = Missing.Value;
		PasswordDocument = Missing.Value;
		AddToRecentFiles = Missing.Value;
		ReadOnly = Missing.Value;
		ConfirmConversions = Missing.Value;
		FileName = Missing.Value;
		Document document3 = documents3.Open(ref XMLTransform, ref NoEncodingDialog, ref DocumentDirection, ref OpenAndRepair, ref Visible, ref Encoding, ref Format, ref WritePasswordTemplate, ref WritePasswordDocument, ref Revert, ref PasswordTemplate, ref PasswordDocument, ref AddToRecentFiles, ref ReadOnly, ref ConfirmConversions, ref FileName);
		text = Conversions.ToString(XMLTransform);
		document = document3;
		application.Visible = true;
		application = null;
	}

	private void MemberReceiptFromExcelToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmImportMemberReceipt.ShowDialog();
			MyProject.Forms.frmImportMemberReceipt = null;
		}
	}

	private void A4ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		JregisterBlank jregisterBlank = new JregisterBlank();
		frmCRShow frmCRShow2 = new frmCRShow();
		((ReportDocument)jregisterBlank).SetParameterValue("societyname", (object)Constant.societyname);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = jregisterBlank;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}

	private void A4PaperToolStripMenuItem_Click(object sender, EventArgs e)
	{
		ShareRegisterBlank shareRegisterBlank = new ShareRegisterBlank();
		frmCRShow frmCRShow2 = new frmCRShow();
		((ReportDocument)shareRegisterBlank).SetParameterValue("societyname", (object)Constant.societyname);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = shareRegisterBlank;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}

	private void A4PaperToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		NregisterBlank nregisterBlank = new NregisterBlank();
		frmCRShow frmCRShow2 = new frmCRShow();
		((ReportDocument)nregisterBlank).SetParameterValue("societyname", (object)Constant.societyname);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = nregisterBlank;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}

	private void A4PaperToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		IregisterBlank iregisterBlank = new IregisterBlank();
		frmCRShow frmCRShow2 = new frmCRShow();
		((ReportDocument)iregisterBlank).SetParameterValue("societyname", (object)Constant.societyname);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = iregisterBlank;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}

	private void LegalPaperToolStripMenuItem_Click(object sender, EventArgs e)
	{
		JregisterBlankLegal jregisterBlankLegal = new JregisterBlankLegal();
		frmCRShow frmCRShow2 = new frmCRShow();
		((ReportDocument)jregisterBlankLegal).SetParameterValue("societyname", (object)Constant.societyname);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = jregisterBlankLegal;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}

	private void LegalPaperToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		ShareRegisterBlankLegal shareRegisterBlankLegal = new ShareRegisterBlankLegal();
		frmCRShow frmCRShow2 = new frmCRShow();
		((ReportDocument)shareRegisterBlankLegal).SetParameterValue("societyname", (object)Constant.societyname);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = shareRegisterBlankLegal;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}

	private void LegalPaperToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		NregisterBlankLegal nregisterBlankLegal = new NregisterBlankLegal();
		frmCRShow frmCRShow2 = new frmCRShow();
		((ReportDocument)nregisterBlankLegal).SetParameterValue("societyname", (object)Constant.societyname);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = nregisterBlankLegal;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}

	private void LegalPaperToolStripMenuItem3_Click(object sender, EventArgs e)
	{
		IregisterBlankLegal iregisterBlankLegal = new IregisterBlankLegal();
		frmCRShow frmCRShow2 = new frmCRShow();
		((ReportDocument)iregisterBlankLegal).SetParameterValue("societyname", (object)Constant.societyname);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = iregisterBlankLegal;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}

	private void ToolStripMenuItem13_Click_1(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmMemberBillMasterSelect.lblType.Text = "3";
			MyProject.Forms.frmMemberBillMasterSelect.lblHeading.Text = " Member Bill Master ";
			MyProject.Forms.frmMemberBillMasterSelect.ShowDialog();
		}
	}

	private void ToolStripMenuItem16_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmYearExten.ShowDialog();
			MyProject.Forms.frmYearExten = null;
		}
	}

	private void PaymentFromExcelToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmImportPayment.ShowDialog();
			MyProject.Forms.frmImportPayment = null;
		}
	}

	private void MemberConfirmationToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Balance Confirmation Letter";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
	}

	private void ToolStripButton20_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmSocSelectionChange.ShowDialog();
		MyProject.Forms.frmSocSelectionChange = null;
	}

	private void ToolStripButton22_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "M";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			MyProject.Forms.frmMember.ShowDialog();
			MyProject.Forms.frmMember = null;
		}
	}

	private void IncomeExpenditureAcMarathiToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportIncomeExpenditureMarathi.ShowDialog();
		MyProject.Forms.frmReportIncomeExpenditureMarathi = null;
	}

	private void BalanceSheetMarathiToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportBalanceSheetMarathi.ShowDialog();
		MyProject.Forms.frmReportBalanceSheetMarathi = null;
	}

	private void MessageToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Blank Mail";
			MyProject.Forms.frmWhatsupMemberAccount.txtBodyOs.Text = "";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
	}

	private void OutstandingReminderToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Member Outstanding";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
	}

	private void ReceiptToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Receipt";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
	}

	private void MemberAccountToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Member Account";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
	}

	private void ToolStripMenuItem19_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmWhatsupSetting.ShowDialog();
			MyProject.Forms.frmWhatsupSetting = null;
		}
	}

	private void MemberRegisterToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Member Register";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
	}

	private void BalanceConfirmationLetterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Balance Confirmation Letter";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
	}

	private void MessageWithPdfToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Pdf Mail";
			MyProject.Forms.frmEmailMemberAccount.txtBodyOs.Text = "";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
	}

	private void MessageWithPdfToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Pdf Mail";
			MyProject.Forms.frmWhatsupMemberAccount.txtBodyOs.Text = "";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
	}

	private void SelectedBillingMasterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmMemberMasterSelected.ShowDialog();
			MyProject.Forms.frmMemberMasterSelected = null;
		}
	}

	private void JournalVoucherToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportPayment.lblType.Text = "Jrnl";
		MyProject.Forms.frmReportPayment.ShowDialog();
	}

	private void SocietyMasterReceiptRemarkToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			MyProject.Forms.frmSocietyMasterRecRek.ShowDialog();
			MyProject.Forms.frmSocietyMasterRecRek = null;
		}
	}

	private void ReceiptFromExcelToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmImportReceipt.ShowDialog();
			MyProject.Forms.frmImportReceipt = null;
		}
	}

	private void FundRegisterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportFundRegister.ShowDialog();
		MyProject.Forms.frmReportFundRegister = null;
	}

	private void OutstandingLetterToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmEmailMemberAccount.lblReportType.Text = "Outstanding Letter";
			MyProject.Forms.frmEmailMemberAccount.ShowDialog();
			MyProject.Forms.frmEmailMemberAccount = null;
		}
	}

	private void ToolStripMenuItem20_Click(object sender, EventArgs e)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
			if (MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount >= 1)
			{
				MyProject.Forms.frmMemReceipt.lblTrType.Text = "MJnl";
				MyProject.Forms.frmMemReceipt.Text = "Member Journal List";
				MyProject.Forms.frmMemReceipt.ShowDialog();
				MyProject.Forms.frmMemReceipt = null;
			}
			else
			{
				Interaction.MsgBox((object)"First create Member Account", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void ToolStripMenuItem21_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportPVRegister.lblType.Text = "MJnl";
		MyProject.Forms.frmReportPVRegister.ShowDialog();
		MyProject.Forms.frmReportPVRegister = null;
	}

	private void NormalToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberBillRegisterNew.lblType.Text = "MBil";
		MyProject.Forms.frmReportMemberBillRegisterNew.ShowDialog();
		MyProject.Forms.frmReportMemberBillRegisterNew = null;
	}

	private void BillRegisgerWithReceiptToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberBillRegisterNewReceipt.lblType.Text = "MBil";
		MyProject.Forms.frmReportMemberBillRegisterNewReceipt.ShowDialog();
		MyProject.Forms.frmReportMemberBillRegisterNewReceipt = null;
	}

	private void GSTBillRegisterToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberBillRegisterNewGST.lblType.Text = "MBil";
		MyProject.Forms.frmReportMemberBillRegisterNewGST.ShowDialog();
		MyProject.Forms.frmReportMemberBillRegisterNewGST = null;
	}

	private void FullPage21HeadBillWithReceiptFormat2ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportBillWithReceipt.rb9.Checked = true;
		MyProject.Forms.frmReportBillWithReceipt.txtBillHeading.Text = "BILL";
		MyProject.Forms.frmReportBillWithReceipt.ShowDialog();
		MyProject.Forms.frmReportBillWithReceipt = null;
	}

	private void AllToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel.ToString().Trim(), "3", false) != 0 && Operators.CompareString(Constant.loginLevel.ToString().Trim(), "4", false) != 0)
		{
			MyProject.Forms.frmPaymentVerify.lblAllCheckUncheck.Text = "ALL";
			MyProject.Forms.frmPaymentVerify.ShowDialog();
			MyProject.Forms.frmPaymentVerify = null;
		}
	}

	private void VoucherCheckReportToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportVoucherCheck.ShowDialog();
		MyProject.Forms.frmReportVoucherCheck = null;
	}

	private void OkToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel.ToString().Trim(), "3", false) != 0 && Operators.CompareString(Constant.loginLevel.ToString().Trim(), "4", false) != 0)
		{
			MyProject.Forms.frmPaymentVerify.lblAllCheckUncheck.Text = "UNCHECK";
			MyProject.Forms.frmPaymentVerify.ShowDialog();
			MyProject.Forms.frmPaymentVerify = null;
		}
	}

	private void CheckToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel.ToString().Trim(), "3", false) != 0 && Operators.CompareString(Constant.loginLevel.ToString().Trim(), "4", false) != 0)
		{
			MyProject.Forms.frmPaymentVerify.lblAllCheckUncheck.Text = "CHECK";
			MyProject.Forms.frmPaymentVerify.ShowDialog();
			MyProject.Forms.frmPaymentVerify = null;
		}
	}

	private void BillFormatToolStripMenuItem_Click(object sender, EventArgs e)
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
		System.Data.DataTable dataTable = new System.Data.DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "1. Half Page (Bill)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill";
			MyProject.Forms.frmWhatsupMemberAccount.rb3.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.Text = "1. Half Page (Bill)";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "2. Half Page Vertical (Bill)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill";
			MyProject.Forms.frmWhatsupMemberAccount.rb5.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.Text = "2. Half Page Vertical (Bill)";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "3. Half Page Vertical Double (Bill)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill";
			MyProject.Forms.frmWhatsupMemberAccount.rb6.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.Text = "3. Half Page Vertical Double (Bill)";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "4. Full Page (Bill)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill";
			MyProject.Forms.frmWhatsupMemberAccount.rb10.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.Text = "4. Full Page (Bill)";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "5. Full Page New (Bill)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill";
			MyProject.Forms.frmWhatsupMemberAccount.rb11.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.Text = "5. Full Page New (Bill)";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "6. Half Page (Bill with Receipt)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmWhatsupMemberAccount.rb3.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.Text = "6. Half Page (Bill with Receipt)";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "7. Full Page - 21 Head (Bill with Receipt)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmWhatsupMemberAccount.rb9.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.Text = "7. Full Page - 21 Head (Bill with Receipt)";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "8. Full Page - 14 Head New (Bill with Receipt)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmWhatsupMemberAccount.rb11.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.Text = "8. Full Page - 14 Head New (Bill with Receipt)";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "9. Full Page - 14 Head Old (Bill with Receipt)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmWhatsupMemberAccount.rb4.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.Text = "9. Full Page - 14 Head Old (Bill with Receipt)";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "10. Full Page - 21 Head New (Bill with Receipt)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmWhatsupMemberAccount.rb12.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.Text = "10. Full Page - 21 Head New (Bill with Receipt)";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "11.Full Page - 21 Head (Bill with Receipt) Format-1", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmWhatsupMemberAccount.rb17.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.Text = "11.Full Page - 21 Head (Bill with Receipt) Format-1";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "12.Full Page - 21 Head (Bill with Receipt) Format-2", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmWhatsupMemberAccount.rb18.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.Text = "12.Full Page - 21 Head (Bill with Receipt) Format-2";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "G01.Full Page - GST (Bill with Receipt)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmWhatsupMemberAccount.rb7.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.Text = "G01.Full Page - GST (Bill with Receipt)";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "G02.Full Page - GST1 (Bill with Receipt)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmWhatsupMemberAccount.rb8.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.Text = "G02.Full Page - GST1 (Bill with Receipt)";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "G03.Full Page - GST (Bill with Receipt)(With address)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmWhatsupMemberAccount.rb16.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.Text = "G03.Full Page - GST (Bill with Receipt)(With address)";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "M01. Half Page - vertical (Marathi)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill";
			MyProject.Forms.frmWhatsupMemberAccount.rb13.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.txtBillHeading.Text = "द\u0947यक";
			MyProject.Forms.frmWhatsupMemberAccount.Text = "M01. Half Page - vertical (Marathi)";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
		if (Operators.CompareString(DataGridView2.Rows[0].Cells[65].Value.ToString().Trim(), "M02. Full Page - 21 Head New (Bill with Receipt)(Marathi)", false) == 0 && Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			MyProject.Forms.frmWhatsupMemberAccount.lblReportType.Text = "Bill With Receipt";
			MyProject.Forms.frmWhatsupMemberAccount.rb15.Checked = true;
			MyProject.Forms.frmWhatsupMemberAccount.txtBillHeading.Text = "द\u0947यक";
			MyProject.Forms.frmWhatsupMemberAccount.Text = "M02. Full Page - 21 Head New (Bill with Receipt)(Marathi)";
			MyProject.Forms.frmWhatsupMemberAccount.ShowDialog();
			MyProject.Forms.frmWhatsupMemberAccount = null;
		}
	}

	private void CodeWiseToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportAccountLedgerNew.ShowDialog();
		MyProject.Forms.frmReportAccountLedgerNew = null;
	}

	private void GroupWiseToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportAccountLedgerNewGroup.ShowDialog();
		MyProject.Forms.frmReportAccountLedgerNew = null;
	}

	private void BooksOfAccountToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmBOA.ShowDialog();
		MyProject.Forms.frmBOA = null;
	}

	private void BooksOfAccountTableFromOtherSocietyToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmImportBankList.lblType.Text = "BOA";
		MyProject.Forms.frmImportBankList.ShowDialog();
		MyProject.Forms.frmImportBankList = null;
	}

	private void WhatsNewIn202425ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Process.Start(Constant.CnString2 + "\\Data\\Whatsnew2425.pdf");
	}
}
