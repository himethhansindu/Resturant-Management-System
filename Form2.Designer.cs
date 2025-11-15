namespace project_GAD
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_un = new System.Windows.Forms.TextBox();
            this.txt_pw_user_login = new System.Windows.Forms.TextBox();
            this.btn_login_user = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_back_user = new System.Windows.Forms.Button();
            this.linkLabel_reg_ul = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(84, 107);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "User Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.Info;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(84, 192);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 29);
            this.label2.TabIndex = 2;
            this.label2.Text = "Passward";
            // 
            // txt_un
            // 
            this.txt_un.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_un.Location = new System.Drawing.Point(274, 107);
            this.txt_un.Name = "txt_un";
            this.txt_un.Size = new System.Drawing.Size(270, 34);
            this.txt_un.TabIndex = 3;
            // 
            // txt_pw_user_login
            // 
            this.txt_pw_user_login.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_pw_user_login.Location = new System.Drawing.Point(274, 192);
            this.txt_pw_user_login.Name = "txt_pw_user_login";
            this.txt_pw_user_login.PasswordChar = '#';
            this.txt_pw_user_login.Size = new System.Drawing.Size(270, 34);
            this.txt_pw_user_login.TabIndex = 4;
            // 
            // btn_login_user
            // 
            this.btn_login_user.BackColor = System.Drawing.Color.YellowGreen;
            this.btn_login_user.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_login_user.Location = new System.Drawing.Point(89, 282);
            this.btn_login_user.Name = "btn_login_user";
            this.btn_login_user.Size = new System.Drawing.Size(153, 86);
            this.btn_login_user.TabIndex = 5;
            this.btn_login_user.Text = "Login";
            this.btn_login_user.UseVisualStyleBackColor = false;
            this.btn_login_user.Click += new System.EventHandler(this.btn_login_user_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(227, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(161, 32);
            this.label3.TabIndex = 6;
            this.label3.Text = "User Login";
            // 
            // btn_back_user
            // 
            this.btn_back_user.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_back_user.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btn_back_user.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_back_user.Location = new System.Drawing.Point(264, 282);
            this.btn_back_user.Name = "btn_back_user";
            this.btn_back_user.Size = new System.Drawing.Size(153, 86);
            this.btn_back_user.TabIndex = 7;
            this.btn_back_user.Text = "Back";
            this.btn_back_user.UseVisualStyleBackColor = false;
            this.btn_back_user.Click += new System.EventHandler(this.btn_back_user_Click);
            // 
            // linkLabel_reg_ul
            // 
            this.linkLabel_reg_ul.AutoSize = true;
            this.linkLabel_reg_ul.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel_reg_ul.Location = new System.Drawing.Point(87, 394);
            this.linkLabel_reg_ul.Name = "linkLabel_reg_ul";
            this.linkLabel_reg_ul.Size = new System.Drawing.Size(252, 29);
            this.linkLabel_reg_ul.TabIndex = 8;
            this.linkLabel_reg_ul.TabStop = true;
            this.linkLabel_reg_ul.Text = "Customer Registration";
            this.linkLabel_reg_ul.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel_reg_ul_LinkClicked);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::project_GAD.Properties.Resources.istockphoto_1334574014_612x612;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(612, 450);
            this.Controls.Add(this.linkLabel_reg_ul);
            this.Controls.Add(this.btn_back_user);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btn_login_user);
            this.Controls.Add(this.txt_pw_user_login);
            this.Controls.Add(this.txt_un);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultBounds;
            this.Text = "User Login";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_un;
        private System.Windows.Forms.TextBox txt_pw_user_login;
        private System.Windows.Forms.Button btn_login_user;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_back_user;
        private System.Windows.Forms.LinkLabel linkLabel_reg_ul;
    }
}