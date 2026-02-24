using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace CPV
{
	public partial class frmReportViewer : Form
	{
		public frmReportViewer()
		{
			InitializeComponent();
		}

		public static string reportType;
		public static int currentRecord;
		public static DataSet ds = new DataSet();
		public ReportParameter[] parameters;
		private void frmReportViewer_Load(object sender, EventArgs e)
		{
			try
			{
				#region Initialize Report DataSource

				BindingSource bindingSource = new System.Windows.Forms.BindingSource();
				Microsoft.Reporting.WinForms.ReportDataSource reportDataSource = new Microsoft.Reporting.WinForms.ReportDataSource();
				reportDataSource.Value = bindingSource;
				RV.LocalReport.DataSources.Add(reportDataSource);

                #endregion

                if (reportType == "PaymentVoucher_AL_YUSR_CARS")
                {
                    #region Cash/Cheque Payment Voucher

                    PaymentVoucher or = new PaymentVoucher();
                    or.ID = currentRecord;
                    reportDataSource.Name = "DataSet1";
                    bindingSource.DataSource = typeof(PaymentVoucher);
                    RV.LocalReport.ReportEmbeddedResource = "CPV.PaymentVoucher_AL_YUSR_CARS.rdlc";
                    bindingSource.DataSource = PaymentVoucher.GetObjects(or.GetWhere(PaymentVoucherFields.ID, CND.EQUAL));

                    #endregion
                    this.Text = "AL YUSR CARS MAINTENANCE CENTER";
                }


                if (reportType == "CashChequePaymentVoucher_Full_Format")
				{
					#region Cash/Cheque Payment Voucher

					PaymentVoucher or = new PaymentVoucher();
					or.ID = currentRecord;
					reportDataSource.Name = "DataSet1";
					bindingSource.DataSource = typeof(PaymentVoucher);
					RV.LocalReport.ReportEmbeddedResource = "CPV.PaymentVoucher.rdlc";
					bindingSource.DataSource = PaymentVoucher.GetObjects(or.GetWhere(PaymentVoucherFields.ID, CND.EQUAL));

                    #endregion
                    this.Text = "Full Formated Report";
				}
				else if (reportType == "CashChequePaymentVoucher_Fill")
				{
					#region Cash/Cheque Payment Voucher

					PaymentVoucher or = new PaymentVoucher();
					or.ID = currentRecord;
					reportDataSource.Name = "DataSet1";
					bindingSource.DataSource = typeof(PaymentVoucher);
					RV.LocalReport.ReportEmbeddedResource = "CPV.PaymentVoucher_Fill.rdlc";
					bindingSource.DataSource = PaymentVoucher.GetObjects(or.GetWhere(PaymentVoucherFields.ID, CND.EQUAL));

                    #endregion
                    this.Text = "Just Fill for Preprinted Form";
                }

				RV.RefreshReport();
				this.RV.RefreshReport();
                RV.SetDisplayMode(DisplayMode.PrintLayout);
            }
			catch (Exception) { }
		}

        private void RV_Load(object sender, EventArgs e)
        {

        }
    }
}