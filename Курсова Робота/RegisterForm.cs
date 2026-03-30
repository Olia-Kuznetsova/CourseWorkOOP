using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Курсова_Робота
{
    public partial class RegisterForm : Form
    {
        // --- Константи (вирішення проблеми Magic Strings) ---
        private const string NamePlaceholder = "Введіть ім'я";
        private const string SurnamePlaceholder = "Введіть прізвище";
        private const string LoginPlaceholder = "Введіть логін";

        private Point lastPoint;

        public RegisterForm()
        {
            InitializeComponent();

            NameLine.Text = NamePlaceholder;
            NameLine.ForeColor = Color.Gray;

            Surname.Text = SurnamePlaceholder;
            Surname.ForeColor = Color.Gray;

            Login.Text = LoginPlaceholder;
            Login.ForeColor = Color.Gray;
        }

        // --- Об'єднання дублюючих методів ---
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

        // --- Виправлення помилок Copy-Paste ---
        private void NameLine_Enter(object sender, EventArgs e)
        {
            if (NameLine.Text == NamePlaceholder)
            {
                NameLine.Text = "";
                NameLine.ForeColor = Color.Black;
            }
        }

        private void NameLine_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(NameLine.Text))
            {
                NameLine.Text = NamePlaceholder;
                NameLine.ForeColor = Color.Gray;
            }
        }

        private void Surname_Enter(object sender, EventArgs e)
        {
            if (Surname.Text == SurnamePlaceholder)
            {
                Surname.Text = "";
                Surname.ForeColor = Color.Black;
            }
        }

        private void Surname_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Surname.Text)) // Виправлено: перевіряється Surname
            {
                Surname.Text = SurnamePlaceholder;
                Surname.ForeColor = Color.Gray;
            }
        }

        private void Login_Enter(object sender, EventArgs e)
        {
            if (Login.Text == LoginPlaceholder)
            {
                Login.Text = "";
                Login.ForeColor = Color.Black;
            }
        }

        private void Login_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Login.Text)) // Виправлено: перевіряється Login
            {
                Login.Text = LoginPlaceholder;
                Login.ForeColor = Color.Gray;
            }
        }

        // --- Логіка реєстрації ---
        private void Registration_Click(object sender, EventArgs e)
        {
            // Виправлено логіку: тепер перевірки реально зупиняють реєстрацію
            if (!CheckIntroductionFields())
                return;

            if (IsUserExist())
                return;

            DB db;
            MySqlCommand command;
            ConnectionDB(out db, out command);
            ResultOfCreatingAccount(command);

            db.CloseConnection();
        }

        public bool IsUserExist()
        {
            DataTable table = ConnectionWithDB();
            return CheckExistenceUser(table);
        }

        private void LoginLink_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }

        private void LoginLink_MouseEnter(object sender, EventArgs e)
        {
            LoginLink.ForeColor = Color.Gray;
        }

        private void LoginLink_MouseLeave(object sender, EventArgs e)
        {
            LoginLink.ForeColor = Color.White;
        }

        private static void ResultOfCreatingAccount(MySqlCommand command)
        {
            if (command.ExecuteNonQuery() == 1)
                MessageBox.Show("Акаунт успішно створено!\nДякуємо за реєстрацію!");
            else
                MessageBox.Show("Не вдалося створити акаунт :(\nСпробуйте ще раз!");
        }

        private void ConnectionDB(out DB db, out MySqlCommand command)
        {
            db = new DB();
            command = new MySqlCommand("INSERT INTO `users` (`Login`, `Password`, `Name`, `Surname`) VALUES (@login, @password, @name, @surname)", db.GetConnection());
            command.Parameters.Add("@login", MySqlDbType.VarChar).Value = Login.Text;
            command.Parameters.Add("@password", MySqlDbType.VarChar).Value = Password.Text; // Важливо: тут використовується Password.Text
            command.Parameters.Add("@name", MySqlDbType.VarChar).Value = NameLine.Text;
            command.Parameters.Add("@surname", MySqlDbType.VarChar).Value = Surname.Text;

            db.OpenConnection();
        }

        // Метод змінено на bool, щоб коректно керувати потоком
        private bool CheckIntroductionFields()
        {
            if (NameLine.Text == NamePlaceholder || string.IsNullOrEmpty(NameLine.Text))
            {
                MessageBox.Show("Введіть ім'я!");
                return false;
            }

            if (Surname.Text == SurnamePlaceholder || string.IsNullOrEmpty(Surname.Text))
            {
                MessageBox.Show("Введіть прізвище!");
                return false;
            }

            if (Login.Text == LoginPlaceholder || string.IsNullOrEmpty(Login.Text))
            {
                MessageBox.Show("Введіть логін!");
                return false;
            }

            if (string.IsNullOrEmpty(Password.Text)) // Виправлено: перевіряється Password
            {
                MessageBox.Show("Введіть пароль!");
                return false;
            }

            return true;
        }

        private static bool CheckExistenceUser(DataTable table)
        {
            if (table.Rows.Count > 0)
            {
                MessageBox.Show("Такий користувач вже існує!\nВведіть інший логін!");
                return true;
            }
            return false;
        }

        private DataTable ConnectionWithDB()
        {
            DB db = new DB();
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand("SELECT * FROM `users` WHERE `Login` = @UL", db.GetConnection());
            command.Parameters.Add("@UL", MySqlDbType.VarChar).Value = Login.Text;

            adapter.SelectCommand = command;
            adapter.Fill(table);
            return table;
        }
    }
}