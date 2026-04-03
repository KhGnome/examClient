using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static WindowsFormsApp1.Form1;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public class User
        {
            public string Username { get; set; }
            public string Password { get; set; }
            public string Login { get; set; }
        }
        List<User> users = new List<User>();
        string filePath = "users.json";

        void LoadUsers()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    users = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
                }
            }
            catch
            {
                users = new List<User>();
            }
        }

        void SaveUsers()
        {
            string json = JsonSerializer.Serialize(users, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(filePath, json);
        }


        private void enterBtn_Click(object sender, EventArgs e)
        {
            string username = usernameTxt.Text;
            string password = passTxt.Text;
            string login = loginTxt.Text;

            if (logOrSignCheck.Checked)
            {
                var user = users.FirstOrDefault(u =>
                    u.Login == login && u.Password == password);

                if (user != null)
                {
                    MessageBox.Show($"Вітаю, {user.Username}!");
                    ChatForm chat = new ChatForm(user, users);
                    chat.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid login or password.");
                }
            }
            else
            {
                bool exists = users.Any(u => u.Login == login);

                if (exists)
                {
                    MessageBox.Show("Користувач вже існує!");
                    return;
                }

                users.Add(new User
                {
                    Username = usernameTxt.Text,
                    Password = passTxt.Text,
                    Login = loginTxt.Text
                });

            }
        }
        
    }
}
