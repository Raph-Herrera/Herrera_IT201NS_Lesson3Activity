using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Herrera_IT201NS_Lesson3Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Program_cb_SelectedIndexChanged(object sender, EventArgs e)
        {
            Program_cb.Items.Add("BS Information technology");
            Program_cb.Items.Add("BS Computer Engineering");
            Program_cb.Items.Add("BS Electrical Engineering");
            Program_cb.Items.Add("BS Computer Science");
            Program_cb.Items.Add("BS Mechanical Engineering");
            Program_cb.Items.Add("BS Industrial Engineering");
        }

        private void ComputeFees_but_Click(object sender, EventArgs e)
        {
            double LEC_FEE = 1500;
            double LAB_FEE = 2500;
            double CISCO_FEE = 4500;
            double EXAM_FEE = 450;
            double SAP_FEE = 2000;
            double DOWNPAYMENT = 8000;

            double unitLecture1 = Convert.ToDouble(LecU1_txt.Text);
            double unitLecture2 = Convert.ToDouble(LecU2_txt.Text);
            double unitLecture3 = Convert.ToDouble(LecU3_txt.Text);
            double unitLecture4 = Convert.ToDouble(LecU4_txt.Text);
            double unitLecture5 = Convert.ToDouble(LecU5_txt.Text);
            double unitLecture6 = Convert.ToDouble(LecU6_txt.Text);
            double unitLecture7 = Convert.ToDouble(LecU7_txt.Text);

            double unitLab1 = Convert.ToDouble(LabU1_txt.Text);
            double unitLab2 = Convert.ToDouble(LabU2_txt.Text);
            double unitLab3 = Convert.ToDouble(LabU3_txt.Text);
            double unitLab4 = Convert.ToDouble(LabU4_txt.Text);
            double unitLab5 = Convert.ToDouble(LabU5_txt.Text);
            double unitLab6 = Convert.ToDouble(LabU6_txt.Text);
            double unitLab7 = Convert.ToDouble(LabU7_txt.Text);

            double totalunits1 = unitLecture1 + unitLab1;
            double totalunits2 = unitLecture2 + unitLab2;
            double totalunits3 = unitLecture3 + unitLab3;
            double totalunits4 = unitLecture4 + unitLab4;
            double totalunits5 = unitLecture5 + unitLab5;
            double totalunits6 = unitLecture6 + unitLab6;
            double totalunits7 = unitLecture7 + unitLab7;

            CU1_txt.Text = totalunits1.ToString();
            CU2_txt.Text = totalunits2.ToString();
            CU3_txt.Text = totalunits3.ToString();
            CU4_txt.Text = totalunits4.ToString();
            CU5_txt.Text = totalunits5.ToString();
            CU6_txt.Text = totalunits6.ToString();
            CU7_txt.Text = totalunits7.ToString();

            double total = 0;

            total += Convert.ToDouble(CU1_txt.Text);
            total += Convert.ToDouble(CU2_txt.Text);
            total += Convert.ToDouble(CU3_txt.Text);
            total += Convert.ToDouble(CU4_txt.Text);
            total += Convert.ToDouble(CU5_txt.Text);
            total += Convert.ToDouble(CU6_txt.Text);
            total += Convert.ToDouble(CU7_txt.Text);

            TotalCredUnits_txt.Text = total.ToString();

            double totalLecUnits = unitLecture1 + unitLecture2 + unitLecture3 + unitLecture4 + unitLecture5 + unitLecture6 + unitLecture7;
            double totalTuition = totalLecUnits * LEC_FEE;
            TotalTuitionFee_txt.Text = totalTuition.ToString();

            double totalLabUnits = unitLab1 + unitLab2 + unitLab3 + unitLab4 + unitLab5 + unitLab6 + unitLab7;
            double totalLabFee = totalLabUnits * LAB_FEE;

            CompLabFee_txt.Text = totalLabFee.ToString();

            double totalmiscellaneousfee = totalLabFee + CISCO_FEE + SAP_FEE + EXAM_FEE;

            MiscFees_txt.Text = totalmiscellaneousfee.ToString();
            TotalOtherSchoolFees_txt.Text = totalmiscellaneousfee.ToString();

            SAPFee_txt.Text = SAP_FEE.ToString();
            CiscoLabFee_txt.Text = CISCO_FEE.ToString();
            ExamBooklet_txt.Text = EXAM_FEE.ToString();

            ModeOfPayment_txt.Text = "Installment";
            InstallmentCharge_txt.Text = "No Charge";
            Downpayment_txt.Text = DOWNPAYMENT.ToString();

            double totaltuitionandfee = totalmiscellaneousfee + totalTuition;

            TotalTuitionAndFees_txt.Text = totaltuitionandfee.ToString();

            double feeminusdp = totaltuitionandfee - DOWNPAYMENT;
            double feeforinstallment = feeminusdp / 3;

            Payment1_txt.Text = feeforinstallment.ToString();
            Payment2_txt.Text = feeforinstallment.ToString();
            Payment3_txt.Text = feeforinstallment.ToString();

            AmountDue_txt.Text = feeminusdp.ToString();

            GrandTotal_txt.Text = totaltuitionandfee.ToString();

            Discount_txt.Text = "0";
        }

        private void ClearStudentInfo_but_Click(object sender, EventArgs e)
        {
            StudentName_txt.Clear();
            Program_cb.SelectedIndex = -1;
            StudentNo_txt.Clear();
            YearLevel_cb.SelectedIndex = -1;
            Scholar_cb.SelectedIndex = -1;
        }

        private void ClearSchedOfCourses_but_Click(object sender, EventArgs e)
        {
            CC1_txt.Clear(); CC2_txt.Clear(); CC3_txt.Clear(); CC4_txt.Clear(); CC5_txt.Clear(); CC6_txt.Clear(); CC7_txt.Clear();
            S1_txt.Clear(); S2_txt.Clear(); S3_txt.Clear(); S4_txt.Clear(); S5_txt.Clear(); S6_txt.Clear(); S7_txt.Clear();
            Desc1_txt.Clear(); Desc2_txt.Clear(); Desc3_txt.Clear(); Desc4_txt.Clear(); Desc5_txt.Clear(); Desc6_txt.Clear(); Desc7_txt.Clear();
            LecU1_txt.Clear(); LecU2_txt.Clear(); LecU3_txt.Clear(); LecU4_txt.Clear(); LecU5_txt.Clear(); LecU6_txt.Clear(); LecU7_txt.Clear();
            LabU1_txt.Clear(); LabU2_txt.Clear(); LabU3_txt.Clear(); LabU4_txt.Clear(); LabU5_txt.Clear(); LabU6_txt.Clear(); LabU7_txt.Clear();
            CU1_txt.Clear(); CU2_txt.Clear(); CU3_txt.Clear(); CU4_txt.Clear(); CU5_txt.Clear(); CU6_txt.Clear(); CU7_txt.Clear();
            TotalCredUnits_txt.Clear();
            T1_txt.Clear(); T2_txt.Clear(); T3_txt.Clear(); T4_txt.Clear(); T5_txt.Clear(); T6_txt.Clear(); T7_txt.Clear();
            D1_txt.Clear(); D2_txt.Clear(); D3_txt.Clear(); D4_txt.Clear(); D5_txt.Clear(); D6_txt.Clear(); D7_txt.Clear();
            R1_txt.Clear(); R2_txt.Clear(); R3_txt.Clear(); R4_txt.Clear(); R5_txt.Clear(); R6_txt.Clear(); R7_txt.Clear();
        }

        private void Exit_but_Click(object sender, EventArgs e)
        {
           this.Close();
        }
    }
}