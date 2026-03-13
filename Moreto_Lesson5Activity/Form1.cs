using System.Runtime.Intrinsics.Arm;
using System.Security.Policy;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
using WinFormsTextBox = System.Windows.Forms.TextBox;

namespace Moreto_Lesson5Activity

{
    public partial class Form1 : Form

    {
        double SSSL, PIL, FSD, FSL, SL, OL, TD, NI, SIGross, RD, OD;
        double SSSC, PHC, PIC = 200.00, ITC;


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboLoans.Items.Add("Other 1");
            cboLoans.Items.Add("Other 2");
            cboLoans.Items.Add("Other 3");
            cboLoans.Items.Add("Other 4");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double BscRate, BscHours, BscIncome, HonRate, HonHours, HonIncome, OthRate, OthHours, OthIncome;


            double.TryParse(BIRate.Text, out BscRate);
            double.TryParse(BIHours.Text, out BscHours);
            double.TryParse(HIRate.Text, out HonRate);
            double.TryParse(HIHours.Text, out HonHours);
            double.TryParse(OIRate.Text, out OthRate);
            double.TryParse(OIHours.Text, out OthHours);

            BscIncome = BscRate * BscHours;
            HonIncome = HonRate * HonHours;
            OthIncome = OthRate * OthHours;
            SIGross = BscIncome + HonIncome + OthIncome;

            string result_BscInc = BscIncome.ToString();
            string result_HonInc = HonIncome.ToString();
            string result_OthInc = OthIncome.ToString();
            string result_SumGross = SIGross.ToString();

            BIIncome.Text = result_BscInc;
            HIIncome.Text = result_HonInc;
            OIIncome.Text = result_OthInc;
            SumGross.Text = result_SumGross;

            try
            {

                if (SIGross <= 10000)
                {
                    PHC = 137.50;
                }
                else if (SIGross > 10000 && SIGross <= 11000)
                {
                    PHC = 151.25;
                }
                else if (SIGross > 11000 && SIGross <= 12000)
                {
                    PHC = 165.00;
                }
                else if (SIGross > 12000 && SIGross <= 13000)
                {
                    PHC = 178.75;
                }
                else if (SIGross > 13000 && SIGross <= 14000)
                {
                    PHC = 192.50;
                }
                else if (SIGross > 14000 && SIGross <= 15000)
                {
                    PHC = 206.25;
                }
                else if (SIGross > 15000 && SIGross <= 16000)
                {
                    PHC = 220.00;
                }
                else if (SIGross > 16000 && SIGross <= 17000)
                {
                    PHC = 233.75;
                }
                else if (SIGross > 17000 && SIGross <= 18000)
                {
                    PHC = 247.50;
                }
                else if (SIGross > 18000 && SIGross <= 19000)
                {
                    PHC = 261.25;
                }
                else if (SIGross > 19000 && SIGross <= 20000)
                {
                    PHC = 275.00;
                }
                else if (SIGross > 20000 && SIGross <= 21000)
                {
                    PHC = 288.75;
                }
                else if (SIGross > 21000 && SIGross <= 22000)
                {
                    PHC = 302.50;
                }
                else if (SIGross > 22000 && SIGross <= 23000)
                {
                    PHC = 316.25;
                }
                else if (SIGross > 23000 && SIGross <= 24000)
                {
                    PHC = 330.00;
                }
                else if (SIGross > 24000 && SIGross <= 25000)
                {
                    PHC = 343.75;
                }
                else if (SIGross > 25000 && SIGross <= 26000)
                {
                    PHC = 357.50;
                }
                else if (SIGross > 26000 && SIGross <= 27000)
                {
                    PHC = 371.25;
                }
                else if (SIGross > 27000 && SIGross <= 28000)
                {
                    PHC = 385.00;
                }
                else if (SIGross > 28000 && SIGross <= 29000)
                {
                    PHC = 398.75;
                }
                else if (SIGross > 29000 && SIGross <= 30000)
                {
                    PHC = 412.50;
                }
                else if (SIGross > 30000 && SIGross <= 31000)
                {
                    PHC = 426.25;
                }
                else if (SIGross > 31000 && SIGross <= 32000)
                {
                    PHC = 440.00;
                }
                else if (SIGross > 32000 && SIGross <= 33000)
                {
                    PHC = 453.75;
                }
                else if (SIGross > 33000 && SIGross <= 34000)
                {
                    PHC = 467.50;
                }
                else if (SIGross > 34000 && SIGross <= 35000)
                {
                    PHC = 481.25;
                }
                else if (SIGross > 35000 && SIGross <= 36000)
                {
                    PHC = 495.00;
                }
                else if (SIGross > 36000 && SIGross <= 37000)
                {
                    PHC = 508.75;
                }
                else if (SIGross > 37000 && SIGross <= 38000)
                {
                    PHC = 522.50;
                }
                else if (SIGross > 38000 && SIGross <= 39000)
                {
                    PHC = 536.25;
                }
                else if (SIGross > 39000 && SIGross <= 39999.99)
                {
                    PHC = 543.13;
                }
                else
                {
                    PHC = 550.00;
                }

                if (SIGross < 1000)
                {
                    SSSC = 0.00;
                }
                else if (SIGross >= 1000 && SIGross <= 1249.99)
                {
                    SSSC = 36.30;
                }
                else if (SIGross >= 1250 && SIGross <= 1749.99)
                {
                    SSSC = 54.50;
                }
                else if (SIGross >= 1750 && SIGross <= 2249.99)
                {
                    SSSC = 72.70;
                }
                else if (SIGross >= 2250 && SIGross <= 2749.99)
                {
                    SSSC = 90.80;
                }
                else if (SIGross >= 2750 && SIGross <= 3249.99)
                {
                    SSSC = 109.00;
                }
                else if (SIGross >= 3250 && SIGross <= 3749.99)
                {
                    SSSC = 127.20;
                }
                else if (SIGross >= 3750 && SIGross <= 4249.99)
                {
                    SSSC = 145.30;
                }
                else if (SIGross >= 4250 && SIGross <= 4749.99)
                {
                    SSSC = 163.50;
                }
                else if (SIGross >= 4750 && SIGross <= 5249.99)
                {
                    SSSC = 181.70;
                }
                else if (SIGross >= 5250 && SIGross <= 5749.99)
                {
                    SSSC = 199.80;
                }
                else if (SIGross >= 5750 && SIGross <= 6249.99)
                {
                    SSSC = 218.00;
                }
                else if (SIGross >= 6250 && SIGross <= 6749.99)
                {
                    SSSC = 236.29;
                }
                else if (SIGross >= 6750 && SIGross <= 7249.99)
                {
                    SSSC = 254.30;
                }
                else if (SIGross >= 7250 && SIGross <= 7749.99)
                {
                    SSSC = 272.50;
                }
                else if (SIGross >= 7750 && SIGross <= 8249.99)
                {
                    SSSC = 290.70;
                }
                else if (SIGross >= 8250 && SIGross <= 8749.99)
                {
                    SSSC = 308.80;
                }
                else if (SIGross >= 8750 && SIGross <= 9249.99)
                {
                    SSSC = 327.00;
                }
                else if (SIGross >= 9250 && SIGross <= 9749.99)
                {
                    SSSC = 345.20;
                }
                else if (SIGross >= 9750 && SIGross <= 10249.99)
                {
                    SSSC = 363.30;
                }
                else if (SIGross >= 10250 && SIGross <= 10749.99)
                {
                    SSSC = 381.50;
                }
                else if (SIGross >= 10750 && SIGross <= 11249.99)
                {
                    SSSC = 399.70;
                }
                else if (SIGross >= 11250 && SIGross <= 11749.99)
                {
                    SSSC = 417.80;
                }
                else if (SIGross >= 11750 && SIGross <= 12249.99)
                {
                    SSSC = 436.00;
                }
                else if (SIGross >= 12250 && SIGross <= 12749.99)
                {
                    SSSC = 454.20;
                }
                else if (SIGross >= 12750 && SIGross <= 13249.99)
                {
                    SSSC = 472.30;
                }
                else if (SIGross >= 13250 && SIGross <= 13749.99)
                {
                    SSSC = 490.50;
                }
                else if (SIGross >= 13750 && SIGross <= 14249.99)
                {
                    SSSC = 508.70;
                }
                else if (SIGross >= 14250 && SIGross <= 14749.99)
                {
                    SSSC = 526.80;
                }
                else if (SIGross >= 14750 && SIGross <= 15249.99)
                {
                    SSSC = 545.00;
                }
                else if (SIGross >= 15250 && SIGross <= 15749.99)
                {
                    SSSC = 563.20;
                }
                if (SIGross < (250000 / 24))
                {
                    ITC = 581.30;
                }
                else if (SIGross > 10416.67 && SIGross <= 16666.67)
                {
                    ITC = (((SIGross * 24) - 250000) * 0.20 / 24);
                }
                else if (SIGross > 16666.67 && SIGross <= 33333.33)
                {
                    ITC = (((SIGross * 24) - 400000) * 0.25 + 30000) / 24;
                }
                else if (SIGross > 33333.33 && SIGross <= 83333.33)
                {
                    ITC = (((SIGross * 24) - 800000) * 0.30 + 130000) / 24;
                }
                else if (SIGross > 83333.33 && SIGross <= 333333.33)
                {
                    ITC = (((SIGross * 24) - 2000000) * 0.32 + 490000) / 24;
                }
                else
                {
                    ITC = (((SIGross * 24) - 8000000) * 0.35 + 2410000) / 24;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Invalid data entry");
            }

            if (cboLoans.Text == "Other 1")
            {
                OL = 500.00;
            }
            else if (cboLoans.Text == "Other 2")
            {
                OL = 550.00;
            }
            else if (cboLoans.Text == "Other 3")
            {
                OL = 1550.00;
            }
            else if (cboLoans.Text == "Other 4")
            {
                OL = 1250.00;
            }
            else
            {
                MessageBox.Show("No other loan option selected!");
                foreach (var c in this.Controls)
                {
                    if (c is WinFormsTextBox)
                    {
                        ((WinFormsTextBox)c).Text = String.Empty;
                    }
                }
            }


            SSSContri.Text = SSSC.ToString();
            PhilHealthContri.Text = PHC.ToString();
            PagibigContri.Text = PIC.ToString();
            IncTaxContri.Text = ITC.ToString("N2");
            OthLoans.Text = OL.ToString();
        }


        private void button2_Click(object sender, EventArgs e)
        {

            double.TryParse(SSSLoan.Text, out SSSL);
            double.TryParse(PagibigLoan.Text, out PIL);
            double.TryParse(FamSavingsDep.Text, out FSD);
            double.TryParse(FamSavingsLoan.Text, out FSL);
            double.TryParse(SalLoan.Text, out SL);



            RD = SSSC + PHC + PIC + ITC;
            OD = SSSL + PIL + FSD + FSL + SL + OL;
            TD = RD + OD;
            NI = SIGross - TD;

            TotDed.Text = TD.ToString("N2");
            SINet.Text = NI.ToString("N2");

        }

        private void button3_Click(object sender, EventArgs e)
        {
            var data = new PayrollData();
            data.EmployeeName = FirstN.Text + " " + MiddleN.Text + " " + SurN.Text;
            data.EmployeeNumber = EmpNum.Text;
            data.Department = Dep.Text;
            data.CutOff = Paydate.Text;
            data.BasicPay = BIIncome.Text;
            data.Honorarium = HIIncome.Text;
            data.Overtime = OIIncome.Text;
            data.SSSContribution = SSSC.ToString();
            data.PagIbigContribution = PIC.ToString();
            data.PhilHealth = PHC.ToString();
            data.Tax = IncTaxContri.Text;
            data.GrossPay = SumGross.Text;
            data.Deductions = TotDed.Text;
            data.NetPay = SINet.Text;

            Payslip payslipForm = new Payslip(data);
            payslipForm.Show();
        }
        public class PayrollData
        {
            public string EmployeeName { get; set; }
            public string EmployeeNumber { get; set; }
            public string Department { get; set; }
            public string CutOff { get; set; }
            public string BasicPay { get; set; }
            public string Overtime { get; set; }
            public string Honorarium { get; set; }
            public string SSSContribution { get; set; }
            public string PhilHealth { get; set; }
            public string PagIbigContribution { get; set; }
            public string Tax { get; set; }
            public string GrossPay { get; set; }
            public string Deductions { get; set; }
            public string NetPay { get; set; }

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            foreach (var c in this.Controls)
            {
                if (c is WinFormsTextBox)
                {
                    ((WinFormsTextBox)c).Text = String.Empty;
                }
            }
        }

        private void label29_Click(object sender, EventArgs e)
        {

        }

        private void BIRate_TextChanged(object sender, EventArgs e)
        {

        }

        private void SSSContri_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
