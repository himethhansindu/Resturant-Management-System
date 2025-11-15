namespace project_GAD
{
    partial class Form6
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
            this.dataGridView_admin_int = new System.Windows.Forms.DataGridView();
            this.btn_view_rate = new System.Windows.Forms.Button();
            this.btn_View_supplier = new System.Windows.Forms.Button();
            this.btn_view_stock = new System.Windows.Forms.Button();
            this.linkLabel_splier_f = new System.Windows.Forms.LinkLabel();
            this.linkLabel_stck_f = new System.Windows.Forms.LinkLabel();
            this.linkLabel_item_f = new System.Windows.Forms.LinkLabel();
            this.linkLabel_menu = new System.Windows.Forms.LinkLabel();
            this.button1 = new System.Windows.Forms.Button();
            this.btn_back_ali = new System.Windows.Forms.Button();
            this.btn_print = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_admin_int)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(290, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(257, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Admin Login Inteface";
            // 
            // dataGridView_admin_int
            // 
            this.dataGridView_admin_int.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_admin_int.Location = new System.Drawing.Point(331, 61);
            this.dataGridView_admin_int.Name = "dataGridView_admin_int";
            this.dataGridView_admin_int.RowHeadersWidth = 51;
            this.dataGridView_admin_int.RowTemplate.Height = 24;
            this.dataGridView_admin_int.Size = new System.Drawing.Size(545, 450);
            this.dataGridView_admin_int.TabIndex = 1;
            // 
            // btn_view_rate
            // 
            this.btn_view_rate.BackColor = System.Drawing.Color.LightBlue;
            this.btn_view_rate.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_view_rate.Location = new System.Drawing.Point(12, 51);
            this.btn_view_rate.Name = "btn_view_rate";
            this.btn_view_rate.Size = new System.Drawing.Size(173, 56);
            this.btn_view_rate.TabIndex = 2;
            this.btn_view_rate.Text = "View Rate";
            this.btn_view_rate.UseVisualStyleBackColor = false;
            this.btn_view_rate.Click += new System.EventHandler(this.btn_view_rate_Click);
            // 
            // btn_View_supplier
            // 
            this.btn_View_supplier.BackColor = System.Drawing.Color.DarkKhaki;
            this.btn_View_supplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_View_supplier.Location = new System.Drawing.Point(12, 113);
            this.btn_View_supplier.Name = "btn_View_supplier";
            this.btn_View_supplier.Size = new System.Drawing.Size(238, 61);
            this.btn_View_supplier.TabIndex = 3;
            this.btn_View_supplier.Text = "View Supplier";
            this.btn_View_supplier.UseVisualStyleBackColor = false;
            this.btn_View_supplier.Click += new System.EventHandler(this.btn_View_supplier_Click);
            // 
            // btn_view_stock
            // 
            this.btn_view_stock.BackColor = System.Drawing.Color.Goldenrod;
            this.btn_view_stock.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_view_stock.Location = new System.Drawing.Point(11, 180);
            this.btn_view_stock.Name = "btn_view_stock";
            this.btn_view_stock.Size = new System.Drawing.Size(173, 56);
            this.btn_view_stock.TabIndex = 4;
            this.btn_view_stock.Text = "View Stock";
            this.btn_view_stock.UseVisualStyleBackColor = false;
            this.btn_view_stock.Click += new System.EventHandler(this.btn_view_stock_Click);
            // 
            // linkLabel_splier_f
            // 
            this.linkLabel_splier_f.AutoSize = true;
            this.linkLabel_splier_f.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel_splier_f.Location = new System.Drawing.Point(38, 318);
            this.linkLabel_splier_f.Name = "linkLabel_splier_f";
            this.linkLabel_splier_f.Size = new System.Drawing.Size(180, 29);
            this.linkLabel_splier_f.TabIndex = 5;
            this.linkLabel_splier_f.TabStop = true;
            this.linkLabel_splier_f.Text = "Supplier Form";
            this.linkLabel_splier_f.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel_splier_f_LinkClicked);
            // 
            // linkLabel_stck_f
            // 
            this.linkLabel_stck_f.AutoSize = true;
            this.linkLabel_stck_f.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel_stck_f.Location = new System.Drawing.Point(38, 373);
            this.linkLabel_stck_f.Name = "linkLabel_stck_f";
            this.linkLabel_stck_f.Size = new System.Drawing.Size(146, 29);
            this.linkLabel_stck_f.TabIndex = 6;
            this.linkLabel_stck_f.TabStop = true;
            this.linkLabel_stck_f.Text = "Stock Form";
            this.linkLabel_stck_f.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel_stck_f_LinkClicked);
            // 
            // linkLabel_item_f
            // 
            this.linkLabel_item_f.AutoSize = true;
            this.linkLabel_item_f.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel_item_f.Location = new System.Drawing.Point(38, 423);
            this.linkLabel_item_f.Name = "linkLabel_item_f";
            this.linkLabel_item_f.Size = new System.Drawing.Size(131, 29);
            this.linkLabel_item_f.TabIndex = 7;
            this.linkLabel_item_f.TabStop = true;
            this.linkLabel_item_f.Text = "Item Form";
            this.linkLabel_item_f.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel_item_f_LinkClicked);
            // 
            // linkLabel_menu
            // 
            this.linkLabel_menu.AutoSize = true;
            this.linkLabel_menu.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel_menu.Location = new System.Drawing.Point(38, 468);
            this.linkLabel_menu.Name = "linkLabel_menu";
            this.linkLabel_menu.Size = new System.Drawing.Size(77, 29);
            this.linkLabel_menu.TabIndex = 8;
            this.linkLabel_menu.TabStop = true;
            this.linkLabel_menu.Text = "Menu";
            this.linkLabel_menu.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel_menu_LinkClicked);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.SaddleBrown;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(12, 242);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(104, 51);
            this.button1.TabIndex = 9;
            this.button1.Text = "EXIT";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_back_ali
            // 
            this.btn_back_ali.BackColor = System.Drawing.Color.OrangeRed;
            this.btn_back_ali.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_back_ali.Location = new System.Drawing.Point(122, 242);
            this.btn_back_ali.Name = "btn_back_ali";
            this.btn_back_ali.Size = new System.Drawing.Size(104, 51);
            this.btn_back_ali.TabIndex = 10;
            this.btn_back_ali.Text = "BACK";
            this.btn_back_ali.UseVisualStyleBackColor = false;
            this.btn_back_ali.Click += new System.EventHandler(this.btn_back_ali_Click);
            // 
            // btn_print
            // 
            this.btn_print.BackColor = System.Drawing.Color.GreenYellow;
            this.btn_print.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_print.Location = new System.Drawing.Point(190, 180);
            this.btn_print.Name = "btn_print";
            this.btn_print.Size = new System.Drawing.Size(104, 51);
            this.btn_print.TabIndex = 11;
            this.btn_print.Text = "Print";
            this.btn_print.UseVisualStyleBackColor = false;
            this.btn_print.Click += new System.EventHandler(this.btn_print_Click);
            // 
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::project_GAD.Properties.Resources.ai_generated_cutlery_setting_on_a_restaurant_table_advertising_foodgraphy_photo;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(888, 536);
            this.Controls.Add(this.btn_print);
            this.Controls.Add(this.btn_back_ali);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.linkLabel_menu);
            this.Controls.Add(this.linkLabel_item_f);
            this.Controls.Add(this.linkLabel_stck_f);
            this.Controls.Add(this.linkLabel_splier_f);
            this.Controls.Add(this.btn_view_stock);
            this.Controls.Add(this.btn_View_supplier);
            this.Controls.Add(this.btn_view_rate);
            this.Controls.Add(this.dataGridView_admin_int);
            this.Controls.Add(this.label1);
            this.Name = "Form6";
            this.StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultBounds;
            this.Text = "Admin Login Interface";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_admin_int)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView_admin_int;
        private System.Windows.Forms.Button btn_view_rate;
        private System.Windows.Forms.Button btn_View_supplier;
        private System.Windows.Forms.Button btn_view_stock;
        private System.Windows.Forms.LinkLabel linkLabel_splier_f;
        private System.Windows.Forms.LinkLabel linkLabel_stck_f;
        private System.Windows.Forms.LinkLabel linkLabel_item_f;
        private System.Windows.Forms.LinkLabel linkLabel_menu;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btn_back_ali;
        private System.Windows.Forms.Button btn_print;
    }
}