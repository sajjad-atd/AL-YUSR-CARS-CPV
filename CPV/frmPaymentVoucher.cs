using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace CPV
{
    public partial class frmPaymentVoucher : Form
    {
        public frmPaymentVoucher()
        {
            InitializeComponent();
        }
        public static bool IsOpen = false;
        bool IsNew = false, IsEdit = false, IsSearch = false, OnAccount = false;
        private void frmPaymentVoucher_Load(object sender, EventArgs e)
        {
            try
            {
                System.Threading.Thread.Sleep(50);
                IsOpen = true;
                #region Load Data From Table PaymentVoucher
                PaymentVoucher obj = new PaymentVoucher();
                //txtID.Text = (obj.GetMax(PaymentVoucherFields.ID) + 1).ToString();
                txtNo.Text = obj.No.Trim();
                dtVDate.Text = obj.VDate.Trim();
                cmbBeneficiary.DataSource = DBA.ExecuteQuery("SELECT distinct Beneficiary FROM PaymentVoucher").Tables[0];
                cmbBeneficiary.DisplayMember = "Beneficiary";
                cmbBeneficiary.Text = "";
                txtOnAccount.Text = "";
                txtOnAccount1.Text = "";
                txtAmountInWords.Text = "";
                txtChequeDrawn.Text = obj.ChequeDrawn.Trim();
                txtChequeNo.Text = obj.ChequeNo.Trim();
                txtAccountNo.Text = obj.AccountNo.Trim();
                txtAccountNo1.Text = obj.AccountNo1.Trim();
                txtAccountNo2.Text = obj.AccountNo2.Trim();
                txtAccountNo3.Text = obj.AccountNo3.Trim();
                txtAccountNo4.Text = obj.AccountNo4.Trim();
                txtAccountNo5.Text = obj.AccountNo5.Trim();
                txtAccountNo6.Text = obj.AccountNo6.Trim();
                txtAccountNo7.Text = obj.AccountNo7.Trim();
                txtAccountNo8.Text = obj.AccountNo8.Trim();
                txtAccountName.Text = obj.AccountName.Trim();
                txtAccountName1.Text = obj.AccountName1.Trim();
                txtAccountName2.Text = obj.AccountName2.Trim();
                txtAccountName3.Text = obj.AccountName3.Trim();
                txtAccountName4.Text = obj.AccountName4.Trim();
                txtAccountName5.Text = obj.AccountName5.Trim();
                txtAccountName6.Text = obj.AccountName6.Trim();
                txtAccountName7.Text = obj.AccountName7.Trim();
                txtAccountName8.Text = obj.AccountName8.Trim();
                txtDetail.Text = obj.Detail.Trim();
                txtDetail1.Text = obj.Detail1.Trim();
                txtDetail2.Text = obj.Detail2.Trim();
                txtDetail3.Text = obj.Detail3.Trim();
                txtDetail4.Text = obj.Detail4.Trim();
                txtDetail5.Text = obj.Detail5.Trim();
                txtDetail6.Text = obj.Detail6.Trim();
                txtDetail7.Text = obj.Detail7.Trim();
                txtDetail8.Text = obj.Detail8.Trim();
                txtAmount.Text = txtAmount1.Text = txtAmount2.Text = txtAmount3.Text = txtAmount4.Text = txtAmount5.Text = txtAmount6.Text = txtAmount7.Text = txtAmount8.Text = "";
                txtTotal.Text = "";
                DG.DataSource = obj.GetAll();
                if (DG.RowCount > 0 && !IsNew)
                    DG_CellClick(null, new DataGridViewCellEventArgs(0, 0));
                #endregion
                for (int i = 0; i < DG.ColumnCount; i++)
                    DG.Columns[i].Visible = false;
                if (DG.Rows.Count < 1) return;
                DG.Columns[PaymentVoucherFields.VDate.ToString()].Visible = true;
                DG.Columns[PaymentVoucherFields.VDate.ToString()].HeaderText = "Date";
                DG.Columns[PaymentVoucherFields.VDate.ToString()].Width = 70;
                DG.Columns[PaymentVoucherFields.Beneficiary.ToString()].Visible = true;
                DG.Columns[PaymentVoucherFields.Beneficiary.ToString()].Width = 210;
                DG.Columns[PaymentVoucherFields.OnAccount.ToString()].Visible = true;
                DG.Columns[PaymentVoucherFields.OnAccount.ToString()].HeaderText = "On Account";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data is not being Load Properly.\nPlease Close the Application and Open again\nTechnical Error Specification: " + ex.Message);
                this.Cursor = Cursors.Arrow;
                this.Close();
            }
        }
        private void frmPaymentVoucher_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsOpen = false;
        }
        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                System.Threading.Thread.Sleep(50);
                if (e.ColumnIndex == -1 || e.RowIndex == -1)
                    return;
                #region Load Data
                txtID.Text = DG[PaymentVoucherFields.ID.ToString(), e.RowIndex].Value.ToString();
                txtNo.Text = DG[PaymentVoucherFields.No.ToString(), e.RowIndex].Value.ToString().Trim();
                dtVDate.Text = DG[PaymentVoucherFields.VDate.ToString(), e.RowIndex].Value.ToString().Trim();
                cmbBeneficiary.Text = DG[PaymentVoucherFields.Beneficiary.ToString(), e.RowIndex].Value.ToString().Trim();
                txtOnAccount.Text = DG[PaymentVoucherFields.OnAccount.ToString(), e.RowIndex].Value.ToString().Trim();
                txtOnAccount1.Text = DG[PaymentVoucherFields.OnAccount1.ToString(), e.RowIndex].Value.ToString().Trim();
                txtChequeDrawn.Text = DG[PaymentVoucherFields.ChequeDrawn.ToString(), e.RowIndex].Value.ToString().Trim();
                txtChequeNo.Text = DG[PaymentVoucherFields.ChequeNo.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountNo.Text = DG[PaymentVoucherFields.AccountNo.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountNo1.Text = DG[PaymentVoucherFields.AccountNo1.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountNo2.Text = DG[PaymentVoucherFields.AccountNo2.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountNo3.Text = DG[PaymentVoucherFields.AccountNo3.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountNo4.Text = DG[PaymentVoucherFields.AccountNo4.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountNo5.Text = DG[PaymentVoucherFields.AccountNo5.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountNo6.Text = DG[PaymentVoucherFields.AccountNo6.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountNo7.Text = DG[PaymentVoucherFields.AccountNo7.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountNo8.Text = DG[PaymentVoucherFields.AccountNo8.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountName.Text = DG[PaymentVoucherFields.AccountName.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountName1.Text = DG[PaymentVoucherFields.AccountName1.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountName2.Text = DG[PaymentVoucherFields.AccountName2.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountName3.Text = DG[PaymentVoucherFields.AccountName3.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountName4.Text = DG[PaymentVoucherFields.AccountName4.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountName5.Text = DG[PaymentVoucherFields.AccountName5.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountName6.Text = DG[PaymentVoucherFields.AccountName6.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountName7.Text = DG[PaymentVoucherFields.AccountName7.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAccountName8.Text = DG[PaymentVoucherFields.AccountName8.ToString(), e.RowIndex].Value.ToString().Trim();
                txtDetail.Text = DG[PaymentVoucherFields.Detail.ToString(), e.RowIndex].Value.ToString().Trim();
                txtDetail1.Text = DG[PaymentVoucherFields.Detail1.ToString(), e.RowIndex].Value.ToString().Trim();
                txtDetail2.Text = DG[PaymentVoucherFields.Detail2.ToString(), e.RowIndex].Value.ToString().Trim();
                txtDetail3.Text = DG[PaymentVoucherFields.Detail3.ToString(), e.RowIndex].Value.ToString().Trim();
                txtDetail4.Text = DG[PaymentVoucherFields.Detail4.ToString(), e.RowIndex].Value.ToString().Trim();
                txtDetail5.Text = DG[PaymentVoucherFields.Detail5.ToString(), e.RowIndex].Value.ToString().Trim();
                txtDetail6.Text = DG[PaymentVoucherFields.Detail6.ToString(), e.RowIndex].Value.ToString().Trim();
                txtDetail7.Text = DG[PaymentVoucherFields.Detail7.ToString(), e.RowIndex].Value.ToString().Trim();
                txtDetail8.Text = DG[PaymentVoucherFields.Detail8.ToString(), e.RowIndex].Value.ToString().Trim();
                txtAmount.Text = DG[PaymentVoucherFields.Amount.ToString(), e.RowIndex].Value.ToString();
                txtAmount1.Text = DG[PaymentVoucherFields.Amount1.ToString(), e.RowIndex].Value.ToString();
                txtAmount2.Text = DG[PaymentVoucherFields.Amount2.ToString(), e.RowIndex].Value.ToString();
                txtAmount3.Text = DG[PaymentVoucherFields.Amount3.ToString(), e.RowIndex].Value.ToString();
                txtAmount4.Text = DG[PaymentVoucherFields.Amount4.ToString(), e.RowIndex].Value.ToString();
                txtAmount5.Text = DG[PaymentVoucherFields.Amount5.ToString(), e.RowIndex].Value.ToString();
                txtAmount6.Text = DG[PaymentVoucherFields.Amount6.ToString(), e.RowIndex].Value.ToString();
                txtAmount7.Text = DG[PaymentVoucherFields.Amount7.ToString(), e.RowIndex].Value.ToString();
                txtAmount8.Text = DG[PaymentVoucherFields.Amount8.ToString(), e.RowIndex].Value.ToString();
                #endregion
                #region Disable Edit
                txtID.Enabled = false;
                txtNo.Enabled = false;
                dtVDate.Enabled = false;
                cmbBeneficiary.Enabled = false;
                txtOnAccount.Enabled = false;
                txtOnAccount1.Enabled = false;
                txtChequeDrawn.Enabled = false;
                txtChequeNo.Enabled = false;
                txtAccountNo.Enabled = false;
                txtAccountNo1.Enabled = false;
                txtAccountNo2.Enabled = false;
                txtAccountNo3.Enabled = false;
                txtAccountNo4.Enabled = false;
                txtAccountNo5.Enabled = false;
                txtAccountNo6.Enabled = false;
                txtAccountNo7.Enabled = false;
                txtAccountNo8.Enabled = false;
                txtAccountName.Enabled = false;
                txtAccountName1.Enabled = false;
                txtAccountName2.Enabled = false;
                txtAccountName3.Enabled = false;
                txtAccountName4.Enabled = false;
                txtAccountName5.Enabled = false;
                txtAccountName6.Enabled = false;
                txtAccountName7.Enabled = false;
                txtAccountName8.Enabled = false;
                txtDetail.Enabled = false;
                txtDetail1.Enabled = false;
                txtDetail2.Enabled = false;
                txtDetail3.Enabled = false;
                txtDetail4.Enabled = false;
                txtDetail5.Enabled = false;
                txtDetail6.Enabled = false;
                txtDetail7.Enabled = false;
                txtDetail8.Enabled = false;
                txtAmount.Enabled = false;
                txtAmount1.Enabled = false;
                txtAmount2.Enabled = false;
                txtAmount3.Enabled = false;
                txtAmount4.Enabled = false;
                txtAmount5.Enabled = false;
                txtAmount6.Enabled = false;
                txtAmount7.Enabled = false;
                txtAmount8.Enabled = false;
                IsEdit = false;
                IsNew = false;
                IsSearch = false;
                #endregion
                txtTotal.Text = (decimal.Parse(txtAmount.Text) + decimal.Parse(txtAmount1.Text) + decimal.Parse(txtAmount2.Text) + decimal.Parse(txtAmount3.Text) + decimal.Parse(txtAmount4.Text) + decimal.Parse(txtAmount5.Text) + decimal.Parse(txtAmount6.Text) + decimal.Parse(txtAmount7.Text) + decimal.Parse(txtAmount8.Text)).ToString();
                txtTotal.Text = txtTotal.Text.Substring(0, txtTotal.Text.Length - 2);
                if (txtTotal.Text.Length > 0)
                {
                    if (txtTotal.Text.Contains("."))
                        txtAmountInWords.Text = AmountInWrods.FigureToWords(long.Parse(txtTotal.Text.Split((".").ToCharArray())[0]));
                    else
                        txtAmountInWords.Text = AmountInWrods.FigureToWords(long.Parse(txtTotal.Text));
                }
                else
                    txtAmountInWords.Text = "";
                btnEdit_Click(null, null);
                txtAmount.Text = (txtAmount.Text.Equals("0.0000") ? "" : txtAmount.Text);
                txtAmount1.Text = (txtAmount1.Text.Equals("0.0000") ? "" : txtAmount1.Text);
                txtAmount2.Text = (txtAmount2.Text.Equals("0.0000") ? "" : txtAmount2.Text);
                txtAmount3.Text = (txtAmount3.Text.Equals("0.0000") ? "" : txtAmount3.Text);
                txtAmount4.Text = (txtAmount4.Text.Equals("0.0000") ? "" : txtAmount4.Text);
                txtAmount5.Text = (txtAmount5.Text.Equals("0.0000") ? "" : txtAmount5.Text);
                txtAmount6.Text = (txtAmount6.Text.Equals("0.0000") ? "" : txtAmount6.Text);
                txtAmount7.Text = (txtAmount7.Text.Equals("0.0000") ? "" : txtAmount7.Text);
                txtAmount8.Text = (txtAmount8.Text.Equals("0.0000") ? "" : txtAmount8.Text);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Selected Entry Not Load Properly.\nPlease Close the Application and Open again\nTechnical Error Specification: " + ex.Message);
                this.Cursor = Cursors.Arrow;
            }
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            System.Threading.Thread.Sleep(50);
            #region New Record
            txtNo.Enabled = true;
            dtVDate.Enabled = true;
            cmbBeneficiary.Enabled = true;
            txtOnAccount.Enabled = true;
            txtOnAccount1.Enabled = true;
            txtChequeDrawn.Enabled = true;
            txtChequeNo.Enabled = true;
            txtAccountNo.Enabled = true;
            txtAccountNo1.Enabled = true;
            txtAccountNo2.Enabled = true;
            txtAccountNo3.Enabled = true;
            txtAccountNo4.Enabled = true;
            txtAccountNo5.Enabled = true;
            txtAccountNo6.Enabled = true;
            txtAccountNo7.Enabled = true;
            txtAccountNo8.Enabled = true;
            txtAccountName.Enabled = true;
            txtAccountName1.Enabled = true;
            txtAccountName2.Enabled = true;
            txtAccountName3.Enabled = true;
            txtAccountName4.Enabled = true;
            txtAccountName5.Enabled = true;
            txtAccountName6.Enabled = true;
            txtAccountName7.Enabled = true;
            txtAccountName8.Enabled = true;
            txtDetail.Enabled = true;
            txtDetail1.Enabled = true;
            txtDetail2.Enabled = true;
            txtDetail3.Enabled = true;
            txtDetail4.Enabled = true;
            txtDetail5.Enabled = true;
            txtDetail6.Enabled = true;
            txtDetail7.Enabled = true;
            txtDetail8.Enabled = true;
            txtAmount.Enabled = true;
            txtAmount1.Enabled = true;
            txtAmount2.Enabled = true;
            txtAmount3.Enabled = true;
            txtAmount4.Enabled = true;
            txtAmount5.Enabled = true;
            txtAmount6.Enabled = true;
            txtAmount7.Enabled = true;
            txtAmount8.Enabled = true;
            txtNo.Focus();
            IsNew = true;
            frmPaymentVoucher_Load(null, null);
            #endregion
            OnAccount = false;
            this.Cursor = Cursors.Arrow;

        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            #region Enable Edit
            txtNo.Enabled = true;
            dtVDate.Enabled = true;
            cmbBeneficiary.Enabled = true;
            txtOnAccount.Enabled = true;
            txtOnAccount1.Enabled = true;
            txtChequeDrawn.Enabled = true;
            txtChequeNo.Enabled = true;
            txtAccountNo.Enabled = true;
            txtAccountNo1.Enabled = true;
            txtAccountNo2.Enabled = true;
            txtAccountNo3.Enabled = true;
            txtAccountNo4.Enabled = true;
            txtAccountNo5.Enabled = true;
            txtAccountNo6.Enabled = true;
            txtAccountNo7.Enabled = true;
            txtAccountNo8.Enabled = true;

            txtAccountName.Enabled = true;
            txtAccountName1.Enabled = true;
            txtAccountName2.Enabled = true;
            txtAccountName3.Enabled = true;
            txtAccountName4.Enabled = true;
            txtAccountName5.Enabled = true;
            txtAccountName6.Enabled = true;
            txtAccountName7.Enabled = true;
            txtAccountName8.Enabled = true;

            txtDetail.Enabled = true;
            txtDetail1.Enabled = true;
            txtDetail2.Enabled = true;
            txtDetail3.Enabled = true;
            txtDetail4.Enabled = true;
            txtDetail5.Enabled = true;
            txtDetail6.Enabled = true;
            txtDetail7.Enabled = true;
            txtDetail8.Enabled = true;

            txtAmount.Enabled = true;
            txtAmount1.Enabled = true;
            txtAmount2.Enabled = true;
            txtAmount3.Enabled = true;
            txtAmount4.Enabled = true;
            txtAmount5.Enabled = true;
            txtAmount6.Enabled = true;
            txtAmount7.Enabled = true;
            txtAmount8.Enabled = true;

            //txtNo.Focus();
            IsEdit = true;
            #endregion
            OnAccount = false;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                System.Threading.Thread.Sleep(50);
                #region Save New Record For Table PaymentVoucher
                PaymentVoucher obj = new PaymentVoucher();
                obj.ID = int.Parse(txtID.Text.Trim());
                obj.No = txtNo.Text.Trim();
                obj.VDate = dtVDate.Text.Trim();
                obj.Beneficiary = cmbBeneficiary.Text.Trim().Replace("'", "''");

                obj.OnAccount = txtOnAccount.Text.Replace("'", "''");
                obj.OnAccount1 = txtOnAccount1.Text.Replace("'", "''");
                obj.ChequeDrawn = txtChequeDrawn.Text.Trim().Replace("'", "''");
                obj.ChequeNo = txtChequeNo.Text.Trim().Replace("'", "''");
                obj.AccountNo = txtAccountNo.Text.Trim().Replace("'", "''");
                obj.AccountNo1 = txtAccountNo1.Text.Trim().Replace("'", "''");
                obj.AccountNo2 = txtAccountNo2.Text.Trim().Replace("'", "''");
                obj.AccountNo3 = txtAccountNo3.Text.Trim().Replace("'", "''");
                obj.AccountNo4 = txtAccountNo4.Text.Trim().Replace("'", "''");
                obj.AccountNo5 = txtAccountNo5.Text.Trim().Replace("'", "''");
                obj.AccountNo6 = txtAccountNo6.Text.Trim().Replace("'", "''");
                obj.AccountNo7 = txtAccountNo7.Text.Trim().Replace("'", "''");
                obj.AccountNo8 = txtAccountNo8.Text.Trim().Replace("'", "''");

                obj.AccountName = txtAccountName.Text.Trim().Replace("'", "''");
                obj.AccountName1 = txtAccountName1.Text.Trim().Replace("'", "''");
                obj.AccountName2 = txtAccountName2.Text.Trim().Replace("'", "''");
                obj.AccountName3 = txtAccountName3.Text.Trim().Replace("'", "''");
                obj.AccountName4 = txtAccountName4.Text.Trim().Replace("'", "''");
                obj.AccountName5 = txtAccountName5.Text.Trim().Replace("'", "''");
                obj.AccountName6 = txtAccountName6.Text.Trim().Replace("'", "''");
                obj.AccountName7 = txtAccountName7.Text.Trim().Replace("'", "''");
                obj.AccountName8 = txtAccountName8.Text.Trim().Replace("'", "''");

                obj.Detail = txtDetail.Text.Trim().Replace("'", "''");
                obj.Detail1 = txtDetail1.Text.Trim().Replace("'", "''");
                obj.Detail2 = txtDetail2.Text.Trim().Replace("'", "''");
                obj.Detail3 = txtDetail3.Text.Trim().Replace("'", "''");
                obj.Detail4 = txtDetail4.Text.Trim().Replace("'", "''");
                obj.Detail5 = txtDetail5.Text.Trim().Replace("'", "''");
                obj.Detail6 = txtDetail6.Text.Trim().Replace("'", "''");
                obj.Detail7 = txtDetail7.Text.Trim().Replace("'", "''");
                obj.Detail8 = txtDetail8.Text.Trim().Replace("'", "''");

                obj.Amount = decimal.Parse(txtAmount.Text.Trim().Equals("") ? "0" : txtAmount.Text.Trim());
                obj.Amount1 = decimal.Parse(txtAmount1.Text.Trim().Equals("") ? "0" : txtAmount1.Text.Trim());
                obj.Amount2 = decimal.Parse(txtAmount2.Text.Trim().Equals("") ? "0" : txtAmount2.Text.Trim());
                obj.Amount3 = decimal.Parse(txtAmount3.Text.Trim().Equals("") ? "0" : txtAmount3.Text.Trim());
                obj.Amount4 = decimal.Parse(txtAmount4.Text.Trim().Equals("") ? "0" : txtAmount4.Text.Trim());
                obj.Amount5 = decimal.Parse(txtAmount5.Text.Trim().Equals("") ? "0" : txtAmount5.Text.Trim());
                obj.Amount6 = decimal.Parse(txtAmount6.Text.Trim().Equals("") ? "0" : txtAmount6.Text.Trim());
                obj.Amount7 = decimal.Parse(txtAmount7.Text.Trim().Equals("") ? "0" : txtAmount7.Text.Trim());
                obj.Amount8 = decimal.Parse(txtAmount8.Text.Trim().Equals("") ? "0" : txtAmount8.Text.Trim());
                obj.TotalAmount = (decimal)(obj.Amount + obj.Amount1 + obj.Amount2 + obj.Amount3 + obj.Amount4 + obj.Amount5 + obj.Amount6 + obj.Amount7 + obj.Amount8);
                if (IsNew)
                {
                    obj.NewPaymentVoucher();
                    IsNew = false;
                }
                else if (IsEdit)
                {
                    obj.SetAll();
                    IsEdit = false;
                }
                frmPaymentVoucher_Load(null, null);
                DG.Focus();
                OnAccount = false;
                #endregion
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Not being Save.\nPlease Try Again\nTechnical Error Specification" + ex.Message);
                this.Cursor = Cursors.Arrow;
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure and want to delete the record?", "Warning Message!", MessageBoxButtons.YesNo) == DialogResult.No) return;
                this.Cursor = Cursors.WaitCursor;
                System.Threading.Thread.Sleep(50);
                #region Delete
                if (DG.RowCount <= 0) return;
                PaymentVoucher obj = new PaymentVoucher(int.Parse(txtID.Text.Trim()));
                obj.DeleteWhere(PaymentVoucherFields.ID, CND.EQUAL);
                frmPaymentVoucher_Load(null, null);
                DG.Focus();
                #endregion
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception) { }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                #region Search
                if (!IsSearch)
                {
                    txtNo.Enabled = true;
                    txtNo.Text = "";
                    dtVDate.Enabled = true;
                    dtVDate.Text = "";
                    cmbBeneficiary.Enabled = true;
                    cmbBeneficiary.Text = "";
                    txtOnAccount.Enabled = true;
                    txtOnAccount.Text = "";
                    txtOnAccount1.Enabled = true;
                    txtOnAccount1.Text = "";
                    txtChequeDrawn.Enabled = true;
                    txtChequeDrawn.Text = "";
                    txtChequeNo.Enabled = true;
                    txtChequeNo.Text = "";
                    txtAccountNo.Enabled = true;
                    txtAccountNo.Text = "";
                    txtAccountNo1.Enabled = true;
                    txtAccountNo1.Text = "";
                    txtAccountNo2.Enabled = true;
                    txtAccountNo2.Text = "";
                    txtAccountNo3.Enabled = true;
                    txtAccountNo3.Text = "";
                    txtAccountNo4.Enabled = true;
                    txtAccountNo4.Text = "";
                    txtAccountNo5.Enabled = true;
                    txtAccountNo5.Text = "";
                    txtAccountNo6.Enabled = true;
                    txtAccountNo6.Text = "";
                    txtAccountNo7.Enabled = true;
                    txtAccountNo7.Text = "";
                    txtAccountNo8.Enabled = true;
                    txtAccountNo8.Text = "";


                    txtAccountName.Enabled = true;
                    txtAccountName.Text = "";
                    txtAccountName1.Enabled = true;
                    txtAccountName1.Text = "";
                    txtAccountName2.Enabled = true;
                    txtAccountName2.Text = "";
                    txtAccountName3.Enabled = true;
                    txtAccountName3.Text = "";
                    txtAccountName4.Enabled = true;
                    txtAccountName4.Text = "";
                    txtAccountName5.Enabled = true;
                    txtAccountName5.Text = "";
                    txtAccountName6.Enabled = true;
                    txtAccountName6.Text = "";
                    txtAccountName7.Enabled = true;
                    txtAccountName7.Text = "";
                    txtAccountName8.Enabled = true;
                    txtAccountName8.Text = "";
                    txtDetail.Enabled = true;
                    txtDetail.Text = "";
                    txtDetail1.Enabled = true;
                    txtDetail1.Text = "";
                    txtDetail2.Enabled = true;
                    txtDetail2.Text = "";
                    txtDetail3.Enabled = true;
                    txtDetail3.Text = "";
                    txtDetail4.Enabled = true;
                    txtDetail4.Text = "";
                    txtDetail5.Enabled = true;
                    txtDetail5.Text = "";
                    txtDetail6.Enabled = true;
                    txtDetail6.Text = "";
                    txtDetail7.Enabled = true;
                    txtDetail7.Text = "";
                    txtDetail8.Enabled = true;
                    txtDetail8.Text = "";
                    cmbBeneficiary.Focus();
                    DG.Enabled = false;
                    IsSearch = true;
                    return;
                }
                IsSearch = false;
                PaymentVoucher obj = new PaymentVoucher();
                txtNo.Enabled = false;
                obj.No = txtNo.Text.Trim().Replace("'", "''");
                dtVDate.Enabled = false;
                obj.VDate = dtVDate.Text.Trim().Replace("'", "''");
                cmbBeneficiary.Enabled = false;
                obj.Beneficiary = cmbBeneficiary.Text.Trim().Replace("'", "''");
                txtOnAccount.Enabled = false;
                obj.OnAccount = txtOnAccount.Text.Trim().Replace("'", "''");
                txtOnAccount1.Enabled = false;
                obj.OnAccount1 = txtOnAccount1.Text.Trim().Replace("'", "''");
                txtChequeDrawn.Enabled = false;
                obj.ChequeDrawn = txtChequeDrawn.Text.Trim().Replace("'", "''");
                txtChequeNo.Enabled = false;
                obj.ChequeNo = txtChequeNo.Text.Trim().Replace("'", "''");
                txtAccountNo.Enabled = false;
                obj.AccountNo = txtAccountNo.Text.Trim().Replace("'", "''");
                txtAccountNo1.Enabled = false;
                obj.AccountNo1 = txtAccountNo1.Text.Trim().Replace("'", "''");
                txtAccountNo2.Enabled = false;
                obj.AccountNo2 = txtAccountNo2.Text.Trim().Replace("'", "''");
                txtAccountNo3.Enabled = false;
                obj.AccountNo3 = txtAccountNo3.Text.Trim().Replace("'", "''");
                txtAccountNo4.Enabled = false;
                obj.AccountNo4 = txtAccountNo4.Text.Trim().Replace("'", "''");
                txtAccountNo5.Enabled = false;
                obj.AccountNo5 = txtAccountNo5.Text.Trim().Replace("'", "''");
                txtAccountNo6.Enabled = false;
                obj.AccountNo6 = txtAccountNo6.Text.Trim().Replace("'", "''");
                txtAccountNo7.Enabled = false;
                obj.AccountNo7 = txtAccountNo7.Text.Trim().Replace("'", "''");
                txtAccountNo8.Enabled = false;
                obj.AccountNo8 = txtAccountNo8.Text.Trim().Replace("'", "''");
                txtAccountName.Enabled = false;
                obj.AccountName = txtAccountName.Text.Trim().Replace("'", "''");
                txtAccountName1.Enabled = false;
                obj.AccountName1 = txtAccountName1.Text.Trim().Replace("'", "''");
                txtAccountName2.Enabled = false;
                obj.AccountName2 = txtAccountName2.Text.Trim().Replace("'", "''");
                txtAccountName3.Enabled = false;
                obj.AccountName3 = txtAccountName3.Text.Trim().Replace("'", "''");
                txtAccountName4.Enabled = false;
                obj.AccountName4 = txtAccountName4.Text.Trim().Replace("'", "''");
                txtAccountName5.Enabled = false;
                obj.AccountName5 = txtAccountName5.Text.Trim().Replace("'", "''");
                txtAccountName6.Enabled = false;
                obj.AccountName6 = txtAccountName6.Text.Trim().Replace("'", "''");
                txtAccountName7.Enabled = false;
                obj.AccountName7 = txtAccountName7.Text.Trim().Replace("'", "''");
                txtAccountName8.Enabled = false;
                obj.AccountName8 = txtAccountName8.Text.Trim().Replace("'", "''");
                txtDetail.Enabled = false;
                obj.Detail = txtDetail.Text.Trim().Replace("'", "''");
                txtDetail1.Enabled = false;
                obj.Detail1 = txtDetail1.Text.Trim().Replace("'", "''");
                txtDetail2.Enabled = false;
                obj.Detail2 = txtDetail2.Text.Trim().Replace("'", "''");
                txtDetail3.Enabled = false;
                obj.Detail3 = txtDetail3.Text.Trim().Replace("'", "''");
                txtDetail4.Enabled = false;
                obj.Detail4 = txtDetail4.Text.Trim().Replace("'", "''");
                txtDetail5.Enabled = false;
                obj.Detail5 = txtDetail5.Text.Trim().Replace("'", "''");
                txtDetail6.Enabled = false;
                obj.Detail6 = txtDetail6.Text.Trim().Replace("'", "''");
                txtDetail7.Enabled = false;
                obj.Detail7 = txtDetail7.Text.Trim().Replace("'", "''");
                txtDetail8.Enabled = false;
                obj.Detail8 = txtDetail8.Text.Trim().Replace("'", "''");
                this.Cursor = Cursors.WaitCursor;
                System.Threading.Thread.Sleep(50);
                DG.DataSource = obj.GetWhereLike(PaymentVoucherFields.No, PaymentVoucherFields.Beneficiary, PaymentVoucherFields.OnAccount, PaymentVoucherFields.ChequeDrawn, PaymentVoucherFields.ChequeNo, PaymentVoucherFields.AccountNo, PaymentVoucherFields.AccountNo1, PaymentVoucherFields.AccountNo2, PaymentVoucherFields.AccountNo3, PaymentVoucherFields.AccountNo4, PaymentVoucherFields.AccountNo5, PaymentVoucherFields.AccountNo6, PaymentVoucherFields.AccountNo7, PaymentVoucherFields.AccountNo8, PaymentVoucherFields.AccountNo9, PaymentVoucherFields.AccountName, PaymentVoucherFields.AccountName1, PaymentVoucherFields.AccountName2, PaymentVoucherFields.AccountName3, PaymentVoucherFields.AccountName4, PaymentVoucherFields.AccountName5, PaymentVoucherFields.AccountName6, PaymentVoucherFields.AccountName7, PaymentVoucherFields.AccountName8, PaymentVoucherFields.AccountName9, PaymentVoucherFields.Detail, PaymentVoucherFields.Detail1, PaymentVoucherFields.Detail2, PaymentVoucherFields.Detail3, PaymentVoucherFields.Detail4, PaymentVoucherFields.Detail5, PaymentVoucherFields.Detail6, PaymentVoucherFields.Detail7, PaymentVoucherFields.Detail8, PaymentVoucherFields.Detail9);
                DG.Enabled = true;
                DG.Focus();
                #endregion
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occure During PaymentVoucher Searching!\nSystem Exception : " + ex.Message);
            }
        }
        private void DG_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (DG.RowCount > 1)
                    if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                        DG_CellClick(sender, new DataGridViewCellEventArgs(DG.CurrentCell.ColumnIndex, DG.CurrentRow.Index));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in Searching.\nPlease Take Snap Shot and send it to System Administrator.\nTechnical Error Specification: " + ex.Message);
                this.Cursor = Cursors.Arrow;
            }
        }
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtID_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtID.Text.Trim().Length > 0)
                txtNo.Focus();
            if (e.KeyCode == Keys.Escape)
                txtID.Text = "";
        }
        private void txtNo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtNo.Text.Trim().Length > 0)
                dtVDate.Focus();
            if (e.KeyCode == Keys.Escape)
                txtNo.Text = "";
        }
        private void txtVDate_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && dtVDate.Text.Trim().Length > 0)
                cmbBeneficiary.Focus();
            if (e.KeyCode == Keys.Escape)
                dtVDate.Text = "";
        }
        private void txtBeneficiary_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                cmbBeneficiary.Text = "";
        }
        private void txtOnAccount_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtOnAccount.Text.Trim().Length > 0)
                txtOnAccount1.Focus();
            if (e.KeyCode == Keys.Escape)
                txtOnAccount.Text = "";
            OnAccount = true;
        }
        private void txtOnAccount1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtOnAccount1.Text.Trim().Length > 0)
                txtChequeDrawn.Focus();
            if (e.KeyCode == Keys.Escape)
                txtOnAccount1.Text = "";
            OnAccount = true;
        }
        private void txtChequeDrawn_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtChequeDrawn.Text.Trim().Length > 0)
                txtChequeNo.Focus();
            if (e.KeyCode == Keys.Escape)
                txtChequeDrawn.Text = "";
        }
        private void txtChequeNo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtChequeNo.Text.Trim().Length > 0)
                txtAccountNo.Focus();
            if (e.KeyCode == Keys.Escape)
                txtChequeNo.Text = "";
        }
        private void txtAccountNo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountNo.Text.Trim().Length > 0)
                txtAccountNo1.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountNo.Text = "";
        }
        private void txtAccountNo1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountNo1.Text.Trim().Length > 0)
                txtAccountNo2.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountNo1.Text = "";
        }
        private void txtAccountNo2_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountNo2.Text.Trim().Length > 0)
                txtAccountNo3.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountNo2.Text = "";
        }
        private void txtAccountNo3_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountNo3.Text.Trim().Length > 0)
                txtAccountNo4.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountNo3.Text = "";
        }
        private void txtAccountNo4_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountNo4.Text.Trim().Length > 0)
                txtAccountNo5.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountNo4.Text = "";
        }
        private void txtAccountNo5_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountNo5.Text.Trim().Length > 0)
                txtAccountNo6.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountNo5.Text = "";
        }
        private void txtAccountNo6_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountNo6.Text.Trim().Length > 0)
                txtAccountNo7.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountNo6.Text = "";
        }
        private void txtAccountNo7_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountNo7.Text.Trim().Length > 0)
                txtAccountNo8.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountNo7.Text = "";
        }
        private void txtAccountNo8_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountNo8.Text.Trim().Length > 0)
                txtAccountName.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountNo8.Text = "";
        }
        private void txtAccountName_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountName.Text.Trim().Length > 0)
                txtAccountName1.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountName.Text = "";
        }
        private void txtAccountName1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountName1.Text.Trim().Length > 0)
                txtAccountName2.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountName1.Text = "";
        }
        private void txtAccountName2_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountName2.Text.Trim().Length > 0)
                txtAccountName3.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountName2.Text = "";
        }
        private void txtAccountName3_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountName3.Text.Trim().Length > 0)
                txtAccountName4.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountName3.Text = "";
        }
        private void txtAccountName4_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountName4.Text.Trim().Length > 0)
                txtAccountName5.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountName4.Text = "";
        }
        private void txtAccountName5_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountName5.Text.Trim().Length > 0)
                txtAccountName6.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountName5.Text = "";
        }
        private void txtAccountName6_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountName6.Text.Trim().Length > 0)
                txtAccountName7.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountName6.Text = "";
        }
        private void txtAccountName7_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountName7.Text.Trim().Length > 0)
                txtAccountName8.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountName7.Text = "";
        }
        private void txtAccountName8_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAccountName8.Text.Trim().Length > 0)
                txtDetail.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAccountName8.Text = "";
        }
        private void txtDetail_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtDetail.Text.Trim().Length > 0)
                txtDetail1.Focus();
            if (e.KeyCode == Keys.Escape)
                txtDetail.Text = "";
        }
        private void txtDetail1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtDetail1.Text.Trim().Length > 0)
                txtDetail2.Focus();
            if (e.KeyCode == Keys.Escape)
                txtDetail1.Text = "";
        }
        private void txtDetail2_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtDetail2.Text.Trim().Length > 0)
                txtDetail3.Focus();
            if (e.KeyCode == Keys.Escape)
                txtDetail2.Text = "";
        }
        private void txtDetail3_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtDetail3.Text.Trim().Length > 0)
                txtDetail4.Focus();
            if (e.KeyCode == Keys.Escape)
                txtDetail3.Text = "";
        }
        private void txtDetail4_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtDetail4.Text.Trim().Length > 0)
                txtDetail5.Focus();
            if (e.KeyCode == Keys.Escape)
                txtDetail4.Text = "";
        }
        private void txtDetail5_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtDetail5.Text.Trim().Length > 0)
                txtDetail6.Focus();
            if (e.KeyCode == Keys.Escape)
                txtDetail5.Text = "";
        }
        private void txtDetail6_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtDetail6.Text.Trim().Length > 0)
                txtDetail7.Focus();
            if (e.KeyCode == Keys.Escape)
                txtDetail6.Text = "";
        }
        private void txtDetail7_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtDetail7.Text.Trim().Length > 0)
                txtDetail8.Focus();
            if (e.KeyCode == Keys.Escape)
                txtDetail7.Text = "";
        }
        private void txtDetail8_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtDetail8.Text.Trim().Length > 0)
                txtAmount.Focus();
            if (e.KeyCode == Keys.Escape)
                txtDetail8.Text = "";
        }
        private void txtAmount_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAmount.Text.Trim().Length > 0)
                txtAmount1.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAmount.Text = "";
        }
        private void txtAmount1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAmount1.Text.Trim().Length > 0)
                txtAmount2.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAmount1.Text = "";
        }
        private void txtAmount2_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAmount2.Text.Trim().Length > 0)
                txtAmount3.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAmount2.Text = "";
        }
        private void txtAmount3_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAmount3.Text.Trim().Length > 0)
                txtAmount4.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAmount3.Text = "";
        }
        private void txtAmount4_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAmount4.Text.Trim().Length > 0)
                txtAmount5.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAmount4.Text = "";
        }
        private void txtAmount5_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAmount5.Text.Trim().Length > 0)
                txtAmount6.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAmount5.Text = "";
        }
        private void txtAmount6_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAmount6.Text.Trim().Length > 0)
                txtAmount7.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAmount6.Text = "";
        }
        private void txtAmount7_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAmount7.Text.Trim().Length > 0)
                txtAmount8.Focus();
            if (e.KeyCode == Keys.Escape)
                txtAmount7.Text = "";
        }
        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!IsEdit) return;
            IsEdit = false;
            IsNew = true;
            btnSave_Click(null, null);
        }

        private void aLYUSRCARSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                System.Threading.Thread.Sleep(50);
                frmReportViewer.reportType = "PaymentVoucher_AL_YUSR_CARS";
                frmReportViewer.currentRecord = int.Parse(txtID.Text);
                frmReportViewer obj = new frmReportViewer();
                obj.ShowDialog();
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception) { }
        }

        private void txtAmount8_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtAmount8.Text.Trim().Length > 0)

                if (e.KeyCode == Keys.Escape)
                    txtAmount8.Text = "";
        }
        private void fullFormatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                System.Threading.Thread.Sleep(50);
                frmReportViewer.reportType = "CashChequePaymentVoucher_Full_Format";
                frmReportViewer.currentRecord = int.Parse(txtID.Text);
                frmReportViewer obj = new frmReportViewer();
                obj.ShowDialog();
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception) { }
        }
        private void fillOnlyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                System.Threading.Thread.Sleep(50);
                frmReportViewer.reportType = "CashChequePaymentVoucher_Fill";
                frmReportViewer.currentRecord = int.Parse(txtID.Text);
                frmReportViewer obj = new frmReportViewer();
                obj.ShowDialog();
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception) { }
        }

    }
}