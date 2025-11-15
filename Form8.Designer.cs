namespace project_GAD
{
    partial class Form8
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
            this.dataGridView_item = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_item_code = new System.Windows.Forms.TextBox();
            this.txt_item_name = new System.Windows.Forms.TextBox();
            this.txt_sup_id = new System.Windows.Forms.TextBox();
            this.btn_add_item = new System.Windows.Forms.Button();
            this.btn_load_item = new System.Windows.Forms.Button();
            this.btn_remove_item = new System.Windows.Forms.Button();
            this.btn_load_gridview_item = new System.Windows.Forms.Button();
            this.btn_next_item = new System.Windows.Forms.Button();
            this.btn_prev_item = new System.Windows.Forms.Button();
            this.btn_bck8 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_item)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(331, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Item";
            // 
            // dataGridView_item
            // 
            this.dataGridView_item.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_item.Location = new System.Drawing.Point(44, 53);
            this.dataGridView_item.Name = "dataGridView_item";
            this.dataGridView_item.RowHeadersWidth = 51;
            this.dataGridView_item.RowTemplate.Height = 24;
            this.dataGridView_item.Size = new System.Drawing.Size(690, 187);
            this.dataGridView_item.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(39, 274);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 29);
            this.label2.TabIndex = 2;
            this.label2.Text = "Item Code";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(39, 330);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(130, 29);
            this.label3.TabIndex = 3;
            this.label3.Text = "Item Name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(39, 382);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(133, 29);
            this.label4.TabIndex = 4;
            this.label4.Text = "Supplier ID";
            // 
            // txt_item_code
            // 
            this.txt_item_code.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_item_code.Location = new System.Drawing.Point(235, 265);
            this.txt_item_code.Name = "txt_item_code";
            this.txt_item_code.Size = new System.Drawing.Size(191, 34);
            this.txt_item_code.TabIndex = 5;
            // 
            // txt_item_name
            // 
            this.txt_item_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_item_name.Location = new System.Drawing.Point(235, 325);
            this.txt_item_name.Name = "txt_item_name";
            this.txt_item_name.Size = new System.Drawing.Size(191, 34);
            this.txt_item_name.TabIndex = 6;
            // 
            // txt_sup_id
            // 
            this.txt_sup_id.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_sup_id.Location = new System.Drawing.Point(235, 382);
            this.txt_sup_id.Name = "txt_sup_id";
            this.txt_sup_id.Size = new System.Drawing.Size(191, 34);
            this.txt_sup_id.TabIndex = 7;
            // 
            // btn_add_item
            // 
            this.btn_add_item.BackColor = System.Drawing.Color.YellowGreen;
            this.btn_add_item.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add_item.Location = new System.Drawing.Point(432, 261);
            this.btn_add_item.Name = "btn_add_item";
            this.btn_add_item.Size = new System.Drawing.Size(115, 45);
            this.btn_add_item.TabIndex = 8;
            this.btn_add_item.Text = "ADD";
            this.btn_add_item.UseVisualStyleBackColor = false;
            this.btn_add_item.Click += new System.EventHandler(this.btn_add_item_Click);
            // 
            // btn_load_item
            // 
            this.btn_load_item.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btn_load_item.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_load_item.Location = new System.Drawing.Point(553, 261);
            this.btn_load_item.Name = "btn_load_item";
            this.btn_load_item.Size = new System.Drawing.Size(115, 45);
            this.btn_load_item.TabIndex = 9;
            this.btn_load_item.Text = "LOAD";
            this.btn_load_item.UseVisualStyleBackColor = false;
            this.btn_load_item.Click += new System.EventHandler(this.btn_load_item_Click);
            // 
            // btn_remove_item
            // 
            this.btn_remove_item.BackColor = System.Drawing.Color.SaddleBrown;
            this.btn_remove_item.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_remove_item.Location = new System.Drawing.Point(673, 261);
            this.btn_remove_item.Name = "btn_remove_item";
            this.btn_remove_item.Size = new System.Drawing.Size(115, 45);
            this.btn_remove_item.TabIndex = 10;
            this.btn_remove_item.Text = "REMOVE";
            this.btn_remove_item.UseVisualStyleBackColor = false;
            this.btn_remove_item.Click += new System.EventHandler(this.btn_remove_item_Click);
            // 
            // btn_load_gridview_item
            // 
            this.btn_load_gridview_item.BackColor = System.Drawing.Color.PeachPuff;
            this.btn_load_gridview_item.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_load_gridview_item.Location = new System.Drawing.Point(432, 312);
            this.btn_load_gridview_item.Name = "btn_load_gridview_item";
            this.btn_load_gridview_item.Size = new System.Drawing.Size(144, 45);
            this.btn_load_gridview_item.TabIndex = 11;
            this.btn_load_gridview_item.Text = "LOAD DAP";
            this.btn_load_gridview_item.UseVisualStyleBackColor = false;
            this.btn_load_gridview_item.Click += new System.EventHandler(this.btn_load_gridview_item_Click);
            // 
            // btn_next_item
            // 
            this.btn_next_item.BackColor = System.Drawing.Color.Tan;
            this.btn_next_item.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_next_item.Location = new System.Drawing.Point(432, 363);
            this.btn_next_item.Name = "btn_next_item";
            this.btn_next_item.Size = new System.Drawing.Size(115, 45);
            this.btn_next_item.TabIndex = 12;
            this.btn_next_item.Text = "NEXT";
            this.btn_next_item.UseVisualStyleBackColor = false;
            this.btn_next_item.Click += new System.EventHandler(this.btn_next_item_Click);
            // 
            // btn_prev_item
            // 
            this.btn_prev_item.BackColor = System.Drawing.Color.NavajoWhite;
            this.btn_prev_item.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_prev_item.Location = new System.Drawing.Point(553, 364);
            this.btn_prev_item.Name = "btn_prev_item";
            this.btn_prev_item.Size = new System.Drawing.Size(125, 45);
            this.btn_prev_item.TabIndex = 13;
            this.btn_prev_item.Text = "PREVIOUS";
            this.btn_prev_item.UseVisualStyleBackColor = false;
            this.btn_prev_item.Click += new System.EventHandler(this.btn_prev_item_Click);
            // 
            // btn_bck8
            // 
            this.btn_bck8.BackColor = System.Drawing.Color.OrangeRed;
            this.btn_bck8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_bck8.Location = new System.Drawing.Point(684, 363);
            this.btn_bck8.Name = "btn_bck8";
            this.btn_bck8.Size = new System.Drawing.Size(91, 45);
            this.btn_bck8.TabIndex = 14;
            this.btn_bck8.Text = "BACK";
            this.btn_bck8.UseVisualStyleBackColor = false;
            this.btn_bck8.Click += new System.EventHandler(this.btn_bck8_Click);
            // 
            // Form8
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::project_GAD.Properties.Resources.ai_generated_cutlery_setting_on_a_restaurant_table_advertising_foodgraphy_photo;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_bck8);
            this.Controls.Add(this.btn_prev_item);
            this.Controls.Add(this.btn_next_item);
            this.Controls.Add(this.btn_load_gridview_item);
            this.Controls.Add(this.btn_remove_item);
            this.Controls.Add(this.btn_load_item);
            this.Controls.Add(this.btn_add_item);
            this.Controls.Add(this.txt_sup_id);
            this.Controls.Add(this.txt_item_name);
            this.Controls.Add(this.txt_item_code);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridView_item);
            this.Controls.Add(this.label1);
            this.Name = "Form8";
            this.StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultBounds;
            this.Text = "Item Form";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_item)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView_item;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_item_code;
        private System.Windows.Forms.TextBox txt_item_name;
        private System.Windows.Forms.TextBox txt_sup_id;
        private System.Windows.Forms.Button btn_add_item;
        private System.Windows.Forms.Button btn_load_item;
        private System.Windows.Forms.Button btn_remove_item;
        private System.Windows.Forms.Button btn_load_gridview_item;
        private System.Windows.Forms.Button btn_next_item;
        private System.Windows.Forms.Button btn_prev_item;
        private System.Windows.Forms.Button btn_bck8;
    }
}