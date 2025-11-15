namespace project_GAD
{
    partial class Form9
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
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_itemcode_stock = new System.Windows.Forms.TextBox();
            this.txt_quant_stock = new System.Windows.Forms.TextBox();
            this.monthCalendar_stock = new System.Windows.Forms.MonthCalendar();
            this.dataGridView_stock = new System.Windows.Forms.DataGridView();
            this.btn_add_stock = new System.Windows.Forms.Button();
            this.btn_load_stock = new System.Windows.Forms.Button();
            this.btn_next_stock = new System.Windows.Forms.Button();
            this.btn_prev_stock = new System.Windows.Forms.Button();
            this.btn_load_gridview_stock = new System.Windows.Forms.Button();
            this.btn_remove_stock = new System.Windows.Forms.Button();
            this.btn_bck9 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_stock)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(199, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Stock ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(25, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "Item Code";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(25, 124);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "Quantity";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(25, 175);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 29);
            this.label4.TabIndex = 3;
            this.label4.Text = "Date";
            // 
            // txt_itemcode_stock
            // 
            this.txt_itemcode_stock.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_itemcode_stock.Location = new System.Drawing.Point(167, 58);
            this.txt_itemcode_stock.Name = "txt_itemcode_stock";
            this.txt_itemcode_stock.Size = new System.Drawing.Size(178, 34);
            this.txt_itemcode_stock.TabIndex = 4;
            // 
            // txt_quant_stock
            // 
            this.txt_quant_stock.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_quant_stock.Location = new System.Drawing.Point(167, 124);
            this.txt_quant_stock.Name = "txt_quant_stock";
            this.txt_quant_stock.Size = new System.Drawing.Size(178, 34);
            this.txt_quant_stock.TabIndex = 5;
            this.txt_quant_stock.TextChanged += new System.EventHandler(this.txt_quant_stock_TextChanged);
            // 
            // monthCalendar_stock
            // 
            this.monthCalendar_stock.Location = new System.Drawing.Point(30, 213);
            this.monthCalendar_stock.Name = "monthCalendar_stock";
            this.monthCalendar_stock.TabIndex = 6;
            // 
            // dataGridView_stock
            // 
            this.dataGridView_stock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_stock.Location = new System.Drawing.Point(395, 12);
            this.dataGridView_stock.Name = "dataGridView_stock";
            this.dataGridView_stock.RowHeadersWidth = 51;
            this.dataGridView_stock.RowTemplate.Height = 24;
            this.dataGridView_stock.Size = new System.Drawing.Size(380, 360);
            this.dataGridView_stock.TabIndex = 7;
            // 
            // btn_add_stock
            // 
            this.btn_add_stock.BackColor = System.Drawing.Color.YellowGreen;
            this.btn_add_stock.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add_stock.Location = new System.Drawing.Point(204, 432);
            this.btn_add_stock.Name = "btn_add_stock";
            this.btn_add_stock.Size = new System.Drawing.Size(75, 38);
            this.btn_add_stock.TabIndex = 8;
            this.btn_add_stock.Text = "ADD";
            this.btn_add_stock.UseVisualStyleBackColor = false;
            this.btn_add_stock.Click += new System.EventHandler(this.btn_add_stock_Click);
            // 
            // btn_load_stock
            // 
            this.btn_load_stock.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_load_stock.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_load_stock.Location = new System.Drawing.Point(340, 388);
            this.btn_load_stock.Name = "btn_load_stock";
            this.btn_load_stock.Size = new System.Drawing.Size(122, 38);
            this.btn_load_stock.TabIndex = 9;
            this.btn_load_stock.Text = "LOAD";
            this.btn_load_stock.UseVisualStyleBackColor = false;
            this.btn_load_stock.Click += new System.EventHandler(this.btn_load_stock_Click);
            // 
            // btn_next_stock
            // 
            this.btn_next_stock.BackColor = System.Drawing.Color.PeachPuff;
            this.btn_next_stock.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_next_stock.Location = new System.Drawing.Point(487, 434);
            this.btn_next_stock.Name = "btn_next_stock";
            this.btn_next_stock.Size = new System.Drawing.Size(115, 38);
            this.btn_next_stock.TabIndex = 10;
            this.btn_next_stock.Text = "NEXT";
            this.btn_next_stock.UseVisualStyleBackColor = false;
            this.btn_next_stock.Click += new System.EventHandler(this.btn_next_stock_Click);
            // 
            // btn_prev_stock
            // 
            this.btn_prev_stock.BackColor = System.Drawing.Color.PeachPuff;
            this.btn_prev_stock.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_prev_stock.Location = new System.Drawing.Point(614, 432);
            this.btn_prev_stock.Name = "btn_prev_stock";
            this.btn_prev_stock.Size = new System.Drawing.Size(174, 38);
            this.btn_prev_stock.TabIndex = 11;
            this.btn_prev_stock.Text = "PREVIOUS";
            this.btn_prev_stock.UseVisualStyleBackColor = false;
            this.btn_prev_stock.Click += new System.EventHandler(this.btn_prev_stock_Click);
            // 
            // btn_load_gridview_stock
            // 
            this.btn_load_gridview_stock.BackColor = System.Drawing.SystemColors.Info;
            this.btn_load_gridview_stock.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_load_gridview_stock.Location = new System.Drawing.Point(285, 432);
            this.btn_load_gridview_stock.Name = "btn_load_gridview_stock";
            this.btn_load_gridview_stock.Size = new System.Drawing.Size(196, 38);
            this.btn_load_gridview_stock.TabIndex = 12;
            this.btn_load_gridview_stock.Text = "LOAD DGV";
            this.btn_load_gridview_stock.UseVisualStyleBackColor = false;
            this.btn_load_gridview_stock.Click += new System.EventHandler(this.btn_load_gridview_stock_Click);
            // 
            // btn_remove_stock
            // 
            this.btn_remove_stock.BackColor = System.Drawing.Color.SaddleBrown;
            this.btn_remove_stock.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_remove_stock.Location = new System.Drawing.Point(468, 390);
            this.btn_remove_stock.Name = "btn_remove_stock";
            this.btn_remove_stock.Size = new System.Drawing.Size(120, 34);
            this.btn_remove_stock.TabIndex = 13;
            this.btn_remove_stock.Text = "REMOVE";
            this.btn_remove_stock.UseVisualStyleBackColor = false;
            this.btn_remove_stock.Click += new System.EventHandler(this.btn_remove_stock_Click);
            // 
            // btn_bck9
            // 
            this.btn_bck9.BackColor = System.Drawing.Color.OrangeRed;
            this.btn_bck9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_bck9.Location = new System.Drawing.Point(594, 388);
            this.btn_bck9.Name = "btn_bck9";
            this.btn_bck9.Size = new System.Drawing.Size(115, 36);
            this.btn_bck9.TabIndex = 14;
            this.btn_bck9.Text = "BACK";
            this.btn_bck9.UseVisualStyleBackColor = false;
            this.btn_bck9.Click += new System.EventHandler(this.btn_bck9_Click);
            // 
            // Form9
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::project_GAD.Properties.Resources.ai_generated_cutlery_setting_on_a_restaurant_table_advertising_foodgraphy_photo;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 484);
            this.Controls.Add(this.btn_bck9);
            this.Controls.Add(this.btn_remove_stock);
            this.Controls.Add(this.btn_load_gridview_stock);
            this.Controls.Add(this.btn_prev_stock);
            this.Controls.Add(this.btn_next_stock);
            this.Controls.Add(this.btn_load_stock);
            this.Controls.Add(this.btn_add_stock);
            this.Controls.Add(this.dataGridView_stock);
            this.Controls.Add(this.monthCalendar_stock);
            this.Controls.Add(this.txt_quant_stock);
            this.Controls.Add(this.txt_itemcode_stock);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form9";
            this.StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultBounds;
            this.Text = "Stocks ";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_stock)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_itemcode_stock;
        private System.Windows.Forms.TextBox txt_quant_stock;
        private System.Windows.Forms.MonthCalendar monthCalendar_stock;
        private System.Windows.Forms.DataGridView dataGridView_stock;
        private System.Windows.Forms.Button btn_add_stock;
        private System.Windows.Forms.Button btn_load_stock;
        private System.Windows.Forms.Button btn_next_stock;
        private System.Windows.Forms.Button btn_prev_stock;
        private System.Windows.Forms.Button btn_load_gridview_stock;
        private System.Windows.Forms.Button btn_remove_stock;
        private System.Windows.Forms.Button btn_bck9;
    }
}