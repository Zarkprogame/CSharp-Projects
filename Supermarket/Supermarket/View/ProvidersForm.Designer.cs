namespace Supermarket.View
{
    partial class ProvidersForm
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
            DgProvider = new DataGridView();
            IdPayMode = new DataGridViewTextBoxColumn();
            NamePayMode = new DataGridViewTextBoxColumn();
            Address = new DataGridViewTextBoxColumn();
            Number = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            btnClose = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnNew = new Button();
            Data = new GroupBox();
            txtNumber = new TextBox();
            txtAddress = new TextBox();
            lblNumber = new Label();
            lblAddress = new Label();
            txtName = new TextBox();
            txtNit = new TextBox();
            lblName = new Label();
            lblNit = new Label();
            ((System.ComponentModel.ISupportInitialize)DgProvider).BeginInit();
            groupBox1.SuspendLayout();
            Data.SuspendLayout();
            SuspendLayout();
            // 
            // DgProvider
            // 
            DgProvider.AllowUserToAddRows = false;
            DgProvider.AllowUserToDeleteRows = false;
            DgProvider.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgProvider.Columns.AddRange(new DataGridViewColumn[] { IdPayMode, NamePayMode, Address, Number });
            DgProvider.Location = new Point(25, 270);
            DgProvider.Name = "DgProvider";
            DgProvider.ReadOnly = true;
            DgProvider.RowHeadersWidth = 51;
            DgProvider.RowTemplate.Height = 29;
            DgProvider.Size = new Size(810, 218);
            DgProvider.TabIndex = 8;
            DgProvider.Click += DgProvider_Click;
            // 
            // IdPayMode
            // 
            IdPayMode.HeaderText = "Id";
            IdPayMode.MinimumWidth = 6;
            IdPayMode.Name = "IdPayMode";
            IdPayMode.ReadOnly = true;
            IdPayMode.Resizable = DataGridViewTriState.False;
            IdPayMode.Width = 124;
            // 
            // NamePayMode
            // 
            NamePayMode.HeaderText = "Name";
            NamePayMode.MinimumWidth = 6;
            NamePayMode.Name = "NamePayMode";
            NamePayMode.ReadOnly = true;
            NamePayMode.Resizable = DataGridViewTriState.False;
            NamePayMode.Width = 213;
            // 
            // Address
            // 
            Address.HeaderText = "Address";
            Address.MinimumWidth = 6;
            Address.Name = "Address";
            Address.ReadOnly = true;
            Address.Width = 250;
            // 
            // Number
            // 
            Number.HeaderText = "Number";
            Number.MinimumWidth = 6;
            Number.Name = "Number";
            Number.ReadOnly = true;
            Number.Width = 170;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnClose);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnEdit);
            groupBox1.Controls.Add(btnNew);
            groupBox1.Location = new Point(474, 21);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(361, 219);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Commands";
            // 
            // btnClose
            // 
            btnClose.Image = Properties.Resources.cerrar;
            btnClose.ImageAlign = ContentAlignment.TopCenter;
            btnClose.Location = new Point(188, 126);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(114, 68);
            btnClose.TabIndex = 3;
            btnClose.Text = "&Close";
            btnClose.TextImageRelation = TextImageRelation.ImageAboveText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnDelete
            // 
            btnDelete.Image = Properties.Resources.delete;
            btnDelete.ImageAlign = ContentAlignment.TopCenter;
            btnDelete.Location = new Point(56, 127);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(114, 68);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "&Delete";
            btnDelete.TextImageRelation = TextImageRelation.ImageAboveText;
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Image = Properties.Resources.edit;
            btnEdit.ImageAlign = ContentAlignment.TopCenter;
            btnEdit.Location = new Point(188, 42);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(114, 68);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "&Edit";
            btnEdit.TextImageRelation = TextImageRelation.ImageAboveText;
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnNew
            // 
            btnNew.Image = Properties.Resources._new;
            btnNew.ImageAlign = ContentAlignment.TopCenter;
            btnNew.Location = new Point(56, 42);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(114, 68);
            btnNew.TabIndex = 0;
            btnNew.Text = "&New";
            btnNew.TextImageRelation = TextImageRelation.ImageAboveText;
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // Data
            // 
            Data.Controls.Add(txtNumber);
            Data.Controls.Add(txtAddress);
            Data.Controls.Add(lblNumber);
            Data.Controls.Add(lblAddress);
            Data.Controls.Add(txtName);
            Data.Controls.Add(txtNit);
            Data.Controls.Add(lblName);
            Data.Controls.Add(lblNit);
            Data.Location = new Point(25, 21);
            Data.Name = "Data";
            Data.Size = new Size(391, 219);
            Data.TabIndex = 6;
            Data.TabStop = false;
            Data.Text = "Data";
            // 
            // txtNumber
            // 
            txtNumber.Enabled = false;
            txtNumber.Location = new Point(107, 171);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(199, 27);
            txtNumber.TabIndex = 7;
            txtNumber.TextAlign = HorizontalAlignment.Right;
            // 
            // txtAddress
            // 
            txtAddress.Enabled = false;
            txtAddress.Location = new Point(107, 127);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(199, 27);
            txtAddress.TabIndex = 6;
            txtAddress.TextAlign = HorizontalAlignment.Right;
            // 
            // lblNumber
            // 
            lblNumber.AutoSize = true;
            lblNumber.Location = new Point(25, 174);
            lblNumber.Name = "lblNumber";
            lblNumber.Size = new Size(63, 20);
            lblNumber.TabIndex = 5;
            lblNumber.Text = "Number";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(25, 130);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(62, 20);
            lblAddress.TabIndex = 4;
            lblAddress.Text = "Address";
            // 
            // txtName
            // 
            txtName.Enabled = false;
            txtName.Location = new Point(107, 87);
            txtName.Name = "txtName";
            txtName.Size = new Size(199, 27);
            txtName.TabIndex = 3;
            txtName.TextAlign = HorizontalAlignment.Right;
            // 
            // txtNit
            // 
            txtNit.Enabled = false;
            txtNit.Location = new Point(107, 39);
            txtNit.Name = "txtNit";
            txtNit.Size = new Size(199, 27);
            txtNit.TabIndex = 2;
            txtNit.TextAlign = HorizontalAlignment.Right;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(25, 90);
            lblName.Name = "lblName";
            lblName.Size = new Size(49, 20);
            lblName.TabIndex = 1;
            lblName.Text = "Name";
            // 
            // lblNit
            // 
            lblNit.AutoSize = true;
            lblNit.Location = new Point(25, 42);
            lblNit.Name = "lblNit";
            lblNit.Size = new Size(29, 20);
            lblNit.TabIndex = 0;
            lblNit.Text = "Nit";
            // 
            // ProvidersForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 503);
            ControlBox = false;
            Controls.Add(DgProvider);
            Controls.Add(groupBox1);
            Controls.Add(Data);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "ProvidersForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Providers Management";
            ((System.ComponentModel.ISupportInitialize)DgProvider).EndInit();
            groupBox1.ResumeLayout(false);
            Data.ResumeLayout(false);
            Data.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView DgProvider;
        private GroupBox groupBox1;
        private Button btnClose;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnNew;
        private GroupBox Data;
        private ComboBox cbCategory;
        private Label lblCategoryId;
        private Label lblStock;
        private TextBox txtStock;
        private TextBox txtPrice;
        private Label lblAddress;
        private TextBox txtName;
        private TextBox txtNit;
        private Label lblName;
        private Label lblNit;
        private DataGridViewTextBoxColumn IdPayMode;
        private DataGridViewTextBoxColumn NamePayMode;
        private DataGridViewTextBoxColumn Address;
        private DataGridViewTextBoxColumn Number;
        private TextBox txtNumber;
        private TextBox txtAddress;
        private Label lblNumber;
    }
}