using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp.Forms
{
    public partial class LayOutForm : Form
    {
        public LayOutForm()
        {
            InitializeComponent();
        }

        private void ثبتنامدانشجوToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            RegisterUserForm form = new RegisterUserForm();
            form.Show();
        }

        private void مشاهدهدانشجویانToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            UserListForm userListForm = new UserListForm();
            userListForm.Show();
        }
    }
}
