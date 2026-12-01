using Newtonsoft.Json;
using project.BusinessLayer.Businesses;
using project.BusinessLayer.Dtos;
using project.BusinessLayer.Extentions;
using project.BusinessLayer.Validations;
using project.DataLayer.Models;

namespace WinFormsApp.Forms
{
    public partial class RegisterUserForm : Form
    {
        private Student currectStudentForUpdate = null;
        StudentBusiness StudentBusiness = new();
        public RegisterUserForm()
        {
            InitializeComponent();

            StudentBusiness studentBusiness = new StudentBusiness();
            userDataGridView.DataSource = studentBusiness.GetStudents();
        }

        private void createUserButton_Click(object sender, EventArgs e)
        {
            try
            {
                //static class -> refactor -> json & json -> class

                RegisterStudentByAdminDto dto = new RegisterStudentByAdminDto()
                {
                    name = firstNameTextBox.Text,
                    lastName = lastNameTextBox.Text,
                    mobile = mobileTextBox.Text,
                    nationalCode = nationalCodeTextBox.Text,
                    birthDate = birthDateTimePicker.Value,
                };

                if (dto.name.Length < 2 && dto.lastName.Length < 2)
                {
                    MessageBox.Show("لطفا شماره همراه خود را به صورت صحیح و عددی و با 11 کاراکتر وارد نمایید.");
                    return;
                }

                //MobileValidation mobileValidation = new MobileValidation();
                if (!MobileValidation.Validate(dto.mobile))
                {
                    MessageBox.Show("لطفا شماره همراه خود را به صورت صحیح و عددی و با 11 کاراکتر وارد نمایید.");
                    return;
                }

                StudentBusiness studentBusiness = new StudentBusiness();
                studentBusiness.RegisterByAdmin(dto);
                userDataGridView.DataSource = studentBusiness.GetStudents();
                ResetForm();
            }
            catch (Exception ex)
            {

                MessageBox.Show("خطایی رخ داده است.");
            }
        }

        private void showByMockButton_Click_1(object sender, EventArgs e)
        {
            StudentBusiness studentBusiness = new StudentBusiness();
            userDataGridView.DataSource = studentBusiness.LoadStudentMockData();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void userDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = userDataGridView.Rows[e.RowIndex];

                var id = (int)row.Cells["Id"].Value;

                //MessageBox.Show($"Row ID: {id}");
                currectStudentForUpdate = StudentBusiness.GetById(id);
                firstNameTextBox.Text = currectStudentForUpdate.Name;
                lastNameTextBox.Text = currectStudentForUpdate.LastName;
                mobileTextBox.Text = currectStudentForUpdate.MobileNumber;
                nationalCodeTextBox.Text = currectStudentForUpdate.NationalCode;
                birthDateTimePicker.Value = currectStudentForUpdate.BirthDate;
            }
        }

        private void updateStudentButton_Click(object sender, EventArgs e)
        {
            UpdateStudentDto dto = new UpdateStudentDto()
            {
                LastName = lastNameTextBox.Text,
                Name = firstNameTextBox.Text,
                UserId = currectStudentForUpdate.Id,
            };
            bool isSuccess = StudentBusiness.Update(dto);
            if (isSuccess)
            {
                MessageBox.Show("اطلاعات با موفقیت ویرایش شد.");
                ResetForm();
            }
            else
            {
                MessageBox.Show("ویرایش اطلاعات با مشکل مواجه شد.");
            }

        }

        private void deleteUserButton_Click(object sender, EventArgs e)
        {
            if (currectStudentForUpdate is null)
            {
                MessageBox.Show("لطفا کاربری را جهت حذف انتخاب نمایید.");
                return;
            }

            bool isSuccess = StudentBusiness.HardDelete(id: currectStudentForUpdate.Id);
            if (isSuccess)
            {
                MessageBox.Show("اطلاعات با موفقیت حذف شد.");
                ResetForm();
            }
            else
            {
                MessageBox.Show("حذف اطلاعات با مشکل مواجه شد.");
            }
        }

        private void ResetForm()
        {
            currectStudentForUpdate = null;

            firstNameTextBox.Text = default;
            lastNameTextBox.Text = default;
            mobileTextBox.Text = default;
            nationalCodeTextBox.Text = default;
            birthDateTimePicker.Value = DateTime.Now;
        }

        private void softDeleteUserButton_Click(object sender, EventArgs e)
        {
            if (currectStudentForUpdate is null)
            {
                MessageBox.Show("لطفا کاربری را جهت حذف انتخاب نمایید.");
                return;
            }

            bool isSuccess = StudentBusiness.SoftDelete(id: currectStudentForUpdate.Id);
            if (isSuccess)
            {
                MessageBox.Show("اطلاعات با موفقیت حذف شد.");
                ResetForm();
            }
            else
            {
                MessageBox.Show("حذف اطلاعات با مشکل مواجه شد.");
            }
        }
    }
}
