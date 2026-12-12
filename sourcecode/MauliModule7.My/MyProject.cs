using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7.My;

[StandardModule]
[HideModuleName]
[GeneratedCode("MyTemplate", "8.0.0.0")]
internal sealed class MyProject
{
	[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class MyForms
	{
		public DeleteDialog m_DeleteDialog;

		public Dialog1 m_Dialog1;

		public frmAboutUs m_frmAboutUs;

		public frmAboutUsMenu m_frmAboutUsMenu;

		public frmAccount m_frmAccount;

		public frmAccountDetail m_frmAccountDetail;

		public frmAccountDetailDirect m_frmAccountDetailDirect;

		public frmAllGroup m_frmAllGroup;

		public frmAlterNo m_frmAlterNo;

		public frmAlterNoVendor m_frmAlterNoVendor;

		public frmAutoBill m_frmAutoBill;

		public frmAutoBillChange m_frmAutoBillChange;

		public frmAutoBillDelete m_frmAutoBillDelete;

		public frmBackUp m_frmBackUp;

		public frmBankReco m_frmBankReco;

		public frmBillMasterOnOff m_frmBillMasterOnOff;

		public frmBillSetting m_frmBillSetting;

		public frmBOA m_frmBOA;

		public frmBOADetail m_frmBOADetail;

		public frmCalculate m_frmCalculate;

		public frmCalculateDayWise m_frmCalculateDayWise;

		public frmCheckDiff m_frmCheckDiff;

		public frmCloseConfirm m_frmCloseConfirm;

		public frmCommittee m_frmCommittee;

		public frmCommitteeDetail m_frmCommitteeDetail;

		public frmCommitteeList m_frmCommitteeList;

		public frmConstantGrid m_frmConstantGrid;

		public frmCRShow m_frmCRShow;

		public frmDefaultGroupSetting m_frmDefaultGroupSetting;

		public frmDeleteFolder m_frmDeleteFolder;

		public frmDigAccountSelection m_frmDigAccountSelection;

		public frmDigAutoMasterAdd m_frmDigAutoMasterAdd;

		public frmDigMemberSelection m_frmDigMemberSelection;

		public frmDigMemberSelection1 m_frmDigMemberSelection1;

		public frmDigNumber m_frmDigNumber;

		public frmDigNumberJreg m_frmDigNumberJreg;

		public frmDigNumberRange m_frmDigNumberRange;

		public frmDigNumberStat m_frmDigNumberStat;

		public frmDigPeriodRange m_frmDigPeriodRange;

		public frmDigPeriodRangeRec m_frmDigPeriodRangeRec;

		public frmDigPeriodRangeUpto m_frmDigPeriodRangeUpto;

		public frmDigSearch m_frmDigSearch;

		public frmEmailMember m_frmEmailMember;

		public frmEmailMemberAccount m_frmEmailMemberAccount;

		public frmEmailSetting m_frmEmailSetting;

		public frmFDRDetail m_frmFDRDetail;

		public frmFDRReminder m_frmFDRReminder;

		public frmFlatTransfer m_frmFlatTransfer;

		public frmFlatTransferDetail m_frmFlatTransferDetail;

		public frmGroup m_frmGroup;

		public frmGroupDetail m_frmGroupDetail;

		public frmGroupDetailDirect m_frmGroupDetailDirect;

		public frmGSTCalculate m_frmGSTCalculate;

		public frmImportBankList m_frmImportBankList;

		public frmImportMemberMaster m_frmImportMemberMaster;

		public frmImportMemberReceipt m_frmImportMemberReceipt;

		public frmImportPayment m_frmImportPayment;

		public frmImportReceipt m_frmImportReceipt;

		public frmImportStatMaster m_frmImportStatMaster;

		public frmJournal m_frmJournal;

		public frmJournalDetail m_frmJournalDetail;

		public frmJournalDetailDirect m_frmJournalDetailDirect;

		public frmListCall m_frmListCall;

		public frmListcashaccount m_frmListcashaccount;

		public frmListGroup m_frmListGroup;

		public frmListMember m_frmListMember;

		public frmMember m_frmMember;

		public frmMember1 m_frmMember1;

		public frmMemberBillMaster m_frmMemberBillMaster;

		public frmMemberBillMasterSelect m_frmMemberBillMasterSelect;

		public frmMemberdetails m_frmMemberdetails;

		public frmMemberdetailsDirect m_frmMemberdetailsDirect;

		public frmMemberElectionListReport m_frmMemberElectionListReport;

		public frmMemberExportList m_frmMemberExportList;

		public frmMemberJournalDetail m_frmMemberJournalDetail;

		public frmMemberListReport m_frmMemberListReport;

		public frmMemberListTransferReport m_frmMemberListTransferReport;

		public frmMemberMaster m_frmMemberMaster;

		public frmMemberMasterSelected m_frmMemberMasterSelected;

		public frmMemberShowdetails m_frmMemberShowdetails;

		public frmMemBilldetail m_frmMemBilldetail;

		public frmMemBilldetailDirect m_frmMemBilldetailDirect;

		public frmMemBilling m_frmMemBilling;

		public frmMemReceipt m_frmMemReceipt;

		public frmMemReceiptDetail m_frmMemReceiptDetail;

		public frmMemReceiptDetailBif m_frmMemReceiptDetailBif;

		public frmMemReceiptDetailBifDirect m_frmMemReceiptDetailBifDirect;

		public frmMemReceiptDetailDirect m_frmMemReceiptDetailDirect;

		public frmMenu m_frmMenu;

		public frmMultiReceiptMaster m_frmMultiReceiptMaster;

		public frmMultiReceiptMaster1 m_frmMultiReceiptMaster1;

		public frmMultiReceiptMemberSelect m_frmMultiReceiptMemberSelect;

		public frmMultiReceiptMemberSelect1 m_frmMultiReceiptMemberSelect1;

		public frmOpeningBalance m_frmOpeningBalance;

		public frmOpeningRecoDetail m_frmOpeningRecoDetail;

		public frmPartList m_frmPartList;

		public frmPath m_frmPath;

		public frmPathListAdd m_frmPathListAdd;

		public frmPayment m_frmPayment;

		public frmPaymentDetails m_frmPaymentDetails;

		public frmPaymentDetailsDirect m_frmPaymentDetailsDirect;

		public frmPaymentVerify m_frmPaymentVerify;

		public frmRebuild m_frmRebuild;

		public frmReceipt m_frmReceipt;

		public frmReceiptDetails m_frmReceiptDetails;

		public frmRenumber m_frmRenumber;

		public frmRenumberConfirmDialog m_frmRenumberConfirmDialog;

		public frmReportAccountCashBank m_frmReportAccountCashBank;

		public frmReportAccountLedger m_frmReportAccountLedger;

		public frmReportAccountLedgerNew m_frmReportAccountLedgerNew;

		public frmReportAccountLedgerNewGroup m_frmReportAccountLedgerNewGroup;

		public frmReportAccountLedgerShow m_frmReportAccountLedgerShow;

		public frmreportAccountList m_frmreportAccountList;

		public frmReportBalanceSheet m_frmReportBalanceSheet;

		public frmReportBalanceSheetMarathi m_frmReportBalanceSheetMarathi;

		public frmReportBankReco m_frmReportBankReco;

		public frmReportBillDetail m_frmReportBillDetail;

		public frmReportBillFullPage m_frmReportBillFullPage;

		public frmReportBillWithReceipt m_frmReportBillWithReceipt;

		public frmReportFundRegister m_frmReportFundRegister;

		public frmReportGroupList m_frmReportGroupList;

		public frmReportIncomeExpenditure m_frmReportIncomeExpenditure;

		public frmReportIncomeExpenditureMarathi m_frmReportIncomeExpenditureMarathi;

		public frmReportMemAcc m_frmReportMemAcc;

		public frmReportMemberAccountNew m_frmReportMemberAccountNew;

		public frmReportMemberAdjustmentPrint m_frmReportMemberAdjustmentPrint;

		public frmReportMemberBillRegisterNew m_frmReportMemberBillRegisterNew;

		public frmReportMemberBillRegisterNewGST m_frmReportMemberBillRegisterNewGST;

		public frmReportMemberBillRegisterNewReceipt m_frmReportMemberBillRegisterNewReceipt;

		public frmReportMemberConfirmationNew m_frmReportMemberConfirmationNew;

		public frmReportMemberControlAccount m_frmReportMemberControlAccount;

		public frmReportMemberMemberRegisterNew m_frmReportMemberMemberRegisterNew;

		public frmReportMemberOutstandingNew m_frmReportMemberOutstandingNew;

		public frmReportMemberReceipt m_frmReportMemberReceipt;

		public frmReportMemberReceiptPrint m_frmReportMemberReceiptPrint;

		public frmReportMemHeadwiseList m_frmReportMemHeadwiseList;

		public frmReportMemList m_frmReportMemList;

		public frmReportMemSignList m_frmReportMemSignList;

		public frmReportMonthly m_frmReportMonthly;

		public frmReportPayment m_frmReportPayment;

		public frmReportPVRegister m_frmReportPVRegister;

		public frmReportReceiptPayment m_frmReportReceiptPayment;

		public frmReportReceiptPaymentGroup m_frmReportReceiptPaymentGroup;

		public frmReportSchedule m_frmReportSchedule;

		public FrmReportTrialBalance m_FrmReportTrialBalance;

		public frmReportUpload m_frmReportUpload;

		public frmReportVoucherCheck m_frmReportVoucherCheck;

		public frmServantDetail m_frmServantDetail;

		public frmSocietyDetail m_frmSocietyDetail;

		public frmSocietyMaster m_frmSocietyMaster;

		public frmSocietyMasterBillPrintSet m_frmSocietyMasterBillPrintSet;

		public frmSocietyMasterGST m_frmSocietyMasterGST;

		public frmSocietyMasterReceipt m_frmSocietyMasterReceipt;

		public frmSocietyMasterRecRek m_frmSocietyMasterRecRek;

		public frmSocLockInfo m_frmSocLockInfo;

		public frmSocLoginInfo m_frmSocLoginInfo;

		public frmSocSelection m_frmSocSelection;

		public frmSocSelectionChange m_frmSocSelectionChange;

		public frmStatIDetail m_frmStatIDetail;

		public frmStatIList m_frmStatIList;

		public frmStatINDetail m_frmStatINDetail;

		public frmStatINList m_frmStatINList;

		public frmStatJDetails m_frmStatJDetails;

		public frmStatJList m_frmStatJList;

		public frmStatMemberDetail m_frmStatMemberDetail;

		public frmStatMemberList m_frmStatMemberList;

		public frmStatNDetail m_frmStatNDetail;

		public frmStatNList m_frmStatNList;

		public frmStatPDetail m_frmStatPDetail;

		public frmStatPList m_frmStatPList;

		public frmStatSDetail m_frmStatSDetail;

		public frmStatSIDetail m_frmStatSIDetail;

		public frmStatSIList m_frmStatSIList;

		public frmStatSList m_frmStatSList;

		public frmStatSocietyDetail m_frmStatSocietyDetail;

		public frmSubGroup m_frmSubGroup;

		public frmSubGroupDetail m_frmSubGroupDetail;

		public frmTEST m_frmTEST;

		public frmtest1 m_frmtest1;

		public frmTransfer m_frmTransfer;

		public frmTranType m_frmTranType;

		public frmTranTypeAdd m_frmTranTypeAdd;

		public frmTranTypeDetail m_frmTranTypeDetail;

		public frmVendor m_frmVendor;

		public frmVendorDetail m_frmVendorDetail;

		public frmWhatsupMemberAccount m_frmWhatsupMemberAccount;

		public frmWhatsupSetting m_frmWhatsupSetting;

		public frmYearBf m_frmYearBf;

		public frmYearcf m_frmYearcf;

		public frmYearExten m_frmYearExten;

		public frmZerowise m_frmZerowise;

		public ILISTMultiple m_ILISTMultiple;

		public JLISTMulti m_JLISTMulti;

		public LoginDetails m_LoginDetails;

		public LoginForm1 m_LoginForm1;

		public OverwirteDialog m_OverwirteDialog;

		public SLISTMultiple m_SLISTMultiple;

		public SocietyBfDialog m_SocietyBfDialog;

		public SocietyDeleteDialog m_SocietyDeleteDialog;

		public SplashScreen1 m_SplashScreen1;

		public UpdateChangesDialog m_UpdateChangesDialog;

		public WarningDialog m_WarningDialog;

		[ThreadStatic]
		private static Hashtable m_FormBeingCreated;

		public DeleteDialog DeleteDialog
		{
			[DebuggerNonUserCode]
			get
			{
				m_DeleteDialog = Create__Instance__(m_DeleteDialog);
				return m_DeleteDialog;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_DeleteDialog)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_DeleteDialog);
				}
			}
		}

		public Dialog1 Dialog1
		{
			[DebuggerNonUserCode]
			get
			{
				m_Dialog1 = Create__Instance__(m_Dialog1);
				return m_Dialog1;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Dialog1)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Dialog1);
				}
			}
		}

		public frmAboutUs frmAboutUs
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAboutUs = Create__Instance__(m_frmAboutUs);
				return m_frmAboutUs;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAboutUs)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAboutUs);
				}
			}
		}

		public frmAboutUsMenu frmAboutUsMenu
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAboutUsMenu = Create__Instance__(m_frmAboutUsMenu);
				return m_frmAboutUsMenu;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAboutUsMenu)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAboutUsMenu);
				}
			}
		}

		public frmAccount frmAccount
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAccount = Create__Instance__(m_frmAccount);
				return m_frmAccount;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAccount)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAccount);
				}
			}
		}

		public frmAccountDetail frmAccountDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAccountDetail = Create__Instance__(m_frmAccountDetail);
				return m_frmAccountDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAccountDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAccountDetail);
				}
			}
		}

		public frmAccountDetailDirect frmAccountDetailDirect
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAccountDetailDirect = Create__Instance__(m_frmAccountDetailDirect);
				return m_frmAccountDetailDirect;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAccountDetailDirect)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAccountDetailDirect);
				}
			}
		}

		public frmAllGroup frmAllGroup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAllGroup = Create__Instance__(m_frmAllGroup);
				return m_frmAllGroup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAllGroup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAllGroup);
				}
			}
		}

		public frmAlterNo frmAlterNo
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAlterNo = Create__Instance__(m_frmAlterNo);
				return m_frmAlterNo;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAlterNo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAlterNo);
				}
			}
		}

		public frmAlterNoVendor frmAlterNoVendor
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAlterNoVendor = Create__Instance__(m_frmAlterNoVendor);
				return m_frmAlterNoVendor;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAlterNoVendor)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAlterNoVendor);
				}
			}
		}

		public frmAutoBill frmAutoBill
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAutoBill = Create__Instance__(m_frmAutoBill);
				return m_frmAutoBill;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAutoBill)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAutoBill);
				}
			}
		}

		public frmAutoBillChange frmAutoBillChange
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAutoBillChange = Create__Instance__(m_frmAutoBillChange);
				return m_frmAutoBillChange;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAutoBillChange)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAutoBillChange);
				}
			}
		}

		public frmAutoBillDelete frmAutoBillDelete
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmAutoBillDelete = Create__Instance__(m_frmAutoBillDelete);
				return m_frmAutoBillDelete;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmAutoBillDelete)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAutoBillDelete);
				}
			}
		}

		public frmBackUp frmBackUp
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBackUp = Create__Instance__(m_frmBackUp);
				return m_frmBackUp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBackUp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBackUp);
				}
			}
		}

		public frmBankReco frmBankReco
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBankReco = Create__Instance__(m_frmBankReco);
				return m_frmBankReco;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBankReco)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBankReco);
				}
			}
		}

		public frmBillMasterOnOff frmBillMasterOnOff
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBillMasterOnOff = Create__Instance__(m_frmBillMasterOnOff);
				return m_frmBillMasterOnOff;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBillMasterOnOff)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBillMasterOnOff);
				}
			}
		}

		public frmBillSetting frmBillSetting
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBillSetting = Create__Instance__(m_frmBillSetting);
				return m_frmBillSetting;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBillSetting)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBillSetting);
				}
			}
		}

		public frmBOA frmBOA
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBOA = Create__Instance__(m_frmBOA);
				return m_frmBOA;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBOA)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBOA);
				}
			}
		}

		public frmBOADetail frmBOADetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmBOADetail = Create__Instance__(m_frmBOADetail);
				return m_frmBOADetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmBOADetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmBOADetail);
				}
			}
		}

		public frmCalculate frmCalculate
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCalculate = Create__Instance__(m_frmCalculate);
				return m_frmCalculate;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCalculate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCalculate);
				}
			}
		}

		public frmCalculateDayWise frmCalculateDayWise
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCalculateDayWise = Create__Instance__(m_frmCalculateDayWise);
				return m_frmCalculateDayWise;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCalculateDayWise)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCalculateDayWise);
				}
			}
		}

		public frmCheckDiff frmCheckDiff
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCheckDiff = Create__Instance__(m_frmCheckDiff);
				return m_frmCheckDiff;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCheckDiff)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCheckDiff);
				}
			}
		}

		public frmCloseConfirm frmCloseConfirm
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCloseConfirm = Create__Instance__(m_frmCloseConfirm);
				return m_frmCloseConfirm;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCloseConfirm)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCloseConfirm);
				}
			}
		}

		public frmCommittee frmCommittee
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCommittee = Create__Instance__(m_frmCommittee);
				return m_frmCommittee;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCommittee)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCommittee);
				}
			}
		}

		public frmCommitteeDetail frmCommitteeDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCommitteeDetail = Create__Instance__(m_frmCommitteeDetail);
				return m_frmCommitteeDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCommitteeDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCommitteeDetail);
				}
			}
		}

		public frmCommitteeList frmCommitteeList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCommitteeList = Create__Instance__(m_frmCommitteeList);
				return m_frmCommitteeList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCommitteeList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCommitteeList);
				}
			}
		}

		public frmConstantGrid frmConstantGrid
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmConstantGrid = Create__Instance__(m_frmConstantGrid);
				return m_frmConstantGrid;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmConstantGrid)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmConstantGrid);
				}
			}
		}

		public frmCRShow frmCRShow
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmCRShow = Create__Instance__(m_frmCRShow);
				return m_frmCRShow;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmCRShow)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCRShow);
				}
			}
		}

		public frmDefaultGroupSetting frmDefaultGroupSetting
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDefaultGroupSetting = Create__Instance__(m_frmDefaultGroupSetting);
				return m_frmDefaultGroupSetting;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDefaultGroupSetting)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefaultGroupSetting);
				}
			}
		}

		public frmDeleteFolder frmDeleteFolder
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDeleteFolder = Create__Instance__(m_frmDeleteFolder);
				return m_frmDeleteFolder;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDeleteFolder)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDeleteFolder);
				}
			}
		}

		public frmDigAccountSelection frmDigAccountSelection
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDigAccountSelection = Create__Instance__(m_frmDigAccountSelection);
				return m_frmDigAccountSelection;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDigAccountSelection)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDigAccountSelection);
				}
			}
		}

		public frmDigAutoMasterAdd frmDigAutoMasterAdd
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDigAutoMasterAdd = Create__Instance__(m_frmDigAutoMasterAdd);
				return m_frmDigAutoMasterAdd;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDigAutoMasterAdd)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDigAutoMasterAdd);
				}
			}
		}

		public frmDigMemberSelection frmDigMemberSelection
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDigMemberSelection = Create__Instance__(m_frmDigMemberSelection);
				return m_frmDigMemberSelection;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDigMemberSelection)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDigMemberSelection);
				}
			}
		}

		public frmDigMemberSelection1 frmDigMemberSelection1
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDigMemberSelection1 = Create__Instance__(m_frmDigMemberSelection1);
				return m_frmDigMemberSelection1;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDigMemberSelection1)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDigMemberSelection1);
				}
			}
		}

		public frmDigNumber frmDigNumber
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDigNumber = Create__Instance__(m_frmDigNumber);
				return m_frmDigNumber;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDigNumber)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDigNumber);
				}
			}
		}

		public frmDigNumberJreg frmDigNumberJreg
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDigNumberJreg = Create__Instance__(m_frmDigNumberJreg);
				return m_frmDigNumberJreg;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDigNumberJreg)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDigNumberJreg);
				}
			}
		}

		public frmDigNumberRange frmDigNumberRange
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDigNumberRange = Create__Instance__(m_frmDigNumberRange);
				return m_frmDigNumberRange;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDigNumberRange)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDigNumberRange);
				}
			}
		}

		public frmDigNumberStat frmDigNumberStat
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDigNumberStat = Create__Instance__(m_frmDigNumberStat);
				return m_frmDigNumberStat;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDigNumberStat)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDigNumberStat);
				}
			}
		}

		public frmDigPeriodRange frmDigPeriodRange
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDigPeriodRange = Create__Instance__(m_frmDigPeriodRange);
				return m_frmDigPeriodRange;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDigPeriodRange)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDigPeriodRange);
				}
			}
		}

		public frmDigPeriodRangeRec frmDigPeriodRangeRec
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDigPeriodRangeRec = Create__Instance__(m_frmDigPeriodRangeRec);
				return m_frmDigPeriodRangeRec;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDigPeriodRangeRec)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDigPeriodRangeRec);
				}
			}
		}

		public frmDigPeriodRangeUpto frmDigPeriodRangeUpto
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDigPeriodRangeUpto = Create__Instance__(m_frmDigPeriodRangeUpto);
				return m_frmDigPeriodRangeUpto;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDigPeriodRangeUpto)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDigPeriodRangeUpto);
				}
			}
		}

		public frmDigSearch frmDigSearch
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDigSearch = Create__Instance__(m_frmDigSearch);
				return m_frmDigSearch;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDigSearch)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDigSearch);
				}
			}
		}

		public frmEmailMember frmEmailMember
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmEmailMember = Create__Instance__(m_frmEmailMember);
				return m_frmEmailMember;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmEmailMember)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmEmailMember);
				}
			}
		}

		public frmEmailMemberAccount frmEmailMemberAccount
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmEmailMemberAccount = Create__Instance__(m_frmEmailMemberAccount);
				return m_frmEmailMemberAccount;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmEmailMemberAccount)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmEmailMemberAccount);
				}
			}
		}

		public frmEmailSetting frmEmailSetting
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmEmailSetting = Create__Instance__(m_frmEmailSetting);
				return m_frmEmailSetting;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmEmailSetting)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmEmailSetting);
				}
			}
		}

		public frmFDRDetail frmFDRDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmFDRDetail = Create__Instance__(m_frmFDRDetail);
				return m_frmFDRDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmFDRDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmFDRDetail);
				}
			}
		}

		public frmFDRReminder frmFDRReminder
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmFDRReminder = Create__Instance__(m_frmFDRReminder);
				return m_frmFDRReminder;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmFDRReminder)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmFDRReminder);
				}
			}
		}

		public frmFlatTransfer frmFlatTransfer
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmFlatTransfer = Create__Instance__(m_frmFlatTransfer);
				return m_frmFlatTransfer;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmFlatTransfer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmFlatTransfer);
				}
			}
		}

		public frmFlatTransferDetail frmFlatTransferDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmFlatTransferDetail = Create__Instance__(m_frmFlatTransferDetail);
				return m_frmFlatTransferDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmFlatTransferDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmFlatTransferDetail);
				}
			}
		}

		public frmGroup frmGroup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGroup = Create__Instance__(m_frmGroup);
				return m_frmGroup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGroup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGroup);
				}
			}
		}

		public frmGroupDetail frmGroupDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGroupDetail = Create__Instance__(m_frmGroupDetail);
				return m_frmGroupDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGroupDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGroupDetail);
				}
			}
		}

		public frmGroupDetailDirect frmGroupDetailDirect
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGroupDetailDirect = Create__Instance__(m_frmGroupDetailDirect);
				return m_frmGroupDetailDirect;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGroupDetailDirect)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGroupDetailDirect);
				}
			}
		}

		public frmGSTCalculate frmGSTCalculate
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGSTCalculate = Create__Instance__(m_frmGSTCalculate);
				return m_frmGSTCalculate;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGSTCalculate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGSTCalculate);
				}
			}
		}

		public frmImportBankList frmImportBankList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmImportBankList = Create__Instance__(m_frmImportBankList);
				return m_frmImportBankList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmImportBankList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmImportBankList);
				}
			}
		}

		public frmImportMemberMaster frmImportMemberMaster
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmImportMemberMaster = Create__Instance__(m_frmImportMemberMaster);
				return m_frmImportMemberMaster;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmImportMemberMaster)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmImportMemberMaster);
				}
			}
		}

		public frmImportMemberReceipt frmImportMemberReceipt
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmImportMemberReceipt = Create__Instance__(m_frmImportMemberReceipt);
				return m_frmImportMemberReceipt;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmImportMemberReceipt)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmImportMemberReceipt);
				}
			}
		}

		public frmImportPayment frmImportPayment
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmImportPayment = Create__Instance__(m_frmImportPayment);
				return m_frmImportPayment;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmImportPayment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmImportPayment);
				}
			}
		}

		public frmImportReceipt frmImportReceipt
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmImportReceipt = Create__Instance__(m_frmImportReceipt);
				return m_frmImportReceipt;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmImportReceipt)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmImportReceipt);
				}
			}
		}

		public frmImportStatMaster frmImportStatMaster
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmImportStatMaster = Create__Instance__(m_frmImportStatMaster);
				return m_frmImportStatMaster;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmImportStatMaster)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmImportStatMaster);
				}
			}
		}

		public frmJournal frmJournal
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmJournal = Create__Instance__(m_frmJournal);
				return m_frmJournal;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmJournal)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmJournal);
				}
			}
		}

		public frmJournalDetail frmJournalDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmJournalDetail = Create__Instance__(m_frmJournalDetail);
				return m_frmJournalDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmJournalDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmJournalDetail);
				}
			}
		}

		public frmJournalDetailDirect frmJournalDetailDirect
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmJournalDetailDirect = Create__Instance__(m_frmJournalDetailDirect);
				return m_frmJournalDetailDirect;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmJournalDetailDirect)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmJournalDetailDirect);
				}
			}
		}

		public frmListCall frmListCall
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmListCall = Create__Instance__(m_frmListCall);
				return m_frmListCall;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmListCall)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmListCall);
				}
			}
		}

		public frmListcashaccount frmListcashaccount
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmListcashaccount = Create__Instance__(m_frmListcashaccount);
				return m_frmListcashaccount;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmListcashaccount)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmListcashaccount);
				}
			}
		}

		public frmListGroup frmListGroup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmListGroup = Create__Instance__(m_frmListGroup);
				return m_frmListGroup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmListGroup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmListGroup);
				}
			}
		}

		public frmListMember frmListMember
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmListMember = Create__Instance__(m_frmListMember);
				return m_frmListMember;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmListMember)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmListMember);
				}
			}
		}

		public frmMember frmMember
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMember = Create__Instance__(m_frmMember);
				return m_frmMember;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMember)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMember);
				}
			}
		}

		public frmMember1 frmMember1
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMember1 = Create__Instance__(m_frmMember1);
				return m_frmMember1;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMember1)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMember1);
				}
			}
		}

		public frmMemberBillMaster frmMemberBillMaster
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberBillMaster = Create__Instance__(m_frmMemberBillMaster);
				return m_frmMemberBillMaster;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberBillMaster)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberBillMaster);
				}
			}
		}

		public frmMemberBillMasterSelect frmMemberBillMasterSelect
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberBillMasterSelect = Create__Instance__(m_frmMemberBillMasterSelect);
				return m_frmMemberBillMasterSelect;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberBillMasterSelect)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberBillMasterSelect);
				}
			}
		}

		public frmMemberdetails frmMemberdetails
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberdetails = Create__Instance__(m_frmMemberdetails);
				return m_frmMemberdetails;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberdetails)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberdetails);
				}
			}
		}

		public frmMemberdetailsDirect frmMemberdetailsDirect
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberdetailsDirect = Create__Instance__(m_frmMemberdetailsDirect);
				return m_frmMemberdetailsDirect;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberdetailsDirect)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberdetailsDirect);
				}
			}
		}

		public frmMemberElectionListReport frmMemberElectionListReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberElectionListReport = Create__Instance__(m_frmMemberElectionListReport);
				return m_frmMemberElectionListReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberElectionListReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberElectionListReport);
				}
			}
		}

		public frmMemberExportList frmMemberExportList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberExportList = Create__Instance__(m_frmMemberExportList);
				return m_frmMemberExportList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberExportList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberExportList);
				}
			}
		}

		public frmMemberJournalDetail frmMemberJournalDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberJournalDetail = Create__Instance__(m_frmMemberJournalDetail);
				return m_frmMemberJournalDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberJournalDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberJournalDetail);
				}
			}
		}

		public frmMemberListReport frmMemberListReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberListReport = Create__Instance__(m_frmMemberListReport);
				return m_frmMemberListReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberListReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberListReport);
				}
			}
		}

		public frmMemberListTransferReport frmMemberListTransferReport
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberListTransferReport = Create__Instance__(m_frmMemberListTransferReport);
				return m_frmMemberListTransferReport;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberListTransferReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberListTransferReport);
				}
			}
		}

		public frmMemberMaster frmMemberMaster
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberMaster = Create__Instance__(m_frmMemberMaster);
				return m_frmMemberMaster;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberMaster)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberMaster);
				}
			}
		}

		public frmMemberMasterSelected frmMemberMasterSelected
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberMasterSelected = Create__Instance__(m_frmMemberMasterSelected);
				return m_frmMemberMasterSelected;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberMasterSelected)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberMasterSelected);
				}
			}
		}

		public frmMemberShowdetails frmMemberShowdetails
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemberShowdetails = Create__Instance__(m_frmMemberShowdetails);
				return m_frmMemberShowdetails;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemberShowdetails)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemberShowdetails);
				}
			}
		}

		public frmMemBilldetail frmMemBilldetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemBilldetail = Create__Instance__(m_frmMemBilldetail);
				return m_frmMemBilldetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemBilldetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemBilldetail);
				}
			}
		}

		public frmMemBilldetailDirect frmMemBilldetailDirect
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemBilldetailDirect = Create__Instance__(m_frmMemBilldetailDirect);
				return m_frmMemBilldetailDirect;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemBilldetailDirect)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemBilldetailDirect);
				}
			}
		}

		public frmMemBilling frmMemBilling
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemBilling = Create__Instance__(m_frmMemBilling);
				return m_frmMemBilling;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemBilling)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemBilling);
				}
			}
		}

		public frmMemReceipt frmMemReceipt
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemReceipt = Create__Instance__(m_frmMemReceipt);
				return m_frmMemReceipt;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemReceipt)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemReceipt);
				}
			}
		}

		public frmMemReceiptDetail frmMemReceiptDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemReceiptDetail = Create__Instance__(m_frmMemReceiptDetail);
				return m_frmMemReceiptDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemReceiptDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemReceiptDetail);
				}
			}
		}

		public frmMemReceiptDetailBif frmMemReceiptDetailBif
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemReceiptDetailBif = Create__Instance__(m_frmMemReceiptDetailBif);
				return m_frmMemReceiptDetailBif;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemReceiptDetailBif)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemReceiptDetailBif);
				}
			}
		}

		public frmMemReceiptDetailBifDirect frmMemReceiptDetailBifDirect
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemReceiptDetailBifDirect = Create__Instance__(m_frmMemReceiptDetailBifDirect);
				return m_frmMemReceiptDetailBifDirect;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemReceiptDetailBifDirect)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemReceiptDetailBifDirect);
				}
			}
		}

		public frmMemReceiptDetailDirect frmMemReceiptDetailDirect
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMemReceiptDetailDirect = Create__Instance__(m_frmMemReceiptDetailDirect);
				return m_frmMemReceiptDetailDirect;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMemReceiptDetailDirect)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMemReceiptDetailDirect);
				}
			}
		}

		public frmMenu frmMenu
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMenu = Create__Instance__(m_frmMenu);
				return m_frmMenu;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMenu)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMenu);
				}
			}
		}

		public frmMultiReceiptMaster frmMultiReceiptMaster
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMultiReceiptMaster = Create__Instance__(m_frmMultiReceiptMaster);
				return m_frmMultiReceiptMaster;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMultiReceiptMaster)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMultiReceiptMaster);
				}
			}
		}

		public frmMultiReceiptMaster1 frmMultiReceiptMaster1
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMultiReceiptMaster1 = Create__Instance__(m_frmMultiReceiptMaster1);
				return m_frmMultiReceiptMaster1;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMultiReceiptMaster1)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMultiReceiptMaster1);
				}
			}
		}

		public frmMultiReceiptMemberSelect frmMultiReceiptMemberSelect
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMultiReceiptMemberSelect = Create__Instance__(m_frmMultiReceiptMemberSelect);
				return m_frmMultiReceiptMemberSelect;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMultiReceiptMemberSelect)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMultiReceiptMemberSelect);
				}
			}
		}

		public frmMultiReceiptMemberSelect1 frmMultiReceiptMemberSelect1
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMultiReceiptMemberSelect1 = Create__Instance__(m_frmMultiReceiptMemberSelect1);
				return m_frmMultiReceiptMemberSelect1;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMultiReceiptMemberSelect1)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMultiReceiptMemberSelect1);
				}
			}
		}

		public frmOpeningBalance frmOpeningBalance
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmOpeningBalance = Create__Instance__(m_frmOpeningBalance);
				return m_frmOpeningBalance;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmOpeningBalance)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOpeningBalance);
				}
			}
		}

		public frmOpeningRecoDetail frmOpeningRecoDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmOpeningRecoDetail = Create__Instance__(m_frmOpeningRecoDetail);
				return m_frmOpeningRecoDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmOpeningRecoDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOpeningRecoDetail);
				}
			}
		}

		public frmPartList frmPartList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPartList = Create__Instance__(m_frmPartList);
				return m_frmPartList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPartList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPartList);
				}
			}
		}

		public frmPath frmPath
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPath = Create__Instance__(m_frmPath);
				return m_frmPath;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPath)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPath);
				}
			}
		}

		public frmPathListAdd frmPathListAdd
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPathListAdd = Create__Instance__(m_frmPathListAdd);
				return m_frmPathListAdd;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPathListAdd)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPathListAdd);
				}
			}
		}

		public frmPayment frmPayment
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPayment = Create__Instance__(m_frmPayment);
				return m_frmPayment;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPayment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPayment);
				}
			}
		}

		public frmPaymentDetails frmPaymentDetails
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPaymentDetails = Create__Instance__(m_frmPaymentDetails);
				return m_frmPaymentDetails;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPaymentDetails)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPaymentDetails);
				}
			}
		}

		public frmPaymentDetailsDirect frmPaymentDetailsDirect
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPaymentDetailsDirect = Create__Instance__(m_frmPaymentDetailsDirect);
				return m_frmPaymentDetailsDirect;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPaymentDetailsDirect)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPaymentDetailsDirect);
				}
			}
		}

		public frmPaymentVerify frmPaymentVerify
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPaymentVerify = Create__Instance__(m_frmPaymentVerify);
				return m_frmPaymentVerify;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPaymentVerify)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPaymentVerify);
				}
			}
		}

		public frmRebuild frmRebuild
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRebuild = Create__Instance__(m_frmRebuild);
				return m_frmRebuild;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRebuild)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRebuild);
				}
			}
		}

		public frmReceipt frmReceipt
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReceipt = Create__Instance__(m_frmReceipt);
				return m_frmReceipt;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReceipt)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReceipt);
				}
			}
		}

		public frmReceiptDetails frmReceiptDetails
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReceiptDetails = Create__Instance__(m_frmReceiptDetails);
				return m_frmReceiptDetails;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReceiptDetails)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReceiptDetails);
				}
			}
		}

		public frmRenumber frmRenumber
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRenumber = Create__Instance__(m_frmRenumber);
				return m_frmRenumber;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRenumber)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRenumber);
				}
			}
		}

		public frmRenumberConfirmDialog frmRenumberConfirmDialog
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmRenumberConfirmDialog = Create__Instance__(m_frmRenumberConfirmDialog);
				return m_frmRenumberConfirmDialog;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmRenumberConfirmDialog)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRenumberConfirmDialog);
				}
			}
		}

		public frmReportAccountCashBank frmReportAccountCashBank
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportAccountCashBank = Create__Instance__(m_frmReportAccountCashBank);
				return m_frmReportAccountCashBank;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportAccountCashBank)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportAccountCashBank);
				}
			}
		}

		public frmReportAccountLedger frmReportAccountLedger
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportAccountLedger = Create__Instance__(m_frmReportAccountLedger);
				return m_frmReportAccountLedger;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportAccountLedger)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportAccountLedger);
				}
			}
		}

		public frmReportAccountLedgerNew frmReportAccountLedgerNew
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportAccountLedgerNew = Create__Instance__(m_frmReportAccountLedgerNew);
				return m_frmReportAccountLedgerNew;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportAccountLedgerNew)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportAccountLedgerNew);
				}
			}
		}

		public frmReportAccountLedgerNewGroup frmReportAccountLedgerNewGroup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportAccountLedgerNewGroup = Create__Instance__(m_frmReportAccountLedgerNewGroup);
				return m_frmReportAccountLedgerNewGroup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportAccountLedgerNewGroup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportAccountLedgerNewGroup);
				}
			}
		}

		public frmReportAccountLedgerShow frmReportAccountLedgerShow
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportAccountLedgerShow = Create__Instance__(m_frmReportAccountLedgerShow);
				return m_frmReportAccountLedgerShow;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportAccountLedgerShow)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportAccountLedgerShow);
				}
			}
		}

		public frmreportAccountList frmreportAccountList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmreportAccountList = Create__Instance__(m_frmreportAccountList);
				return m_frmreportAccountList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmreportAccountList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmreportAccountList);
				}
			}
		}

		public frmReportBalanceSheet frmReportBalanceSheet
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportBalanceSheet = Create__Instance__(m_frmReportBalanceSheet);
				return m_frmReportBalanceSheet;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportBalanceSheet)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportBalanceSheet);
				}
			}
		}

		public frmReportBalanceSheetMarathi frmReportBalanceSheetMarathi
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportBalanceSheetMarathi = Create__Instance__(m_frmReportBalanceSheetMarathi);
				return m_frmReportBalanceSheetMarathi;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportBalanceSheetMarathi)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportBalanceSheetMarathi);
				}
			}
		}

		public frmReportBankReco frmReportBankReco
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportBankReco = Create__Instance__(m_frmReportBankReco);
				return m_frmReportBankReco;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportBankReco)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportBankReco);
				}
			}
		}

		public frmReportBillDetail frmReportBillDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportBillDetail = Create__Instance__(m_frmReportBillDetail);
				return m_frmReportBillDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportBillDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportBillDetail);
				}
			}
		}

		public frmReportBillFullPage frmReportBillFullPage
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportBillFullPage = Create__Instance__(m_frmReportBillFullPage);
				return m_frmReportBillFullPage;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportBillFullPage)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportBillFullPage);
				}
			}
		}

		public frmReportBillWithReceipt frmReportBillWithReceipt
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportBillWithReceipt = Create__Instance__(m_frmReportBillWithReceipt);
				return m_frmReportBillWithReceipt;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportBillWithReceipt)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportBillWithReceipt);
				}
			}
		}

		public frmReportFundRegister frmReportFundRegister
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportFundRegister = Create__Instance__(m_frmReportFundRegister);
				return m_frmReportFundRegister;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportFundRegister)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportFundRegister);
				}
			}
		}

		public frmReportGroupList frmReportGroupList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportGroupList = Create__Instance__(m_frmReportGroupList);
				return m_frmReportGroupList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportGroupList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportGroupList);
				}
			}
		}

		public frmReportIncomeExpenditure frmReportIncomeExpenditure
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportIncomeExpenditure = Create__Instance__(m_frmReportIncomeExpenditure);
				return m_frmReportIncomeExpenditure;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportIncomeExpenditure)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportIncomeExpenditure);
				}
			}
		}

		public frmReportIncomeExpenditureMarathi frmReportIncomeExpenditureMarathi
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportIncomeExpenditureMarathi = Create__Instance__(m_frmReportIncomeExpenditureMarathi);
				return m_frmReportIncomeExpenditureMarathi;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportIncomeExpenditureMarathi)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportIncomeExpenditureMarathi);
				}
			}
		}

		public frmReportMemAcc frmReportMemAcc
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportMemAcc = Create__Instance__(m_frmReportMemAcc);
				return m_frmReportMemAcc;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportMemAcc)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportMemAcc);
				}
			}
		}

		public frmReportMemberAccountNew frmReportMemberAccountNew
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportMemberAccountNew = Create__Instance__(m_frmReportMemberAccountNew);
				return m_frmReportMemberAccountNew;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportMemberAccountNew)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportMemberAccountNew);
				}
			}
		}

		public frmReportMemberAdjustmentPrint frmReportMemberAdjustmentPrint
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportMemberAdjustmentPrint = Create__Instance__(m_frmReportMemberAdjustmentPrint);
				return m_frmReportMemberAdjustmentPrint;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportMemberAdjustmentPrint)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportMemberAdjustmentPrint);
				}
			}
		}

		public frmReportMemberBillRegisterNew frmReportMemberBillRegisterNew
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportMemberBillRegisterNew = Create__Instance__(m_frmReportMemberBillRegisterNew);
				return m_frmReportMemberBillRegisterNew;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportMemberBillRegisterNew)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportMemberBillRegisterNew);
				}
			}
		}

		public frmReportMemberBillRegisterNewGST frmReportMemberBillRegisterNewGST
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportMemberBillRegisterNewGST = Create__Instance__(m_frmReportMemberBillRegisterNewGST);
				return m_frmReportMemberBillRegisterNewGST;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportMemberBillRegisterNewGST)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportMemberBillRegisterNewGST);
				}
			}
		}

		public frmReportMemberBillRegisterNewReceipt frmReportMemberBillRegisterNewReceipt
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportMemberBillRegisterNewReceipt = Create__Instance__(m_frmReportMemberBillRegisterNewReceipt);
				return m_frmReportMemberBillRegisterNewReceipt;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportMemberBillRegisterNewReceipt)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportMemberBillRegisterNewReceipt);
				}
			}
		}

		public frmReportMemberConfirmationNew frmReportMemberConfirmationNew
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportMemberConfirmationNew = Create__Instance__(m_frmReportMemberConfirmationNew);
				return m_frmReportMemberConfirmationNew;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportMemberConfirmationNew)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportMemberConfirmationNew);
				}
			}
		}

		public frmReportMemberControlAccount frmReportMemberControlAccount
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportMemberControlAccount = Create__Instance__(m_frmReportMemberControlAccount);
				return m_frmReportMemberControlAccount;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportMemberControlAccount)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportMemberControlAccount);
				}
			}
		}

		public frmReportMemberMemberRegisterNew frmReportMemberMemberRegisterNew
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportMemberMemberRegisterNew = Create__Instance__(m_frmReportMemberMemberRegisterNew);
				return m_frmReportMemberMemberRegisterNew;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportMemberMemberRegisterNew)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportMemberMemberRegisterNew);
				}
			}
		}

		public frmReportMemberOutstandingNew frmReportMemberOutstandingNew
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportMemberOutstandingNew = Create__Instance__(m_frmReportMemberOutstandingNew);
				return m_frmReportMemberOutstandingNew;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportMemberOutstandingNew)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportMemberOutstandingNew);
				}
			}
		}

		public frmReportMemberReceipt frmReportMemberReceipt
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportMemberReceipt = Create__Instance__(m_frmReportMemberReceipt);
				return m_frmReportMemberReceipt;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportMemberReceipt)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportMemberReceipt);
				}
			}
		}

		public frmReportMemberReceiptPrint frmReportMemberReceiptPrint
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportMemberReceiptPrint = Create__Instance__(m_frmReportMemberReceiptPrint);
				return m_frmReportMemberReceiptPrint;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportMemberReceiptPrint)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportMemberReceiptPrint);
				}
			}
		}

		public frmReportMemHeadwiseList frmReportMemHeadwiseList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportMemHeadwiseList = Create__Instance__(m_frmReportMemHeadwiseList);
				return m_frmReportMemHeadwiseList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportMemHeadwiseList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportMemHeadwiseList);
				}
			}
		}

		public frmReportMemList frmReportMemList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportMemList = Create__Instance__(m_frmReportMemList);
				return m_frmReportMemList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportMemList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportMemList);
				}
			}
		}

		public frmReportMemSignList frmReportMemSignList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportMemSignList = Create__Instance__(m_frmReportMemSignList);
				return m_frmReportMemSignList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportMemSignList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportMemSignList);
				}
			}
		}

		public frmReportMonthly frmReportMonthly
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportMonthly = Create__Instance__(m_frmReportMonthly);
				return m_frmReportMonthly;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportMonthly)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportMonthly);
				}
			}
		}

		public frmReportPayment frmReportPayment
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportPayment = Create__Instance__(m_frmReportPayment);
				return m_frmReportPayment;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportPayment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportPayment);
				}
			}
		}

		public frmReportPVRegister frmReportPVRegister
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportPVRegister = Create__Instance__(m_frmReportPVRegister);
				return m_frmReportPVRegister;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportPVRegister)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportPVRegister);
				}
			}
		}

		public frmReportReceiptPayment frmReportReceiptPayment
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportReceiptPayment = Create__Instance__(m_frmReportReceiptPayment);
				return m_frmReportReceiptPayment;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportReceiptPayment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportReceiptPayment);
				}
			}
		}

		public frmReportReceiptPaymentGroup frmReportReceiptPaymentGroup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportReceiptPaymentGroup = Create__Instance__(m_frmReportReceiptPaymentGroup);
				return m_frmReportReceiptPaymentGroup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportReceiptPaymentGroup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportReceiptPaymentGroup);
				}
			}
		}

		public frmReportSchedule frmReportSchedule
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportSchedule = Create__Instance__(m_frmReportSchedule);
				return m_frmReportSchedule;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportSchedule)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportSchedule);
				}
			}
		}

		public FrmReportTrialBalance FrmReportTrialBalance
		{
			[DebuggerNonUserCode]
			get
			{
				m_FrmReportTrialBalance = Create__Instance__(m_FrmReportTrialBalance);
				return m_FrmReportTrialBalance;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_FrmReportTrialBalance)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_FrmReportTrialBalance);
				}
			}
		}

		public frmReportUpload frmReportUpload
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportUpload = Create__Instance__(m_frmReportUpload);
				return m_frmReportUpload;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportUpload)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportUpload);
				}
			}
		}

		public frmReportVoucherCheck frmReportVoucherCheck
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmReportVoucherCheck = Create__Instance__(m_frmReportVoucherCheck);
				return m_frmReportVoucherCheck;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmReportVoucherCheck)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmReportVoucherCheck);
				}
			}
		}

		public frmServantDetail frmServantDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmServantDetail = Create__Instance__(m_frmServantDetail);
				return m_frmServantDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmServantDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmServantDetail);
				}
			}
		}

		public frmSocietyDetail frmSocietyDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSocietyDetail = Create__Instance__(m_frmSocietyDetail);
				return m_frmSocietyDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSocietyDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSocietyDetail);
				}
			}
		}

		public frmSocietyMaster frmSocietyMaster
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSocietyMaster = Create__Instance__(m_frmSocietyMaster);
				return m_frmSocietyMaster;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSocietyMaster)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSocietyMaster);
				}
			}
		}

		public frmSocietyMasterBillPrintSet frmSocietyMasterBillPrintSet
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSocietyMasterBillPrintSet = Create__Instance__(m_frmSocietyMasterBillPrintSet);
				return m_frmSocietyMasterBillPrintSet;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSocietyMasterBillPrintSet)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSocietyMasterBillPrintSet);
				}
			}
		}

		public frmSocietyMasterGST frmSocietyMasterGST
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSocietyMasterGST = Create__Instance__(m_frmSocietyMasterGST);
				return m_frmSocietyMasterGST;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSocietyMasterGST)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSocietyMasterGST);
				}
			}
		}

		public frmSocietyMasterReceipt frmSocietyMasterReceipt
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSocietyMasterReceipt = Create__Instance__(m_frmSocietyMasterReceipt);
				return m_frmSocietyMasterReceipt;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSocietyMasterReceipt)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSocietyMasterReceipt);
				}
			}
		}

		public frmSocietyMasterRecRek frmSocietyMasterRecRek
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSocietyMasterRecRek = Create__Instance__(m_frmSocietyMasterRecRek);
				return m_frmSocietyMasterRecRek;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSocietyMasterRecRek)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSocietyMasterRecRek);
				}
			}
		}

		public frmSocLockInfo frmSocLockInfo
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSocLockInfo = Create__Instance__(m_frmSocLockInfo);
				return m_frmSocLockInfo;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSocLockInfo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSocLockInfo);
				}
			}
		}

		public frmSocLoginInfo frmSocLoginInfo
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSocLoginInfo = Create__Instance__(m_frmSocLoginInfo);
				return m_frmSocLoginInfo;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSocLoginInfo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSocLoginInfo);
				}
			}
		}

		public frmSocSelection frmSocSelection
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSocSelection = Create__Instance__(m_frmSocSelection);
				return m_frmSocSelection;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSocSelection)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSocSelection);
				}
			}
		}

		public frmSocSelectionChange frmSocSelectionChange
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSocSelectionChange = Create__Instance__(m_frmSocSelectionChange);
				return m_frmSocSelectionChange;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSocSelectionChange)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSocSelectionChange);
				}
			}
		}

		public frmStatIDetail frmStatIDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatIDetail = Create__Instance__(m_frmStatIDetail);
				return m_frmStatIDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatIDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatIDetail);
				}
			}
		}

		public frmStatIList frmStatIList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatIList = Create__Instance__(m_frmStatIList);
				return m_frmStatIList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatIList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatIList);
				}
			}
		}

		public frmStatINDetail frmStatINDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatINDetail = Create__Instance__(m_frmStatINDetail);
				return m_frmStatINDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatINDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatINDetail);
				}
			}
		}

		public frmStatINList frmStatINList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatINList = Create__Instance__(m_frmStatINList);
				return m_frmStatINList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatINList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatINList);
				}
			}
		}

		public frmStatJDetails frmStatJDetails
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatJDetails = Create__Instance__(m_frmStatJDetails);
				return m_frmStatJDetails;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatJDetails)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatJDetails);
				}
			}
		}

		public frmStatJList frmStatJList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatJList = Create__Instance__(m_frmStatJList);
				return m_frmStatJList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatJList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatJList);
				}
			}
		}

		public frmStatMemberDetail frmStatMemberDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatMemberDetail = Create__Instance__(m_frmStatMemberDetail);
				return m_frmStatMemberDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatMemberDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatMemberDetail);
				}
			}
		}

		public frmStatMemberList frmStatMemberList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatMemberList = Create__Instance__(m_frmStatMemberList);
				return m_frmStatMemberList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatMemberList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatMemberList);
				}
			}
		}

		public frmStatNDetail frmStatNDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatNDetail = Create__Instance__(m_frmStatNDetail);
				return m_frmStatNDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatNDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatNDetail);
				}
			}
		}

		public frmStatNList frmStatNList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatNList = Create__Instance__(m_frmStatNList);
				return m_frmStatNList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatNList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatNList);
				}
			}
		}

		public frmStatPDetail frmStatPDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatPDetail = Create__Instance__(m_frmStatPDetail);
				return m_frmStatPDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatPDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatPDetail);
				}
			}
		}

		public frmStatPList frmStatPList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatPList = Create__Instance__(m_frmStatPList);
				return m_frmStatPList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatPList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatPList);
				}
			}
		}

		public frmStatSDetail frmStatSDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatSDetail = Create__Instance__(m_frmStatSDetail);
				return m_frmStatSDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatSDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatSDetail);
				}
			}
		}

		public frmStatSIDetail frmStatSIDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatSIDetail = Create__Instance__(m_frmStatSIDetail);
				return m_frmStatSIDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatSIDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatSIDetail);
				}
			}
		}

		public frmStatSIList frmStatSIList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatSIList = Create__Instance__(m_frmStatSIList);
				return m_frmStatSIList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatSIList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatSIList);
				}
			}
		}

		public frmStatSList frmStatSList
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatSList = Create__Instance__(m_frmStatSList);
				return m_frmStatSList;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatSList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatSList);
				}
			}
		}

		public frmStatSocietyDetail frmStatSocietyDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmStatSocietyDetail = Create__Instance__(m_frmStatSocietyDetail);
				return m_frmStatSocietyDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmStatSocietyDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmStatSocietyDetail);
				}
			}
		}

		public frmSubGroup frmSubGroup
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSubGroup = Create__Instance__(m_frmSubGroup);
				return m_frmSubGroup;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSubGroup)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSubGroup);
				}
			}
		}

		public frmSubGroupDetail frmSubGroupDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmSubGroupDetail = Create__Instance__(m_frmSubGroupDetail);
				return m_frmSubGroupDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmSubGroupDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSubGroupDetail);
				}
			}
		}

		public frmTEST frmTEST
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTEST = Create__Instance__(m_frmTEST);
				return m_frmTEST;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTEST)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTEST);
				}
			}
		}

		public frmtest1 frmtest1
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmtest1 = Create__Instance__(m_frmtest1);
				return m_frmtest1;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmtest1)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmtest1);
				}
			}
		}

		public frmTransfer frmTransfer
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTransfer = Create__Instance__(m_frmTransfer);
				return m_frmTransfer;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTransfer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTransfer);
				}
			}
		}

		public frmTranType frmTranType
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTranType = Create__Instance__(m_frmTranType);
				return m_frmTranType;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTranType)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTranType);
				}
			}
		}

		public frmTranTypeAdd frmTranTypeAdd
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTranTypeAdd = Create__Instance__(m_frmTranTypeAdd);
				return m_frmTranTypeAdd;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTranTypeAdd)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTranTypeAdd);
				}
			}
		}

		public frmTranTypeDetail frmTranTypeDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmTranTypeDetail = Create__Instance__(m_frmTranTypeDetail);
				return m_frmTranTypeDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmTranTypeDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTranTypeDetail);
				}
			}
		}

		public frmVendor frmVendor
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmVendor = Create__Instance__(m_frmVendor);
				return m_frmVendor;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmVendor)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmVendor);
				}
			}
		}

		public frmVendorDetail frmVendorDetail
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmVendorDetail = Create__Instance__(m_frmVendorDetail);
				return m_frmVendorDetail;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmVendorDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmVendorDetail);
				}
			}
		}

		public frmWhatsupMemberAccount frmWhatsupMemberAccount
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWhatsupMemberAccount = Create__Instance__(m_frmWhatsupMemberAccount);
				return m_frmWhatsupMemberAccount;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWhatsupMemberAccount)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWhatsupMemberAccount);
				}
			}
		}

		public frmWhatsupSetting frmWhatsupSetting
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmWhatsupSetting = Create__Instance__(m_frmWhatsupSetting);
				return m_frmWhatsupSetting;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmWhatsupSetting)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmWhatsupSetting);
				}
			}
		}

		public frmYearBf frmYearBf
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmYearBf = Create__Instance__(m_frmYearBf);
				return m_frmYearBf;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmYearBf)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmYearBf);
				}
			}
		}

		public frmYearcf frmYearcf
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmYearcf = Create__Instance__(m_frmYearcf);
				return m_frmYearcf;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmYearcf)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmYearcf);
				}
			}
		}

		public frmYearExten frmYearExten
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmYearExten = Create__Instance__(m_frmYearExten);
				return m_frmYearExten;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmYearExten)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmYearExten);
				}
			}
		}

		public frmZerowise frmZerowise
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmZerowise = Create__Instance__(m_frmZerowise);
				return m_frmZerowise;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmZerowise)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmZerowise);
				}
			}
		}

		public ILISTMultiple ILISTMultiple
		{
			[DebuggerNonUserCode]
			get
			{
				m_ILISTMultiple = Create__Instance__(m_ILISTMultiple);
				return m_ILISTMultiple;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_ILISTMultiple)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_ILISTMultiple);
				}
			}
		}

		public JLISTMulti JLISTMulti
		{
			[DebuggerNonUserCode]
			get
			{
				m_JLISTMulti = Create__Instance__(m_JLISTMulti);
				return m_JLISTMulti;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_JLISTMulti)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_JLISTMulti);
				}
			}
		}

		public LoginDetails LoginDetails
		{
			[DebuggerNonUserCode]
			get
			{
				m_LoginDetails = Create__Instance__(m_LoginDetails);
				return m_LoginDetails;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_LoginDetails)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_LoginDetails);
				}
			}
		}

		public LoginForm1 LoginForm1
		{
			[DebuggerNonUserCode]
			get
			{
				m_LoginForm1 = Create__Instance__(m_LoginForm1);
				return m_LoginForm1;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_LoginForm1)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_LoginForm1);
				}
			}
		}

		public OverwirteDialog OverwirteDialog
		{
			[DebuggerNonUserCode]
			get
			{
				m_OverwirteDialog = Create__Instance__(m_OverwirteDialog);
				return m_OverwirteDialog;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_OverwirteDialog)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_OverwirteDialog);
				}
			}
		}

		public SLISTMultiple SLISTMultiple
		{
			[DebuggerNonUserCode]
			get
			{
				m_SLISTMultiple = Create__Instance__(m_SLISTMultiple);
				return m_SLISTMultiple;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_SLISTMultiple)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_SLISTMultiple);
				}
			}
		}

		public SocietyBfDialog SocietyBfDialog
		{
			[DebuggerNonUserCode]
			get
			{
				m_SocietyBfDialog = Create__Instance__(m_SocietyBfDialog);
				return m_SocietyBfDialog;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_SocietyBfDialog)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_SocietyBfDialog);
				}
			}
		}

		public SocietyDeleteDialog SocietyDeleteDialog
		{
			[DebuggerNonUserCode]
			get
			{
				m_SocietyDeleteDialog = Create__Instance__(m_SocietyDeleteDialog);
				return m_SocietyDeleteDialog;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_SocietyDeleteDialog)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_SocietyDeleteDialog);
				}
			}
		}

		public SplashScreen1 SplashScreen1
		{
			[DebuggerNonUserCode]
			get
			{
				m_SplashScreen1 = Create__Instance__(m_SplashScreen1);
				return m_SplashScreen1;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_SplashScreen1)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_SplashScreen1);
				}
			}
		}

		public UpdateChangesDialog UpdateChangesDialog
		{
			[DebuggerNonUserCode]
			get
			{
				m_UpdateChangesDialog = Create__Instance__(m_UpdateChangesDialog);
				return m_UpdateChangesDialog;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_UpdateChangesDialog)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_UpdateChangesDialog);
				}
			}
		}

		public WarningDialog WarningDialog
		{
			[DebuggerNonUserCode]
			get
			{
				m_WarningDialog = Create__Instance__(m_WarningDialog);
				return m_WarningDialog;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_WarningDialog)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_WarningDialog);
				}
			}
		}

		[DebuggerHidden]
		private static T Create__Instance__<T>(T Instance) where T : Form, new()
		{
			if (Instance == null || (Instance.IsDisposed ? true : false))
			{
				if (m_FormBeingCreated != null)
				{
					if (m_FormBeingCreated.ContainsKey(typeof(T)))
					{
						throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate", new string[0]));
					}
				}
				else
				{
					m_FormBeingCreated = new Hashtable();
				}
				m_FormBeingCreated.Add(typeof(T), null);
				try
				{
					return new T();
				}
				catch (TargetInvocationException ex) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					ProjectData.SetProjectError((Exception)ex);
					return ex.InnerException != null;
				}).Invoke())
				{
					string resourceString = Utils.GetResourceString("WinForms_SeeInnerException", new string[1] { ex.InnerException.Message });
					throw new InvalidOperationException(resourceString, ex.InnerException);
				}
				finally
				{
					m_FormBeingCreated.Remove(typeof(T));
				}
			}
			return Instance;
		}

		[DebuggerHidden]
		private void Dispose__Instance__<T>(ref T instance) where T : Form
		{
			instance.Dispose();
			instance = null;
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public MyForms()
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object o)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(o));
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal new Type GetType()
		{
			return typeof(MyForms);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}
	}

	[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class MyWebServices
	{
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override bool Equals(object o)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(o));
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal new Type GetType()
		{
			return typeof(MyWebServices);
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		[DebuggerHidden]
		private static T Create__Instance__<T>(T instance) where T : new()
		{
			if (instance == null)
			{
				return new T();
			}
			return instance;
		}

		[DebuggerHidden]
		private void Dispose__Instance__<T>(ref T instance)
		{
			instance = default(T);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public MyWebServices()
		{
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(false)]
	internal sealed class ThreadSafeObjectProvider<T> where T : new()
	{
		[CompilerGenerated]
		[ThreadStatic]
		private static T m_ThreadStaticValue;

		internal T GetInstance
		{
			[DebuggerHidden]
			get
			{
				if (m_ThreadStaticValue == null)
				{
					m_ThreadStaticValue = new T();
				}
				return m_ThreadStaticValue;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public ThreadSafeObjectProvider()
		{
		}
	}

	private static readonly ThreadSafeObjectProvider<MyComputer> m_ComputerObjectProvider = new ThreadSafeObjectProvider<MyComputer>();

	private static readonly ThreadSafeObjectProvider<MyApplication> m_AppObjectProvider = new ThreadSafeObjectProvider<MyApplication>();

	private static readonly ThreadSafeObjectProvider<User> m_UserObjectProvider = new ThreadSafeObjectProvider<User>();

	private static ThreadSafeObjectProvider<MyForms> m_MyFormsObjectProvider = new ThreadSafeObjectProvider<MyForms>();

	private static readonly ThreadSafeObjectProvider<MyWebServices> m_MyWebServicesObjectProvider = new ThreadSafeObjectProvider<MyWebServices>();

	[HelpKeyword("My.Computer")]
	internal static MyComputer Computer
	{
		[DebuggerHidden]
		get
		{
			return m_ComputerObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.Application")]
	internal static MyApplication Application
	{
		[DebuggerHidden]
		get
		{
			return m_AppObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.User")]
	internal static User User
	{
		[DebuggerHidden]
		get
		{
			return m_UserObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.Forms")]
	internal static MyForms Forms
	{
		[DebuggerHidden]
		get
		{
			return m_MyFormsObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.WebServices")]
	internal static MyWebServices WebServices
	{
		[DebuggerHidden]
		get
		{
			return m_MyWebServicesObjectProvider.GetInstance;
		}
	}
}
