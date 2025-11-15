namespace project_GAD
{
    partial class Form5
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
            this.dgv_ul_interface = new System.Windows.Forms.DataGridView();
            this.btn_menu = new System.Windows.Forms.Button();
            this.btn_back = new System.Windows.Forms.Button();
            this.linkLabel_rate = new System.Windows.Forms.LinkLabel();
            this.linkLabel_order = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_ul_interface)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(250, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(248, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "User Login Interface";
            // 
            // dgv_ul_interface
            // 
            this.dgv_ul_interface.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_ul_interface.Location = new System.Drawing.Point(215, 68);
            this.dgv_ul_interface.Name = "dgv_ul_interface";
            this.dgv_ul_interface.RowHeadersWidth = 51;
            this.dgv_ul_interface.RowTemplate.Height = 24;
            this.dgv_ul_interface.Size = new System.Drawing.Size(628, 409);
            this.dgv_ul_interface.TabIndex = 1;
            // 
            // btn_menu
            // 
            this.btn_menu.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_menu.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_menu.Location = new System.Drawing.Point(56, 80);
            this.btn_menu.Name = "btn_menu";
            this.btn_menu.Size = new System.Drawing.Size(133, 77);
            this.btn_menu.TabIndex = 2;
            this.btn_menu.Text = "MENU";
            this.btn_menu.UseVisualStyleBackColor = false;
            this.btn_menu.Click += new System.EventHandler(this.btn_menu_Click);
            // 
            // btn_back
            // 
            this.btn_back.BackColor = System.Drawing.Color.IndianRed;
            this.btn_back.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_back.Location = new System.Drawing.Point(56, 186);
            this.btn_back.Name = "btn_back";
            this.btn_back.Size = new System.Drawing.Size(90, 68);
            this.btn_back.TabIndex = 3;
            this.btn_back.Text = "Back";
            this.btn_back.UseVisualStyleBackColor = false;
            this.btn_back.Click += new System.EventHandler(this.btn_back_Click);
            // 
            // linkLabel_rate
            // 
            this.linkLabel_rate.AutoSize = true;
            this.linkLabel_rate.BackColor = System.Drawing.SystemColors.ControlLight;
            this.linkLabel_rate.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel_rate.Location = new System.Drawing.Point(36, 375);
            this.linkLabel_rate.Name = "linkLabel_rate";
            this.linkLabel_rate.Size = new System.Drawing.Size(112, 29);
            this.linkLabel_rate.TabIndex = 4;
            this.linkLabel_rate.TabStop = true;
            this.linkLabel_rate.Text = "Add Rate";
            this.linkLabel_rate.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel_rate_LinkClicked);
            // 
            // linkLabel_order
            // 
            this.linkLabel_order.AutoSize = true;
            this.linkLabel_order.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel_order.Location = new System.Drawing.Point(36, 419);
            this.linkLabel_order.Name = "linkLabel_order";
            this.linkLabel_order.Size = new System.Drawing.Size(143, 29);
            this.linkLabel_order.TabIndex = 5;
            this.linkLabel_order.TabStop = true;
            this.linkLabel_order.Text = "Place Order";
            this.linkLabel_order.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel_order_LinkClicked);
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::project_GAD.Properties.Resources.res2;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(872, 538);
            this.Controls.Add(this.linkLabel_order);
            this.Controls.Add(this.linkLabel_rate);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.btn_menu);
            this.Controls.Add(this.dgv_ul_interface);
            this.Controls.Add(this.label1);
            this.Name = "Form5";
            this.StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultBounds;
            this.Text = "User Login Interface";
            ((System.ComponentModel.ISupportInitialize)(this.dgv_ul_interface)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgv_ul_interface;
        private System.Windows.Forms.Button btn_menu;
        private System.Windows.Forms.Button btn_back;
        private System.Windows.Forms.LinkLabel linkLabel_rate;
        private System.Windows.Forms.LinkLabel linkLabel_order;
    }
}