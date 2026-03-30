using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Курсова_Робота
{
    public partial class LoginForm : Form
    {
        private Point lastPoint;

        public LoginForm()
        {
            InitializeComponent();

            // Прибрано зайве використання "this."
            Password.AutoSize = false;
            Password.Size = new Size(Password.Size.Width, 64);
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Exit_MouseEnter(object sender, EventArgs e)
        {
            Exit.ForeColor = Color.Red;
        }

        private void Exit_MouseLeave(object sender, EventArgs e)
        {
            Exit.ForeColor = Color.White;
        }

        // --- Об'єднання дублюючих методів ---
        // Цей метод тепер використовується і для Main, і для Up панелей
        private void Main_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        private void Main_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void Login_click_Click(object sender, EventArgs e)
        {
            string logUser = Login.Text;
            string passUser = Password.Text;

            // Логіка підключення стала набагато чистішою
            DataTable table = AuthenticateUserInDB(logUser, passUser);
            UserAuthorization(table);
        }

        private void RegistrationLink_Click(object sender, EventArgs e)
        {
            this.Hide();
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
        }

        private void RegistrationLink_MouseEnter(object sender, EventArgs e)
        {
            RegistrationLink.ForeColor = Color.Gray;
        }

        private void RegistrationLink_MouseLeave(object sender, EventArgs e)
        {
            RegistrationLink.ForeColor = Color.White;
        }

        private void UserAuthorization(DataTable table)
        {
            if (table.Rows.Count > 0)
            {
                this.Hide();
                Form1 game = new Form1();
                game.Show();
            }
            else
            {
                MessageBox.Show("На жаль, користувача не знайдено :(\nПовторіть спробу!");
            }
        }

        // --- Виправлення "Lazy Method" та заплутаних out параметрів ---
        private static DataTable AuthenticateUserInDB(string logUser, string passUser)
        {
            DB db = new DB();
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand("SELECT * FROM `users` WHERE `Login` = @UL AND `Password` = @UP", db.GetConnection());
            command.Parameters.Add("@UL", MySqlDbType.VarChar).Value = logUser;
            command.Parameters.Add("@UP", MySqlDbType.VarChar).Value = passUser;

            adapter.SelectCommand = command;
            adapter.Fill(table);

            return table;
        }
    }
}