namespace PasportSD
{
    partial class Form1
    {
        /// <summary>
        /// Требуется переменная конструктора.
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

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Обязательный метод для поддержки конструктора - не изменяйте
        /// содержимое данного метода при помощи редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.VesselsDataGrid = new System.Windows.Forms.DataGridView();
            this.txtSerial = new System.Windows.Forms.TextBox();
            this.txtDrawing = new System.Windows.Forms.TextBox();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.txtPressure = new System.Windows.Forms.TextBox();
            this.labelSerial = new System.Windows.Forms.Label();
            this.labelDrawing = new System.Windows.Forms.Label();
            this.labelLocation = new System.Windows.Forms.Label();
            this.labelPressure = new System.Windows.Forms.Label();
            this.txtMedium = new System.Windows.Forms.TextBox();
            this.labelMedium = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dtnDelete = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.VesselsDataGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(653, 389);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dtnDelete);
            this.tabPage1.Controls.Add(this.btnAdd);
            this.tabPage1.Controls.Add(this.labelMedium);
            this.tabPage1.Controls.Add(this.txtMedium);
            this.tabPage1.Controls.Add(this.labelPressure);
            this.tabPage1.Controls.Add(this.labelLocation);
            this.tabPage1.Controls.Add(this.labelDrawing);
            this.tabPage1.Controls.Add(this.labelSerial);
            this.tabPage1.Controls.Add(this.txtPressure);
            this.tabPage1.Controls.Add(this.txtLocation);
            this.tabPage1.Controls.Add(this.txtDrawing);
            this.tabPage1.Controls.Add(this.txtSerial);
            this.tabPage1.Controls.Add(this.VesselsDataGrid);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(645, 363);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Сосуд";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dataGridView1);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(645, 363);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Отгрузка и приемка";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // VesselsDataGrid
            // 
            this.VesselsDataGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.VesselsDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.VesselsDataGrid.Location = new System.Drawing.Point(6, 6);
            this.VesselsDataGrid.Name = "VesselsDataGrid";
            this.VesselsDataGrid.Size = new System.Drawing.Size(333, 351);
            this.VesselsDataGrid.TabIndex = 0;
            // 
            // txtSerial
            // 
            this.txtSerial.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSerial.Location = new System.Drawing.Point(346, 7);
            this.txtSerial.Name = "txtSerial";
            this.txtSerial.Size = new System.Drawing.Size(293, 20);
            this.txtSerial.TabIndex = 1;
            this.txtSerial.TextChanged += new System.EventHandler(this.txtSerial_TextChanged);
            // 
            // txtDrawing
            // 
            this.txtDrawing.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDrawing.Location = new System.Drawing.Point(346, 33);
            this.txtDrawing.Name = "txtDrawing";
            this.txtDrawing.Size = new System.Drawing.Size(293, 20);
            this.txtDrawing.TabIndex = 2;
            this.txtDrawing.TextChanged += new System.EventHandler(this.txtDrawing_TextChanged);
            // 
            // txtLocation
            // 
            this.txtLocation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLocation.Location = new System.Drawing.Point(346, 59);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(293, 20);
            this.txtLocation.TabIndex = 3;
            this.txtLocation.TextChanged += new System.EventHandler(this.txtLocation_TextChanged);
            // 
            // txtPressure
            // 
            this.txtPressure.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPressure.Location = new System.Drawing.Point(346, 85);
            this.txtPressure.Name = "txtPressure";
            this.txtPressure.Size = new System.Drawing.Size(293, 20);
            this.txtPressure.TabIndex = 4;
            this.txtPressure.TextChanged += new System.EventHandler(this.Pressure_TextChanged);
            // 
            // labelSerial
            // 
            this.labelSerial.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelSerial.AutoSize = true;
            this.labelSerial.Enabled = false;
            this.labelSerial.Location = new System.Drawing.Point(348, 11);
            this.labelSerial.Name = "labelSerial";
            this.labelSerial.Size = new System.Drawing.Size(38, 13);
            this.labelSerial.TabIndex = 5;
            this.labelSerial.Text = "Серия";
            // 
            // labelDrawing
            // 
            this.labelDrawing.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelDrawing.AutoSize = true;
            this.labelDrawing.Enabled = false;
            this.labelDrawing.Location = new System.Drawing.Point(349, 36);
            this.labelDrawing.Name = "labelDrawing";
            this.labelDrawing.Size = new System.Drawing.Size(86, 13);
            this.labelDrawing.TabIndex = 6;
            this.labelDrawing.Text = "Номер чертежа";
            // 
            // labelLocation
            // 
            this.labelLocation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelLocation.AutoSize = true;
            this.labelLocation.Enabled = false;
            this.labelLocation.Location = new System.Drawing.Point(349, 62);
            this.labelLocation.Name = "labelLocation";
            this.labelLocation.Size = new System.Drawing.Size(95, 13);
            this.labelLocation.TabIndex = 7;
            this.labelLocation.Text = "Местоположение";
            // 
            // labelPressure
            // 
            this.labelPressure.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPressure.AutoSize = true;
            this.labelPressure.Enabled = false;
            this.labelPressure.Location = new System.Drawing.Point(349, 89);
            this.labelPressure.Name = "labelPressure";
            this.labelPressure.Size = new System.Drawing.Size(58, 13);
            this.labelPressure.TabIndex = 8;
            this.labelPressure.Text = "Давление";
            // 
            // txtMedium
            // 
            this.txtMedium.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMedium.Location = new System.Drawing.Point(345, 111);
            this.txtMedium.Name = "txtMedium";
            this.txtMedium.Size = new System.Drawing.Size(294, 20);
            this.txtMedium.TabIndex = 9;
            this.txtMedium.TextChanged += new System.EventHandler(this.txtMedium_TextChanged);
            // 
            // labelMedium
            // 
            this.labelMedium.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelMedium.AutoSize = true;
            this.labelMedium.Enabled = false;
            this.labelMedium.Location = new System.Drawing.Point(349, 114);
            this.labelMedium.Name = "labelMedium";
            this.labelMedium.Size = new System.Drawing.Size(38, 13);
            this.labelMedium.TabIndex = 10;
            this.labelMedium.Text = "Среда";
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.Location = new System.Drawing.Point(345, 150);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(136, 23);
            this.btnAdd.TabIndex = 11;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dtnDelete
            // 
            this.dtnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtnDelete.Location = new System.Drawing.Point(506, 150);
            this.dtnDelete.Name = "dtnDelete";
            this.dtnDelete.Size = new System.Drawing.Size(133, 23);
            this.dtnDelete.TabIndex = 12;
            this.dtnDelete.Text = "Удалить";
            this.dtnDelete.UseVisualStyleBackColor = true;
            this.dtnDelete.Click += new System.EventHandler(this.dtnDelete_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(6, 6);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(349, 351);
            this.dataGridView1.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(677, 413);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.VesselsDataGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button dtnDelete;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label labelMedium;
        private System.Windows.Forms.TextBox txtMedium;
        private System.Windows.Forms.Label labelPressure;
        private System.Windows.Forms.Label labelLocation;
        private System.Windows.Forms.Label labelDrawing;
        private System.Windows.Forms.Label labelSerial;
        private System.Windows.Forms.TextBox txtPressure;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.TextBox txtDrawing;
        private System.Windows.Forms.TextBox txtSerial;
        private System.Windows.Forms.DataGridView VesselsDataGrid;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}

