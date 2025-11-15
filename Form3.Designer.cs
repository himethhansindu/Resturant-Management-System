namespace project_GAD
{
    partial class Form3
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
            this.txt_admin_id = new System.Windows.Forms.TextBox();
            this.txt_pw_admin = new System.Windows.Forms.TextBox();
            this.btn_login_admin = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_back_admin = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(86, 105);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Admin ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(86, 199);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "Passward";
            // 
            // txt_admin_id
            // 
            this.txt_admin_id.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_admin_id.Location = new System.Drawing.Point(271, 100);
            this.txt_admin_id.Name = "txt_admin_id";
            this.txt_admin_id.Size = new System.Drawing.Size(233, 34);
            this.txt_admin_id.TabIndex = 2;
            // 
            // txt_pw_admin
            // 
            this.txt_pw_admin.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_pw_admin.Location = new System.Drawing.Point(271, 199);
            this.txt_pw_admin.Name = "txt_pw_admin";
            this.txt_pw_admin.PasswordChar = '#';
            this.txt_pw_admin.Size = new System.Drawing.Size(233, 34);
            this.txt_pw_admin.TabIndex = 3;
            // 
            // btn_login_admin
            // 
            this.btn_login_admin.BackColor = System.Drawing.Color.YellowGreen;
            this.btn_login_admin.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_login_admin.Location = new System.Drawing.Point(190, 274);
            this.btn_login_admin.Name = "btn_login_admin";
            this.btn_login_admin.Size = new System.Drawing.Size(146, 84);
            this.btn_login_admin.TabIndex = 4;
            this.btn_login_admin.Text = "Login";
            this.btn_login_admin.UseVisualStyleBackColor = false;
            this.btn_login_admin.Click += new System.EventHandler(this.btn_login_admin_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(233, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(184, 32);
            this.label3.TabIndex = 5;
            this.label3.Text = "Admin Login";
            // 
            // btn_back_admin
            // 
            this.btn_back_admin.BackColor = System.Drawing.Color.OrangeRed;
            this.btn_back_admin.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_back_admin.Location = new System.Drawing.Point(358, 274);
            this.btn_back_admin.Name = "btn_back_admin";
            this.btn_back_admin.Size = new System.Drawing.Size(146, 84);
            this.btn_back_admin.TabIndex = 6;
            this.btn_back_admin.Text = "Back";
            this.btn_back_admin.UseVisualStyleBackColor = false;
            this.btn_back_admin.Click += new System.EventHandler(this.btn_back_admin_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::project_GAD.Properties.Resources.ai_generated_cutlery_setting_on_a_restaurant_table_advertising_foodgraphy_photo;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(692, 450);
            this.Controls.Add(this.btn_back_admin);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btn_login_admin);
            this.Controls.Add(this.txt_pw_admin);
            this.Controls.Add(this.txt_admin_id);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultBounds;
            this.Text = "Admin Login";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_admin_id;
        private System.Windows.Forms.TextBox txt_pw_admin;
        private System.Windows.Forms.Button btn_login_admin;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_back_admin;
    }
}