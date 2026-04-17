using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace perez_labact2mt
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            PatientForm patientForm = new PatientForm();
            patientForm.MdiParent = this;
            patientForm.Show();
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            DoctorForm doctorForm = new DoctorForm();
            doctorForm.MdiParent = this;
            doctorForm.Show();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            BillingForm billingForm = new BillingForm();
            billingForm.MdiParent = this;
            billingForm.Show();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.MdiChildren.Length == 0)
            {
                MessageBox.Show("No open windows to arrange.");
                return;
            }
            else
            {
                this.LayoutMdi(MdiLayout.Cascade);
            }
        }

        private void tileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.MdiChildren.Length == 0)
            {
                MessageBox.Show("No open windows to arrange.");
                return;
            }
            else
            {
                this.LayoutMdi(MdiLayout.TileHorizontal);
            }
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.MdiChildren.Length == 0)
            {
                MessageBox.Show("No open windows to arrange.");
                return;
            }
            else
            {
                this.LayoutMdi(MdiLayout.TileVertical);
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
