namespace Supermarket.View
{
    partial class CategoryForm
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
            DgCategory = new DataGridView();
            IdPayMode = new DataGridViewTextBoxColumn();
            NamePayMode = new DataGridViewTextBoxColumn();
            Observation = new DataGridViewTextBoxColumn();
            Commands = new GroupBox();
            btnClose = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnNew = new Button();
            Data = new GroupBox();
            txtObservation = new TextBox();
            lblObservation = new Label();
            txtName = new TextBox();
            txtId = new TextBox();
            lblName = new Label();
            lblId = new Label();
            ((System.ComponentModel.ISupportInitialize)DgCategory).BeginInit();
            Commands.SuspendLayout();
            Data.SuspendLayout();
            SuspendLayout();
            // 
            // DgCategory
            // 
            DgCategory.AllowUserToAddRows = false;
            DgCategory.AllowUserToDeleteRows = false;
            DgCategory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgCategory.Columns.AddRange(new DataGridViewColumn[] { IdPayMode, NamePayMode, Observation });
            DgCategory.Location = new Point(51, 243);
            DgCategory.Name = "DgCategory";
            DgCategory.ReadOnly = true;
            DgCategory.RowHeadersWidth = 51;
            DgCategory.RowTemplate.Height = 29;
            DgCategory.Size = new Size(391, 174);
            DgCategory.TabIndex = 5;
            DgCategory.Click += DgCategory_Click;
            // 
            // IdPayMode
            // 
            IdPayMode.HeaderText = "Id";
            IdPayMode.MinimumWidth = 6;
            IdPayMode.Name = "IdPayMode";
            IdPayMode.ReadOnly = true;
            IdPayMode.Resizable = DataGridViewTriState.False;
            IdPayMode.Width = 50;
            // 
            // NamePayMode
            // 
            NamePayMode.HeaderText = "Name";
            NamePayMode.MinimumWidth = 6;
            NamePayMode.Name = "NamePayMode";
            NamePayMode.ReadOnly = true;
            NamePayMode.Resizable = DataGridViewTriState.False;
            NamePayMode.Width = 130;
            // 
            // Observation
            // 
            Observation.HeaderText = "Observation";
            Observation.MinimumWidth = 6;
            Observation.Name = "Observation";
            Observation.ReadOnly = true;
            Observation.Width = 158;
            // 
            // Commands
            // 
            Commands.Controls.Add(btnClose);
            Commands.Controls.Add(btnDelete);
            Commands.Controls.Add(btnEdit);
            Commands.Controls.Add(btnNew);
            Commands.Location = new Point(500, 34);
            Commands.Name = "Commands";
            Commands.Size = new Size(249, 383);
            Commands.TabIndex = 4;
            Commands.TabStop = false;
            Commands.Text = "Commands";
            // 
            // btnClose
            // 
            btnClose.Image = Properties.Resources.cerrar;
            btnClose.ImageAlign = ContentAlignment.TopCenter;
            btnClose.Location = new Point(68, 292);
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
            btnDelete.Location = new Point(68, 209);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(114, 68);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "&Delete";
            btnDelete.TextImageRelation = TextImageRelation.ImageAboveText;
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // btnEdit
            // 
            btnEdit.Image = Properties.Resources.edit;
            btnEdit.ImageAlign = ContentAlignment.TopCenter;
            btnEdit.Location = new Point(68, 125);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(114, 68);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "&Edit";
            btnEdit.TextImageRelation = TextImageRelation.ImageAboveText;
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click_1;
            // 
            // btnNew
            // 
            btnNew.Image = Properties.Resources._new;
            btnNew.ImageAlign = ContentAlignment.TopCenter;
            btnNew.Location = new Point(68, 42);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(114, 68);
            btnNew.TabIndex = 0;
            btnNew.Text = "&New";
            btnNew.TextImageRelation = TextImageRelation.ImageAboveText;
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click_1;
            // 
            // Data
            // 
            Data.Controls.Add(txtObservation);
            Data.Controls.Add(lblObservation);
            Data.Controls.Add(txtName);
            Data.Controls.Add(txtId);
            Data.Controls.Add(lblName);
            Data.Controls.Add(lblId);
            Data.Location = new Point(51, 34);
            Data.Name = "Data";
            Data.Size = new Size(391, 193);
            Data.TabIndex = 3;
            Data.TabStop = false;
            Data.Text = "Data";
            // 
            // txtObservation
            // 
            txtObservation.Enabled = false;
            txtObservation.Location = new Point(133, 130);
            txtObservation.Name = "txtObservation";
            txtObservation.Size = new Size(199, 27);
            txtObservation.TabIndex = 5;
            txtObservation.TextAlign = HorizontalAlignment.Right;
            // 
            // lblObservation
            // 
            lblObservation.AutoSize = true;
            lblObservation.Location = new Point(25, 133);
            lblObservation.Name = "lblObservation";
            lblObservation.Size = new Size(89, 20);
            lblObservation.TabIndex = 4;
            lblObservation.Text = "Observation";
            // 
            // txtName
            // 
            txtName.Enabled = false;
            txtName.Location = new Point(133, 83);
            txtName.Name = "txtName";
            txtName.Size = new Size(199, 27);
            txtName.TabIndex = 3;
            txtName.TextAlign = HorizontalAlignment.Right;
            // 
            // txtId
            // 
            txtId.Enabled = false;
            txtId.Location = new Point(133, 39);
            txtId.Name = "txtId";
            txtId.Size = new Size(199, 27);
            txtId.TabIndex = 2;
            txtId.TextAlign = HorizontalAlignment.Right;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(25, 85);
            lblName.Name = "lblName";
            lblName.Size = new Size(49, 20);
            lblName.TabIndex = 1;
            lblName.Text = "Name";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(25, 42);
            lblId.Name = "lblId";
            lblId.Size = new Size(22, 20);
            lblId.TabIndex = 0;
            lblId.Text = "Id";
            // 
            // CategoryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            ControlBox = false;
            Controls.Add(DgCategory);
            Controls.Add(Commands);
            Controls.Add(Data);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "CategoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Category Management";
            ((System.ComponentModel.ISupportInitialize)DgCategory).EndInit();
            Commands.ResumeLayout(false);
            Data.ResumeLayout(false);
            Data.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView DgCategory;
        private GroupBox Commands;
        private Button btnClose;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnNew;
        private GroupBox Data;
        private TextBox txtName;
        private TextBox txtId;
        private Label lblName;
        private Label lblId;
        private TextBox txtObservation;
        private Label lblObservation;
        private DataGridViewTextBoxColumn IdPayMode;
        private DataGridViewTextBoxColumn NamePayMode;
        private DataGridViewTextBoxColumn Observation;
    }
}