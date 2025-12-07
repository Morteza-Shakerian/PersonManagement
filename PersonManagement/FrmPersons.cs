using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonManagement
{
    public partial class FrmPersons : Form
    {
        PersonManager personManager;
        public FrmPersons()
        {
            InitializeComponent();
            personManager = new PersonManager();
        }

        private void FrmPersons_Load(object sender, EventArgs e)
        {
            FillDVG();
        }

        private void FillDVG()
        {
            dgvPersons.DataSource = personManager.GetPersons().ToList();
        }

        private void dgvPersons_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (e.ColumnIndex == dgvPersons.Columns[ColDelete.Name].Index)
            {
                var result = MessageBoxHelper.Question("آیا از حذف این شخص مطمئنی؟");
                if (result == DialogResult.No)
                    return;
                var person = dgvPersons.Rows[e.RowIndex].DataBoundItem as Person;
                if (person != null)
                {
                    personManager.RemovePerson(person);
                    FillDVG();

                }
            }
            else if (e.ColumnIndex == dgvPersons.Columns[ColEdit.Name].Index)
            {
                var person = dgvPersons.Rows[e.RowIndex].DataBoundItem as Person;
                var frmNewPerson = new FrmNewPerson()
                {
                    Text = $"ویرایش {person.FullName}",
                    Person = person
                };
                if (frmNewPerson.ShowDialog() == DialogResult.OK)
                {
                    FillDVG();
                }
            }

        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            var frmNewPerson = new FrmNewPerson()
            {
                Text = "شخص جدید"
            };
            if (frmNewPerson.ShowDialog() == DialogResult.OK)
            {
                FillDVG();
            }
        }
    }
}
