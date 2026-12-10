namespace PROJECT
{
    partial class AdminForm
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
            this.dgvReviews = new System.Windows.Forms.DataGridView();
            this.cmbFilterCategory = new System.Windows.Forms.ComboBox();
            this.cmbFilterRating = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnShowCritical = new System.Windows.Forms.Button();
            this.lblAverageAll = new System.Windows.Forms.Label();
            this.lblAverageByCategory = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvReviews
            // 
            this.dgvReviews.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReviews.Location = new System.Drawing.Point(12, 12);
            this.dgvReviews.Name = "dgvReviews";
            this.dgvReviews.RowHeadersWidth = 62;
            this.dgvReviews.RowTemplate.Height = 28;
            this.dgvReviews.Size = new System.Drawing.Size(372, 150);
            this.dgvReviews.TabIndex = 0;
            // 
            // cmbFilterCategory
            // 
            this.cmbFilterCategory.FormattingEnabled = true;
            this.cmbFilterCategory.Items.AddRange(new object[] {
            "Все",
            "Сервис",
            "Качество товара",
            "Скорость работы",
            "ИТ-поддержка"});
            this.cmbFilterCategory.Location = new System.Drawing.Point(12, 177);
            this.cmbFilterCategory.Name = "cmbFilterCategory";
            this.cmbFilterCategory.Size = new System.Drawing.Size(121, 28);
            this.cmbFilterCategory.TabIndex = 1;
            this.cmbFilterCategory.SelectedIndexChanged += new System.EventHandler(this.cmbFilterCategory_SelectedIndexChanged);
            // 
            // cmbFilterRating
            // 
            this.cmbFilterRating.FormattingEnabled = true;
            this.cmbFilterRating.Items.AddRange(new object[] {
            "Все",
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.cmbFilterRating.Location = new System.Drawing.Point(13, 212);
            this.cmbFilterRating.Name = "cmbFilterRating";
            this.cmbFilterRating.Size = new System.Drawing.Size(121, 28);
            this.cmbFilterRating.TabIndex = 2;
            this.cmbFilterRating.SelectedIndexChanged += new System.EventHandler(this.cmbFilterRating_SelectedIndexChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(13, 246);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 47);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnShowCritical
            // 
            this.btnShowCritical.Location = new System.Drawing.Point(13, 300);
            this.btnShowCritical.Name = "btnShowCritical";
            this.btnShowCritical.Size = new System.Drawing.Size(120, 51);
            this.btnShowCritical.TabIndex = 4;
            this.btnShowCritical.Text = "Критические";
            this.btnShowCritical.UseVisualStyleBackColor = true;
            this.btnShowCritical.Click += new System.EventHandler(this.btnShowCritical_Click);
            // 
            // lblAverageAll
            // 
            this.lblAverageAll.AutoSize = true;
            this.lblAverageAll.Location = new System.Drawing.Point(309, 215);
            this.lblAverageAll.Name = "lblAverageAll";
            this.lblAverageAll.Size = new System.Drawing.Size(51, 20);
            this.lblAverageAll.TabIndex = 5;
            this.lblAverageAll.Text = "label1";
            // 
            // lblAverageByCategory
            // 
            this.lblAverageByCategory.AutoSize = true;
            this.lblAverageByCategory.Location = new System.Drawing.Point(165, 215);
            this.lblAverageByCategory.Name = "lblAverageByCategory";
            this.lblAverageByCategory.Size = new System.Drawing.Size(51, 20);
            this.lblAverageByCategory.TabIndex = 6;
            this.lblAverageByCategory.Text = "label2";
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1251, 632);
            this.Controls.Add(this.lblAverageByCategory);
            this.Controls.Add(this.lblAverageAll);
            this.Controls.Add(this.btnShowCritical);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.cmbFilterRating);
            this.Controls.Add(this.cmbFilterCategory);
            this.Controls.Add(this.dgvReviews);
            this.Name = "AdminForm";
            this.Text = "AdminForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvReviews;
        private System.Windows.Forms.ComboBox cmbFilterCategory;
        private System.Windows.Forms.ComboBox cmbFilterRating;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnShowCritical;
        private System.Windows.Forms.Label lblAverageAll;
        private System.Windows.Forms.Label lblAverageByCategory;
    }
}