using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonManagement
{
    public partial class FrmNewPerson : Form
    {
        PersonManager personManager;
        public Person Person { get; set; }

        public FrmNewPerson()
        {
            InitializeComponent();
            personManager = new PersonManager();
        }
        private void FrmNewPerson_Load(object sender, EventArgs e)
        {
            if (Person != null)
            {
                txtFirstName.Text = Person.FirstName;
                txtLastName.Text = Person.LastName;
                txtNationalCode.Text = Person.NationalCode;
                if(Person.Gender==Genders.Male) 
                    rdoMale.Checked = true;
                else if (Person.Gender == Genders.Female)
                    rdoFemale.Checked = true;
                else 
                    rdoUnknown.Checked = true;

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool isEdit = false;
            if (Person == null)
            {
                Person = new Person();
            }
            else
            {
                isEdit = true;
            }
            Person.FirstName = txtFirstName.Text;
            Person.LastName = txtLastName.Text;
            Person.NationalCode = txtNationalCode.Text;
            if (rdoMale.Checked)
                Person.Gender = Genders.Male;
            else if (rdoFemale.Checked)
                Person.Gender = Genders.Female;
            else if(rdoUnknown.Checked)
                Person.Gender = Genders.Unknown;
            else
                Person.Gender = Genders.None;
            if (!isEdit)
            {
                var result = personManager.AddPerson(Person);
                if (!result.IsSuccess)
                {
                    MessageBoxHelper.Error(result.Message);
                    Person = null;
                    return;
                }
            }
            DialogResult = DialogResult.OK;
        }
        private void txtNationalCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void FilterInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }
    }
}
