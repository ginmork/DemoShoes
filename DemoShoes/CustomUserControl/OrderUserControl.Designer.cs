namespace DemoShoes.CustomUserControl
{
    partial class OrderUserControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 

        private void InitializeComponent()
        {
            this.orderIdLabel = new System.Windows.Forms.Label();
            this.dateLabel = new System.Windows.Forms.Label();
            this.sumOrderLabel = new System.Windows.Forms.Label();
            this.userLabel = new System.Windows.Forms.Label();
            this.quantityProdLabel = new System.Windows.Forms.Label();
            this.DeleteOrderButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // orderIdLabel
            // 
            this.orderIdLabel.AutoSize = true;
            this.orderIdLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.orderIdLabel.Location = new System.Drawing.Point(31, 28);
            this.orderIdLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.orderIdLabel.Name = "orderIdLabel";
            this.orderIdLabel.Size = new System.Drawing.Size(95, 25);
            this.orderIdLabel.TabIndex = 0;
            this.orderIdLabel.Text = "Заказ № ";
            this.orderIdLabel.Click += new System.EventHandler(this.orderIdLabel_Click);
            // 
            // dateLabel
            // 
            this.dateLabel.AutoSize = true;
            this.dateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dateLabel.Location = new System.Drawing.Point(31, 69);
            this.dateLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.dateLabel.Name = "dateLabel";
            this.dateLabel.Size = new System.Drawing.Size(72, 25);
            this.dateLabel.TabIndex = 5;
            this.dateLabel.Text = "Дата: ";
            this.dateLabel.Click += new System.EventHandler(this.orderIdLabel_Click);
            // 
            // sumOrderLabel
            // 
            this.sumOrderLabel.AutoSize = true;
            this.sumOrderLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.sumOrderLabel.Location = new System.Drawing.Point(31, 108);
            this.sumOrderLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.sumOrderLabel.Name = "sumOrderLabel";
            this.sumOrderLabel.Size = new System.Drawing.Size(167, 25);
            this.sumOrderLabel.TabIndex = 1;
            this.sumOrderLabel.Text = "Сумма заказа = ";
            this.sumOrderLabel.Click += new System.EventHandler(this.orderIdLabel_Click);
            // 
            // userLabel
            // 
            this.userLabel.AutoSize = true;
            this.userLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.userLabel.Location = new System.Drawing.Point(31, 147);
            this.userLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.userLabel.Name = "userLabel";
            this.userLabel.Size = new System.Drawing.Size(117, 25);
            this.userLabel.TabIndex = 2;
            this.userLabel.Text = "Заказал(а) ";
            this.userLabel.Click += new System.EventHandler(this.orderIdLabel_Click);
            // 
            // quantityProdLabel
            // 
            this.quantityProdLabel.AutoSize = true;
            this.quantityProdLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.quantityProdLabel.Location = new System.Drawing.Point(31, 187);
            this.quantityProdLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.quantityProdLabel.Name = "quantityProdLabel";
            this.quantityProdLabel.Size = new System.Drawing.Size(211, 25);
            this.quantityProdLabel.TabIndex = 3;
            this.quantityProdLabel.Text = "Количество позиций ";
            this.quantityProdLabel.Click += new System.EventHandler(this.orderIdLabel_Click);
            // 
            // DeleteOrderButton
            // 
            this.DeleteOrderButton.BackColor = System.Drawing.Color.White;
            this.DeleteOrderButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DeleteOrderButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.DeleteOrderButton.Location = new System.Drawing.Point(625, 25);
            this.DeleteOrderButton.Name = "DeleteOrderButton";
            this.DeleteOrderButton.Size = new System.Drawing.Size(196, 35);
            this.DeleteOrderButton.TabIndex = 4;
            this.DeleteOrderButton.Text = "Удалить заказ";
            this.DeleteOrderButton.UseVisualStyleBackColor = false;
            this.DeleteOrderButton.Click += new System.EventHandler(this.DeleteOrderButton_Click);
            // 
            // OrderUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(246)))), ((int)(((byte)(231)))));
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.DeleteOrderButton);
            this.Controls.Add(this.quantityProdLabel);
            this.Controls.Add(this.userLabel);
            this.Controls.Add(this.sumOrderLabel);
            this.Controls.Add(this.dateLabel);
            this.Controls.Add(this.orderIdLabel);
            this.Margin = new System.Windows.Forms.Padding(27, 0, 27, 25);
            this.Name = "OrderUserControl";
            this.Padding = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.Size = new System.Drawing.Size(844, 250);
            this.Load += new System.EventHandler(this.OrderUserControl_Load);
            this.Click += new System.EventHandler(this.orderIdLabel_Click);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label orderIdLabel;
        private System.Windows.Forms.Label dateLabel;
        private System.Windows.Forms.Label sumOrderLabel;
        private System.Windows.Forms.Label userLabel;
        private System.Windows.Forms.Label quantityProdLabel;
        private System.Windows.Forms.Button DeleteOrderButton;
    }
}