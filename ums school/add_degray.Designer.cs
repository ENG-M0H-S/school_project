namespace ums_school
{
    partial class add_degray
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.co_subject = new System.Windows.Forms.ComboBox();
            this.subjectBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.schoolDataSet1 = new ums_school.SchoolDataSet1();
            this.button1 = new System.Windows.Forms.Button();
            this.txt_deg4 = new System.Windows.Forms.TextBox();
            this.txt_deg3 = new System.Windows.Forms.TextBox();
            this.txt_deg2 = new System.Windows.Forms.TextBox();
            this.txt_deg1 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.co_class = new System.Windows.Forms.ComboBox();
            this.classBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label15 = new System.Windows.Forms.Label();
            this.txt_name = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txt_id = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.classTableAdapter = new ums_school.SchoolDataSet1TableAdapters.classTableAdapter();
            this.subjectTableAdapter = new ums_school.SchoolDataSet1TableAdapters.subjectTableAdapter();
            this.schoolDataSet11 = new ums_school.SchoolDataSet1();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.subjectBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolDataSet1)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.classBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolDataSet11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.DarkCyan;
            this.groupBox1.Controls.Add(this.co_subject);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.txt_deg4);
            this.groupBox1.Controls.Add(this.txt_deg3);
            this.groupBox1.Controls.Add(this.txt_deg2);
            this.groupBox1.Controls.Add(this.txt_deg1);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Enabled = false;
            this.groupBox1.Font = new System.Drawing.Font("Simplified Arabic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(87, 104);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(578, 227);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // co_subject
            // 
            this.co_subject.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.subjectBindingSource, "subject_id", true));
            this.co_subject.DataSource = this.subjectBindingSource;
            this.co_subject.DisplayMember = "subject_name";
            this.co_subject.FormattingEnabled = true;
            this.co_subject.Location = new System.Drawing.Point(451, 91);
            this.co_subject.Name = "co_subject";
            this.co_subject.Size = new System.Drawing.Size(121, 42);
            this.co_subject.TabIndex = 17;
            this.co_subject.ValueMember = "subject_id";
            // 
            // subjectBindingSource
            // 
            this.subjectBindingSource.DataMember = "subject";
            this.subjectBindingSource.DataSource = this.schoolDataSet1;
            // 
            // schoolDataSet1
            // 
            this.schoolDataSet1.DataSetName = "SchoolDataSet1";
            this.schoolDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Simplified Arabic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(164, 164);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(271, 48);
            this.button1.TabIndex = 1;
            this.button1.Text = "إضافة";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txt_deg4
            // 
            this.txt_deg4.Font = new System.Drawing.Font("Simplified Arabic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_deg4.Location = new System.Drawing.Point(19, 94);
            this.txt_deg4.Name = "txt_deg4";
            this.txt_deg4.Size = new System.Drawing.Size(93, 36);
            this.txt_deg4.TabIndex = 16;
            this.txt_deg4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_deg4.TextChanged += new System.EventHandler(this.txt_deg4_TextChanged);
            // 
            // txt_deg3
            // 
            this.txt_deg3.Font = new System.Drawing.Font("Simplified Arabic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_deg3.Location = new System.Drawing.Point(125, 94);
            this.txt_deg3.Name = "txt_deg3";
            this.txt_deg3.Size = new System.Drawing.Size(93, 36);
            this.txt_deg3.TabIndex = 15;
            this.txt_deg3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_deg3.TextChanged += new System.EventHandler(this.txt_deg3_TextChanged);
            // 
            // txt_deg2
            // 
            this.txt_deg2.Font = new System.Drawing.Font("Simplified Arabic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_deg2.Location = new System.Drawing.Point(234, 94);
            this.txt_deg2.Name = "txt_deg2";
            this.txt_deg2.Size = new System.Drawing.Size(93, 36);
            this.txt_deg2.TabIndex = 14;
            this.txt_deg2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_deg2.TextChanged += new System.EventHandler(this.txt_deg2_TextChanged);
            // 
            // txt_deg1
            // 
            this.txt_deg1.Font = new System.Drawing.Font("Simplified Arabic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_deg1.Location = new System.Drawing.Point(342, 94);
            this.txt_deg1.Name = "txt_deg1";
            this.txt_deg1.Size = new System.Drawing.Size(93, 36);
            this.txt_deg1.TabIndex = 13;
            this.txt_deg1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_deg1.TextChanged += new System.EventHandler(this.txt_deg1_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Simplified Arabic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(17, 37);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 41);
            this.label5.TabIndex = 4;
            this.label5.Text = "نهاية العام";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Simplified Arabic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(125, 37);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 41);
            this.label4.TabIndex = 3;
            this.label4.Text = "المحصلة2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Simplified Arabic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(229, 37);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 41);
            this.label3.TabIndex = 2;
            this.label3.Text = "نصف العام";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Simplified Arabic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(342, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 41);
            this.label2.TabIndex = 1;
            this.label2.Text = "المحصلة1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Simplified Arabic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(482, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "المادة";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Navy;
            this.groupBox2.Controls.Add(this.co_class);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.txt_name);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.txt_id);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(18, 29);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(721, 69);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            // 
            // co_class
            // 
            this.co_class.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.classBindingSource, "class_id", true));
            this.co_class.DataSource = this.classBindingSource;
            this.co_class.DisplayMember = "class_name";
            this.co_class.FormattingEnabled = true;
            this.co_class.Location = new System.Drawing.Point(14, 24);
            this.co_class.Name = "co_class";
            this.co_class.Size = new System.Drawing.Size(97, 32);
            this.co_class.TabIndex = 19;
            this.co_class.ValueMember = "class_id";
            // 
            // classBindingSource
            // 
            this.classBindingSource.DataMember = "class";
            this.classBindingSource.DataSource = this.schoolDataSet1;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label15.Location = new System.Drawing.Point(117, 28);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(64, 24);
            this.label15.TabIndex = 18;
            this.label15.Text = "الصف";
            // 
            // txt_name
            // 
            this.txt_name.Enabled = false;
            this.txt_name.Font = new System.Drawing.Font("Simplified Arabic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_name.Location = new System.Drawing.Point(197, 24);
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(257, 36);
            this.txt_name.TabIndex = 17;
            this.txt_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label14.Location = new System.Drawing.Point(462, 28);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(67, 24);
            this.label14.TabIndex = 16;
            this.label14.Text = "الأسم";
            // 
            // txt_id
            // 
            this.txt_id.Font = new System.Drawing.Font("Simplified Arabic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_id.Location = new System.Drawing.Point(562, 24);
            this.txt_id.Name = "txt_id";
            this.txt_id.Size = new System.Drawing.Size(93, 36);
            this.txt_id.TabIndex = 15;
            this.txt_id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_id.TextChanged += new System.EventHandler(this.txt_id_TextChanged_1);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label13.Location = new System.Drawing.Point(661, 28);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(35, 24);
            this.label13.TabIndex = 14;
            this.label13.Text = "ID";
            // 
            // classTableAdapter
            // 
            this.classTableAdapter.ClearBeforeFill = true;
            // 
            // subjectTableAdapter
            // 
            this.subjectTableAdapter.ClearBeforeFill = true;
            // 
            // schoolDataSet11
            // 
            this.schoolDataSet11.DataSetName = "SchoolDataSet1";
            this.schoolDataSet11.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // add_degray
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(751, 383);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "add_degray";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "اضافة الدرجات ";
            this.Load += new System.EventHandler(this.add_degray_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.subjectBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolDataSet1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.classBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolDataSet11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txt_deg4;
        private System.Windows.Forms.TextBox txt_deg3;
        private System.Windows.Forms.TextBox txt_deg2;
        private System.Windows.Forms.TextBox txt_deg1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox co_class;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txt_name;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txt_id;
        private System.Windows.Forms.Label label13;
        private SchoolDataSet1 schoolDataSet1;
        private System.Windows.Forms.BindingSource classBindingSource;
        private SchoolDataSet1TableAdapters.classTableAdapter classTableAdapter;
        private System.Windows.Forms.ComboBox co_subject;
        private System.Windows.Forms.BindingSource subjectBindingSource;
        private SchoolDataSet1TableAdapters.subjectTableAdapter subjectTableAdapter;
        private SchoolDataSet1 schoolDataSet11;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}