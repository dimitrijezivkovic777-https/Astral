using System;
using System.Drawing;
using System.Windows.Forms;

namespace Astral
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            this.txtNameA = new TextBox();
            this.dtpBirth = new DateTimePicker();
            this.cmbSign = new ComboBox();
            this.btnShow = new Button();
            this.picSymbolA = new PictureBox();
            this.rtbInfoA = new RichTextBox();

            this.txtNameB = new TextBox();
            this.dtpBirthB = new DateTimePicker();
            this.cmbSignB = new ComboBox();
            this.btnShowB = new Button();
            this.picSymbolB = new PictureBox();
            this.rtbInfoB = new RichTextBox();

            this.btnCompare = new Button();
            this.rtbCompare = new RichTextBox();
            this.lblPick = new Label();
            this.lblOr = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.picSymbolA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSymbolB)).BeginInit();
            this.SuspendLayout();
            // Form theme colors
            var bgPurple = Color.FromArgb(18, 4, 42); // deep purple
            var panelPurple = Color.FromArgb(34, 6, 68);
            var neonBlue = Color.FromArgb(0, 229, 255);
            var neonAccent = Color.FromArgb(128, 0, 255);
            var textFont = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            // 
            // Person A controls (left)
            // 
            this.lblPick.AutoSize = true;
            this.lblPick.Location = new Point(20, 16);
            this.lblPick.Name = "lblPick";
            this.lblPick.Size = new Size(80, 15);
            this.lblPick.Text = "Person A:";
            this.lblPick.ForeColor = neonBlue;
            this.lblPick.Font = textFont;

            this.txtNameA.Location = new Point(20, 40);
            this.txtNameA.Name = "txtNameA";
            this.txtNameA.PlaceholderText = "Name";
            this.txtNameA.Size = new Size(180, 26);
            this.txtNameA.BackColor = panelPurple;
            this.txtNameA.ForeColor = neonBlue;
            this.txtNameA.BorderStyle = BorderStyle.None;
            this.txtNameA.Font = textFont;

            this.dtpBirth.Location = new Point(210, 40);
            this.dtpBirth.Name = "dtpBirth";
            this.dtpBirth.Size = new Size(200, 26);
            this.dtpBirth.CalendarForeColor = neonBlue;
            this.dtpBirth.CalendarMonthBackground = panelPurple;
            this.dtpBirth.Font = textFont;

            this.cmbSign.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSign.FormattingEnabled = true;
            this.cmbSign.Location = new Point(430, 40);
            this.cmbSign.Name = "cmbSign";
            this.cmbSign.Size = new Size(160, 26);
            this.cmbSign.BackColor = panelPurple;
            this.cmbSign.ForeColor = neonBlue;
            this.cmbSign.Font = textFont;

            this.btnShow.Location = new Point(600, 38);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new Size(95, 30);
            this.btnShow.TabIndex = 2;
            this.btnShow.Text = "Show A";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.BackColor = neonBlue;
            this.btnShow.ForeColor = bgPurple;
            this.btnShow.FlatStyle = FlatStyle.Flat;
            this.btnShow.Font = textFont;
            this.btnShow.FlatAppearance.BorderSize = 0;
            this.btnShow.Click += new EventHandler(this.btnShow_Click);

            this.picSymbolA.BorderStyle = BorderStyle.None;
            this.picSymbolA.Location = new Point(720, 16);
            this.picSymbolA.Name = "picSymbolA";
            this.picSymbolA.Size = new Size(140, 140);
            this.picSymbolA.BackColor = Color.FromArgb(28, 8, 56);
            this.picSymbolA.SizeMode = PictureBoxSizeMode.CenterImage;

            this.rtbInfoA.Location = new Point(20, 90);
            this.rtbInfoA.Name = "rtbInfoA";
            this.rtbInfoA.ReadOnly = true;
            this.rtbInfoA.Size = new Size(420, 380);
            this.rtbInfoA.TabIndex = 3;
            this.rtbInfoA.Text = "";
            this.rtbInfoA.BackColor = panelPurple;
            this.rtbInfoA.ForeColor = neonBlue;
            this.rtbInfoA.BorderStyle = BorderStyle.None;
            this.rtbInfoA.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

            // Person B controls (right)
            // 
            this.lblOr.AutoSize = true;
            this.lblOr.Location = new Point(780, 16);
            this.lblOr.Name = "lblOr";
            this.lblOr.Size = new Size(80, 15);
            this.lblOr.Text = "Person B:";
            this.lblOr.ForeColor = neonBlue;
            this.lblOr.Font = textFont;

            this.txtNameB.Location = new Point(780, 40);
            this.txtNameB.Name = "txtNameB";
            this.txtNameB.PlaceholderText = "Name";
            this.txtNameB.Size = new Size(180, 26);
            this.txtNameB.BackColor = panelPurple;
            this.txtNameB.ForeColor = neonBlue;
            this.txtNameB.BorderStyle = BorderStyle.None;
            this.txtNameB.Font = textFont;

            this.dtpBirthB.Location = new Point(970, 40);
            this.dtpBirthB.Name = "dtpBirthB";
            this.dtpBirthB.Size = new Size(200, 26);
            this.dtpBirthB.CalendarForeColor = neonBlue;
            this.dtpBirthB.CalendarMonthBackground = panelPurple;
            this.dtpBirthB.Font = textFont;

            this.cmbSignB.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSignB.FormattingEnabled = true;
            this.cmbSignB.Location = new Point(1180, 40);
            this.cmbSignB.Name = "cmbSignB";
            this.cmbSignB.Size = new Size(160, 26);
            this.cmbSignB.BackColor = panelPurple;
            this.cmbSignB.ForeColor = neonBlue;
            this.cmbSignB.Font = textFont;

            this.btnShowB.Location = new Point(1360, 38);
            this.btnShowB.Name = "btnShowB";
            this.btnShowB.Size = new Size(95, 30);
            this.btnShowB.TabIndex = 2;
            this.btnShowB.Text = "Show B";
            this.btnShowB.UseVisualStyleBackColor = false;
            this.btnShowB.BackColor = neonBlue;
            this.btnShowB.ForeColor = bgPurple;
            this.btnShowB.FlatStyle = FlatStyle.Flat;
            this.btnShowB.Font = textFont;
            this.btnShowB.FlatAppearance.BorderSize = 0;
            this.btnShowB.Click += new EventHandler(this.btnShowB_Click);

            this.picSymbolB.BorderStyle = BorderStyle.None;
            this.picSymbolB.Location = new Point(1370, 16);
            this.picSymbolB.Name = "picSymbolB";
            this.picSymbolB.Size = new Size(140, 140);
            this.picSymbolB.BackColor = Color.FromArgb(28, 8, 56);
            this.picSymbolB.SizeMode = PictureBoxSizeMode.CenterImage;

            this.rtbInfoB.Location = new Point(780, 90);
            this.rtbInfoB.Name = "rtbInfoB";
            this.rtbInfoB.ReadOnly = true;
            this.rtbInfoB.Size = new Size(420, 380);
            this.rtbInfoB.TabIndex = 3;
            this.rtbInfoB.Text = "";
            this.rtbInfoB.BackColor = panelPurple;
            this.rtbInfoB.ForeColor = neonBlue;
            this.rtbInfoB.BorderStyle = BorderStyle.None;
            this.rtbInfoB.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

            // Comparison controls (center bottom)
            // 
            this.btnCompare.Location = new Point(520, 480);
            this.btnCompare.Name = "btnCompare";
            this.btnCompare.Size = new Size(160, 36);
            this.btnCompare.TabIndex = 4;
            this.btnCompare.Text = "Compare";
            this.btnCompare.UseVisualStyleBackColor = false;
            this.btnCompare.BackColor = neonBlue;
            this.btnCompare.ForeColor = bgPurple;
            this.btnCompare.FlatStyle = FlatStyle.Flat;
            this.btnCompare.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnCompare.FlatAppearance.BorderSize = 0;
            this.btnCompare.Click += new EventHandler(this.btnCompare_Click);

            this.rtbCompare.Location = new Point(520, 530);
            this.rtbCompare.Name = "rtbCompare";
            this.rtbCompare.ReadOnly = true;
            this.rtbCompare.Size = new Size(420, 220);
            this.rtbCompare.TabIndex = 5;
            this.rtbCompare.Text = "";
            this.rtbCompare.BackColor = Color.FromArgb(20, 6, 50);
            this.rtbCompare.ForeColor = neonBlue;
            this.rtbCompare.BorderStyle = BorderStyle.None;
            this.rtbCompare.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            // 
            // Form1
            // 
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1520, 800);
            this.BackColor = bgPurple;
            // Add controls for A
            this.Controls.Add(this.lblPick);
            this.Controls.Add(this.txtNameA);
            this.Controls.Add(this.dtpBirth);
            this.Controls.Add(this.cmbSign);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.picSymbolA);
            this.Controls.Add(this.rtbInfoA);
            // Add controls for B
            this.Controls.Add(this.lblOr);
            this.Controls.Add(this.txtNameB);
            this.Controls.Add(this.dtpBirthB);
            this.Controls.Add(this.cmbSignB);
            this.Controls.Add(this.btnShowB);
            this.Controls.Add(this.picSymbolB);
            this.Controls.Add(this.rtbInfoB);
            // Comparison
            this.Controls.Add(this.btnCompare);
            this.Controls.Add(this.rtbCompare);
            this.Name = "Form1";
            this.Text = "Astral - Zodiac Professional";
            this.Load += new EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picSymbolA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSymbolB)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblPick;
        private TextBox txtNameA;
        private DateTimePicker dtpBirth;
        private ComboBox cmbSign;
        private Button btnShow;
        private PictureBox picSymbolA;
        private RichTextBox rtbInfoA;

        private Label lblOr;
        private TextBox txtNameB;
        private DateTimePicker dtpBirthB;
        private ComboBox cmbSignB;
        private Button btnShowB;
        private PictureBox picSymbolB;
        private RichTextBox rtbInfoB;

        private Button btnCompare;
        private RichTextBox rtbCompare;

        #endregion
    }
}
