using VeloShop.Services;

namespace VeloShop.Views
{
    public partial class RegisterForm : Form
    {
        private readonly UserService userService =
            new UserService();

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnCreateAccount_Click(
            object sender,
            EventArgs e)
        {
            string firstName =
                lblFirstName.Text.Trim();

            string lastName =
                lblLastName.Text.Trim();

            string email =
                lblEmail.Text.Trim();

            string password =
                lblPassword.Text;

            string confirmPassword =
                lblConfirmPassword.Text;

            // Vérification des champs
            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show(
                    "Please fill in all fields.",
                    "Register",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Vérification de l'email
            if (!email.Contains("@"))
            {
                MessageBox.Show(
                    "Please enter a valid email.",
                    "Register",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Vérification des mots de passe
            if (password != confirmPassword)
            {
                MessageBox.Show(
                    "Passwords do not match.",
                    "Register",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Création du compte
            bool success =
                userService.Register(
                    firstName,
                    lastName,
                    email,
                    password);

            if (success)
            {
                MessageBox.Show(
                    "Account created successfully!",
                    "VeloShop",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "This email is already registered.",
                    "Register",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnBackToLogin_Click(
            object sender,
            EventArgs e)
        {
            this.Close();
        }


    }
}