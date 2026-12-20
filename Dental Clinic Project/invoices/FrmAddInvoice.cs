using DentalClinic_BussinessLayer;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dental_Clinic_Project.invoices
{


    public partial class FrmAddInvoice : Form
    {
        private int _invoiceid;
        private ClsInvoicesBuss invoiceselected;
        private enum enmode { addNew=0,update=1}
        enmode mode = enmode.addNew;
        public FrmAddInvoice()
        {
            mode = enmode.addNew;
            invoiceselected = new ClsInvoicesBuss();
            InitializeComponent();
        }
public FrmAddInvoice(int invoiceID)
        {
            InitializeComponent();
            _invoiceid = invoiceID;
            mode = enmode.update;
        }
        private void _loadData()
        {
            switch (mode)
            {
                case enmode.addNew:

                    txtvisitID.Text = "";
                    TXTpaidAmount.Text = "";
                    cmbStattus.Text = "";
                    txtID.Text = "N/A";
                    txtID.Enabled = false;
                    break;
                case enmode.update:
                    invoiceselected = ClsInvoicesBuss.find(_invoiceid);
                    if (invoiceselected != null)
                    {
                        txtvisitID.Text =invoiceselected.visitID.ToString();
                        TXTpaidAmount.Text =invoiceselected.paidAmount.ToString();
                        cmbStattus.Text = invoiceselected.status;
                        txtID.Text =invoiceselected.invoiceID.ToString();
                        txtID.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("no invoice with ID" + _invoiceid, "invoice not found", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        this.Close();
                        return;
                    }
                  break;

            }
        }
        private void FrmAddInvoice_Load(object sender, EventArgs e)
        {
            _loadData();

        }
        private void Imptytxt_Validating(object sender, CancelEventArgs e)
        {
            Guna2TextBox temp = ((Guna2TextBox)sender);
            if (string.IsNullOrEmpty(temp.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(temp, "this field is required");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(temp, null);
            }
        }
        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
        private void btnTreatments_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("some fields are not valide ,put the mouse over the red icon(s) to see what is required", "validation error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            invoiceselected.visitID =Convert.ToInt16( txtvisitID.Text);
            invoiceselected.paidAmount = Convert.ToDecimal(TXTpaidAmount.Text);
            invoiceselected.status = cmbStattus.Text;
            if (invoiceselected.save())
            {
                MessageBox.Show("Data saved successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblName.Text = "Update";
                txtID.Text = _invoiceid.ToString();
                mode = enmode.update;

            }
            else
            {
                    MessageBox.Show("error saved " +"Data", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                txtID.Enabled = false;
            }
        }
    }
}
