namespace DemoShoes.AppForms
{
    partial class CreateUpdateForm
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label product_NameLabel;
            System.Windows.Forms.Label descriptionLabel;
            System.Windows.Forms.Label compositionLabel;
            System.Windows.Forms.Label priceLabel;
            System.Windows.Forms.Label id_CategoryLabel;
            System.Windows.Forms.Label id_SubcategoryLabel;
            System.Windows.Forms.Label id_FactoryLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateUpdateForm));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.TitleLabel = new System.Windows.Forms.Label();
            this.TitlePictureBox = new System.Windows.Forms.PictureBox();
            this.CancelButton = new System.Windows.Forms.Button();
            this.SaveButton = new System.Windows.Forms.Button();
            this.priceNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.productsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.shoes_kurnikovaDataSet = new DemoShoes.shoes_kurnikovaDataSet();
            this.id_FactoryComboBox = new System.Windows.Forms.ComboBox();
            this.factoriesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.id_SubcategoryComboBox = new System.Windows.Forms.ComboBox();
            this.subcategoriesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.id_CategoryComboBox = new System.Windows.Forms.ComboBox();
            this.categoriesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.imagePictureBox = new System.Windows.Forms.PictureBox();
            this.product_NameTextBox = new System.Windows.Forms.TextBox();
            this.descriptionTextBox = new System.Windows.Forms.TextBox();
            this.compositionTextBox = new System.Windows.Forms.TextBox();
            this.productsTableAdapter = new DemoShoes.shoes_kurnikovaDataSetTableAdapters.ProductsTableAdapter();
            this.tableAdapterManager = new DemoShoes.shoes_kurnikovaDataSetTableAdapters.TableAdapterManager();
            this.categoriesTableAdapter = new DemoShoes.shoes_kurnikovaDataSetTableAdapters.CategoriesTableAdapter();
            this.factoriesTableAdapter = new DemoShoes.shoes_kurnikovaDataSetTableAdapters.FactoriesTableAdapter();
            this.subcategoriesTableAdapter = new DemoShoes.shoes_kurnikovaDataSetTableAdapters.SubcategoriesTableAdapter();
            product_NameLabel = new System.Windows.Forms.Label();
            descriptionLabel = new System.Windows.Forms.Label();
            compositionLabel = new System.Windows.Forms.Label();
            priceLabel = new System.Windows.Forms.Label();
            id_CategoryLabel = new System.Windows.Forms.Label();
            id_SubcategoryLabel = new System.Windows.Forms.Label();
            id_FactoryLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TitlePictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.priceNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.shoes_kurnikovaDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.factoriesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.subcategoriesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imagePictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // product_NameLabel
            // 
            product_NameLabel.AutoSize = true;
            product_NameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            product_NameLabel.Location = new System.Drawing.Point(18, 119);
            product_NameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            product_NameLabel.Name = "product_NameLabel";
            product_NameLabel.Size = new System.Drawing.Size(115, 18);
            product_NameLabel.TabIndex = 10;
            product_NameLabel.Text = "Наименование:";
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            descriptionLabel.Location = new System.Drawing.Point(18, 147);
            descriptionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new System.Drawing.Size(80, 18);
            descriptionLabel.TabIndex = 12;
            descriptionLabel.Text = "Описание:";
            // 
            // compositionLabel
            // 
            compositionLabel.AutoSize = true;
            compositionLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            compositionLabel.Location = new System.Drawing.Point(18, 176);
            compositionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            compositionLabel.Name = "compositionLabel";
            compositionLabel.Size = new System.Drawing.Size(63, 18);
            compositionLabel.TabIndex = 14;
            compositionLabel.Text = "Состав:";
            // 
            // priceLabel
            // 
            priceLabel.AutoSize = true;
            priceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            priceLabel.Location = new System.Drawing.Point(18, 207);
            priceLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            priceLabel.Name = "priceLabel";
            priceLabel.Size = new System.Drawing.Size(47, 18);
            priceLabel.TabIndex = 16;
            priceLabel.Text = "Цена:";
            // 
            // id_CategoryLabel
            // 
            id_CategoryLabel.AutoSize = true;
            id_CategoryLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            id_CategoryLabel.Location = new System.Drawing.Point(18, 27);
            id_CategoryLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            id_CategoryLabel.Name = "id_CategoryLabel";
            id_CategoryLabel.Size = new System.Drawing.Size(84, 18);
            id_CategoryLabel.TabIndex = 18;
            id_CategoryLabel.Text = "Категория:";
            // 
            // id_SubcategoryLabel
            // 
            id_SubcategoryLabel.AutoSize = true;
            id_SubcategoryLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            id_SubcategoryLabel.Location = new System.Drawing.Point(18, 56);
            id_SubcategoryLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            id_SubcategoryLabel.Name = "id_SubcategoryLabel";
            id_SubcategoryLabel.Size = new System.Drawing.Size(111, 18);
            id_SubcategoryLabel.TabIndex = 19;
            id_SubcategoryLabel.Text = "Подкатегория:";
            // 
            // id_FactoryLabel
            // 
            id_FactoryLabel.AutoSize = true;
            id_FactoryLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            id_FactoryLabel.Location = new System.Drawing.Point(18, 88);
            id_FactoryLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            id_FactoryLabel.Name = "id_FactoryLabel";
            id_FactoryLabel.Size = new System.Drawing.Size(122, 18);
            id_FactoryLabel.TabIndex = 20;
            id_FactoryLabel.Text = "Производитель:";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.TitleLabel);
            this.splitContainer1.Panel1.Controls.Add(this.TitlePictureBox);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.CancelButton);
            this.splitContainer1.Panel2.Controls.Add(this.SaveButton);
            this.splitContainer1.Panel2.Controls.Add(this.priceNumericUpDown);
            this.splitContainer1.Panel2.Controls.Add(id_FactoryLabel);
            this.splitContainer1.Panel2.Controls.Add(this.id_FactoryComboBox);
            this.splitContainer1.Panel2.Controls.Add(id_SubcategoryLabel);
            this.splitContainer1.Panel2.Controls.Add(this.id_SubcategoryComboBox);
            this.splitContainer1.Panel2.Controls.Add(id_CategoryLabel);
            this.splitContainer1.Panel2.Controls.Add(this.id_CategoryComboBox);
            this.splitContainer1.Panel2.Controls.Add(this.imagePictureBox);
            this.splitContainer1.Panel2.Controls.Add(product_NameLabel);
            this.splitContainer1.Panel2.Controls.Add(this.product_NameTextBox);
            this.splitContainer1.Panel2.Controls.Add(descriptionLabel);
            this.splitContainer1.Panel2.Controls.Add(this.descriptionTextBox);
            this.splitContainer1.Panel2.Controls.Add(compositionLabel);
            this.splitContainer1.Panel2.Controls.Add(this.compositionTextBox);
            this.splitContainer1.Panel2.Controls.Add(priceLabel);
            this.splitContainer1.Size = new System.Drawing.Size(845, 438);
            this.splitContainer1.SplitterDistance = 131;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 1;
            // 
            // TitleLabel
            // 
            this.TitleLabel.AutoSize = true;
            this.TitleLabel.Font = new System.Drawing.Font("Arial", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.TitleLabel.Location = new System.Drawing.Point(139, 16);
            this.TitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.TitleLabel.Name = "TitleLabel";
            this.TitleLabel.Size = new System.Drawing.Size(26, 40);
            this.TitleLabel.TabIndex = 1;
            this.TitleLabel.Text = " ";
            // 
            // TitlePictureBox
            // 
            this.TitlePictureBox.Image = global::DemoShoes.Properties.Resources.Чудо_Обувь;
            this.TitlePictureBox.Location = new System.Drawing.Point(17, 16);
            this.TitlePictureBox.Margin = new System.Windows.Forms.Padding(4);
            this.TitlePictureBox.Name = "TitlePictureBox";
            this.TitlePictureBox.Size = new System.Drawing.Size(113, 105);
            this.TitlePictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.TitlePictureBox.TabIndex = 0;
            this.TitlePictureBox.TabStop = false;
            // 
            // CancelButton
            // 
            this.CancelButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(178)))), ((int)(((byte)(175)))));
            this.CancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.CancelButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CancelButton.ForeColor = System.Drawing.Color.White;
            this.CancelButton.Location = new System.Drawing.Point(288, 251);
            this.CancelButton.Margin = new System.Windows.Forms.Padding(4);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(228, 29);
            this.CancelButton.TabIndex = 24;
            this.CancelButton.Text = "Отмена";
            this.CancelButton.UseVisualStyleBackColor = false;
            this.CancelButton.Click += new System.EventHandler(this.CancelButton_Click);
            // 
            // SaveButton
            // 
            this.SaveButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(178)))), ((int)(((byte)(175)))));
            this.SaveButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.SaveButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SaveButton.ForeColor = System.Drawing.Color.White;
            this.SaveButton.Location = new System.Drawing.Point(41, 251);
            this.SaveButton.Margin = new System.Windows.Forms.Padding(4);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(228, 29);
            this.SaveButton.TabIndex = 23;
            this.SaveButton.Text = "Сохранить";
            this.SaveButton.UseVisualStyleBackColor = false;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // priceNumericUpDown
            // 
            this.priceNumericUpDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.productsBindingSource, "Price", true));
            this.priceNumericUpDown.DecimalPlaces = 2;
            this.priceNumericUpDown.Location = new System.Drawing.Point(73, 207);
            this.priceNumericUpDown.Margin = new System.Windows.Forms.Padding(4);
            this.priceNumericUpDown.Maximum = new decimal(new int[] {
            1410065407,
            2,
            0,
            0});
            this.priceNumericUpDown.Name = "priceNumericUpDown";
            this.priceNumericUpDown.Size = new System.Drawing.Size(461, 22);
            this.priceNumericUpDown.TabIndex = 22;
            // 
            // productsBindingSource
            // 
            this.productsBindingSource.DataMember = "Products";
            this.productsBindingSource.DataSource = this.shoes_kurnikovaDataSet;
            // 
            // shoes_kurnikovaDataSet
            // 
            this.shoes_kurnikovaDataSet.DataSetName = "shoes_kurnikovaDataSet";
            this.shoes_kurnikovaDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // id_FactoryComboBox
            // 
            this.id_FactoryComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productsBindingSource, "Id_Factory", true));
            this.id_FactoryComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productsBindingSource, "Id_Factory", true));
            this.id_FactoryComboBox.DataSource = this.factoriesBindingSource;
            this.id_FactoryComboBox.DisplayMember = "Factory_Name";
            this.id_FactoryComboBox.FormattingEnabled = true;
            this.id_FactoryComboBox.Location = new System.Drawing.Point(141, 88);
            this.id_FactoryComboBox.Margin = new System.Windows.Forms.Padding(4);
            this.id_FactoryComboBox.Name = "id_FactoryComboBox";
            this.id_FactoryComboBox.Size = new System.Drawing.Size(393, 24);
            this.id_FactoryComboBox.TabIndex = 21;
            this.id_FactoryComboBox.ValueMember = "Id_Factory";
            // 
            // factoriesBindingSource
            // 
            this.factoriesBindingSource.DataMember = "Factories";
            this.factoriesBindingSource.DataSource = this.shoes_kurnikovaDataSet;
            // 
            // id_SubcategoryComboBox
            // 
            this.id_SubcategoryComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productsBindingSource, "Id_Subcategory", true));
            this.id_SubcategoryComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productsBindingSource, "Id_Subcategory", true));
            this.id_SubcategoryComboBox.DataSource = this.subcategoriesBindingSource;
            this.id_SubcategoryComboBox.DisplayMember = "Subcategory_Name";
            this.id_SubcategoryComboBox.FormattingEnabled = true;
            this.id_SubcategoryComboBox.Location = new System.Drawing.Point(141, 56);
            this.id_SubcategoryComboBox.Margin = new System.Windows.Forms.Padding(4);
            this.id_SubcategoryComboBox.Name = "id_SubcategoryComboBox";
            this.id_SubcategoryComboBox.Size = new System.Drawing.Size(393, 24);
            this.id_SubcategoryComboBox.TabIndex = 20;
            this.id_SubcategoryComboBox.ValueMember = "Id_Subcategory";
            // 
            // subcategoriesBindingSource
            // 
            this.subcategoriesBindingSource.DataMember = "Subcategories";
            this.subcategoriesBindingSource.DataSource = this.shoes_kurnikovaDataSet;
            // 
            // id_CategoryComboBox
            // 
            this.id_CategoryComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productsBindingSource, "Id_Category", true));
            this.id_CategoryComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productsBindingSource, "Id_Category", true));
            this.id_CategoryComboBox.DataSource = this.categoriesBindingSource;
            this.id_CategoryComboBox.DisplayMember = "Category_Name";
            this.id_CategoryComboBox.FormattingEnabled = true;
            this.id_CategoryComboBox.Location = new System.Drawing.Point(110, 24);
            this.id_CategoryComboBox.Margin = new System.Windows.Forms.Padding(4);
            this.id_CategoryComboBox.Name = "id_CategoryComboBox";
            this.id_CategoryComboBox.Size = new System.Drawing.Size(424, 24);
            this.id_CategoryComboBox.TabIndex = 19;
            this.id_CategoryComboBox.ValueMember = "Id_Category";
            // 
            // categoriesBindingSource
            // 
            this.categoriesBindingSource.DataMember = "Categories";
            this.categoriesBindingSource.DataSource = this.shoes_kurnikovaDataSet;
            // 
            // imagePictureBox
            // 
            this.imagePictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.imagePictureBox.DataBindings.Add(new System.Windows.Forms.Binding("Image", this.productsBindingSource, "Image", true));
            this.imagePictureBox.Location = new System.Drawing.Point(553, 24);
            this.imagePictureBox.Margin = new System.Windows.Forms.Padding(4);
            this.imagePictureBox.Name = "imagePictureBox";
            this.imagePictureBox.Size = new System.Drawing.Size(271, 256);
            this.imagePictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imagePictureBox.TabIndex = 18;
            this.imagePictureBox.TabStop = false;
            this.imagePictureBox.Click += new System.EventHandler(this.imagePictureBox_Click);
            // 
            // product_NameTextBox
            // 
            this.product_NameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productsBindingSource, "Product_Name", true));
            this.product_NameTextBox.Location = new System.Drawing.Point(141, 118);
            this.product_NameTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.product_NameTextBox.Name = "product_NameTextBox";
            this.product_NameTextBox.Size = new System.Drawing.Size(393, 22);
            this.product_NameTextBox.TabIndex = 11;
            // 
            // descriptionTextBox
            // 
            this.descriptionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productsBindingSource, "Description", true));
            this.descriptionTextBox.Location = new System.Drawing.Point(106, 147);
            this.descriptionTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.descriptionTextBox.Name = "descriptionTextBox";
            this.descriptionTextBox.Size = new System.Drawing.Size(428, 22);
            this.descriptionTextBox.TabIndex = 13;
            // 
            // compositionTextBox
            // 
            this.compositionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productsBindingSource, "Composition", true));
            this.compositionTextBox.Location = new System.Drawing.Point(89, 176);
            this.compositionTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.compositionTextBox.Name = "compositionTextBox";
            this.compositionTextBox.Size = new System.Drawing.Size(445, 22);
            this.compositionTextBox.TabIndex = 15;
            // 
            // productsTableAdapter
            // 
            this.productsTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CategoriesTableAdapter = this.categoriesTableAdapter;
            this.tableAdapterManager.FactoriesTableAdapter = this.factoriesTableAdapter;
            this.tableAdapterManager.Order_ItemsTableAdapter = null;
            this.tableAdapterManager.OrdersTableAdapter = null;
            this.tableAdapterManager.Product_Size_RangeTableAdapter = null;
            this.tableAdapterManager.Product_StockTableAdapter = null;
            this.tableAdapterManager.ProductsTableAdapter = this.productsTableAdapter;
            this.tableAdapterManager.RolesTableAdapter = null;
            this.tableAdapterManager.SubcategoriesTableAdapter = this.subcategoriesTableAdapter;
            this.tableAdapterManager.UpdateOrder = DemoShoes.shoes_kurnikovaDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UsersTableAdapter = null;
            // 
            // categoriesTableAdapter
            // 
            this.categoriesTableAdapter.ClearBeforeFill = true;
            // 
            // factoriesTableAdapter
            // 
            this.factoriesTableAdapter.ClearBeforeFill = true;
            // 
            // subcategoriesTableAdapter
            // 
            this.subcategoriesTableAdapter.ClearBeforeFill = true;
            // 
            // CreateUpdateForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(845, 438);
            this.Controls.Add(this.splitContainer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "CreateUpdateForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Редактирование заказа";
            this.Load += new System.EventHandler(this.CreateUpdateForm_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.TitlePictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.priceNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.shoes_kurnikovaDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.factoriesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.subcategoriesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imagePictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label TitleLabel;
        private System.Windows.Forms.PictureBox TitlePictureBox;
        private shoes_kurnikovaDataSet shoes_kurnikovaDataSet;
        private System.Windows.Forms.BindingSource productsBindingSource;
        private shoes_kurnikovaDataSetTableAdapters.ProductsTableAdapter productsTableAdapter;
        private shoes_kurnikovaDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.PictureBox imagePictureBox;
        private System.Windows.Forms.TextBox product_NameTextBox;
        private System.Windows.Forms.TextBox descriptionTextBox;
        private System.Windows.Forms.TextBox compositionTextBox;
        private System.Windows.Forms.ComboBox id_FactoryComboBox;
        private System.Windows.Forms.ComboBox id_SubcategoryComboBox;
        private System.Windows.Forms.ComboBox id_CategoryComboBox;
        private shoes_kurnikovaDataSetTableAdapters.CategoriesTableAdapter categoriesTableAdapter;
        private System.Windows.Forms.BindingSource categoriesBindingSource;
        private shoes_kurnikovaDataSetTableAdapters.SubcategoriesTableAdapter subcategoriesTableAdapter;
        private System.Windows.Forms.BindingSource subcategoriesBindingSource;
        private shoes_kurnikovaDataSetTableAdapters.FactoriesTableAdapter factoriesTableAdapter;
        private System.Windows.Forms.BindingSource factoriesBindingSource;
        private System.Windows.Forms.NumericUpDown priceNumericUpDown;
        private System.Windows.Forms.Button CancelButton;
        private System.Windows.Forms.Button SaveButton;
    }
}