using System;
using System.Data;
using System.Windows.Forms;
using DVLD_Business;

namespace DVLD_Project.Tests.Test_Types
{
    public partial class frmListTestTypes : Form
    {
        private DataTable _dtTestTypes;

        public frmListTestTypes()
        {
            InitializeComponent();
        }

        private void frmListTestTypes_Load(object sender, EventArgs e)
        {
            _dtTestTypes = clsTestType.GetAllTestTypes();

            dgvTestTypes.DataSource = _dtTestTypes;

            lblNumberOfRecords.Text = dgvTestTypes.Rows.Count.ToString();

            if(dgvTestTypes.Rows.Count > 0)
            {
                dgvTestTypes.Columns[0].HeaderText = "ID";
                dgvTestTypes.Columns[0].Width = 110;

                dgvTestTypes.Columns[1].HeaderText = "Title";
                dgvTestTypes.Columns[1].Width = 150;

                dgvTestTypes.Columns[2].HeaderText = "Description";
                dgvTestTypes.Columns[2].Width = 300;

                dgvTestTypes.Columns[3].HeaderText = "Fees";
                dgvTestTypes.Columns[3].Width = 100;
            }
        }

        private void editTestTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsTestType.enTestType TestTypeID = (clsTestType.enTestType)dgvTestTypes.CurrentRow.Cells[0].Value;

            frmEditTestType Form = new frmEditTestType(TestTypeID);

            Form.ShowDialog();

            frmListTestTypes_Load(null, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}