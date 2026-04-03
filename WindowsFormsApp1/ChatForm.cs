using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace WindowsFormsApp1
{
    public partial class ChatForm : Form
    {
        private Form1.User currentUser;
        private List<Form1.User> allUsers;

        TcpClient client;
        NetworkStream stream;

        public ChatForm(Form1.User user, List<Form1.User> users)
        {
            InitializeComponent();

            currentUser = user;
            allUsers = users;

            ConnectToServer();
            LoadUsers();
        }

        void ConnectToServer()
        {
            client = new TcpClient("127.0.0.1", 5000);
            stream = client.GetStream();

            
            byte[] data = Encoding.UTF8.GetBytes(currentUser.Login);
            stream.Write(data, 0, data.Length);

            Thread thread = new Thread(ReceiveMessages);
            thread.Start();
        }

        void ReceiveMessages()
        {
            byte[] buffer = new byte[1024];

            while (true)
            {
                try
                {
                    int count = stream.Read(buffer, 0, buffer.Length);
                    string msg = Encoding.UTF8.GetString(buffer, 0, count);

                    
                    var parts = msg.Split('|');
                    string from = parts[0];
                    string text = parts[1];

                    Invoke((MethodInvoker)(() =>
                    {
                        listBoxChat.Items.Add($"{from}: {text}");
                    }));
                }
                catch
                {
                    break;
                }
            }
        }

        void LoadUsers()
        {
            listBoxUsers.Items.Clear();

            foreach (var user in allUsers)
            {
                if (user.Login != currentUser.Login)
                    listBoxUsers.Items.Add(user.Username);
            }
        }

        private void sendBtn_Click(object sender, EventArgs e)
        {
            if (listBoxUsers.SelectedItem == null) return;

            string toUser = listBoxUsers.SelectedItem.ToString();
            string text = messageTxt.Text;

            if (string.IsNullOrWhiteSpace(text)) return;

            string message = $"TO|{toUser}|{text}";
            byte[] data = Encoding.UTF8.GetBytes(message);

            stream.Write(data, 0, data.Length);

            listBoxChat.Items.Add($"Me: {text}");
            messageTxt.Clear();
        }
    }
}