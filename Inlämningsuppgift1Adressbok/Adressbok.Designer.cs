namespace Inlämningsuppgift1Adressbok
{
    partial class Adressbok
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
            lstAdresses = new ListBox();
            btnDelete = new Button();
            txtTelephone = new TextBox();
            txtFirstName = new TextBox();
            txtStreet = new TextBox();
            txtLastName = new TextBox();
            txtCity = new TextBox();
            txtEmail = new TextBox();
            txtZip = new TextBox();
            btnUpdate = new Button();
            btnSave = new Button();
            lblName = new Label();
            lblLastName = new Label();
            lblStreet = new Label();
            lblZipCode = new Label();
            lblCity = new Label();
            lblTelephone = new Label();
            lblEmail = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            SuspendLayout();
            // 
            // lstAdresses
            // 
            lstAdresses.FormattingEnabled = true;
            lstAdresses.Location = new Point(374, 133);
            lstAdresses.Name = "lstAdresses";
            lstAdresses.Size = new Size(859, 429);
            lstAdresses.TabIndex = 0;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(1121, 589);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 40);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Radera";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(28, 451);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(275, 31);
            txtTelephone.TabIndex = 2;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(28, 71);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(275, 31);
            txtFirstName.TabIndex = 3;
            // 
            // txtStreet
            // 
            txtStreet.Location = new Point(28, 220);
            txtStreet.Name = "txtStreet";
            txtStreet.Size = new Size(275, 31);
            txtStreet.TabIndex = 4;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(28, 143);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(275, 31);
            txtLastName.TabIndex = 5;
            // 
            // txtCity
            // 
            txtCity.Location = new Point(28, 369);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(275, 31);
            txtCity.TabIndex = 6;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(28, 531);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(275, 31);
            txtEmail.TabIndex = 7;
            // 
            // txtZip
            // 
            txtZip.Location = new Point(28, 294);
            txtZip.Name = "txtZip";
            txtZip.Size = new Size(275, 31);
            txtZip.TabIndex = 8;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(966, 589);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(129, 40);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Uppdatera";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(191, 589);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 40);
            btnSave.TabIndex = 10;
            btnSave.Text = "Spara";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(28, 43);
            lblName.Name = "lblName";
            lblName.Size = new Size(83, 25);
            lblName.TabIndex = 11;
            lblName.Text = "Förnamn";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(28, 114);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(93, 25);
            lblLastName.TabIndex = 12;
            lblLastName.Text = "Efternamn";
            // 
            // lblStreet
            // 
            lblStreet.AutoSize = true;
            lblStreet.Location = new Point(28, 192);
            lblStreet.Name = "lblStreet";
            lblStreet.Size = new Size(100, 25);
            lblStreet.TabIndex = 13;
            lblStreet.Text = "Gatuadress";
            // 
            // lblZipCode
            // 
            lblZipCode.AutoSize = true;
            lblZipCode.Location = new Point(28, 266);
            lblZipCode.Name = "lblZipCode";
            lblZipCode.Size = new Size(113, 25);
            lblZipCode.TabIndex = 14;
            lblZipCode.Text = "Postnummer";
            // 
            // lblCity
            // 
            lblCity.AutoSize = true;
            lblCity.Location = new Point(28, 341);
            lblCity.Name = "lblCity";
            lblCity.Size = new Size(69, 25);
            lblCity.TabIndex = 15;
            lblCity.Text = "Postort";
            // 
            // lblTelephone
            // 
            lblTelephone.AutoSize = true;
            lblTelephone.Location = new Point(29, 419);
            lblTelephone.Name = "lblTelephone";
            lblTelephone.Size = new Size(68, 25);
            lblTelephone.TabIndex = 16;
            lblTelephone.Text = "Telefon";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(29, 503);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 25);
            lblEmail.TabIndex = 17;
            lblEmail.Text = "Email";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(374, 70);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(721, 31);
            txtSearch.TabIndex = 18;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(1121, 65);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 40);
            btnSearch.TabIndex = 19;
            btnSearch.Text = "Sök";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // Adressbok
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1263, 662);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblEmail);
            Controls.Add(lblTelephone);
            Controls.Add(lblCity);
            Controls.Add(lblZipCode);
            Controls.Add(lblStreet);
            Controls.Add(lblLastName);
            Controls.Add(lblName);
            Controls.Add(btnSave);
            Controls.Add(btnUpdate);
            Controls.Add(txtZip);
            Controls.Add(txtEmail);
            Controls.Add(txtCity);
            Controls.Add(txtLastName);
            Controls.Add(txtStreet);
            Controls.Add(txtFirstName);
            Controls.Add(txtTelephone);
            Controls.Add(btnDelete);
            Controls.Add(lstAdresses);
            Name = "Adressbok";
            Text = "Adressbok";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstAdresses;
        private Button btnDelete;
        private TextBox txtTelephone;
        private TextBox txtFirstName;
        private TextBox txtStreet;
        private TextBox txtLastName;
        private TextBox txtCity;
        private TextBox txtEmail;
        private TextBox txtZip;
        private Button btnUpdate;
        private Button btnSave;
        private Label lblName;
        private Label lblLastName;
        private Label lblStreet;
        private Label lblZipCode;
        private Label lblCity;
        private Label lblTelephone;
        private Label lblEmail;
        private TextBox txtSearch;
        private Button btnSearch;
    }
}
