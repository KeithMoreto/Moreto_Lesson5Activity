using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static Moreto_Lesson5Activity.Form1;
using static System.Windows.Forms.AxHost;

namespace Moreto_Lesson5Activity

{
    public partial class Payslip : Form
    {
        double HAres = 0.00, Sres = 0.00, Tres = 0.00, WISP = 750.00;

        private PayrollData _data;
        public Payslip(PayrollData data)
        {
            InitializeComponent();
            _data = data;
            LoadDataIntoLabels();
            ComRes.Text = "Lyceum of the Philippines University Cavite";
        }
        private void LoadDataIntoLabels()
        {
            EmpNameRes.Text = _data.EmployeeName;
            EmpCodeRes.Text = _data.EmployeeNumber;
            DepRes.Text = _data.Department;
            CutOffRes.Text = _data.CutOff;
            PayRes.Text = _data.CutOff;
            BPRes.Text = _data.BasicPay;
            OTRes.Text = _data.Overtime;
            HRes.Text = _data.Honorarium;
            WTRes.Text = _data.Tax;
            SSSCRes.Text = _data.SSSContribution;
            HDMFRes.Text = _data.PagIbigContribution;
            PHRes.Text = _data.PhilHealth;
            label31.Text = _data.NetPay;
            label32.Text = _data.Deductions;
            label33.Text = _data.GrossPay;
            Earnings.Text = _data.GrossPay;
            Deductions.Text = _data.Deductions;
        }
        private void Payslip_Load(object sender, EventArgs e)
        {
            HARes.Text = HAres.ToString();
            SRes.Text = Sres.ToString();
            TRes.Text = Tres.ToString();
            WISPContri.Text = WISP.ToString();
        }
    }
}
