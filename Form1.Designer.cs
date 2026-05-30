namespace FinalNetworking
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            messageBox = new TextBox();
            chatBox = new TextBox();
            messageSend = new Button();
            chatLabel = new Label();
            contactsPanel = new FlowLayoutPanel();
            contactsLabel = new Label();
            usernameLabel = new Label();
            addContact = new Button();
            addGroup = new Button();
            addContactBox = new TextBox();
            addGroupBox = new TextBox();
            connectButton = new Button();
            themeButton = new Button();
            SuspendLayout();
            // 
            // messageBox
            // 
            messageBox.Location = new Point(464, 465);
            messageBox.Multiline = true;
            messageBox.Name = "messageBox";
            messageBox.PlaceholderText = "input user/password in this format to login in or sign up then hit the Send button | also a message field";
            messageBox.ScrollBars = ScrollBars.Vertical;
            messageBox.Size = new Size(885, 50);
            messageBox.TabIndex = 1;
            // 
            // chatBox
            // 
            chatBox.Enabled = false;
            chatBox.Location = new Point(388, 33);
            chatBox.Multiline = true;
            chatBox.Name = "chatBox";
            chatBox.PlaceholderText = "--- welcome ---";
            chatBox.ReadOnly = true;
            chatBox.ScrollBars = ScrollBars.Vertical;
            chatBox.Size = new Size(961, 426);
            chatBox.TabIndex = 0;
            // 
            // messageSend
            // 
            messageSend.Location = new Point(388, 465);
            messageSend.Name = "messageSend";
            messageSend.Size = new Size(70, 50);
            messageSend.TabIndex = 2;
            messageSend.Text = "Send";
            messageSend.UseVisualStyleBackColor = true;
            messageSend.Click += messageSend_Click;
            // 
            // chatLabel
            // 
            chatLabel.AutoSize = true;
            chatLabel.Font = new Font("Segoe UI", 12F);
            chatLabel.Location = new Point(388, 2);
            chatLabel.Name = "chatLabel";
            chatLabel.Size = new Size(95, 28);
            chatLabel.TabIndex = 3;
            chatLabel.Text = "chatLabel";
            // 
            // contactsPanel
            // 
            contactsPanel.AutoScroll = true;
            contactsPanel.Enabled = false;
            contactsPanel.FlowDirection = FlowDirection.TopDown;
            contactsPanel.Location = new Point(12, 33);
            contactsPanel.Name = "contactsPanel";
            contactsPanel.Size = new Size(370, 363);
            contactsPanel.TabIndex = 4;
            contactsPanel.WrapContents = false;
            // 
            // contactsLabel
            // 
            contactsLabel.AutoSize = true;
            contactsLabel.Font = new Font("Segoe UI", 12F);
            contactsLabel.Location = new Point(12, 2);
            contactsLabel.Name = "contactsLabel";
            contactsLabel.Size = new Size(88, 28);
            contactsLabel.TabIndex = 5;
            contactsLabel.Text = "Contacts";
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.Font = new Font("Segoe UI", 12F);
            usernameLabel.Location = new Point(1158, 2);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.RightToLeft = RightToLeft.No;
            usernameLabel.Size = new Size(96, 28);
            usernameLabel.TabIndex = 6;
            usernameLabel.Text = "username";
            // 
            // addContact
            // 
            addContact.Enabled = false;
            addContact.Location = new Point(12, 402);
            addContact.Name = "addContact";
            addContact.Size = new Size(70, 50);
            addContact.TabIndex = 7;
            addContact.Text = "Add contact";
            addContact.UseVisualStyleBackColor = true;
            addContact.Click += addContact_Click;
            // 
            // addGroup
            // 
            addGroup.Enabled = false;
            addGroup.Location = new Point(12, 460);
            addGroup.Name = "addGroup";
            addGroup.Size = new Size(70, 50);
            addGroup.TabIndex = 8;
            addGroup.Text = "Create group";
            addGroup.UseVisualStyleBackColor = true;
            addGroup.Click += addGroup_Click;
            // 
            // addContactBox
            // 
            addContactBox.Location = new Point(88, 414);
            addContactBox.Name = "addContactBox";
            addContactBox.PlaceholderText = "user of the person to chat with";
            addContactBox.Size = new Size(294, 27);
            addContactBox.TabIndex = 9;
            // 
            // addGroupBox
            // 
            addGroupBox.Location = new Point(88, 460);
            addGroupBox.Multiline = true;
            addGroupBox.Name = "addGroupBox";
            addGroupBox.PlaceholderText = "in user/user/user/GCname format";
            addGroupBox.Size = new Size(294, 50);
            addGroupBox.TabIndex = 10;
            // 
            // connectButton
            // 
            connectButton.Location = new Point(288, 2);
            connectButton.Name = "connectButton";
            connectButton.Size = new Size(94, 28);
            connectButton.TabIndex = 11;
            connectButton.Text = "Connect";
            connectButton.UseVisualStyleBackColor = true;
            connectButton.Click += connectButton_Click;
            // 
            // themeButton
            // 
            themeButton.Location = new Point(188, 2);
            themeButton.Name = "themeButton";
            themeButton.Size = new Size(94, 28);
            themeButton.TabIndex = 12;
            themeButton.Text = "Theme";
            themeButton.UseVisualStyleBackColor = true;
            themeButton.Click += themeButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1361, 522);
            Controls.Add(themeButton);
            Controls.Add(connectButton);
            Controls.Add(addGroupBox);
            Controls.Add(addContactBox);
            Controls.Add(addGroup);
            Controls.Add(addContact);
            Controls.Add(usernameLabel);
            Controls.Add(contactsLabel);
            Controls.Add(contactsPanel);
            Controls.Add(chatLabel);
            Controls.Add(messageSend);
            Controls.Add(messageBox);
            Controls.Add(chatBox);
            Name = "Form1";
            Text = "Messagecord";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox messageBox;
        private TextBox chatBox;
        private Button messageSend;
        private Label chatLabel;
        private FlowLayoutPanel contactsPanel;
        private Label contactsLabel;
        private Label usernameLabel;
        private Button addContact;
        private Button addGroup;
        private TextBox addContactBox;
        private TextBox addGroupBox;
        private Button connectButton;
        private Button themeButton;
    }
}
