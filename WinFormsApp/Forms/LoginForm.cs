using WinFormsApp;
using WinFormsApp.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
namespace WinFormsApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "Configs", "logins.txt");
            string[] logins = null;

            if (File.Exists(filePath))
            {
                // Read all the content in one string
                // and display the string
                logins = File.ReadAllLines(filePath);
            }

            else
            {
                MessageBox.Show("سیستم با مشکل مواجه شد.");
                return;
            }

            if (logins is null || logins.Length == 0)
            {
                MessageBox.Show("سیستم با مشکل مواجه شد.");
                return;
            }

            string userName = userNameTextBox.Text;
            string passWord = passwordTextBox.Text;

            bool successfulLogin = false;

            for (int i = 0; i < logins.Length; i++)
            {
                var loginRow = logins[i];
                //leila;1234 ->array [ "leila" , "1234" ]
                string[] login = loginRow.Split(',');

                if (userName == login[0] && passWord == login[1])
                {
                    successfulLogin = true;
                    break;
                }
            }

            if (successfulLogin)
            {
                LayOutForm layOutForm = new LayOutForm();
                layOutForm.Show();
            }
            else
            {
                MessageBox.Show("نام کاربری یا رمز عبور اشتباه است");
                userNameTextBox.Text = string.Empty;
                passwordTextBox.Text = string.Empty;
            }
        }
    }
}