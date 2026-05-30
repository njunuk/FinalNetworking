using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace FinalNetworking
{
    public partial class Form1 : Form
    {
        TcpClient client = null;
        IPEndPoint IPEP = new IPEndPoint(IPAddress.Loopback, 9999);
        bool loggedIn = false;
        string password = "";
        string currentchat = "";
        int theme = 2;
        Color color1Back = Color.FromArgb(243, 246, 248);
        Color color1But = Color.FromArgb(255, 255, 255);
        Color color1Inp = Color.FromArgb(230, 235, 240);
        Color color1Text = Color.FromArgb(40, 50, 70);
        Color color2Back = Color.FromArgb(28, 27, 26);
        Color color2But = Color.FromArgb(40, 42, 44);
        Color color2Inp = Color.FromArgb(8, 12, 12);
        Color color2Text = Color.FromArgb(240, 240, 246);
        public Form1()
        {
            InitializeComponent();
        }

        private void createPcButton(string message)
        {
            System.Windows.Forms.Button b = new System.Windows.Forms.Button();
            b.Text = message;
            b.Width = contactsPanel.Width - 25;
            b.Height = 40;
            b.Click += PCButton_Click;
            if (theme == 1)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = color1But;
                b.ForeColor = color1Text;
            }

            else if (theme == 2) {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = color2But;
                b.ForeColor = color2Text;
            }
            contactsPanel.Controls.Add(b);
        }
        private void createGcButton(string message)
        {
            System.Windows.Forms.Button b = new System.Windows.Forms.Button();
            b.Text = message;
            b.Width = contactsPanel.Width - 25;
            b.Height = 40;
            b.Click += GCButton_Click;
            if (theme == 1)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = color1But;
                b.ForeColor = color1Text;
            }
            else if (theme == 2)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = color2But;
                b.ForeColor = color2Text;
            }
            contactsPanel.Controls.Add(b);
        }
        private async void messageSend_Click(object sender, EventArgs e)
        {
            //string message = messageBox.Text;
            //byte[] data = Encoding.UTF8.GetBytes(message);
            //await client.GetStream().WriteAsync(data, 0, data.Length);

            //byte[] buffer = new byte[4096];
            //int readdata = await client.GetStream().ReadAsync(buffer, 0, buffer.Length);
            //string answear = Encoding.UTF8.GetString(buffer, 0, readdata);
            //chatBox.Enabled = true;
            //chatBox.AppendText(answear);
            if (loggedIn == false)
            {
                try
                {
                    string message = messageBox.Text;
                    byte[] data = Encoding.UTF8.GetBytes("LOGSINGIN/" + message);
                    await client.GetStream().WriteAsync(data, 0, data.Length);

                    byte[] buffer = new byte[4096];
                    int readdata = await client.GetStream().ReadAsync(buffer, 0, buffer.Length);
                    string answear = Encoding.UTF8.GetString(buffer, 0, readdata);
                    if (answear == "IN") //add all the buttons for gcs and pcs too
                    {
                        MessageBox.Show("Signed in!");
                        password = message.Split('/')[1];
                        chatBox.Enabled = true;
                        addContact.Enabled = true;
                        addGroup.Enabled = true;
                        loggedIn = true;
                        contactsPanel.Enabled = true;
                        usernameLabel.Text = message.Split('/')[0];
                        //pc button adding
                        byte[] data2 = Encoding.UTF8.GetBytes("GETALLPCS/" + message.Split('/')[0]);
                        await client.GetStream().WriteAsync(data2, 0, data2.Length);

                        byte[] buffer2 = new byte[4096];
                        int readdata2 = await client.GetStream().ReadAsync(buffer2, 0, buffer2.Length);
                        string answear2 = Encoding.UTF8.GetString(buffer2, 0, readdata2);
                        string[] userpcs = answear2.Split("/");
                        if (userpcs.Length > 0)
                        {
                            if (userpcs[0] == "PCLIST")
                            {
                                foreach (string user in userpcs)
                                {
                                    if (!(user == "PCLIST"))
                                        createPcButton(user);
                                }
                            }
                        }

                        //gc button adding
                        byte[] data3 = Encoding.UTF8.GetBytes("GETALLGCS/" + message.Split('/')[0]); //GETALLGCS/USERNAME
                        await client.GetStream().WriteAsync(data3, 0, data3.Length);

                        byte[] buffer3 = new byte[4096];
                        int readdata3 = await client.GetStream().ReadAsync(buffer3, 0, buffer3.Length);
                        string answear3 = Encoding.UTF8.GetString(buffer3, 0, readdata3);
                        string[] gclist = answear3.Split("/");
                        if (gclist.Length > 0)
                        {
                            if (gclist[0] == "GCLIST")
                            {
                                foreach (string gc in gclist)
                                {
                                    if (!(gc == "GCLIST"))
                                        createGcButton(gc);
                                }
                            }
                        }
                    }
                    else if (answear == "INNEW")
                    {
                        MessageBox.Show("New account created!");
                        password = message.Split('/')[1];
                        chatBox.Enabled = true;
                        addContact.Enabled = true;
                        addGroup.Enabled = true;
                        loggedIn = true;
                        contactsPanel.Enabled = true;
                        usernameLabel.Text = message.Split('/')[0];
                    }
                    else if (answear == "WRONGPASS")
                    {
                        MessageBox.Show("Wrong password!");
                    }
                    else
                    {
                        MessageBox.Show("Something went wrong...");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            else if (loggedIn == true) //pc send = PC/Usertosend gc = GC/gcname
            {
                string message = messageBox.Text;
                string meessageF = message.Replace('/', '|');
                byte[] data = Encoding.UTF8.GetBytes("MESSAGE/" + usernameLabel.Text + "/" + currentchat + "/" + meessageF); //MESSAGE/USER/PC/CURRENCHAT/messagetextlalala
                await client.GetStream().WriteAsync(data, 0, data.Length);

                byte[] buffer = new byte[4096];
                int readdata = await client.GetStream().ReadAsync(buffer, 0, buffer.Length);
                string answear = Encoding.UTF8.GetString(buffer, 0, readdata);
                chatBox.Text = answear;
            }
        }

        private async void addContact_Click(object sender, EventArgs e)
        {
            string message = addContactBox.Text;
            byte[] data = Encoding.UTF8.GetBytes("ADDCON/" + usernameLabel.Text + "/" + message);
            await client.GetStream().WriteAsync(data, 0, data.Length);
            byte[] buffer = new byte[4096];
            int readdata = await client.GetStream().ReadAsync(buffer, 0, buffer.Length);
            string answear = Encoding.UTF8.GetString(buffer, 0, readdata);
            if (answear == "EXISTS")
            {
                MessageBox.Show("Personal chat already exists!");
            }
            else if (answear == "CREATED")
            {
                MessageBox.Show("Created new personal chat!");
                createPcButton(message);
            }
            else if (answear == "USERNOTFOUND")
            {
                MessageBox.Show("User not found!");
            }
            else
            {
                MessageBox.Show("Something went wrong...");
            }
        }

        private async void addGroup_Click(object sender, EventArgs e)
        {
            string message = addGroupBox.Text;
            byte[] data = Encoding.UTF8.GetBytes("ADDGRP/" + usernameLabel.Text + "/" + message); //ADDGRP/THISUSER/USER/USER/USER/GCNAME
            await client.GetStream().WriteAsync(data, 0, data.Length);

            byte[] buffer = new byte[4096];
            int readdata = await client.GetStream().ReadAsync(buffer, 0, buffer.Length);
            string answear = Encoding.UTF8.GetString(buffer, 0, readdata);
            if (answear == "EXISTS")
            {
                MessageBox.Show("Group chat with that name already exists!");
            }
            else if (answear == "CREATED")
            {
                MessageBox.Show("Created new group chat!");
                createGcButton(message.Split('/')[^1]);
            }
            else if (answear == "USERNOTFOUND")
            {
                MessageBox.Show("One or more of the users not found!");
            }
            else
            {
                MessageBox.Show("Something went wrong...");
            }
        }

        private async void connectButton_Click(object sender, EventArgs e)
        {
            try
            {
                client = new TcpClient();
                await client.ConnectAsync(IPEP);
                MessageBox.Show("Connected");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private async void PCButton_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Button clickedButton = (System.Windows.Forms.Button)sender;
            currentchat = "PC/" + clickedButton.Text;
            chatLabel.Text = clickedButton.Text;
            //load messages
            byte[] data = Encoding.UTF8.GetBytes("LOADPC/" + usernameLabel.Text + "/" + currentchat); //LOADPC/USER/PC/CURRENCHAT
            await client.GetStream().WriteAsync(data, 0, data.Length);

            byte[] buffer = new byte[4096];
            int readdata = await client.GetStream().ReadAsync(buffer, 0, buffer.Length);
            string answear = Encoding.UTF8.GetString(buffer, 0, readdata);
            chatBox.Text = answear;
        }
        private async void GCButton_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Button clickedButton = (System.Windows.Forms.Button)sender;
            currentchat = "GC/" + clickedButton.Text;
            chatLabel.Text = clickedButton.Text;

            //load messages
            byte[] data = Encoding.UTF8.GetBytes("LOADGC/" + usernameLabel.Text + "/" + currentchat); //LOADGC/USER/GC/CURRENGC
            await client.GetStream().WriteAsync(data, 0, data.Length);

            byte[] buffer = new byte[4096];
            int readdata = await client.GetStream().ReadAsync(buffer, 0, buffer.Length);
            string answear = Encoding.UTF8.GetString(buffer, 0, readdata);
            chatBox.Text = answear;
        }

        private void themeButton_Click(object sender, EventArgs e)
        {
            theme+=1;
            if (theme > 2)
            {
                theme = 1;
            }

            if (theme == 1)
            {
                this.BackColor = color1Back;
                chatLabel.BackColor = color1Back;
                usernameLabel.BackColor = color1Back;
                contactsLabel.BackColor = color1Back;
                contactsPanel.BackColor = color1Back;


                chatLabel.ForeColor = color1Text;
                usernameLabel.ForeColor = color1Text;
                contactsLabel.ForeColor = color1Text;

                themeButton.ForeColor = color1Text;
                connectButton.ForeColor = color1Text;
                addContact.ForeColor = color1Text;
                addGroup.ForeColor = color1Text;
                messageSend.ForeColor = color1Text;

                chatBox.ForeColor = color1Text;
                messageBox.ForeColor = color1Text;
                addContactBox.ForeColor = color1Text;
                addGroupBox.ForeColor = color1Text;

                themeButton.FlatStyle = FlatStyle.Flat;
                themeButton.FlatAppearance.BorderSize = 0;
                connectButton.FlatStyle = FlatStyle.Flat;
                connectButton.FlatAppearance.BorderSize = 0;
                addContact.FlatStyle = FlatStyle.Flat;
                addContact.FlatAppearance.BorderSize = 0;
                addGroup.FlatStyle = FlatStyle.Flat;
                addGroup.FlatAppearance.BorderSize = 0;
                messageSend.FlatStyle = FlatStyle.Flat;
                messageSend.FlatAppearance.BorderSize = 0;

                themeButton.BackColor = color1But;
                connectButton.BackColor = color1But;
                addContact.BackColor = color1But;
                addGroup.BackColor = color1But;
                messageSend.BackColor = color1But;

                chatBox.BorderStyle = BorderStyle.None;
                messageBox.BorderStyle = BorderStyle.None;
                addContactBox.BorderStyle = BorderStyle.None;
                addGroupBox.BorderStyle = BorderStyle.None;

                chatBox.BackColor = color1Inp;
                messageBox.BackColor = color1Inp;
                addContactBox.BackColor = color1Inp;
                addGroupBox.BackColor = color1Inp;
            }
            else if (theme == 2)
            {
                this.BackColor = color2Back;
                chatLabel.BackColor = color2Back;
                usernameLabel.BackColor = color2Back;
                contactsLabel.BackColor = color2Back;
                contactsPanel.BackColor = color2Back;
                chatLabel.ForeColor = color2Text;
                usernameLabel.ForeColor = color2Text;
                contactsLabel.ForeColor = color2Text;
                themeButton.ForeColor = color2Text;
                connectButton.ForeColor = color2Text;
                addContact.ForeColor = color2Text;
                addGroup.ForeColor = color2Text;
                messageSend.ForeColor = color2Text;
                chatBox.ForeColor = color2Text;
                messageBox.ForeColor = color2Text;
                addContactBox.ForeColor = color2Text;
                addGroupBox.ForeColor = color2Text;
                themeButton.BackColor = color2But;
                connectButton.BackColor = color2But;
                addContact.BackColor = color2But;
                addGroup.BackColor = color2But;
                messageSend.BackColor = color2But;
                chatBox.BackColor = color2Inp;
                messageBox.BackColor = color2Inp;
                addContactBox.BackColor = color2Inp;
                addGroupBox.BackColor = color2Inp;
            }
        }
    }
}
