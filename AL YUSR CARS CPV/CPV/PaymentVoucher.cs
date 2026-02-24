using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of PaymentVoucher Table. [ Developed By Sajjad ]
/// </summary>
public enum PaymentVoucherFields
{

    ID, No, VDate, Beneficiary, TotalAmount, OnAccount, OnAccount1, ChequeDrawn, ChequeNo, AccountNo, AccountNo1, AccountNo2, AccountNo3, AccountNo4, AccountNo5, AccountNo6, AccountNo7, AccountNo8, AccountNo9, AccountName, AccountName1, AccountName2, AccountName3, AccountName4, AccountName5, AccountName6, AccountName7, AccountName8, AccountName9, Detail, Detail1, Detail2, Detail3, Detail4, Detail5, Detail6, Detail7, Detail8, Detail9, Amount, Amount1, Amount2, Amount3, Amount4, Amount5, Amount6, Amount7, Amount8, Amount9, AND__, OR__

}

/// <summary>
/// Class Extract From Table PaymentVoucher. [ Developed By Sajjad ]
/// </summary>
partial class PaymentVoucher
{

    #region Define Variables

    private int _ID;    //INTEGER(10)
    private string _No; //VARCHAR(50)
    private string _VDate;  //VARCHAR(50)
    private string _Beneficiary;    //VARCHAR(50)
    private decimal _TotalAmount; //DECIMAL(10)
    private string _OnAccount;  //VARCHAR(50)
    private string _OnAccount1; //VARCHAR(50)
    private string _ChequeDrawn;    //VARCHAR(50)
    private string _ChequeNo;   //VARCHAR(50)
    private string _AccountNo;  //VARCHAR(50)
    private string _AccountNo1; //VARCHAR(50)
    private string _AccountNo2; //VARCHAR(50)
    private string _AccountNo3; //VARCHAR(50)
    private string _AccountNo4; //VARCHAR(50)
    private string _AccountNo5; //VARCHAR(50)
    private string _AccountNo6; //VARCHAR(50)
    private string _AccountNo7; //VARCHAR(50)
    private string _AccountNo8; //VARCHAR(50)
    private string _AccountNo9; //VARCHAR(50)
    private string _AccountName;    //VARCHAR(50)
    private string _AccountName1;   //VARCHAR(50)
    private string _AccountName2;   //VARCHAR(50)
    private string _AccountName3;   //VARCHAR(50)
    private string _AccountName4;   //VARCHAR(50)
    private string _AccountName5;   //VARCHAR(50)
    private string _AccountName6;   //VARCHAR(50)
    private string _AccountName7;   //VARCHAR(50)
    private string _AccountName8;   //VARCHAR(50)
    private string _AccountName9;   //VARCHAR(50)
    private string _Detail; //VARCHAR(50)
    private string _Detail1;    //VARCHAR(50)
    private string _Detail2;    //VARCHAR(50)
    private string _Detail3;    //VARCHAR(50)
    private string _Detail4;    //VARCHAR(50)
    private string _Detail5;    //VARCHAR(50)
    private string _Detail6;    //VARCHAR(50)
    private string _Detail7;    //VARCHAR(50)
    private string _Detail8;    //VARCHAR(50)
    private string _Detail9;    //VARCHAR(50)
    private decimal _Amount;  //DECIMAL(10)
    private decimal _Amount1; //DECIMAL(10)
    private decimal _Amount2; //DECIMAL(10)
    private decimal _Amount3; //DECIMAL(10)
    private decimal _Amount4; //DECIMAL(10)
    private decimal _Amount5; //DECIMAL(10)
    private decimal _Amount6; //DECIMAL(10)
    private decimal _Amount7; //DECIMAL(10)
    private decimal _Amount8; //DECIMAL(10)
    private decimal _Amount9; //DECIMAL(10)

    #endregion

    #region Constructors

    public PaymentVoucher()
    {

        InitilizeVariables();

    }
    public PaymentVoucher(int c_ID)
    {

        #region Assigning Values

        _ID = c_ID;
        DataTable Ds;
        Ds = GetWhere(PaymentVoucherFields.ID, CND.EQUAL);
        if (Ds == null || Ds.Rows.Count < 1)
            throw new Exception(PaymentVoucherFields.ID.ToString() + " = " + _ID + "Not Found!");
        InitilizeVariables();
        if (Ds.Rows[0]["ID"] != DBNull.Value)
            _ID = int.Parse(Ds.Rows[0]["ID"].ToString());
        if (Ds.Rows[0]["No"] != DBNull.Value)
            _No = Ds.Rows[0]["No"].ToString().Trim();
        if (Ds.Rows[0]["VDate"] != DBNull.Value)
            _VDate = Ds.Rows[0]["VDate"].ToString().Trim();
        if (Ds.Rows[0]["Beneficiary"] != DBNull.Value)
            _Beneficiary = Ds.Rows[0]["Beneficiary"].ToString().Trim();
        if (Ds.Rows[0]["TotalAmount"] != DBNull.Value)
            _TotalAmount = decimal.Parse(Ds.Rows[0]["TotalAmount"].ToString());
        if (Ds.Rows[0]["OnAccount"] != DBNull.Value)
            _OnAccount = Ds.Rows[0]["OnAccount"].ToString().Trim();
        if (Ds.Rows[0]["OnAccount1"] != DBNull.Value)
            _OnAccount = Ds.Rows[0]["OnAccount1"].ToString().Trim();
        if (Ds.Rows[0]["ChequeDrawn"] != DBNull.Value)
            _ChequeDrawn = Ds.Rows[0]["ChequeDrawn"].ToString().Trim();
        if (Ds.Rows[0]["ChequeNo"] != DBNull.Value)
            _ChequeNo = Ds.Rows[0]["ChequeNo"].ToString().Trim();
        if (Ds.Rows[0]["AccountNo"] != DBNull.Value)
            _AccountNo = Ds.Rows[0]["AccountNo"].ToString().Trim();
        if (Ds.Rows[0]["AccountNo1"] != DBNull.Value)
            _AccountNo1 = Ds.Rows[0]["AccountNo1"].ToString().Trim();
        if (Ds.Rows[0]["AccountNo2"] != DBNull.Value)
            _AccountNo2 = Ds.Rows[0]["AccountNo2"].ToString().Trim();
        if (Ds.Rows[0]["AccountNo3"] != DBNull.Value)
            _AccountNo3 = Ds.Rows[0]["AccountNo3"].ToString().Trim();
        if (Ds.Rows[0]["AccountNo4"] != DBNull.Value)
            _AccountNo4 = Ds.Rows[0]["AccountNo4"].ToString().Trim();
        if (Ds.Rows[0]["AccountNo5"] != DBNull.Value)
            _AccountNo5 = Ds.Rows[0]["AccountNo5"].ToString().Trim();
        if (Ds.Rows[0]["AccountNo6"] != DBNull.Value)
            _AccountNo6 = Ds.Rows[0]["AccountNo6"].ToString().Trim();
        if (Ds.Rows[0]["AccountNo7"] != DBNull.Value)
            _AccountNo7 = Ds.Rows[0]["AccountNo7"].ToString().Trim();
        if (Ds.Rows[0]["AccountNo8"] != DBNull.Value)
            _AccountNo8 = Ds.Rows[0]["AccountNo8"].ToString().Trim();
        if (Ds.Rows[0]["AccountNo9"] != DBNull.Value)
            _AccountNo9 = Ds.Rows[0]["AccountNo9"].ToString().Trim();
        if (Ds.Rows[0]["AccountName"] != DBNull.Value)
            _AccountName = Ds.Rows[0]["AccountName"].ToString().Trim();
        if (Ds.Rows[0]["AccountName1"] != DBNull.Value)
            _AccountName1 = Ds.Rows[0]["AccountName1"].ToString().Trim();
        if (Ds.Rows[0]["AccountName2"] != DBNull.Value)
            _AccountName2 = Ds.Rows[0]["AccountName2"].ToString().Trim();
        if (Ds.Rows[0]["AccountName3"] != DBNull.Value)
            _AccountName3 = Ds.Rows[0]["AccountName3"].ToString().Trim();
        if (Ds.Rows[0]["AccountName4"] != DBNull.Value)
            _AccountName4 = Ds.Rows[0]["AccountName4"].ToString().Trim();
        if (Ds.Rows[0]["AccountName5"] != DBNull.Value)
            _AccountName5 = Ds.Rows[0]["AccountName5"].ToString().Trim();
        if (Ds.Rows[0]["AccountName6"] != DBNull.Value)
            _AccountName6 = Ds.Rows[0]["AccountName6"].ToString().Trim();
        if (Ds.Rows[0]["AccountName7"] != DBNull.Value)
            _AccountName7 = Ds.Rows[0]["AccountName7"].ToString().Trim();
        if (Ds.Rows[0]["AccountName8"] != DBNull.Value)
            _AccountName8 = Ds.Rows[0]["AccountName8"].ToString().Trim();
        if (Ds.Rows[0]["AccountName9"] != DBNull.Value)
            _AccountName9 = Ds.Rows[0]["AccountName9"].ToString().Trim();
        if (Ds.Rows[0]["Detail"] != DBNull.Value)
            _Detail = Ds.Rows[0]["Detail"].ToString().Trim();
        if (Ds.Rows[0]["Detail1"] != DBNull.Value)
            _Detail1 = Ds.Rows[0]["Detail1"].ToString().Trim();
        if (Ds.Rows[0]["Detail2"] != DBNull.Value)
            _Detail2 = Ds.Rows[0]["Detail2"].ToString().Trim();
        if (Ds.Rows[0]["Detail3"] != DBNull.Value)
            _Detail3 = Ds.Rows[0]["Detail3"].ToString().Trim();
        if (Ds.Rows[0]["Detail4"] != DBNull.Value)
            _Detail4 = Ds.Rows[0]["Detail4"].ToString().Trim();
        if (Ds.Rows[0]["Detail5"] != DBNull.Value)
            _Detail5 = Ds.Rows[0]["Detail5"].ToString().Trim();
        if (Ds.Rows[0]["Detail6"] != DBNull.Value)
            _Detail6 = Ds.Rows[0]["Detail6"].ToString().Trim();
        if (Ds.Rows[0]["Detail7"] != DBNull.Value)
            _Detail7 = Ds.Rows[0]["Detail7"].ToString().Trim();
        if (Ds.Rows[0]["Detail8"] != DBNull.Value)
            _Detail8 = Ds.Rows[0]["Detail8"].ToString().Trim();
        if (Ds.Rows[0]["Detail9"] != DBNull.Value)
            _Detail9 = Ds.Rows[0]["Detail9"].ToString().Trim();
        if (Ds.Rows[0]["Amount"] != DBNull.Value)
            _Amount = decimal.Parse(Ds.Rows[0]["Amount"].ToString());
        if (Ds.Rows[0]["Amount1"] != DBNull.Value)
            _Amount1 = decimal.Parse(Ds.Rows[0]["Amount1"].ToString());
        if (Ds.Rows[0]["Amount2"] != DBNull.Value)
            _Amount2 = decimal.Parse(Ds.Rows[0]["Amount2"].ToString());
        if (Ds.Rows[0]["Amount3"] != DBNull.Value)
            _Amount3 = decimal.Parse(Ds.Rows[0]["Amount3"].ToString());
        if (Ds.Rows[0]["Amount4"] != DBNull.Value)
            _Amount4 = decimal.Parse(Ds.Rows[0]["Amount4"].ToString());
        if (Ds.Rows[0]["Amount5"] != DBNull.Value)
            _Amount5 = decimal.Parse(Ds.Rows[0]["Amount5"].ToString());
        if (Ds.Rows[0]["Amount6"] != DBNull.Value)
            _Amount6 = decimal.Parse(Ds.Rows[0]["Amount6"].ToString());
        if (Ds.Rows[0]["Amount7"] != DBNull.Value)
            _Amount7 = decimal.Parse(Ds.Rows[0]["Amount7"].ToString());
        if (Ds.Rows[0]["Amount8"] != DBNull.Value)
            _Amount8 = decimal.Parse(Ds.Rows[0]["Amount8"].ToString());
        if (Ds.Rows[0]["Amount9"] != DBNull.Value)
            _Amount9 = decimal.Parse(Ds.Rows[0]["Amount9"].ToString());

        #endregion

    }

    #endregion

    #region Properties

    public int ID
    {
        get { return _ID; }
        set { _ID = value; }
    }
    public string No
    {
        get { return _No.Trim(); }
        set { _No = value.Trim(); }
    }
    public string VDate
    {
        get { return _VDate.Trim(); }// + "12:00:00 AM"; }
        set { _VDate = value.Trim(); }
    }
    public string Beneficiary
    {
        get { return _Beneficiary.Trim(); }
        set { _Beneficiary = value.Trim(); }
    }
    public decimal TotalAmount
    {
        get { return _TotalAmount; }
        set { _TotalAmount = value; }
    }
    public string OnAccount
    {
        get { return _OnAccount.Trim(); }
        set { _OnAccount = value.Trim(); }
    }
    public string OnAccount1
    {
        get { return _OnAccount1.Trim(); }
        set { _OnAccount1 = value.Trim(); }
    }
    public string ChequeDrawn
    {
        get { return _ChequeDrawn.Trim(); }
        set { _ChequeDrawn = value.Trim(); }
    }
    public string ChequeNo
    {
        get { return _ChequeNo.Trim(); }
        set { _ChequeNo = value.Trim(); }
    }
    public string AccountNo
    {
        get { return _AccountNo.Trim(); }
        set { _AccountNo = value.Trim(); }
    }
    public string AccountNo1
    {
        get { return _AccountNo1.Trim(); }
        set { _AccountNo1 = value.Trim(); }
    }
    public string AccountNo2
    {
        get { return _AccountNo2.Trim(); }
        set { _AccountNo2 = value.Trim(); }
    }
    public string AccountNo3
    {
        get { return _AccountNo3.Trim(); }
        set { _AccountNo3 = value.Trim(); }
    }
    public string AccountNo4
    {
        get { return _AccountNo4.Trim(); }
        set { _AccountNo4 = value.Trim(); }
    }
    public string AccountNo5
    {
        get { return _AccountNo5.Trim(); }
        set { _AccountNo5 = value.Trim(); }
    }
    public string AccountNo6
    {
        get { return _AccountNo6.Trim(); }
        set { _AccountNo6 = value.Trim(); }
    }
    public string AccountNo7
    {
        get { return _AccountNo7.Trim(); }
        set { _AccountNo7 = value.Trim(); }
    }
    public string AccountNo8
    {
        get { return _AccountNo8.Trim(); }
        set { _AccountNo8 = value.Trim(); }
    }
    public string AccountNo9
    {
        get { return _AccountNo9.Trim(); }
        set { _AccountNo9 = value.Trim(); }
    }
    public string AccountName
    {
        get { return _AccountName.Trim(); }
        set { _AccountName = value.Trim(); }
    }
    public string AccountName1
    {
        get { return _AccountName1.Trim(); }
        set { _AccountName1 = value.Trim(); }
    }
    public string AccountName2
    {
        get { return _AccountName2.Trim(); }
        set { _AccountName2 = value.Trim(); }
    }
    public string AccountName3
    {
        get { return _AccountName3.Trim(); }
        set { _AccountName3 = value.Trim(); }
    }
    public string AccountName4
    {
        get { return _AccountName4.Trim(); }
        set { _AccountName4 = value.Trim(); }
    }
    public string AccountName5
    {
        get { return _AccountName5.Trim(); }
        set { _AccountName5 = value.Trim(); }
    }
    public string AccountName6
    {
        get { return _AccountName6.Trim(); }
        set { _AccountName6 = value.Trim(); }
    }
    public string AccountName7
    {
        get { return _AccountName7.Trim(); }
        set { _AccountName7 = value.Trim(); }
    }
    public string AccountName8
    {
        get { return _AccountName8.Trim(); }
        set { _AccountName8 = value.Trim(); }
    }
    public string AccountName9
    {
        get { return _AccountName9.Trim(); }
        set { _AccountName9 = value.Trim(); }
    }
    public string Detail
    {
        get { return _Detail.Trim(); }
        set { _Detail = value.Trim(); }
    }
    public string Detail1
    {
        get { return _Detail1.Trim(); }
        set { _Detail1 = value.Trim(); }
    }
    public string Detail2
    {
        get { return _Detail2.Trim(); }
        set { _Detail2 = value.Trim(); }
    }
    public string Detail3
    {
        get { return _Detail3.Trim(); }
        set { _Detail3 = value.Trim(); }
    }
    public string Detail4
    {
        get { return _Detail4.Trim(); }
        set { _Detail4 = value.Trim(); }
    }
    public string Detail5
    {
        get { return _Detail5.Trim(); }
        set { _Detail5 = value.Trim(); }
    }
    public string Detail6
    {
        get { return _Detail6.Trim(); }
        set { _Detail6 = value.Trim(); }
    }
    public string Detail7
    {
        get { return _Detail7.Trim(); }
        set { _Detail7 = value.Trim(); }
    }
    public string Detail8
    {
        get { return _Detail8.Trim(); }
        set { _Detail8 = value.Trim(); }
    }
    public string Detail9
    {
        get { return _Detail9.Trim(); }
        set { _Detail9 = value.Trim(); }
    }
    public decimal Amount
    {
        get { return _Amount; }
        set { _Amount = value; }
    }
    public decimal Amount1
    {
        get { return _Amount1; }
        set { _Amount1 = value; }
    }
    public decimal Amount2
    {
        get { return _Amount2; }
        set { _Amount2 = value; }
    }
    public decimal Amount3
    {
        get { return _Amount3; }
        set { _Amount3 = value; }
    }
    public decimal Amount4
    {
        get { return _Amount4; }
        set { _Amount4 = value; }
    }
    public decimal Amount5
    {
        get { return _Amount5; }
        set { _Amount5 = value; }
    }
    public decimal Amount6
    {
        get { return _Amount6; }
        set { _Amount6 = value; }
    }
    public decimal Amount7
    {
        get { return _Amount7; }
        set { _Amount7 = value; }
    }
    public decimal Amount8
    {
        get { return _Amount8; }
        set { _Amount8 = value; }
    }
    public decimal Amount9
    {
        get { return _Amount9; }
        set { _Amount9 = value; }
    }
    public string Amount_Words
    {
        get
        {
            return AmountInWrods.FigureToWords((long)_TotalAmount) + ((_TotalAmount % 1) > 0 ? "and " +
            AmountInWrods.FigureToWords((long.Parse(((_TotalAmount % 1).ToString().Split('.')[1] +
            ((_TotalAmount % 1).ToString().Split('.')[1].Length == 1 ? "0" : "")).Substring(0, 2)))) + " Halala" : "");
        }
    }
    public string TotalAmountDotSpace
    {
        get
        {
            return _TotalAmount.ToString("N", new System.Globalization.CultureInfo("en-US"));
        }

    }

    #endregion

    #region Methods

    #region Get Data Methods


    /// <summary>
    /// For Get All From PaymentVoucher Table's Selected Field. [ Developed By Sajjad ]
    /// </summary>
    public DataTable GetAll()
    {
        DataSet Ds;
        string SQL;
        try
        {
            SQL = "SELECT PaymentVoucher.ID, PaymentVoucher.[No], VDate, PaymentVoucher.Beneficiary, PaymentVoucher.TotalAmount, PaymentVoucher.OnAccount, PaymentVoucher.OnAccount1, PaymentVoucher.ChequeDrawn, PaymentVoucher.ChequeNo, PaymentVoucher.AccountNo, PaymentVoucher.AccountNo1, PaymentVoucher.AccountNo2, PaymentVoucher.AccountNo3, PaymentVoucher.AccountNo4, PaymentVoucher.AccountNo5, PaymentVoucher.AccountNo6, PaymentVoucher.AccountNo7, PaymentVoucher.AccountNo8, PaymentVoucher.AccountNo9, PaymentVoucher.AccountName, PaymentVoucher.AccountName1, PaymentVoucher.AccountName2, PaymentVoucher.AccountName3, PaymentVoucher.AccountName4, PaymentVoucher.AccountName5, PaymentVoucher.AccountName6, PaymentVoucher.AccountName7, PaymentVoucher.AccountName8, PaymentVoucher.AccountName9, PaymentVoucher.Detail, PaymentVoucher.Detail1, PaymentVoucher.Detail2, PaymentVoucher.Detail3, PaymentVoucher.Detail4, PaymentVoucher.Detail5, PaymentVoucher.Detail6, PaymentVoucher.Detail7, PaymentVoucher.Detail8, PaymentVoucher.Detail9, PaymentVoucher.Amount, PaymentVoucher.Amount1, PaymentVoucher.Amount2, PaymentVoucher.Amount3, PaymentVoucher.Amount4, PaymentVoucher.Amount5, PaymentVoucher.Amount6, PaymentVoucher.Amount7, PaymentVoucher.Amount8, PaymentVoucher.Amount9 FROM PaymentVoucher  ORDER BY ID DESC";
            Ds = DBA.ExecuteQuery(SQL.Replace("'", "''"));
            if (Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0)
                return null;
        }
        catch (Exception e)
        {
            Ds = null;
            throw new Exception("Can't Get Data From PaymentVoucher Table.\nSystem Exception : " + e.Message);
        }
        return Ds.Tables[0];
    }

    /// <summary>
    /// For Get Data From PaymentVoucher Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
    /// </summary>
    public DataTable GetWhere(PaymentVoucherFields Target, CND Con)
    {
        DataSet Ds = new DataSet();
        string SQL = "";
        try
        {
            SQL = "Select * From [PaymentVoucher] Where ";
            if (PaymentVoucherFields.ID == Target)
            {
                SQL += " [ID] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _ID;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _ID;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _ID;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _ID;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _ID;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ID]");
            }
            else if (PaymentVoucherFields.No == Target)
            {
                SQL += " [No] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _No.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _No.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [No]");
            }
            else if (PaymentVoucherFields.VDate == Target)
            {
                SQL += " [VDate] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _VDate.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _VDate.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VDate]");
            }
            else if (PaymentVoucherFields.Beneficiary == Target)
            {
                SQL += " [Beneficiary] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Beneficiary.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Beneficiary.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Beneficiary]");
            }
            else if (PaymentVoucherFields.TotalAmount == Target)
            {
                SQL += " [TotalAmount] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _TotalAmount;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _TotalAmount;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _TotalAmount;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _TotalAmount;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _TotalAmount;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [TotalAmount]");
            }
            else if (PaymentVoucherFields.OnAccount == Target)
            {
                SQL += " [OnAccount] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _OnAccount.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _OnAccount.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OnAccount]");
            }
            else if (PaymentVoucherFields.OnAccount1 == Target)
            {
                SQL += " [OnAccount1] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _OnAccount1.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _OnAccount1.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OnAccount1]");
            }
            else if (PaymentVoucherFields.ChequeDrawn == Target)
            {
                SQL += " [ChequeDrawn] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _ChequeDrawn.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _ChequeDrawn.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ChequeDrawn]");
            }
            else if (PaymentVoucherFields.ChequeNo == Target)
            {
                SQL += " [ChequeNo] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _ChequeNo.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _ChequeNo.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ChequeNo]");
            }
            else if (PaymentVoucherFields.AccountNo == Target)
            {
                SQL += " [AccountNo] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo]");
            }
            else if (PaymentVoucherFields.AccountNo1 == Target)
            {
                SQL += " [AccountNo1] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo1.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo1.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo1]");
            }
            else if (PaymentVoucherFields.AccountNo2 == Target)
            {
                SQL += " [AccountNo2] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo2.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo2.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo2]");
            }
            else if (PaymentVoucherFields.AccountNo3 == Target)
            {
                SQL += " [AccountNo3] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo3.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo3.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo3]");
            }
            else if (PaymentVoucherFields.AccountNo4 == Target)
            {
                SQL += " [AccountNo4] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo4.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo4.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo4]");
            }
            else if (PaymentVoucherFields.AccountNo5 == Target)
            {
                SQL += " [AccountNo5] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo5.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo5.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo5]");
            }
            else if (PaymentVoucherFields.AccountNo6 == Target)
            {
                SQL += " [AccountNo6] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo6.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo6.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo6]");
            }
            else if (PaymentVoucherFields.AccountNo7 == Target)
            {
                SQL += " [AccountNo7] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo7.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo7.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo7]");
            }
            else if (PaymentVoucherFields.AccountNo8 == Target)
            {
                SQL += " [AccountNo8] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo8.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo8.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo8]");
            }
            else if (PaymentVoucherFields.AccountNo9 == Target)
            {
                SQL += " [AccountNo9] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo9.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo9.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo9]");
            }
            else if (PaymentVoucherFields.AccountName == Target)
            {
                SQL += " [AccountName] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName]");
            }
            else if (PaymentVoucherFields.AccountName1 == Target)
            {
                SQL += " [AccountName1] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName1.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName1.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName1]");
            }
            else if (PaymentVoucherFields.AccountName2 == Target)
            {
                SQL += " [AccountName2] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName2.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName2.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName2]");
            }
            else if (PaymentVoucherFields.AccountName3 == Target)
            {
                SQL += " [AccountName3] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName3.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName3.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName3]");
            }
            else if (PaymentVoucherFields.AccountName4 == Target)
            {
                SQL += " [AccountName4] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName4.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName4.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName4]");
            }
            else if (PaymentVoucherFields.AccountName5 == Target)
            {
                SQL += " [AccountName5] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName5.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName5.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName5]");
            }
            else if (PaymentVoucherFields.AccountName6 == Target)
            {
                SQL += " [AccountName6] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName6.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName6.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName6]");
            }
            else if (PaymentVoucherFields.AccountName7 == Target)
            {
                SQL += " [AccountName7] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName7.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName7.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName7]");
            }
            else if (PaymentVoucherFields.AccountName8 == Target)
            {
                SQL += " [AccountName8] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName8.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName8.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName8]");
            }
            else if (PaymentVoucherFields.AccountName9 == Target)
            {
                SQL += " [AccountName9] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName9.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName9.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName9]");
            }
            else if (PaymentVoucherFields.Detail == Target)
            {
                SQL += " [Detail] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail]");
            }
            else if (PaymentVoucherFields.Detail1 == Target)
            {
                SQL += " [Detail1] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail1.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail1.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail1]");
            }
            else if (PaymentVoucherFields.Detail2 == Target)
            {
                SQL += " [Detail2] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail2.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail2.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail2]");
            }
            else if (PaymentVoucherFields.Detail3 == Target)
            {
                SQL += " [Detail3] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail3.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail3.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail3]");
            }
            else if (PaymentVoucherFields.Detail4 == Target)
            {
                SQL += " [Detail4] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail4.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail4.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail4]");
            }
            else if (PaymentVoucherFields.Detail5 == Target)
            {
                SQL += " [Detail5] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail5.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail5.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail5]");
            }
            else if (PaymentVoucherFields.Detail6 == Target)
            {
                SQL += " [Detail6] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail6.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail6.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail6]");
            }
            else if (PaymentVoucherFields.Detail7 == Target)
            {
                SQL += " [Detail7] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail7.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail7.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail7]");
            }
            else if (PaymentVoucherFields.Detail8 == Target)
            {
                SQL += " [Detail8] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail8.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail8.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail8]");
            }
            else if (PaymentVoucherFields.Detail9 == Target)
            {
                SQL += " [Detail9] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail9.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail9.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail9]");
            }
            else if (PaymentVoucherFields.Amount == Target)
            {
                SQL += " [Amount] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount]");
            }
            else if (PaymentVoucherFields.Amount1 == Target)
            {
                SQL += " [Amount1] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount1;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount1;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount1;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount1;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount1;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount1]");
            }
            else if (PaymentVoucherFields.Amount2 == Target)
            {
                SQL += " [Amount2] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount2;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount2;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount2;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount2;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount2;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount2]");
            }
            else if (PaymentVoucherFields.Amount3 == Target)
            {
                SQL += " [Amount3] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount3;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount3;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount3;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount3;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount3;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount3]");
            }
            else if (PaymentVoucherFields.Amount4 == Target)
            {
                SQL += " [Amount4] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount4;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount4;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount4;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount4;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount4;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount4]");
            }
            else if (PaymentVoucherFields.Amount5 == Target)
            {
                SQL += " [Amount5] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount5;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount5;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount5;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount5;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount5;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount5]");
            }
            else if (PaymentVoucherFields.Amount6 == Target)
            {
                SQL += " [Amount6] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount6;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount6;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount6;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount6;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount6;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount6]");
            }
            else if (PaymentVoucherFields.Amount7 == Target)
            {
                SQL += " [Amount7] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount7;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount7;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount7;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount7;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount7;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount7]");
            }
            else if (PaymentVoucherFields.Amount8 == Target)
            {
                SQL += " [Amount8] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount8;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount8;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount8;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount8;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount8;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount8]");
            }
            else if (PaymentVoucherFields.Amount9 == Target)
            {
                SQL += " [Amount9] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount9;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount9;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount9;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount9;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount9;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount9]");
            }
            Ds = DBA.ExecuteQuery(SQL);
        }
        catch (Exception e)
        {
            Ds = null;
            throw new Exception("Can't Get Data From PaymentVoucher Table.\nSystem Exception : " + e.Message);
        }
        return Ds.Tables[0];
    }

    /// <summary>
    /// Get PaymentVoucher Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
    /// </summary>
    /// <param name="dataTable">Data Table Must Contain PaymentVoucher's Table Columns Only.</param>
    /// <returns></returns>
    public static PaymentVoucher[] GetObjects(DataTable dataTable)
    {
        if (dataTable == null) return null;
        PaymentVoucher[] obj = new PaymentVoucher[dataTable.Rows.Count];
        try
        {
            for (int i = 0; i < dataTable.Rows.Count; i++)
            {

                obj[i] = new PaymentVoucher();
                obj[i].ID = int.Parse(dataTable.Rows[i][PaymentVoucherFields.ID.ToString()].ToString());
                obj[i].No = dataTable.Rows[i][PaymentVoucherFields.No.ToString()].ToString();
                obj[i].VDate = dataTable.Rows[i][PaymentVoucherFields.VDate.ToString()].ToString();
                obj[i].Beneficiary = dataTable.Rows[i][PaymentVoucherFields.Beneficiary.ToString()].ToString();
                obj[i].TotalAmount = decimal.Parse(dataTable.Rows[i][PaymentVoucherFields.TotalAmount.ToString()].ToString());
                obj[i].OnAccount = dataTable.Rows[i][PaymentVoucherFields.OnAccount.ToString()].ToString();
                obj[i].OnAccount1 = dataTable.Rows[i][PaymentVoucherFields.OnAccount1.ToString()].ToString();
                obj[i].ChequeDrawn = dataTable.Rows[i][PaymentVoucherFields.ChequeDrawn.ToString()].ToString();
                obj[i].ChequeNo = dataTable.Rows[i][PaymentVoucherFields.ChequeNo.ToString()].ToString();
                obj[i].AccountNo = dataTable.Rows[i][PaymentVoucherFields.AccountNo.ToString()].ToString();
                obj[i].AccountNo1 = dataTable.Rows[i][PaymentVoucherFields.AccountNo1.ToString()].ToString();
                obj[i].AccountNo2 = dataTable.Rows[i][PaymentVoucherFields.AccountNo2.ToString()].ToString();
                obj[i].AccountNo3 = dataTable.Rows[i][PaymentVoucherFields.AccountNo3.ToString()].ToString();
                obj[i].AccountNo4 = dataTable.Rows[i][PaymentVoucherFields.AccountNo4.ToString()].ToString();
                obj[i].AccountNo5 = dataTable.Rows[i][PaymentVoucherFields.AccountNo5.ToString()].ToString();
                obj[i].AccountNo6 = dataTable.Rows[i][PaymentVoucherFields.AccountNo6.ToString()].ToString();
                obj[i].AccountNo7 = dataTable.Rows[i][PaymentVoucherFields.AccountNo7.ToString()].ToString();
                obj[i].AccountNo8 = dataTable.Rows[i][PaymentVoucherFields.AccountNo8.ToString()].ToString();
                obj[i].AccountNo9 = dataTable.Rows[i][PaymentVoucherFields.AccountNo9.ToString()].ToString();
                obj[i].AccountName = dataTable.Rows[i][PaymentVoucherFields.AccountName.ToString()].ToString();
                obj[i].AccountName1 = dataTable.Rows[i][PaymentVoucherFields.AccountName1.ToString()].ToString();
                obj[i].AccountName2 = dataTable.Rows[i][PaymentVoucherFields.AccountName2.ToString()].ToString();
                obj[i].AccountName3 = dataTable.Rows[i][PaymentVoucherFields.AccountName3.ToString()].ToString();
                obj[i].AccountName4 = dataTable.Rows[i][PaymentVoucherFields.AccountName4.ToString()].ToString();
                obj[i].AccountName5 = dataTable.Rows[i][PaymentVoucherFields.AccountName5.ToString()].ToString();
                obj[i].AccountName6 = dataTable.Rows[i][PaymentVoucherFields.AccountName6.ToString()].ToString();
                obj[i].AccountName7 = dataTable.Rows[i][PaymentVoucherFields.AccountName7.ToString()].ToString();
                obj[i].AccountName8 = dataTable.Rows[i][PaymentVoucherFields.AccountName8.ToString()].ToString();
                obj[i].AccountName9 = dataTable.Rows[i][PaymentVoucherFields.AccountName9.ToString()].ToString();
                obj[i].Detail = dataTable.Rows[i][PaymentVoucherFields.Detail.ToString()].ToString();
                obj[i].Detail1 = dataTable.Rows[i][PaymentVoucherFields.Detail1.ToString()].ToString();
                obj[i].Detail2 = dataTable.Rows[i][PaymentVoucherFields.Detail2.ToString()].ToString();
                obj[i].Detail3 = dataTable.Rows[i][PaymentVoucherFields.Detail3.ToString()].ToString();
                obj[i].Detail4 = dataTable.Rows[i][PaymentVoucherFields.Detail4.ToString()].ToString();
                obj[i].Detail5 = dataTable.Rows[i][PaymentVoucherFields.Detail5.ToString()].ToString();
                obj[i].Detail6 = dataTable.Rows[i][PaymentVoucherFields.Detail6.ToString()].ToString();
                obj[i].Detail7 = dataTable.Rows[i][PaymentVoucherFields.Detail7.ToString()].ToString();
                obj[i].Detail8 = dataTable.Rows[i][PaymentVoucherFields.Detail8.ToString()].ToString();
                obj[i].Detail9 = dataTable.Rows[i][PaymentVoucherFields.Detail9.ToString()].ToString();
                obj[i].Amount = decimal.Parse(dataTable.Rows[i][PaymentVoucherFields.Amount.ToString()].ToString());
                obj[i].Amount1 = decimal.Parse(dataTable.Rows[i][PaymentVoucherFields.Amount1.ToString()].ToString());
                obj[i].Amount2 = decimal.Parse(dataTable.Rows[i][PaymentVoucherFields.Amount2.ToString()].ToString());
                obj[i].Amount3 = decimal.Parse(dataTable.Rows[i][PaymentVoucherFields.Amount3.ToString()].ToString());
                obj[i].Amount4 = decimal.Parse(dataTable.Rows[i][PaymentVoucherFields.Amount4.ToString()].ToString());
                obj[i].Amount5 = decimal.Parse(dataTable.Rows[i][PaymentVoucherFields.Amount5.ToString()].ToString());
                obj[i].Amount6 = decimal.Parse(dataTable.Rows[i][PaymentVoucherFields.Amount6.ToString()].ToString());
                obj[i].Amount7 = decimal.Parse(dataTable.Rows[i][PaymentVoucherFields.Amount7.ToString()].ToString());
                obj[i].Amount8 = decimal.Parse(dataTable.Rows[i][PaymentVoucherFields.Amount8.ToString()].ToString());
                obj[i].Amount9 = decimal.Parse(dataTable.Rows[i][PaymentVoucherFields.Amount9.ToString()].ToString());
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error Occure During Creating PaymentVoucher Objects Array!\nSystem Exception : " + ex.Message);
        }
        return obj;
    }

    /// <summary>
    /// For Get Data From Multiple PaymentVoucher Table's Fields. [ Developed By Sajjad ]
    /// </summary>
    public DataTable GetWhereMulti(params PaymentVoucherFields[] Target)
    {
        DataSet Ds = new DataSet();
        string SQL = "";
        try
        {
            SQL = "Select * From [PaymentVoucher] Where ";
            int count = Target.GetLength(0);
            for (int i = 0; i < count; i++)
            {
                if (PaymentVoucherFields.ID == Target[i])
                    SQL += "[ID] =0" + _ID;
                else if (PaymentVoucherFields.No == Target[i])
                    SQL += "[No] =' " + _No.Trim() + "'";
                else if (PaymentVoucherFields.VDate == Target[i])
                    SQL += "[VDate] =' " + _VDate.Trim() + "'";
                else if (PaymentVoucherFields.Beneficiary == Target[i])
                    SQL += "[Beneficiary] =' " + _Beneficiary.Trim() + "'";
                else if (PaymentVoucherFields.TotalAmount == Target[i])
                    SQL += "[TotalAmount] =0" + _TotalAmount;
                else if (PaymentVoucherFields.OnAccount == Target[i])
                    SQL += "[OnAccount] =' " + _OnAccount.Trim() + "'";
                else if (PaymentVoucherFields.OnAccount1 == Target[i])
                    SQL += "[OnAccount1] =' " + _OnAccount1.Trim() + "'";
                else if (PaymentVoucherFields.ChequeDrawn == Target[i])
                    SQL += "[ChequeDrawn] =' " + _ChequeDrawn.Trim() + "'";
                else if (PaymentVoucherFields.ChequeNo == Target[i])
                    SQL += "[ChequeNo] =' " + _ChequeNo.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo == Target[i])
                    SQL += "[AccountNo] =' " + _AccountNo.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo1 == Target[i])
                    SQL += "[AccountNo1] =' " + _AccountNo1.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo2 == Target[i])
                    SQL += "[AccountNo2] =' " + _AccountNo2.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo3 == Target[i])
                    SQL += "[AccountNo3] =' " + _AccountNo3.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo4 == Target[i])
                    SQL += "[AccountNo4] =' " + _AccountNo4.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo5 == Target[i])
                    SQL += "[AccountNo5] =' " + _AccountNo5.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo6 == Target[i])
                    SQL += "[AccountNo6] =' " + _AccountNo6.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo7 == Target[i])
                    SQL += "[AccountNo7] =' " + _AccountNo7.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo8 == Target[i])
                    SQL += "[AccountNo8] =' " + _AccountNo8.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo9 == Target[i])
                    SQL += "[AccountNo9] =' " + _AccountNo9.Trim() + "'";
                else if (PaymentVoucherFields.AccountName == Target[i])
                    SQL += "[AccountName] =' " + _AccountName.Trim() + "'";
                else if (PaymentVoucherFields.AccountName1 == Target[i])
                    SQL += "[AccountName1] =' " + _AccountName1.Trim() + "'";
                else if (PaymentVoucherFields.AccountName2 == Target[i])
                    SQL += "[AccountName2] =' " + _AccountName2.Trim() + "'";
                else if (PaymentVoucherFields.AccountName3 == Target[i])
                    SQL += "[AccountName3] =' " + _AccountName3.Trim() + "'";
                else if (PaymentVoucherFields.AccountName4 == Target[i])
                    SQL += "[AccountName4] =' " + _AccountName4.Trim() + "'";
                else if (PaymentVoucherFields.AccountName5 == Target[i])
                    SQL += "[AccountName5] =' " + _AccountName5.Trim() + "'";
                else if (PaymentVoucherFields.AccountName6 == Target[i])
                    SQL += "[AccountName6] =' " + _AccountName6.Trim() + "'";
                else if (PaymentVoucherFields.AccountName7 == Target[i])
                    SQL += "[AccountName7] =' " + _AccountName7.Trim() + "'";
                else if (PaymentVoucherFields.AccountName8 == Target[i])
                    SQL += "[AccountName8] =' " + _AccountName8.Trim() + "'";
                else if (PaymentVoucherFields.AccountName9 == Target[i])
                    SQL += "[AccountName9] =' " + _AccountName9.Trim() + "'";
                else if (PaymentVoucherFields.Detail == Target[i])
                    SQL += "[Detail] =' " + _Detail.Trim() + "'";
                else if (PaymentVoucherFields.Detail1 == Target[i])
                    SQL += "[Detail1] =' " + _Detail1.Trim() + "'";
                else if (PaymentVoucherFields.Detail2 == Target[i])
                    SQL += "[Detail2] =' " + _Detail2.Trim() + "'";
                else if (PaymentVoucherFields.Detail3 == Target[i])
                    SQL += "[Detail3] =' " + _Detail3.Trim() + "'";
                else if (PaymentVoucherFields.Detail4 == Target[i])
                    SQL += "[Detail4] =' " + _Detail4.Trim() + "'";
                else if (PaymentVoucherFields.Detail5 == Target[i])
                    SQL += "[Detail5] =' " + _Detail5.Trim() + "'";
                else if (PaymentVoucherFields.Detail6 == Target[i])
                    SQL += "[Detail6] =' " + _Detail6.Trim() + "'";
                else if (PaymentVoucherFields.Detail7 == Target[i])
                    SQL += "[Detail7] =' " + _Detail7.Trim() + "'";
                else if (PaymentVoucherFields.Detail8 == Target[i])
                    SQL += "[Detail8] =' " + _Detail8.Trim() + "'";
                else if (PaymentVoucherFields.Detail9 == Target[i])
                    SQL += "[Detail9] =' " + _Detail9.Trim() + "'";
                else if (PaymentVoucherFields.Amount == Target[i])
                    SQL += "[Amount] =0" + _Amount;
                else if (PaymentVoucherFields.Amount1 == Target[i])
                    SQL += "[Amount1] =0" + _Amount1;
                else if (PaymentVoucherFields.Amount2 == Target[i])
                    SQL += "[Amount2] =0" + _Amount2;
                else if (PaymentVoucherFields.Amount3 == Target[i])
                    SQL += "[Amount3] =0" + _Amount3;
                else if (PaymentVoucherFields.Amount4 == Target[i])
                    SQL += "[Amount4] =0" + _Amount4;
                else if (PaymentVoucherFields.Amount5 == Target[i])
                    SQL += "[Amount5] =0" + _Amount5;
                else if (PaymentVoucherFields.Amount6 == Target[i])
                    SQL += "[Amount6] =0" + _Amount6;
                else if (PaymentVoucherFields.Amount7 == Target[i])
                    SQL += "[Amount7] =0" + _Amount7;
                else if (PaymentVoucherFields.Amount8 == Target[i])
                    SQL += "[Amount8] =0" + _Amount8;
                else if (PaymentVoucherFields.Amount9 == Target[i])
                    SQL += "[Amount9] =0" + _Amount9;
                else if (PaymentVoucherFields.AND__ == Target[i])
                    SQL += " AND ";
                else if (PaymentVoucherFields.OR__ == Target[i])
                    SQL += " OR ";
            }
            Ds = DBA.ExecuteQuery(SQL);
        }
        catch (Exception e)
        {
            Ds = null;
            throw new Exception("Can't Get Data From PaymentVoucher Table.\nSystem Exception : " + e.Message);
        }
        return Ds.Tables[0];
    }

    /// <summary>
    /// For Get Data From Multiple PaymentVoucher Table's Fields Only For String Searching. [ Developed By Sajjad ]
    /// </summary>
    public DataTable GetWhereLike(params PaymentVoucherFields[] Target)
    {
        DataSet Ds = new DataSet();
        string SQL = "";
        try
        {
            SQL = "Select * From [PaymentVoucher] Where ";
            int count = Target.GetLength(0);
            for (int i = 0; i < count; i++)
            {
                if (PaymentVoucherFields.No == Target[i])
                    SQL += "[No] Like '%" + _No.Trim() + "%'";
                if (PaymentVoucherFields.VDate == Target[i])
                    SQL += "[VDate] Like '#" + _VDate.Trim() + "#'";
                if (PaymentVoucherFields.Beneficiary == Target[i])
                    SQL += "[Beneficiary] Like '%" + _Beneficiary.Trim() + "%'";
                if (PaymentVoucherFields.OnAccount == Target[i])
                    SQL += "[OnAccount] Like '%" + _OnAccount.Trim() + "%'";
                if (PaymentVoucherFields.OnAccount1 == Target[i])
                    SQL += "[OnAccount1] Like '%" + _OnAccount1.Trim() + "%'";
                if (PaymentVoucherFields.ChequeDrawn == Target[i])
                    SQL += "[ChequeDrawn] Like '%" + _ChequeDrawn.Trim() + "%'";
                if (PaymentVoucherFields.ChequeNo == Target[i])
                    SQL += "[ChequeNo] Like '%" + _ChequeNo.Trim() + "%'";
                if (PaymentVoucherFields.AccountNo == Target[i])
                    SQL += "[AccountNo] Like '%" + _AccountNo.Trim() + "%'";
                if (PaymentVoucherFields.AccountNo1 == Target[i])
                    SQL += "[AccountNo1] Like '%" + _AccountNo1.Trim() + "%'";
                if (PaymentVoucherFields.AccountNo2 == Target[i])
                    SQL += "[AccountNo2] Like '%" + _AccountNo2.Trim() + "%'";
                if (PaymentVoucherFields.AccountNo3 == Target[i])
                    SQL += "[AccountNo3] Like '%" + _AccountNo3.Trim() + "%'";
                if (PaymentVoucherFields.AccountNo4 == Target[i])
                    SQL += "[AccountNo4] Like '%" + _AccountNo4.Trim() + "%'";
                if (PaymentVoucherFields.AccountNo5 == Target[i])
                    SQL += "[AccountNo5] Like '%" + _AccountNo5.Trim() + "%'";
                if (PaymentVoucherFields.AccountNo6 == Target[i])
                    SQL += "[AccountNo6] Like '%" + _AccountNo6.Trim() + "%'";
                if (PaymentVoucherFields.AccountNo7 == Target[i])
                    SQL += "[AccountNo7] Like '%" + _AccountNo7.Trim() + "%'";
                if (PaymentVoucherFields.AccountNo8 == Target[i])
                    SQL += "[AccountNo8] Like '%" + _AccountNo8.Trim() + "%'";
                if (PaymentVoucherFields.AccountNo9 == Target[i])
                    SQL += "[AccountNo9] Like '%" + _AccountNo9.Trim() + "%'";
                if (PaymentVoucherFields.AccountName == Target[i])
                    SQL += "[AccountName] Like '%" + _AccountName.Trim() + "%'";
                if (PaymentVoucherFields.AccountName1 == Target[i])
                    SQL += "[AccountName1] Like '%" + _AccountName1.Trim() + "%'";
                if (PaymentVoucherFields.AccountName2 == Target[i])
                    SQL += "[AccountName2] Like '%" + _AccountName2.Trim() + "%'";
                if (PaymentVoucherFields.AccountName3 == Target[i])
                    SQL += "[AccountName3] Like '%" + _AccountName3.Trim() + "%'";
                if (PaymentVoucherFields.AccountName4 == Target[i])
                    SQL += "[AccountName4] Like '%" + _AccountName4.Trim() + "%'";
                if (PaymentVoucherFields.AccountName5 == Target[i])
                    SQL += "[AccountName5] Like '%" + _AccountName5.Trim() + "%'";
                if (PaymentVoucherFields.AccountName6 == Target[i])
                    SQL += "[AccountName6] Like '%" + _AccountName6.Trim() + "%'";
                if (PaymentVoucherFields.AccountName7 == Target[i])
                    SQL += "[AccountName7] Like '%" + _AccountName7.Trim() + "%'";
                if (PaymentVoucherFields.AccountName8 == Target[i])
                    SQL += "[AccountName8] Like '%" + _AccountName8.Trim() + "%'";
                if (PaymentVoucherFields.AccountName9 == Target[i])
                    SQL += "[AccountName9] Like '%" + _AccountName9.Trim() + "%'";
                if (PaymentVoucherFields.Detail == Target[i])
                    SQL += "[Detail] Like ' %" + _Detail.Trim() + "%'";
                if (PaymentVoucherFields.Detail1 == Target[i])
                    SQL += "[Detail1] Like '%" + _Detail1.Trim() + "%'";
                if (PaymentVoucherFields.Detail2 == Target[i])
                    SQL += "[Detail2] Like '%" + _Detail2.Trim() + "%'";
                if (PaymentVoucherFields.Detail3 == Target[i])
                    SQL += "[Detail3] Like '%" + _Detail3.Trim() + "%'";
                if (PaymentVoucherFields.Detail4 == Target[i])
                    SQL += "[Detail4] Like '%" + _Detail4.Trim() + "%'";
                if (PaymentVoucherFields.Detail5 == Target[i])
                    SQL += "[Detail5] Like '%" + _Detail5.Trim() + "%'";
                if (PaymentVoucherFields.Detail6 == Target[i])
                    SQL += "[Detail6] Like '%" + _Detail6.Trim() + "%'";
                if (PaymentVoucherFields.Detail7 == Target[i])
                    SQL += "[Detail7] Like '%" + _Detail7.Trim() + "%'";
                if (PaymentVoucherFields.Detail8 == Target[i])
                    SQL += "[Detail8] Like '%" + _Detail8.Trim() + "%'";
                if (PaymentVoucherFields.Detail9 == Target[i])
                    SQL += "[Detail9] Like '%" + _Detail9.Trim() + "%'";
                if (count - 1 > i)
                    SQL += " AND ";
            }
            Ds = DBA.ExecuteQuery(SQL + " ORDER BY ID DESC");
        }
        catch (Exception e)
        {
            Ds = null;
            throw new Exception("Can't Get Data From PaymentVoucher Table.\nSystem Exception : " + e.Message);
        }
        return Ds.Tables[0];
    }

    /// <summary>
    /// For Get Max Value From PaymentVoucher Table's Selected Field. [ Developed By Sajjad ]
    /// </summary>
    public int GetMax(PaymentVoucherFields Target)
    {
        int EffectedRows = -1;
        string SQL = "";
        try
        {
            if (PaymentVoucherFields.ID == Target)
                SQL = "SELECT Max([ID]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.No == Target)
                SQL = "SELECT Max([No]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.VDate == Target)
                SQL = "SELECT Max([VDate]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Beneficiary == Target)
                SQL = "SELECT Max([Beneficiary]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.TotalAmount == Target)
                SQL = "SELECT Max([TotalAmount]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.OnAccount == Target)
                SQL = "SELECT Max([OnAccount]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.OnAccount1 == Target)
                SQL = "SELECT Max([OnAccount1]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.ChequeDrawn == Target)
                SQL = "SELECT Max([ChequeDrawn]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.ChequeNo == Target)
                SQL = "SELECT Max([ChequeNo]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountNo == Target)
                SQL = "SELECT Max([AccountNo]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountNo1 == Target)
                SQL = "SELECT Max([AccountNo1]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountNo2 == Target)
                SQL = "SELECT Max([AccountNo2]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountNo3 == Target)
                SQL = "SELECT Max([AccountNo3]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountNo4 == Target)
                SQL = "SELECT Max([AccountNo4]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountNo5 == Target)
                SQL = "SELECT Max([AccountNo5]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountNo6 == Target)
                SQL = "SELECT Max([AccountNo6]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountNo7 == Target)
                SQL = "SELECT Max([AccountNo7]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountNo8 == Target)
                SQL = "SELECT Max([AccountNo8]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountNo9 == Target)
                SQL = "SELECT Max([AccountNo9]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountName == Target)
                SQL = "SELECT Max([AccountName]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountName1 == Target)
                SQL = "SELECT Max([AccountName1]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountName2 == Target)
                SQL = "SELECT Max([AccountName2]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountName3 == Target)
                SQL = "SELECT Max([AccountName3]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountName4 == Target)
                SQL = "SELECT Max([AccountName4]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountName5 == Target)
                SQL = "SELECT Max([AccountName5]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountName6 == Target)
                SQL = "SELECT Max([AccountName6]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountName7 == Target)
                SQL = "SELECT Max([AccountName7]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountName8 == Target)
                SQL = "SELECT Max([AccountName8]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.AccountName9 == Target)
                SQL = "SELECT Max([AccountName9]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Detail == Target)
                SQL = "SELECT Max([Detail]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Detail1 == Target)
                SQL = "SELECT Max([Detail1]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Detail2 == Target)
                SQL = "SELECT Max([Detail2]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Detail3 == Target)
                SQL = "SELECT Max([Detail3]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Detail4 == Target)
                SQL = "SELECT Max([Detail4]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Detail5 == Target)
                SQL = "SELECT Max([Detail5]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Detail6 == Target)
                SQL = "SELECT Max([Detail6]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Detail7 == Target)
                SQL = "SELECT Max([Detail7]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Detail8 == Target)
                SQL = "SELECT Max([Detail8]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Detail9 == Target)
                SQL = "SELECT Max([Detail9]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Amount == Target)
                SQL = "SELECT Max([Amount]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Amount1 == Target)
                SQL = "SELECT Max([Amount1]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Amount2 == Target)
                SQL = "SELECT Max([Amount2]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Amount3 == Target)
                SQL = "SELECT Max([Amount3]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Amount4 == Target)
                SQL = "SELECT Max([Amount4]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Amount5 == Target)
                SQL = "SELECT Max([Amount5]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Amount6 == Target)
                SQL = "SELECT Max([Amount6]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Amount7 == Target)
                SQL = "SELECT Max([Amount7]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Amount8 == Target)
                SQL = "SELECT Max([Amount8]) AS [Max Value] FROM [PaymentVoucher]";
            else if (PaymentVoucherFields.Amount9 == Target)
                SQL = "SELECT Max([Amount9]) AS [Max Value] FROM [PaymentVoucher]";
            DataSet Ds = new DataSet();
            Ds = DBA.ExecuteQuery(SQL);
            if (Ds.Tables[0].Rows.Count > 0 && Ds.Tables[0].Rows[0][0].ToString() != "")
                EffectedRows = int.Parse(Ds.Tables[0].Rows[0][0].ToString());
            else
                EffectedRows = 0;
        }
        catch (Exception e)
        {
            EffectedRows = -1;
            throw new Exception("Can't Getting Max Value From " + Target.ToString() + " Field.\nSystem Exception : " + e.Message);
        }
        return EffectedRows;
    }

    /// <summary>
    /// For Get Missing Or Next Value From PaymentVoucher Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
    /// </summary>
    public int GetNext(PaymentVoucherFields Target)
    {
        int EffectedRows = -1;
        string SQL = "";
        try
        {
            if (PaymentVoucherFields.ID == Target)
                SQL = "SELECT [ID] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [ID]";
            else if (PaymentVoucherFields.No == Target)
                SQL = "SELECT [No] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [No]";
            else if (PaymentVoucherFields.VDate == Target)
                SQL = "SELECT [VDate] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [VDate]";
            else if (PaymentVoucherFields.Beneficiary == Target)
                SQL = "SELECT [Beneficiary] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Beneficiary]";
            else if (PaymentVoucherFields.TotalAmount == Target)
                SQL = "SELECT [TotalAmount] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [TotalAmount]";
            else if (PaymentVoucherFields.OnAccount == Target)
                SQL = "SELECT [OnAccount] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [OnAccount]";
            else if (PaymentVoucherFields.OnAccount1 == Target)
                SQL = "SELECT [OnAccount1] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [OnAccount1]";
            else if (PaymentVoucherFields.ChequeDrawn == Target)
                SQL = "SELECT [ChequeDrawn] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [ChequeDrawn]";
            else if (PaymentVoucherFields.ChequeNo == Target)
                SQL = "SELECT [ChequeNo] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [ChequeNo]";
            else if (PaymentVoucherFields.AccountNo == Target)
                SQL = "SELECT [AccountNo] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountNo]";
            else if (PaymentVoucherFields.AccountNo1 == Target)
                SQL = "SELECT [AccountNo1] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountNo1]";
            else if (PaymentVoucherFields.AccountNo2 == Target)
                SQL = "SELECT [AccountNo2] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountNo2]";
            else if (PaymentVoucherFields.AccountNo3 == Target)
                SQL = "SELECT [AccountNo3] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountNo3]";
            else if (PaymentVoucherFields.AccountNo4 == Target)
                SQL = "SELECT [AccountNo4] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountNo4]";
            else if (PaymentVoucherFields.AccountNo5 == Target)
                SQL = "SELECT [AccountNo5] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountNo5]";
            else if (PaymentVoucherFields.AccountNo6 == Target)
                SQL = "SELECT [AccountNo6] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountNo6]";
            else if (PaymentVoucherFields.AccountNo7 == Target)
                SQL = "SELECT [AccountNo7] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountNo7]";
            else if (PaymentVoucherFields.AccountNo8 == Target)
                SQL = "SELECT [AccountNo8] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountNo8]";
            else if (PaymentVoucherFields.AccountNo9 == Target)
                SQL = "SELECT [AccountNo9] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountNo9]";
            else if (PaymentVoucherFields.AccountName == Target)
                SQL = "SELECT [AccountName] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountName]";
            else if (PaymentVoucherFields.AccountName1 == Target)
                SQL = "SELECT [AccountName1] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountName1]";
            else if (PaymentVoucherFields.AccountName2 == Target)
                SQL = "SELECT [AccountName2] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountName2]";
            else if (PaymentVoucherFields.AccountName3 == Target)
                SQL = "SELECT [AccountName3] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountName3]";
            else if (PaymentVoucherFields.AccountName4 == Target)
                SQL = "SELECT [AccountName4] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountName4]";
            else if (PaymentVoucherFields.AccountName5 == Target)
                SQL = "SELECT [AccountName5] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountName5]";
            else if (PaymentVoucherFields.AccountName6 == Target)
                SQL = "SELECT [AccountName6] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountName6]";
            else if (PaymentVoucherFields.AccountName7 == Target)
                SQL = "SELECT [AccountName7] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountName7]";
            else if (PaymentVoucherFields.AccountName8 == Target)
                SQL = "SELECT [AccountName8] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountName8]";
            else if (PaymentVoucherFields.AccountName9 == Target)
                SQL = "SELECT [AccountName9] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [AccountName9]";
            else if (PaymentVoucherFields.Detail == Target)
                SQL = "SELECT [Detail] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Detail]";
            else if (PaymentVoucherFields.Detail1 == Target)
                SQL = "SELECT [Detail1] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Detail1]";
            else if (PaymentVoucherFields.Detail2 == Target)
                SQL = "SELECT [Detail2] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Detail2]";
            else if (PaymentVoucherFields.Detail3 == Target)
                SQL = "SELECT [Detail3] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Detail3]";
            else if (PaymentVoucherFields.Detail4 == Target)
                SQL = "SELECT [Detail4] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Detail4]";
            else if (PaymentVoucherFields.Detail5 == Target)
                SQL = "SELECT [Detail5] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Detail5]";
            else if (PaymentVoucherFields.Detail6 == Target)
                SQL = "SELECT [Detail6] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Detail6]";
            else if (PaymentVoucherFields.Detail7 == Target)
                SQL = "SELECT [Detail7] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Detail7]";
            else if (PaymentVoucherFields.Detail8 == Target)
                SQL = "SELECT [Detail8] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Detail8]";
            else if (PaymentVoucherFields.Detail9 == Target)
                SQL = "SELECT [Detail9] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Detail9]";
            else if (PaymentVoucherFields.Amount == Target)
                SQL = "SELECT [Amount] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Amount]";
            else if (PaymentVoucherFields.Amount1 == Target)
                SQL = "SELECT [Amount1] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Amount1]";
            else if (PaymentVoucherFields.Amount2 == Target)
                SQL = "SELECT [Amount2] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Amount2]";
            else if (PaymentVoucherFields.Amount3 == Target)
                SQL = "SELECT [Amount3] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Amount3]";
            else if (PaymentVoucherFields.Amount4 == Target)
                SQL = "SELECT [Amount4] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Amount4]";
            else if (PaymentVoucherFields.Amount5 == Target)
                SQL = "SELECT [Amount5] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Amount5]";
            else if (PaymentVoucherFields.Amount6 == Target)
                SQL = "SELECT [Amount6] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Amount6]";
            else if (PaymentVoucherFields.Amount7 == Target)
                SQL = "SELECT [Amount7] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Amount7]";
            else if (PaymentVoucherFields.Amount8 == Target)
                SQL = "SELECT [Amount8] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Amount8]";
            else if (PaymentVoucherFields.Amount9 == Target)
                SQL = "SELECT [Amount9] AS [Next Value] FROM [PaymentVoucher]  ORDER BY [Amount9]";
            DataSet Ds = new DataSet();
            Ds = DBA.ExecuteQuery(SQL);
            if (Ds.Tables[0].Rows.Count > 0)
                if (int.Parse(Ds.Tables[0].Rows[0][0].ToString()) != 0)
                    return 0;
                else
                    for (int i = 1; i < Ds.Tables[0].Rows.Count; i++)
                        if (int.Parse(Ds.Tables[0].Rows[i][0].ToString()) != i)
                            return i;
        }
        catch (Exception e)
        {
            EffectedRows = -1;
            throw new Exception("Can't Getting Next Value From " + Target.ToString() + " Field.\nSystem Exception : " + e.Message);
        }
        return EffectedRows;
    }

    #endregion

    #region Set Data Methods

    /// <summary>
    /// Set All Data Fields Of PaymentVoucher Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
    /// </summary>
    public int SetAll()
    {
        int EffectedRows;
        string SQL;
        try
        {
            SQL = "Update [PaymentVoucher] Set ";
            SQL += "[No] =' " + _No.Trim() + "'";
            SQL += ",[VDate] =#" + _VDate.Split('/')[1] + "/" + _VDate.Split('/')[0] + "/" + _VDate.Split('/')[2] + "#";
            SQL += ",[Beneficiary] =' " + _Beneficiary.Trim() + "'";
            SQL += ",[TotalAmount] =0" + _TotalAmount;
            SQL += ",[OnAccount] =' " + _OnAccount.Trim() + "'";
            SQL += ",[OnAccount1] =' " + _OnAccount1.Trim() + "'";
            SQL += ",[ChequeDrawn] =' " + _ChequeDrawn.Trim() + "'";
            SQL += ",[ChequeNo] =' " + _ChequeNo.Trim() + "'";
            SQL += ",[AccountNo] =' " + _AccountNo.Trim() + "'";
            SQL += ",[AccountNo1] =' " + _AccountNo1.Trim() + "'";
            SQL += ",[AccountNo2] =' " + _AccountNo2.Trim() + "'";
            SQL += ",[AccountNo3] =' " + _AccountNo3.Trim() + "'";
            SQL += ",[AccountNo4] =' " + _AccountNo4.Trim() + "'";
            SQL += ",[AccountNo5] =' " + _AccountNo5.Trim() + "'";
            SQL += ",[AccountNo6] =' " + _AccountNo6.Trim() + "'";
            SQL += ",[AccountNo7] =' " + _AccountNo7.Trim() + "'";
            SQL += ",[AccountNo8] =' " + _AccountNo8.Trim() + "'";
            SQL += ",[AccountNo9] =' " + _AccountNo9.Trim() + "'";
            SQL += ",[AccountName] =' " + _AccountName.Trim() + "'";
            SQL += ",[AccountName1] =' " + _AccountName1.Trim() + "'";
            SQL += ",[AccountName2] =' " + _AccountName2.Trim() + "'";
            SQL += ",[AccountName3] =' " + _AccountName3.Trim() + "'";
            SQL += ",[AccountName4] =' " + _AccountName4.Trim() + "'";
            SQL += ",[AccountName5] =' " + _AccountName5.Trim() + "'";
            SQL += ",[AccountName6] =' " + _AccountName6.Trim() + "'";
            SQL += ",[AccountName7] =' " + _AccountName7.Trim() + "'";
            SQL += ",[AccountName8] =' " + _AccountName8.Trim() + "'";
            SQL += ",[AccountName9] =' " + _AccountName9.Trim() + "'";
            SQL += ",[Detail] =' " + _Detail.Trim() + "'";
            SQL += ",[Detail1] =' " + _Detail1.Trim() + "'";
            SQL += ",[Detail2] =' " + _Detail2.Trim() + "'";
            SQL += ",[Detail3] =' " + _Detail3.Trim() + "'";
            SQL += ",[Detail4] =' " + _Detail4.Trim() + "'";
            SQL += ",[Detail5] =' " + _Detail5.Trim() + "'";
            SQL += ",[Detail6] =' " + _Detail6.Trim() + "'";
            SQL += ",[Detail7] =' " + _Detail7.Trim() + "'";
            SQL += ",[Detail8] =' " + _Detail8.Trim() + "'";
            SQL += ",[Detail9] =' " + _Detail9.Trim() + "'";
            SQL += ",[Amount] =0" + _Amount;
            SQL += ",[Amount1] =0" + _Amount1;
            SQL += ",[Amount2] =0" + _Amount2;
            SQL += ",[Amount3] =0" + _Amount3;
            SQL += ",[Amount4] =0" + _Amount4;
            SQL += ",[Amount5] =0" + _Amount5;
            SQL += ",[Amount6] =0" + _Amount6;
            SQL += ",[Amount7] =0" + _Amount7;
            SQL += ",[Amount8] =0" + _Amount8;
            SQL += ",[Amount9] =0" + _Amount9;
            SQL += " Where [ID] = " + _ID;
            EffectedRows = DBA.ExecuteNonQuery(SQL);
        }
        catch (Exception e)
        {
            EffectedRows = -1;
            throw new Exception("Can't Update The PaymentVoucher Table.\nSystem Exception : " + e.Message);
        }
        return EffectedRows;
    }

    /// <summary>
    ///"UPDATE [PaymentVoucher] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
    /// </summary>
    public int SetWhere(PaymentVoucherFields Target, PaymentVoucherFields Source, CND Con)
    {
        int EffectedRows = -1;
        string SQL = "";
        try
        {
            SQL = "Update [PaymentVoucher] Set ";
            if (PaymentVoucherFields.ID == Target)
                SQL += "[ID] =0" + _ID;
            else if (PaymentVoucherFields.No == Target)
                SQL += "[No] =' " + _No.Trim() + "'";
            else if (PaymentVoucherFields.VDate == Target)
                SQL += "[VDate] =#" + _VDate.Trim() + "#";
            else if (PaymentVoucherFields.Beneficiary == Target)
                SQL += "[Beneficiary] =' " + _Beneficiary.Trim() + "'";
            else if (PaymentVoucherFields.TotalAmount == Target)
                SQL += "[TotalAmount] =0" + _TotalAmount;
            else if (PaymentVoucherFields.OnAccount == Target)
                SQL += "[OnAccount] =' " + _OnAccount.Trim() + "'";
            else if (PaymentVoucherFields.OnAccount1 == Target)
                SQL += "[OnAccount1] =' " + _OnAccount1.Trim() + "'";
            else if (PaymentVoucherFields.ChequeDrawn == Target)
                SQL += "[ChequeDrawn] =' " + _ChequeDrawn.Trim() + "'";
            else if (PaymentVoucherFields.ChequeNo == Target)
                SQL += "[ChequeNo] =' " + _ChequeNo.Trim() + "'";
            else if (PaymentVoucherFields.AccountNo == Target)
                SQL += "[AccountNo] =' " + _AccountNo.Trim() + "'";
            else if (PaymentVoucherFields.AccountNo1 == Target)
                SQL += "[AccountNo1] =' " + _AccountNo1.Trim() + "'";
            else if (PaymentVoucherFields.AccountNo2 == Target)
                SQL += "[AccountNo2] =' " + _AccountNo2.Trim() + "'";
            else if (PaymentVoucherFields.AccountNo3 == Target)
                SQL += "[AccountNo3] =' " + _AccountNo3.Trim() + "'";
            else if (PaymentVoucherFields.AccountNo4 == Target)
                SQL += "[AccountNo4] =' " + _AccountNo4.Trim() + "'";
            else if (PaymentVoucherFields.AccountNo5 == Target)
                SQL += "[AccountNo5] =' " + _AccountNo5.Trim() + "'";
            else if (PaymentVoucherFields.AccountNo6 == Target)
                SQL += "[AccountNo6] =' " + _AccountNo6.Trim() + "'";
            else if (PaymentVoucherFields.AccountNo7 == Target)
                SQL += "[AccountNo7] =' " + _AccountNo7.Trim() + "'";
            else if (PaymentVoucherFields.AccountNo8 == Target)
                SQL += "[AccountNo8] =' " + _AccountNo8.Trim() + "'";
            else if (PaymentVoucherFields.AccountNo9 == Target)
                SQL += "[AccountNo9] =' " + _AccountNo9.Trim() + "'";
            else if (PaymentVoucherFields.AccountName == Target)
                SQL += "[AccountName] =' " + _AccountName.Trim() + "'";
            else if (PaymentVoucherFields.AccountName1 == Target)
                SQL += "[AccountName1] =' " + _AccountName1.Trim() + "'";
            else if (PaymentVoucherFields.AccountName2 == Target)
                SQL += "[AccountName2] =' " + _AccountName2.Trim() + "'";
            else if (PaymentVoucherFields.AccountName3 == Target)
                SQL += "[AccountName3] =' " + _AccountName3.Trim() + "'";
            else if (PaymentVoucherFields.AccountName4 == Target)
                SQL += "[AccountName4] =' " + _AccountName4.Trim() + "'";
            else if (PaymentVoucherFields.AccountName5 == Target)
                SQL += "[AccountName5] =' " + _AccountName5.Trim() + "'";
            else if (PaymentVoucherFields.AccountName6 == Target)
                SQL += "[AccountName6] =' " + _AccountName6.Trim() + "'";
            else if (PaymentVoucherFields.AccountName7 == Target)
                SQL += "[AccountName7] =' " + _AccountName7.Trim() + "'";
            else if (PaymentVoucherFields.AccountName8 == Target)
                SQL += "[AccountName8] =' " + _AccountName8.Trim() + "'";
            else if (PaymentVoucherFields.AccountName9 == Target)
                SQL += "[AccountName9] =' " + _AccountName9.Trim() + "'";
            else if (PaymentVoucherFields.Detail == Target)
                SQL += "[Detail] =' " + _Detail.Trim() + "'";
            else if (PaymentVoucherFields.Detail1 == Target)
                SQL += "[Detail1] =' " + _Detail1.Trim() + "'";
            else if (PaymentVoucherFields.Detail2 == Target)
                SQL += "[Detail2] =' " + _Detail2.Trim() + "'";
            else if (PaymentVoucherFields.Detail3 == Target)
                SQL += "[Detail3] =' " + _Detail3.Trim() + "'";
            else if (PaymentVoucherFields.Detail4 == Target)
                SQL += "[Detail4] =' " + _Detail4.Trim() + "'";
            else if (PaymentVoucherFields.Detail5 == Target)
                SQL += "[Detail5] =' " + _Detail5.Trim() + "'";
            else if (PaymentVoucherFields.Detail6 == Target)
                SQL += "[Detail6] =' " + _Detail6.Trim() + "'";
            else if (PaymentVoucherFields.Detail7 == Target)
                SQL += "[Detail7] =' " + _Detail7.Trim() + "'";
            else if (PaymentVoucherFields.Detail8 == Target)
                SQL += "[Detail8] =' " + _Detail8.Trim() + "'";
            else if (PaymentVoucherFields.Detail9 == Target)
                SQL += "[Detail9] =' " + _Detail9.Trim() + "'";
            else if (PaymentVoucherFields.Amount == Target)
                SQL += "[Amount] =0" + _Amount;
            else if (PaymentVoucherFields.Amount1 == Target)
                SQL += "[Amount1] =0" + _Amount1;
            else if (PaymentVoucherFields.Amount2 == Target)
                SQL += "[Amount2] =0" + _Amount2;
            else if (PaymentVoucherFields.Amount3 == Target)
                SQL += "[Amount3] =0" + _Amount3;
            else if (PaymentVoucherFields.Amount4 == Target)
                SQL += "[Amount4] =0" + _Amount4;
            else if (PaymentVoucherFields.Amount5 == Target)
                SQL += "[Amount5] =0" + _Amount5;
            else if (PaymentVoucherFields.Amount6 == Target)
                SQL += "[Amount6] =0" + _Amount6;
            else if (PaymentVoucherFields.Amount7 == Target)
                SQL += "[Amount7] =0" + _Amount7;
            else if (PaymentVoucherFields.Amount8 == Target)
                SQL += "[Amount8] =0" + _Amount8;
            else if (PaymentVoucherFields.Amount9 == Target)
                SQL += "[Amount9] =0" + _Amount9;
            SQL += " Where ";
            if (PaymentVoucherFields.ID == Source)
            {
                SQL += " [ID] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _ID;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _ID;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _ID;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _ID;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _ID;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ID]");
            }
            else if (PaymentVoucherFields.No == Source)
            {
                SQL += " [No] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _No.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _No.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [No]");
            }
            else if (PaymentVoucherFields.VDate == Source)
            {
                SQL += " [VDate] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _VDate.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _VDate.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VDate]");
            }
            else if (PaymentVoucherFields.Beneficiary == Source)
            {
                SQL += " [Beneficiary] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Beneficiary.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Beneficiary.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Beneficiary]");
            }
            else if (PaymentVoucherFields.TotalAmount == Source)
            {
                SQL += " [TotalAmount] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _TotalAmount;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _TotalAmount;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _TotalAmount;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _TotalAmount;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _TotalAmount;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [TotalAmount]");
            }
            else if (PaymentVoucherFields.OnAccount == Source)
            {
                SQL += " [OnAccount] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _OnAccount.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _OnAccount.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OnAccount]");
            }
            else if (PaymentVoucherFields.OnAccount1 == Source)
            {
                SQL += " [OnAccount1] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _OnAccount1.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _OnAccount1.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OnAccount1]");
            }
            else if (PaymentVoucherFields.ChequeDrawn == Source)
            {
                SQL += " [ChequeDrawn] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _ChequeDrawn.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _ChequeDrawn.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ChequeDrawn]");
            }
            else if (PaymentVoucherFields.ChequeNo == Source)
            {
                SQL += " [ChequeNo] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _ChequeNo.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _ChequeNo.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ChequeNo]");
            }
            else if (PaymentVoucherFields.AccountNo == Source)
            {
                SQL += " [AccountNo] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo]");
            }
            else if (PaymentVoucherFields.AccountNo1 == Source)
            {
                SQL += " [AccountNo1] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo1.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo1.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo1]");
            }
            else if (PaymentVoucherFields.AccountNo2 == Source)
            {
                SQL += " [AccountNo2] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo2.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo2.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo2]");
            }
            else if (PaymentVoucherFields.AccountNo3 == Source)
            {
                SQL += " [AccountNo3] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo3.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo3.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo3]");
            }
            else if (PaymentVoucherFields.AccountNo4 == Source)
            {
                SQL += " [AccountNo4] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo4.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo4.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo4]");
            }
            else if (PaymentVoucherFields.AccountNo5 == Source)
            {
                SQL += " [AccountNo5] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo5.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo5.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo5]");
            }
            else if (PaymentVoucherFields.AccountNo6 == Source)
            {
                SQL += " [AccountNo6] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo6.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo6.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo6]");
            }
            else if (PaymentVoucherFields.AccountNo7 == Source)
            {
                SQL += " [AccountNo7] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo7.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo7.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo7]");
            }
            else if (PaymentVoucherFields.AccountNo8 == Source)
            {
                SQL += " [AccountNo8] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo8.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo8.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo8]");
            }
            else if (PaymentVoucherFields.AccountNo9 == Source)
            {
                SQL += " [AccountNo9] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo9.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo9.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo9]");
            }
            else if (PaymentVoucherFields.AccountName == Source)
            {
                SQL += " [AccountName] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName]");
            }
            else if (PaymentVoucherFields.AccountName1 == Source)
            {
                SQL += " [AccountName1] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName1.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName1.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName1]");
            }
            else if (PaymentVoucherFields.AccountName2 == Source)
            {
                SQL += " [AccountName2] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName2.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName2.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName2]");
            }
            else if (PaymentVoucherFields.AccountName3 == Source)
            {
                SQL += " [AccountName3] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName3.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName3.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName3]");
            }
            else if (PaymentVoucherFields.AccountName4 == Source)
            {
                SQL += " [AccountName4] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName4.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName4.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName4]");
            }
            else if (PaymentVoucherFields.AccountName5 == Source)
            {
                SQL += " [AccountName5] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName5.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName5.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName5]");
            }
            else if (PaymentVoucherFields.AccountName6 == Source)
            {
                SQL += " [AccountName6] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName6.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName6.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName6]");
            }
            else if (PaymentVoucherFields.AccountName7 == Source)
            {
                SQL += " [AccountName7] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName7.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName7.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName7]");
            }
            else if (PaymentVoucherFields.AccountName8 == Source)
            {
                SQL += " [AccountName8] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName8.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName8.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName8]");
            }
            else if (PaymentVoucherFields.AccountName9 == Source)
            {
                SQL += " [AccountName9] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName9.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName9.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName9]");
            }
            else if (PaymentVoucherFields.Detail == Source)
            {
                SQL += " [Detail] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail]");
            }
            else if (PaymentVoucherFields.Detail1 == Source)
            {
                SQL += " [Detail1] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail1.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail1.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail1]");
            }
            else if (PaymentVoucherFields.Detail2 == Source)
            {
                SQL += " [Detail2] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail2.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail2.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail2]");
            }
            else if (PaymentVoucherFields.Detail3 == Source)
            {
                SQL += " [Detail3] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail3.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail3.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail3]");
            }
            else if (PaymentVoucherFields.Detail4 == Source)
            {
                SQL += " [Detail4] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail4.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail4.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail4]");
            }
            else if (PaymentVoucherFields.Detail5 == Source)
            {
                SQL += " [Detail5] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail5.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail5.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail5]");
            }
            else if (PaymentVoucherFields.Detail6 == Source)
            {
                SQL += " [Detail6] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail6.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail6.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail6]");
            }
            else if (PaymentVoucherFields.Detail7 == Source)
            {
                SQL += " [Detail7] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail7.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail7.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail7]");
            }
            else if (PaymentVoucherFields.Detail8 == Source)
            {
                SQL += " [Detail8] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail8.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail8.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail8]");
            }
            else if (PaymentVoucherFields.Detail9 == Source)
            {
                SQL += " [Detail9] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail9.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail9.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail9]");
            }
            else if (PaymentVoucherFields.Amount == Source)
            {
                SQL += " [Amount] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount]");
            }
            else if (PaymentVoucherFields.Amount1 == Source)
            {
                SQL += " [Amount1] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount1;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount1;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount1;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount1;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount1;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount1]");
            }
            else if (PaymentVoucherFields.Amount2 == Source)
            {
                SQL += " [Amount2] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount2;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount2;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount2;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount2;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount2;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount2]");
            }
            else if (PaymentVoucherFields.Amount3 == Source)
            {
                SQL += " [Amount3] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount3;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount3;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount3;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount3;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount3;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount3]");
            }
            else if (PaymentVoucherFields.Amount4 == Source)
            {
                SQL += " [Amount4] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount4;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount4;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount4;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount4;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount4;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount4]");
            }
            else if (PaymentVoucherFields.Amount5 == Source)
            {
                SQL += " [Amount5] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount5;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount5;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount5;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount5;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount5;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount5]");
            }
            else if (PaymentVoucherFields.Amount6 == Source)
            {
                SQL += " [Amount6] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount6;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount6;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount6;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount6;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount6;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount6]");
            }
            else if (PaymentVoucherFields.Amount7 == Source)
            {
                SQL += " [Amount7] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount7;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount7;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount7;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount7;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount7;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount7]");
            }
            else if (PaymentVoucherFields.Amount8 == Source)
            {
                SQL += " [Amount8] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount8;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount8;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount8;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount8;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount8;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount8]");
            }
            else if (PaymentVoucherFields.Amount9 == Source)
            {
                SQL += " [Amount9] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount9;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount9;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount9;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount9;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount9;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount9]");
            }
            EffectedRows = DBA.ExecuteNonQuery(SQL);
        }
        catch (Exception e)
        {
            EffectedRows = -1;
            throw new Exception("Can't Update The PaymentVoucher Table.\nSystem Exception : " + e.Message);
        }
        return EffectedRows;
    }

    #endregion

    #region Other Methods

    /// <summary>
    /// For Add New Record In PaymentVoucher Table. [ Developed By Sajjad ]
    /// </summary>
    public int NewPaymentVoucher()
    {
        int EffectedRows;
        string SQL;
        try
        {
            if (_ID == -1)
                _ID = GetMax(PaymentVoucherFields.ID) + 1;
            SQL = "Insert into [PaymentVoucher](";
            SQL += "[No]";
            SQL += ",[VDate]";
            SQL += ",[Beneficiary]";
            SQL += ",[TotalAmount]";
            SQL += ",[OnAccount]";
            SQL += ",[OnAccount1]";
            SQL += ",[ChequeDrawn]";
            SQL += ",[ChequeNo]";
            SQL += ",[AccountNo]";
            SQL += ",[AccountNo1]";
            SQL += ",[AccountNo2]";
            SQL += ",[AccountNo3]";
            SQL += ",[AccountNo4]";
            SQL += ",[AccountNo5]";
            SQL += ",[AccountNo6]";
            SQL += ",[AccountNo7]";
            SQL += ",[AccountNo8]";
            SQL += ",[AccountNo9]";
            SQL += ",[AccountName]";
            SQL += ",[AccountName1]";
            SQL += ",[AccountName2]";
            SQL += ",[AccountName3]";
            SQL += ",[AccountName4]";
            SQL += ",[AccountName5]";
            SQL += ",[AccountName6]";
            SQL += ",[AccountName7]";
            SQL += ",[AccountName8]";
            SQL += ",[AccountName9]";
            SQL += ",[Detail]";
            SQL += ",[Detail1]";
            SQL += ",[Detail2]";
            SQL += ",[Detail3]";
            SQL += ",[Detail4]";
            SQL += ",[Detail5]";
            SQL += ",[Detail6]";
            SQL += ",[Detail7]";
            SQL += ",[Detail8]";
            SQL += ",[Detail9]";
            SQL += ",[Amount]";
            SQL += ",[Amount1]";
            SQL += ",[Amount2]";
            SQL += ",[Amount3]";
            SQL += ",[Amount4]";
            SQL += ",[Amount5]";
            SQL += ",[Amount6]";
            SQL += ",[Amount7]";
            SQL += ",[Amount8]";
            SQL += ",[Amount9]";
            SQL += ") values(";
            SQL += "' " + _No.Trim() + "'";
            SQL += ",#" + _VDate.Split('/')[1] + "/" + _VDate.Split('/')[0] + "/" + _VDate.Split('/')[2] + "#";
            SQL += ",' " + _Beneficiary.Trim() + "'";
            SQL += ",0" + _TotalAmount;
            SQL += ",' " + _OnAccount.Trim() + "'";
            SQL += ",' " + _OnAccount1.Trim() + "'";
            SQL += ",' " + _ChequeDrawn.Trim() + "'";
            SQL += ",' " + _ChequeNo.Trim() + "'";
            SQL += ",' " + _AccountNo.Trim() + "'";
            SQL += ",' " + _AccountNo1.Trim() + "'";
            SQL += ",' " + _AccountNo2.Trim() + "'";
            SQL += ",' " + _AccountNo3.Trim() + "'";
            SQL += ",' " + _AccountNo4.Trim() + "'";
            SQL += ",' " + _AccountNo5.Trim() + "'";
            SQL += ",' " + _AccountNo6.Trim() + "'";
            SQL += ",' " + _AccountNo7.Trim() + "'";
            SQL += ",' " + _AccountNo8.Trim() + "'";
            SQL += ",' " + _AccountNo9.Trim() + "'";
            SQL += ",' " + _AccountName.Trim() + "'";
            SQL += ",' " + _AccountName1.Trim() + "'";
            SQL += ",' " + _AccountName2.Trim() + "'";
            SQL += ",' " + _AccountName3.Trim() + "'";
            SQL += ",' " + _AccountName4.Trim() + "'";
            SQL += ",' " + _AccountName5.Trim() + "'";
            SQL += ",' " + _AccountName6.Trim() + "'";
            SQL += ",' " + _AccountName7.Trim() + "'";
            SQL += ",' " + _AccountName8.Trim() + "'";
            SQL += ",' " + _AccountName9.Trim() + "'";
            SQL += ",' " + _Detail.Trim() + "'";
            SQL += ",' " + _Detail1.Trim() + "'";
            SQL += ",' " + _Detail2.Trim() + "'";
            SQL += ",' " + _Detail3.Trim() + "'";
            SQL += ",' " + _Detail4.Trim() + "'";
            SQL += ",' " + _Detail5.Trim() + "'";
            SQL += ",' " + _Detail6.Trim() + "'";
            SQL += ",' " + _Detail7.Trim() + "'";
            SQL += ",' " + _Detail8.Trim() + "'";
            SQL += ",' " + _Detail9.Trim() + "'";
            SQL += ",0" + _Amount;
            SQL += ",0" + _Amount1;
            SQL += ",0" + _Amount2;
            SQL += ",0" + _Amount3;
            SQL += ",0" + _Amount4;
            SQL += ",0" + _Amount5;
            SQL += ",0" + _Amount6;
            SQL += ",0" + _Amount7;
            SQL += ",0" + _Amount8;
            SQL += ",0" + _Amount9;
            SQL += ")";
            EffectedRows = DBA.ExecuteNonQuery(SQL);
        }
        catch (Exception e)
        {
            EffectedRows = -1;
            throw new Exception("Can't Insert New Record In PaymentVoucher Table.\nSystem Exception : " + e.Message);
        }
        return EffectedRows;
    }

    /// <summary>
    /// For ReSet All Field In PaymentVoucher Class Object. [ Developed By Sajjad ]
    /// </summary>
    public void InitilizeVariables()
    {
        _ID = 0;
        _No = "";
        _VDate = "";
        _Beneficiary = "";
        _TotalAmount = 0;
        _OnAccount = "";
        _OnAccount1 = "";
        _ChequeDrawn = "";
        _ChequeNo = "";
        _AccountNo = "";
        _AccountNo1 = "";
        _AccountNo2 = "";
        _AccountNo3 = "";
        _AccountNo4 = "";
        _AccountNo5 = "";
        _AccountNo6 = "";
        _AccountNo7 = "";
        _AccountNo8 = "";
        _AccountNo9 = "";
        _AccountName = "";
        _AccountName1 = "";
        _AccountName2 = "";
        _AccountName3 = "";
        _AccountName4 = "";
        _AccountName5 = "";
        _AccountName6 = "";
        _AccountName7 = "";
        _AccountName8 = "";
        _AccountName9 = "";
        _Detail = "";
        _Detail1 = "";
        _Detail2 = "";
        _Detail3 = "";
        _Detail4 = "";
        _Detail5 = "";
        _Detail6 = "";
        _Detail7 = "";
        _Detail8 = "";
        _Detail9 = "";
        _Amount = 0;
        _Amount1 = 0;
        _Amount2 = 0;
        _Amount3 = 0;
        _Amount4 = 0;
        _Amount5 = 0;
        _Amount6 = 0;
        _Amount7 = 0;
        _Amount8 = 0;
        _Amount9 = 0;

    }

    /// <summary>
    /// For Delete Record From PaymentVoucher Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
    /// </summary>
    public int DeleteWhere(PaymentVoucherFields Target, CND Con)
    {
        int EffectedRows = -1;
        string SQL;
        try
        {
            SQL = "Delete From [PaymentVoucher] Where ";
            if (PaymentVoucherFields.ID == Target)
            {
                SQL += " [ID] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _ID;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _ID;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _ID;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _ID;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _ID;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ID]");
            }
            else if (PaymentVoucherFields.No == Target)
            {
                SQL += " [No] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _No.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _No.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [No]");
            }
            else if (PaymentVoucherFields.VDate == Target)
            {
                SQL += " [VDate] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _VDate.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _VDate.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VDate]");
            }
            else if (PaymentVoucherFields.Beneficiary == Target)
            {
                SQL += " [Beneficiary] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Beneficiary.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Beneficiary.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Beneficiary]");
            }
            else if (PaymentVoucherFields.TotalAmount == Target)
            {
                SQL += " [TotalAmount] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _TotalAmount;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _TotalAmount;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _TotalAmount;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _TotalAmount;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _TotalAmount;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [TotalAmount]");
            }
            else if (PaymentVoucherFields.OnAccount == Target)
            {
                SQL += " [OnAccount] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _OnAccount.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _OnAccount.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OnAccount]");
            }
            else if (PaymentVoucherFields.OnAccount1 == Target)
            {
                SQL += " [OnAccount1] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _OnAccount1.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _OnAccount1.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OnAccount1]");
            }
            else if (PaymentVoucherFields.ChequeDrawn == Target)
            {
                SQL += " [ChequeDrawn] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _ChequeDrawn.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _ChequeDrawn.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ChequeDrawn]");
            }
            else if (PaymentVoucherFields.ChequeNo == Target)
            {
                SQL += " [ChequeNo] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _ChequeNo.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _ChequeNo.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ChequeNo]");
            }
            else if (PaymentVoucherFields.AccountNo == Target)
            {
                SQL += " [AccountNo] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo]");
            }
            else if (PaymentVoucherFields.AccountNo1 == Target)
            {
                SQL += " [AccountNo1] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo1.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo1.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo1]");
            }
            else if (PaymentVoucherFields.AccountNo2 == Target)
            {
                SQL += " [AccountNo2] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo2.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo2.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo2]");
            }
            else if (PaymentVoucherFields.AccountNo3 == Target)
            {
                SQL += " [AccountNo3] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo3.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo3.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo3]");
            }
            else if (PaymentVoucherFields.AccountNo4 == Target)
            {
                SQL += " [AccountNo4] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo4.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo4.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo4]");
            }
            else if (PaymentVoucherFields.AccountNo5 == Target)
            {
                SQL += " [AccountNo5] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo5.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo5.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo5]");
            }
            else if (PaymentVoucherFields.AccountNo6 == Target)
            {
                SQL += " [AccountNo6] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo6.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo6.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo6]");
            }
            else if (PaymentVoucherFields.AccountNo7 == Target)
            {
                SQL += " [AccountNo7] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo7.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo7.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo7]");
            }
            else if (PaymentVoucherFields.AccountNo8 == Target)
            {
                SQL += " [AccountNo8] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo8.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo8.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo8]");
            }
            else if (PaymentVoucherFields.AccountNo9 == Target)
            {
                SQL += " [AccountNo9] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountNo9.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountNo9.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountNo9]");
            }
            else if (PaymentVoucherFields.AccountName == Target)
            {
                SQL += " [AccountName] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName]");
            }
            else if (PaymentVoucherFields.AccountName1 == Target)
            {
                SQL += " [AccountName1] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName1.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName1.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName1]");
            }
            else if (PaymentVoucherFields.AccountName2 == Target)
            {
                SQL += " [AccountName2] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName2.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName2.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName2]");
            }
            else if (PaymentVoucherFields.AccountName3 == Target)
            {
                SQL += " [AccountName3] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName3.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName3.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName3]");
            }
            else if (PaymentVoucherFields.AccountName4 == Target)
            {
                SQL += " [AccountName4] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName4.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName4.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName4]");
            }
            else if (PaymentVoucherFields.AccountName5 == Target)
            {
                SQL += " [AccountName5] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName5.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName5.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName5]");
            }
            else if (PaymentVoucherFields.AccountName6 == Target)
            {
                SQL += " [AccountName6] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName6.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName6.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName6]");
            }
            else if (PaymentVoucherFields.AccountName7 == Target)
            {
                SQL += " [AccountName7] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName7.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName7.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName7]");
            }
            else if (PaymentVoucherFields.AccountName8 == Target)
            {
                SQL += " [AccountName8] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName8.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName8.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName8]");
            }
            else if (PaymentVoucherFields.AccountName9 == Target)
            {
                SQL += " [AccountName9] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _AccountName9.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _AccountName9.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccountName9]");
            }
            else if (PaymentVoucherFields.Detail == Target)
            {
                SQL += " [Detail] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail]");
            }
            else if (PaymentVoucherFields.Detail1 == Target)
            {
                SQL += " [Detail1] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail1.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail1.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail1]");
            }
            else if (PaymentVoucherFields.Detail2 == Target)
            {
                SQL += " [Detail2] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail2.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail2.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail2]");
            }
            else if (PaymentVoucherFields.Detail3 == Target)
            {
                SQL += " [Detail3] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail3.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail3.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail3]");
            }
            else if (PaymentVoucherFields.Detail4 == Target)
            {
                SQL += " [Detail4] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail4.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail4.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail4]");
            }
            else if (PaymentVoucherFields.Detail5 == Target)
            {
                SQL += " [Detail5] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail5.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail5.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail5]");
            }
            else if (PaymentVoucherFields.Detail6 == Target)
            {
                SQL += " [Detail6] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail6.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail6.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail6]");
            }
            else if (PaymentVoucherFields.Detail7 == Target)
            {
                SQL += " [Detail7] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail7.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail7.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail7]");
            }
            else if (PaymentVoucherFields.Detail8 == Target)
            {
                SQL += " [Detail8] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail8.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail8.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail8]");
            }
            else if (PaymentVoucherFields.Detail9 == Target)
            {
                SQL += " [Detail9] ";
                if (CND.EQUAL == Con)
                    SQL += " = ' " + _Detail9.Trim() + "'";
                else if (CND.LIKE == Con)
                    SQL += "  LIKE '%" + _Detail9.Trim() + "%'";
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Detail9]");
            }
            else if (PaymentVoucherFields.Amount == Target)
            {
                SQL += " [Amount] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount]");
            }
            else if (PaymentVoucherFields.Amount1 == Target)
            {
                SQL += " [Amount1] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount1;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount1;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount1;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount1;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount1;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount1]");
            }
            else if (PaymentVoucherFields.Amount2 == Target)
            {
                SQL += " [Amount2] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount2;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount2;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount2;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount2;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount2;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount2]");
            }
            else if (PaymentVoucherFields.Amount3 == Target)
            {
                SQL += " [Amount3] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount3;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount3;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount3;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount3;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount3;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount3]");
            }
            else if (PaymentVoucherFields.Amount4 == Target)
            {
                SQL += " [Amount4] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount4;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount4;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount4;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount4;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount4;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount4]");
            }
            else if (PaymentVoucherFields.Amount5 == Target)
            {
                SQL += " [Amount5] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount5;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount5;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount5;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount5;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount5;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount5]");
            }
            else if (PaymentVoucherFields.Amount6 == Target)
            {
                SQL += " [Amount6] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount6;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount6;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount6;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount6;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount6;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount6]");
            }
            else if (PaymentVoucherFields.Amount7 == Target)
            {
                SQL += " [Amount7] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount7;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount7;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount7;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount7;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount7;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount7]");
            }
            else if (PaymentVoucherFields.Amount8 == Target)
            {
                SQL += " [Amount8] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount8;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount8;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount8;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount8;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount8;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount8]");
            }
            else if (PaymentVoucherFields.Amount9 == Target)
            {
                SQL += " [Amount9] ";
                if (CND.EQUAL == Con)
                    SQL += " = 0" + _Amount9;
                else if (CND.GREATER == Con)
                    SQL += " > 0" + _Amount9;
                else if (CND.LESS == Con)
                    SQL += " < 0" + _Amount9;
                else if (CND.GREATER_OR_EQUAL == Con)
                    SQL += " >= 0" + _Amount9;
                else if (CND.LESS_OR_EQUAL == Con)
                    SQL += " <= 0" + _Amount9;
                else
                    throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount9]");
            }
            EffectedRows = DBA.ExecuteNonQuery(SQL);
        }
        catch (Exception e)
        {
            EffectedRows = -1;
            throw new Exception("Can't Delete Data From PaymentVoucher Table.\nSystem Exception : " + e.Message);
        }
        return EffectedRows;
    }

    /// <summary>
    /// For Delete Record From PaymentVoucher Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
    /// </summary>
    public int DeleteWhereMulti(params PaymentVoucherFields[] Target)
    {
        int EffectedRows = -1;
        string SQL = "";
        try
        {
            SQL = "Delete From [PaymentVoucher] Where ";
            int count = Target.GetLength(0);
            for (int i = 0; i < count; i++)
            {
                if (PaymentVoucherFields.ID == Target[i])
                    SQL += "[ID] =0" + _ID;
                else if (PaymentVoucherFields.No == Target[i])
                    SQL += "[No] =' " + _No.Trim() + "'";
                else if (PaymentVoucherFields.VDate == Target[i])
                    SQL += "[VDate] =' " + _VDate.Trim() + "'";
                else if (PaymentVoucherFields.Beneficiary == Target[i])
                    SQL += "[Beneficiary] =' " + _Beneficiary.Trim() + "'";
                else if (PaymentVoucherFields.TotalAmount == Target[i])
                    SQL += "[TotalAmount] =0" + _TotalAmount;
                else if (PaymentVoucherFields.OnAccount == Target[i])
                    SQL += "[OnAccount] =' " + _OnAccount.Trim() + "'";
                else if (PaymentVoucherFields.OnAccount1 == Target[i])
                    SQL += "[OnAccount1] =' " + _OnAccount1.Trim() + "'";
                else if (PaymentVoucherFields.ChequeDrawn == Target[i])
                    SQL += "[ChequeDrawn] =' " + _ChequeDrawn.Trim() + "'";
                else if (PaymentVoucherFields.ChequeNo == Target[i])
                    SQL += "[ChequeNo] =' " + _ChequeNo.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo == Target[i])
                    SQL += "[AccountNo] =' " + _AccountNo.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo1 == Target[i])
                    SQL += "[AccountNo1] =' " + _AccountNo1.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo2 == Target[i])
                    SQL += "[AccountNo2] =' " + _AccountNo2.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo3 == Target[i])
                    SQL += "[AccountNo3] =' " + _AccountNo3.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo4 == Target[i])
                    SQL += "[AccountNo4] =' " + _AccountNo4.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo5 == Target[i])
                    SQL += "[AccountNo5] =' " + _AccountNo5.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo6 == Target[i])
                    SQL += "[AccountNo6] =' " + _AccountNo6.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo7 == Target[i])
                    SQL += "[AccountNo7] =' " + _AccountNo7.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo8 == Target[i])
                    SQL += "[AccountNo8] =' " + _AccountNo8.Trim() + "'";
                else if (PaymentVoucherFields.AccountNo9 == Target[i])
                    SQL += "[AccountNo9] =' " + _AccountNo9.Trim() + "'";
                else if (PaymentVoucherFields.AccountName == Target[i])
                    SQL += "[AccountName] =' " + _AccountName.Trim() + "'";
                else if (PaymentVoucherFields.AccountName1 == Target[i])
                    SQL += "[AccountName1] =' " + _AccountName1.Trim() + "'";
                else if (PaymentVoucherFields.AccountName2 == Target[i])
                    SQL += "[AccountName2] =' " + _AccountName2.Trim() + "'";
                else if (PaymentVoucherFields.AccountName3 == Target[i])
                    SQL += "[AccountName3] =' " + _AccountName3.Trim() + "'";
                else if (PaymentVoucherFields.AccountName4 == Target[i])
                    SQL += "[AccountName4] =' " + _AccountName4.Trim() + "'";
                else if (PaymentVoucherFields.AccountName5 == Target[i])
                    SQL += "[AccountName5] =' " + _AccountName5.Trim() + "'";
                else if (PaymentVoucherFields.AccountName6 == Target[i])
                    SQL += "[AccountName6] =' " + _AccountName6.Trim() + "'";
                else if (PaymentVoucherFields.AccountName7 == Target[i])
                    SQL += "[AccountName7] =' " + _AccountName7.Trim() + "'";
                else if (PaymentVoucherFields.AccountName8 == Target[i])
                    SQL += "[AccountName8] =' " + _AccountName8.Trim() + "'";
                else if (PaymentVoucherFields.AccountName9 == Target[i])
                    SQL += "[AccountName9] =' " + _AccountName9.Trim() + "'";
                else if (PaymentVoucherFields.Detail == Target[i])
                    SQL += "[Detail] =' " + _Detail.Trim() + "'";
                else if (PaymentVoucherFields.Detail1 == Target[i])
                    SQL += "[Detail1] =' " + _Detail1.Trim() + "'";
                else if (PaymentVoucherFields.Detail2 == Target[i])
                    SQL += "[Detail2] =' " + _Detail2.Trim() + "'";
                else if (PaymentVoucherFields.Detail3 == Target[i])
                    SQL += "[Detail3] =' " + _Detail3.Trim() + "'";
                else if (PaymentVoucherFields.Detail4 == Target[i])
                    SQL += "[Detail4] =' " + _Detail4.Trim() + "'";
                else if (PaymentVoucherFields.Detail5 == Target[i])
                    SQL += "[Detail5] =' " + _Detail5.Trim() + "'";
                else if (PaymentVoucherFields.Detail6 == Target[i])
                    SQL += "[Detail6] =' " + _Detail6.Trim() + "'";
                else if (PaymentVoucherFields.Detail7 == Target[i])
                    SQL += "[Detail7] =' " + _Detail7.Trim() + "'";
                else if (PaymentVoucherFields.Detail8 == Target[i])
                    SQL += "[Detail8] =' " + _Detail8.Trim() + "'";
                else if (PaymentVoucherFields.Detail9 == Target[i])
                    SQL += "[Detail9] =' " + _Detail9.Trim() + "'";
                else if (PaymentVoucherFields.Amount == Target[i])
                    SQL += "[Amount] =0" + _Amount;
                else if (PaymentVoucherFields.Amount1 == Target[i])
                    SQL += "[Amount1] =0" + _Amount1;
                else if (PaymentVoucherFields.Amount2 == Target[i])
                    SQL += "[Amount2] =0" + _Amount2;
                else if (PaymentVoucherFields.Amount3 == Target[i])
                    SQL += "[Amount3] =0" + _Amount3;
                else if (PaymentVoucherFields.Amount4 == Target[i])
                    SQL += "[Amount4] =0" + _Amount4;
                else if (PaymentVoucherFields.Amount5 == Target[i])
                    SQL += "[Amount5] =0" + _Amount5;
                else if (PaymentVoucherFields.Amount6 == Target[i])
                    SQL += "[Amount6] =0" + _Amount6;
                else if (PaymentVoucherFields.Amount7 == Target[i])
                    SQL += "[Amount7] =0" + _Amount7;
                else if (PaymentVoucherFields.Amount8 == Target[i])
                    SQL += "[Amount8] =0" + _Amount8;
                else if (PaymentVoucherFields.Amount9 == Target[i])
                    SQL += "[Amount9] =0" + _Amount9;
                else if (PaymentVoucherFields.AND__ == Target[i])
                    SQL += " AND ";
                else if (PaymentVoucherFields.OR__ == Target[i])
                    SQL += " OR ";
            }
            EffectedRows = DBA.ExecuteNonQuery(SQL);
        }
        catch (Exception e)
        {
            EffectedRows = -1;
            throw new Exception("Can't Delete Data From PaymentVoucher Table.\nSystem Exception : " + e.Message);
        }
        return EffectedRows;
    }

    #endregion

    #endregion

}