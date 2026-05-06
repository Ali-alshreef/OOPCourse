namespace Week1
{
    partial class Form1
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
            menuStrip1 = new MenuStrip();
            الطلابToolStripMenuItem = new ToolStripMenuItem();
            اضافةطالبجديToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripMenuItem();
            MnuListStudents = new ToolStripMenuItem();
            الموادالدراسيةToolStripMenuItem = new ToolStripMenuItem();
            اضافةمادةToolStripMenuItem = new ToolStripMenuItem();
            عرضالموادالدراسيةToolStripMenuItem = new ToolStripMenuItem();
            button1 = new Button();
            label2 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { الطلابToolStripMenuItem, الموادالدراسيةToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(686, 40);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // الطلابToolStripMenuItem
            // 
            الطلابToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { اضافةطالبجديToolStripMenuItem, MnuListStudents });
            الطلابToolStripMenuItem.Image = Properties.Resources.person;
            الطلابToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            الطلابToolStripMenuItem.Name = "الطلابToolStripMenuItem";
            الطلابToolStripMenuItem.Size = new Size(86, 36);
            الطلابToolStripMenuItem.Text = "الطلاب";
            الطلابToolStripMenuItem.TextImageRelation = TextImageRelation.TextBeforeImage;
            الطلابToolStripMenuItem.Click += الطلابToolStripMenuItem_Click;
            // 
            // اضافةطالبجديToolStripMenuItem
            // 
            اضافةطالبجديToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem2 });
            اضافةطالبجديToolStripMenuItem.Image = Properties.Resources.personeAdd;
            اضافةطالبجديToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            اضافةطالبجديToolStripMenuItem.Name = "اضافةطالبجديToolStripMenuItem";
            اضافةطالبجديToolStripMenuItem.Size = new Size(177, 38);
            اضافةطالبجديToolStripMenuItem.Text = "اضافة طالب جديد";
            اضافةطالبجديToolStripMenuItem.Click += اضافةطالبجديToolStripMenuItem_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem3 });
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(98, 22);
            toolStripMenuItem2.Text = "1111";
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(104, 22);
            toolStripMenuItem3.Text = "22222";
            // 
            // MnuListStudents
            // 
            MnuListStudents.Name = "MnuListStudents";
            MnuListStudents.Size = new Size(177, 38);
            MnuListStudents.Text = "عرض كل الطلاب";
            MnuListStudents.Click += MnuListStudents_Click;
            // 
            // الموادالدراسيةToolStripMenuItem
            // 
            الموادالدراسيةToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { اضافةمادةToolStripMenuItem, عرضالموادالدراسيةToolStripMenuItem });
            الموادالدراسيةToolStripMenuItem.Name = "الموادالدراسيةToolStripMenuItem";
            الموادالدراسيةToolStripMenuItem.Size = new Size(91, 36);
            الموادالدراسيةToolStripMenuItem.Text = "المواد الدراسية";
            // 
            // اضافةمادةToolStripMenuItem
            // 
            اضافةمادةToolStripMenuItem.Name = "اضافةمادةToolStripMenuItem";
            اضافةمادةToolStripMenuItem.Size = new Size(176, 22);
            اضافةمادةToolStripMenuItem.Text = "اضافة مادة";
            // 
            // عرضالموادالدراسيةToolStripMenuItem
            // 
            عرضالموادالدراسيةToolStripMenuItem.Name = "عرضالموادالدراسيةToolStripMenuItem";
            عرضالموادالدراسيةToolStripMenuItem.Size = new Size(176, 22);
            عرضالموادالدراسيةToolStripMenuItem.Text = "عرض المواد الدراسية";
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.Red;
            button1.FlatAppearance.MouseOverBackColor = Color.Green;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("29LT Bukra", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Image = Properties.Resources.Addicon;
            button1.ImageAlign = ContentAlignment.MiddleRight;
            button1.Location = new Point(370, 301);
            button1.Name = "button1";
            button1.Size = new Size(86, 46);
            button1.TabIndex = 1;
            button1.Text = "نسخ";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("29LT Bukra", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(439, 162);
            label2.Name = "label2";
            label2.Size = new Size(196, 20);
            label2.TabIndex = 3;
            label2.Text = "ادخل الاسم جواز السفر";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.CharacterCasing = CharacterCasing.Upper;
            textBox1.Cursor = Cursors.Hand;
            textBox1.ForeColor = Color.Black;
            textBox1.Location = new Point(131, 159);
            textBox1.MaxLength = 12;
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Enter Your Email";
            textBox1.Size = new Size(267, 23);
            textBox1.TabIndex = 4;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.White;
            textBox2.CharacterCasing = CharacterCasing.Upper;
            textBox2.Cursor = Cursors.Hand;
            textBox2.ForeColor = Color.Black;
            textBox2.Location = new Point(131, 217);
            textBox2.MaxLength = 12;
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Enter Your Email";
            textBox2.Size = new Size(267, 23);
            textBox2.TabIndex = 5;
            textBox2.TextAlign = HorizontalAlignment.Center;
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseDownBackColor = Color.Red;
            button2.FlatAppearance.MouseOverBackColor = Color.Green;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("29LT Bukra", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Image = Properties.Resources.Addicon;
            button2.ImageAlign = ContentAlignment.MiddleRight;
            button2.Location = new Point(50, 301);
            button2.Name = "button2";
            button2.Size = new Size(86, 46);
            button2.TabIndex = 6;
            button2.Text = "لصق";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.White;
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseDownBackColor = Color.Red;
            button3.FlatAppearance.MouseOverBackColor = Color.Green;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("29LT Bukra", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Image = Properties.Resources.Addicon;
            button3.ImageAlign = ContentAlignment.MiddleRight;
            button3.Location = new Point(189, 301);
            button3.Name = "button3";
            button3.Size = new Size(86, 46);
            button3.TabIndex = 7;
            button3.Text = "قص";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.White;
            button4.Cursor = Cursors.Hand;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatAppearance.MouseDownBackColor = Color.Red;
            button4.FlatAppearance.MouseOverBackColor = Color.Green;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("29LT Bukra", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.Image = Properties.Resources.Addicon;
            button4.ImageAlign = ContentAlignment.MiddleRight;
            button4.Location = new Point(189, 373);
            button4.Name = "button4";
            button4.Size = new Size(86, 46);
            button4.TabIndex = 8;
            button4.Text = "تحديد";
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(686, 458);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem الطلابToolStripMenuItem;
        private ToolStripMenuItem اضافةطالبجديToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem toolStripMenuItem3;
        private ToolStripMenuItem MnuListStudents;
        private ToolStripMenuItem الموادالدراسيةToolStripMenuItem;
        private ToolStripMenuItem اضافةمادةToolStripMenuItem;
        private ToolStripMenuItem عرضالموادالدراسيةToolStripMenuItem;
        private Button button1;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button2;
        private Button button3;
        private Button button4;
    }
}