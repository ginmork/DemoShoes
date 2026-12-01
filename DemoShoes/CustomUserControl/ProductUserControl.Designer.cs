namespace DemoShoes.CustomUserControl
{
    partial class ProductUserControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.FactoryNameLabel = new System.Windows.Forms.Label();
            this.CategotyLabel = new System.Windows.Forms.Label();
            this.QuantityLabel = new System.Windows.Forms.Label();
            this.CompositionLabel = new System.Windows.Forms.Label();
            this.CostLabel = new System.Windows.Forms.Label();
            this.QuantityNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.AddToOrderButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.shoes_kurnikovaDataSet = new DemoShoes.shoes_kurnikovaDataSet();
            this.product_StockTableAdapter = new DemoShoes.shoes_kurnikovaDataSetTableAdapters.Product_StockTableAdapter();
            this.tableAdapterManager = new DemoShoes.shoes_kurnikovaDataSetTableAdapters.TableAdapterManager();
            this.productsTableAdapter = new DemoShoes.shoes_kurnikovaDataSetTableAdapters.ProductsTableAdapter();
            this.productsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sizeComboBox = new System.Windows.Forms.ComboBox();
            this.DelPictureBox = new System.Windows.Forms.PictureBox();
            this.ProductPictureBox = new System.Windows.Forms.PictureBox();
            this.product_StockBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.QuantityNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.shoes_kurnikovaDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DelPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.product_StockBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // FactoryNameLabel
            // 
            this.FactoryNameLabel.AutoSize = true;
            this.FactoryNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FactoryNameLabel.Location = new System.Drawing.Point(27, 25);
            this.FactoryNameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.FactoryNameLabel.Name = "FactoryNameLabel";
            this.FactoryNameLabel.Size = new System.Drawing.Size(271, 22);
            this.FactoryNameLabel.TabIndex = 1;
            this.FactoryNameLabel.Text = "Производство | Наименование";
            // 
            // CategotyLabel
            // 
            this.CategotyLabel.AutoSize = true;
            this.CategotyLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CategotyLabel.Location = new System.Drawing.Point(192, 64);
            this.CategotyLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.CategotyLabel.Name = "CategotyLabel";
            this.CategotyLabel.Size = new System.Drawing.Size(107, 22);
            this.CategotyLabel.TabIndex = 2;
            this.CategotyLabel.Text = "Категория: ";
            // 
            // QuantityLabel
            // 
            this.QuantityLabel.AutoSize = true;
            this.QuantityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.QuantityLabel.Location = new System.Drawing.Point(192, 98);
            this.QuantityLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.QuantityLabel.Name = "QuantityLabel";
            this.QuantityLabel.Size = new System.Drawing.Size(119, 22);
            this.QuantityLabel.TabIndex = 3;
            this.QuantityLabel.Text = "Количество: ";
            // 
            // CompositionLabel
            // 
            this.CompositionLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CompositionLabel.Location = new System.Drawing.Point(192, 133);
            this.CompositionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.CompositionLabel.Name = "CompositionLabel";
            this.CompositionLabel.Size = new System.Drawing.Size(470, 91);
            this.CompositionLabel.TabIndex = 4;
            this.CompositionLabel.Text = "Состав:";
            // 
            // CostLabel
            // 
            this.CostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CostLabel.Location = new System.Drawing.Point(651, 6);
            this.CostLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.CostLabel.Name = "CostLabel";
            this.CostLabel.Size = new System.Drawing.Size(279, 41);
            this.CostLabel.TabIndex = 5;
            this.CostLabel.Text = "Цена";
            this.CostLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // QuantityNumericUpDown
            // 
            this.QuantityNumericUpDown.BackColor = System.Drawing.Color.White;
            this.QuantityNumericUpDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.QuantityNumericUpDown.Location = new System.Drawing.Point(853, 108);
            this.QuantityNumericUpDown.Margin = new System.Windows.Forms.Padding(4);
            this.QuantityNumericUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.QuantityNumericUpDown.Name = "QuantityNumericUpDown";
            this.QuantityNumericUpDown.Size = new System.Drawing.Size(69, 28);
            this.QuantityNumericUpDown.TabIndex = 6;
            this.QuantityNumericUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.QuantityNumericUpDown.ValueChanged += new System.EventHandler(this.QuantityNumericUpDown_ValueChanged);
            // 
            // AddToOrderButton
            // 
            this.AddToOrderButton.BackColor = System.Drawing.Color.White;
            this.AddToOrderButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddToOrderButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AddToOrderButton.Location = new System.Drawing.Point(682, 187);
            this.AddToOrderButton.Margin = new System.Windows.Forms.Padding(4);
            this.AddToOrderButton.Name = "AddToOrderButton";
            this.AddToOrderButton.Size = new System.Drawing.Size(248, 34);
            this.AddToOrderButton.TabIndex = 7;
            this.AddToOrderButton.Text = "Добавить в корзину";
            this.AddToOrderButton.UseVisualStyleBackColor = false;
            this.AddToOrderButton.Click += new System.EventHandler(this.AddToOrderButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(670, 147);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 22);
            this.label1.TabIndex = 8;
            this.label1.Text = "Выберите размер:";
            // 
            // shoes_kurnikovaDataSet
            // 
            this.shoes_kurnikovaDataSet.DataSetName = "shoes_kurnikovaDataSet";
            this.shoes_kurnikovaDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // product_StockTableAdapter
            // 
            this.product_StockTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CategoriesTableAdapter = null;
            this.tableAdapterManager.FactoriesTableAdapter = null;
            this.tableAdapterManager.Order_ItemsTableAdapter = null;
            this.tableAdapterManager.OrdersTableAdapter = null;
            this.tableAdapterManager.Product_Size_RangeTableAdapter = null;
            this.tableAdapterManager.Product_StockTableAdapter = this.product_StockTableAdapter;
            this.tableAdapterManager.ProductsTableAdapter = this.productsTableAdapter;
            this.tableAdapterManager.RolesTableAdapter = null;
            this.tableAdapterManager.SubcategoriesTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = DemoShoes.shoes_kurnikovaDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UsersTableAdapter = null;
            // 
            // productsTableAdapter
            // 
            this.productsTableAdapter.ClearBeforeFill = true;
            // 
            // productsBindingSource
            // 
            this.productsBindingSource.DataMember = "Products";
            this.productsBindingSource.DataSource = this.shoes_kurnikovaDataSet;
            // 
            // sizeComboBox
            // 
            this.sizeComboBox.BackColor = System.Drawing.Color.White;
            this.sizeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sizeComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.sizeComboBox.FormattingEnabled = true;
            this.sizeComboBox.Location = new System.Drawing.Point(853, 144);
            this.sizeComboBox.Margin = new System.Windows.Forms.Padding(4);
            this.sizeComboBox.Name = "sizeComboBox";
            this.sizeComboBox.Size = new System.Drawing.Size(68, 30);
            this.sizeComboBox.TabIndex = 9;
            this.sizeComboBox.SelectedIndexChanged += new System.EventHandler(this.sizeComboBox_SelectedIndexChanged);
            // 
            // DelPictureBox
            // 
            this.DelPictureBox.Image = global::DemoShoes.Properties.Resources.cancel;
            this.DelPictureBox.Location = new System.Drawing.Point(882, 199);
            this.DelPictureBox.Margin = new System.Windows.Forms.Padding(4);
            this.DelPictureBox.Name = "DelPictureBox";
            this.DelPictureBox.Size = new System.Drawing.Size(40, 37);
            this.DelPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.DelPictureBox.TabIndex = 10;
            this.DelPictureBox.TabStop = false;
            this.DelPictureBox.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // ProductPictureBox
            // 
            this.ProductPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ProductPictureBox.Location = new System.Drawing.Point(31, 64);
            this.ProductPictureBox.Margin = new System.Windows.Forms.Padding(4);
            this.ProductPictureBox.Name = "ProductPictureBox";
            this.ProductPictureBox.Size = new System.Drawing.Size(153, 146);
            this.ProductPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ProductPictureBox.TabIndex = 0;
            this.ProductPictureBox.TabStop = false;
            // 
            // ProductUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(246)))), ((int)(((byte)(231)))));
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.DelPictureBox);
            this.Controls.Add(this.sizeComboBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.AddToOrderButton);
            this.Controls.Add(this.QuantityNumericUpDown);
            this.Controls.Add(this.CostLabel);
            this.Controls.Add(this.CompositionLabel);
            this.Controls.Add(this.QuantityLabel);
            this.Controls.Add(this.CategotyLabel);
            this.Controls.Add(this.FactoryNameLabel);
            this.Controls.Add(this.ProductPictureBox);
            this.Margin = new System.Windows.Forms.Padding(27, 0, 27, 25);
            this.Name = "ProductUserControl";
            this.Padding = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.Size = new System.Drawing.Size(941, 250);
            this.Load += new System.EventHandler(this.ProductUserControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.QuantityNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.shoes_kurnikovaDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DelPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.product_StockBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox ProductPictureBox;
        private System.Windows.Forms.Label FactoryNameLabel;
        private System.Windows.Forms.Label CategotyLabel;
        private System.Windows.Forms.Label QuantityLabel;
        private System.Windows.Forms.Label CompositionLabel;
        private System.Windows.Forms.Label CostLabel;
        private System.Windows.Forms.NumericUpDown QuantityNumericUpDown;
        private System.Windows.Forms.Button AddToOrderButton;
        private System.Windows.Forms.Label label1;
        private shoes_kurnikovaDataSet shoes_kurnikovaDataSet;
        private System.Windows.Forms.BindingSource product_StockBindingSource;
        private shoes_kurnikovaDataSetTableAdapters.Product_StockTableAdapter product_StockTableAdapter;
        private shoes_kurnikovaDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private shoes_kurnikovaDataSetTableAdapters.ProductsTableAdapter productsTableAdapter;
        private System.Windows.Forms.BindingSource productsBindingSource;
        private System.Windows.Forms.ComboBox sizeComboBox;
        private System.Windows.Forms.PictureBox DelPictureBox;
    }
}
