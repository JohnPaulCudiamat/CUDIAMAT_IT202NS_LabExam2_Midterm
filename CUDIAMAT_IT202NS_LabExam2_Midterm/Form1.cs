using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CUDIAMAT_IT202NS_LabExam2_Midterm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void pOSCashierToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        //POS Cashier Tool

        private void jeePOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Example2 newMDiChild = new Example2();
            newMDiChild.MdiParent = this;
            newMDiChild.Show();
        }

        private void jeePOSOrderingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Example4 newMDiChild = new Example4();
            newMDiChild.MdiParent = this;
            newMDiChild.Show();
        }

        private void simplePOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Example1 newMDiChild = new Example1();
            newMDiChild.MdiParent = this;
            newMDiChild.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //POS Admin Tool

        private void jeePOSIncToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POS_Admin posAdmin = new POS_Admin();
            posAdmin.MdiParent = this;
            posAdmin.Show();
        }

        private void jeePOSOrderingToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OrderingPOS_Admin orderAdmin = new OrderingPOS_Admin();
            orderAdmin.MdiParent = this;
            orderAdmin.Show();
        }

        private void userAccountPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            User_AccountFrm newMDIChild = new User_AccountFrm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        //WINDOW TOOL

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }
    }
}
