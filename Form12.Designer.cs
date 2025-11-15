namespace project_GAD
{
    partial class Form12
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
            this.txt_id_order = new System.Windows.Forms.TextBox();
            this.comboBox_Order = new System.Windows.Forms.ComboBox();
            this.checkBox_cash = new System.Windows.Forms.CheckBox();
            this.checkBox_card = new System.Windows.Forms.CheckBox();
            this.btn_order = new System.Windows.Forms.Button();
            this.btn_load_order = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.btn_back_order = new System.Windows.Forms.Button();
            this.btn_prev_order = new System.Windows.Forms.Button();
            this.btn_next_order = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(303, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Order Form";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(37, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "Order ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(37, 211);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(193, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "Payment Method";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(37, 147);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(128, 29);
            this.label4.TabIndex = 3;
            this.label4.Text = "Order Item";
            // 
            // txt_id_order
            // 
            this.txt_id_order.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_id_order.Location = new System.Drawing.Point(308, 90);
            this.txt_id_order.Name = "txt_id_order";
            this.txt_id_order.Size = new System.Drawing.Size(241, 34);
            this.txt_id_order.TabIndex = 4;
            // 
            // comboBox_Order
            // 
            this.comboBox_Order.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_Order.FormattingEnabled = true;
            this.comboBox_Order.Items.AddRange(new object[] {
            "Chicken Kottu",
            "Egg Kottu",
            "Veg Kottu",
            "",
            "Cheese Kottu",
            "Toona Kottu",
            "Dolphin Kottu",
            "Mix Kottu"});
            this.comboBox_Order.Location = new System.Drawing.Point(308, 144);
            this.comboBox_Order.Name = "comboBox_Order";
            this.comboBox_Order.Size = new System.Drawing.Size(214, 37);
            this.comboBox_Order.TabIndex = 5;
            // 
            // checkBox_cash
            // 
            this.checkBox_cash.AutoSize = true;
            this.checkBox_cash.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox_cash.Location = new System.Drawing.Point(308, 220);
            this.checkBox_cash.Name = "checkBox_cash";
            this.checkBox_cash.Size = new System.Drawing.Size(90, 33);
            this.checkBox_cash.TabIndex = 6;
            this.checkBox_cash.Text = "Cash";
            this.checkBox_cash.UseVisualStyleBackColor = true;
            // 
            // checkBox_card
            // 
            this.checkBox_card.AutoSize = true;
            this.checkBox_card.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox_card.Location = new System.Drawing.Point(435, 220);
            this.checkBox_card.Name = "checkBox_card";
            this.checkBox_card.Size = new System.Drawing.Size(87, 33);
            this.checkBox_card.TabIndex = 7;
            this.checkBox_card.Text = "Card";
            this.checkBox_card.UseVisualStyleBackColor = true;
            // 
            // btn_order
            // 
            this.btn_order.BackColor = System.Drawing.Color.YellowGreen;
            this.btn_order.Location = new System.Drawing.Point(64, 294);
            this.btn_order.Name = "btn_order";
            this.btn_order.Size = new System.Drawing.Size(165, 59);
            this.btn_order.TabIndex = 8;
            this.btn_order.Text = "Order";
            this.btn_order.UseVisualStyleBackColor = false;
            this.btn_order.Click += new System.EventHandler(this.btn_order_Click);
            // 
            // btn_load_order
            // 
            this.btn_load_order.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_load_order.Location = new System.Drawing.Point(244, 294);
            this.btn_load_order.Name = "btn_load_order";
            this.btn_load_order.Size = new System.Drawing.Size(165, 59);
            this.btn_load_order.TabIndex = 9;
            this.btn_load_order.Text = "Load";
            this.btn_load_order.UseVisualStyleBackColor = false;
            this.btn_load_order.Click += new System.EventHandler(this.btn_load_order_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.BackColor = System.Drawing.Color.MistyRose;
            this.btn_cancel.Location = new System.Drawing.Point(426, 294);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(165, 59);
            this.btn_cancel.TabIndex = 10;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = false;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_back_order
            // 
            this.btn_back_order.BackColor = System.Drawing.Color.OrangeRed;
            this.btn_back_order.Location = new System.Drawing.Point(597, 294);
            this.btn_back_order.Name = "btn_back_order";
            this.btn_back_order.Size = new System.Drawing.Size(165, 59);
            this.btn_back_order.TabIndex = 11;
            this.btn_back_order.Text = "Back";
            this.btn_back_order.UseVisualStyleBackColor = false;
            this.btn_back_order.Click += new System.EventHandler(this.btn_back_order_Click);
            // 
            // btn_prev_order
            // 
            this.btn_prev_order.Location = new System.Drawing.Point(426, 359);
            this.btn_prev_order.Name = "btn_prev_order";
            this.btn_prev_order.Size = new System.Drawing.Size(165, 59);
            this.btn_prev_order.TabIndex = 13;
            this.btn_prev_order.Text = "Previous";
            this.btn_prev_order.UseVisualStyleBackColor = true;
            this.btn_prev_order.Click += new System.EventHandler(this.btn_prev_order_Click);
            // 
            // btn_next_order
            // 
            this.btn_next_order.Location = new System.Drawing.Point(244, 359);
            this.btn_next_order.Name = "btn_next_order";
            this.btn_next_order.Size = new System.Drawing.Size(165, 59);
            this.btn_next_order.TabIndex = 12;
            this.btn_next_order.Text = "Next";
            this.btn_next_order.UseVisualStyleBackColor = true;
            this.btn_next_order.Click += new System.EventHandler(this.btn_next_order_Click);
            // 
            // Form12
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::project_GAD.Properties.Resources.ai_generated_cutlery_setting_on_a_restaurant_table_advertising_foodgraphy_photo;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_prev_order);
            this.Controls.Add(this.btn_next_order);
            this.Controls.Add(this.btn_back_order);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.btn_load_order);
            this.Controls.Add(this.btn_order);
            this.Controls.Add(this.checkBox_card);
            this.Controls.Add(this.checkBox_cash);
            this.Controls.Add(this.comboBox_Order);
            this.Controls.Add(this.txt_id_order);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form12";
            this.StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultBounds;
            this.Text = "Order Form";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_id_order;
        private System.Windows.Forms.ComboBox comboBox_Order;
        private System.Windows.Forms.CheckBox checkBox_cash;
        private System.Windows.Forms.CheckBox checkBox_card;
        private System.Windows.Forms.Button btn_order;
        private System.Windows.Forms.Button btn_load_order;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.Button btn_back_order;
        private System.Windows.Forms.Button btn_prev_order;
        private System.Windows.Forms.Button btn_next_order;
    }
}