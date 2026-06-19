namespace HabitTracker.AppForms
{
    partial class HistoryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.label4 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblPercent = new System.Windows.Forms.Label();
            this.lblStreak = new System.Windows.Forms.Label();
            this.lblMissedCount = new System.Windows.Forms.Label();
            this.lblDoneCount = new System.Windows.Forms.Label();
            this.lblStatTitle = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelStats = new System.Windows.Forms.Panel();
            this.monthCalendar = new System.Windows.Forms.MonthCalendar();
            this.cmbHabits = new System.Windows.Forms.ComboBox();
            this.IblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelStats.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.label4);
            this.splitContainer1.Panel1.Controls.Add(this.pictureBox1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.lblStatTitle);
            this.splitContainer1.Panel2.Controls.Add(this.btnClose);
            this.splitContainer1.Panel2.Controls.Add(this.panelStats);
            this.splitContainer1.Panel2.Controls.Add(this.monthCalendar);
            this.splitContainer1.Panel2.Controls.Add(this.cmbHabits);
            this.splitContainer1.Panel2.Controls.Add(this.IblTitle);
            this.splitContainer1.Size = new System.Drawing.Size(800, 450);
            this.splitContainer1.SplitterDistance = 90;
            this.splitContainer1.TabIndex = 12;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label4.Font = new System.Drawing.Font("Comic Sans MS", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(119, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(219, 35);
            this.label4.TabIndex = 1;
            this.label4.Text = "Трекер привычек";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::HabitTracker.Properties.Resources.icon;
            this.pictureBox1.Location = new System.Drawing.Point(12, 9);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(78, 70);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblPercent
            // 
            this.lblPercent.AutoSize = true;
            this.lblPercent.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblPercent.Location = new System.Drawing.Point(15, 125);
            this.lblPercent.Name = "lblPercent";
            this.lblPercent.Size = new System.Drawing.Size(81, 15);
            this.lblPercent.TabIndex = 9;
            this.lblPercent.Text = "Прогресс: 0%";
            // 
            // lblStreak
            // 
            this.lblStreak.AutoSize = true;
            this.lblStreak.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStreak.Location = new System.Drawing.Point(15, 88);
            this.lblStreak.Name = "lblStreak";
            this.lblStreak.Size = new System.Drawing.Size(81, 15);
            this.lblStreak.TabIndex = 8;
            this.lblStreak.Text = "Серия: 0 дней";
            // 
            // lblMissedCount
            // 
            this.lblMissedCount.AutoSize = true;
            this.lblMissedCount.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMissedCount.Location = new System.Drawing.Point(14, 49);
            this.lblMissedCount.Name = "lblMissedCount";
            this.lblMissedCount.Size = new System.Drawing.Size(84, 15);
            this.lblMissedCount.TabIndex = 7;
            this.lblMissedCount.Text = "Пропущено: 0";
            // 
            // lblDoneCount
            // 
            this.lblDoneCount.AutoSize = true;
            this.lblDoneCount.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDoneCount.Location = new System.Drawing.Point(15, 10);
            this.lblDoneCount.Name = "lblDoneCount";
            this.lblDoneCount.Size = new System.Drawing.Size(82, 15);
            this.lblDoneCount.TabIndex = 6;
            this.lblDoneCount.Text = "Выполнено: 0";
            // 
            // lblStatTitle
            // 
            this.lblStatTitle.AutoSize = true;
            this.lblStatTitle.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblStatTitle.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStatTitle.Location = new System.Drawing.Point(25, 90);
            this.lblStatTitle.Name = "lblStatTitle";
            this.lblStatTitle.Size = new System.Drawing.Size(66, 15);
            this.lblStatTitle.TabIndex = 5;
            this.lblStatTitle.Text = "Статистика";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnClose.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnClose.Location = new System.Drawing.Point(343, 303);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(108, 23);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panelStats
            // 
            this.panelStats.Controls.Add(this.lblPercent);
            this.panelStats.Controls.Add(this.lblDoneCount);
            this.panelStats.Controls.Add(this.lblStreak);
            this.panelStats.Controls.Add(this.lblMissedCount);
            this.panelStats.Location = new System.Drawing.Point(521, 112);
            this.panelStats.Name = "panelStats";
            this.panelStats.Size = new System.Drawing.Size(276, 151);
            this.panelStats.TabIndex = 3;
            // 
            // monthCalendar
            // 
            this.monthCalendar.CalendarDimensions = new System.Drawing.Size(3, 1);
            this.monthCalendar.Location = new System.Drawing.Point(9, 112);
            this.monthCalendar.MaxSelectionCount = 1;
            this.monthCalendar.Name = "monthCalendar";
            this.monthCalendar.TabIndex = 2;
            // 
            // cmbHabits
            // 
            this.cmbHabits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHabits.FormattingEnabled = true;
            this.cmbHabits.Location = new System.Drawing.Point(0, 53);
            this.cmbHabits.Name = "cmbHabits";
            this.cmbHabits.Size = new System.Drawing.Size(797, 21);
            this.cmbHabits.TabIndex = 1;
            this.cmbHabits.SelectedIndexChanged += new System.EventHandler(this.cmbHabits_SelectedIndexChanged);
            // 
            // IblTitle
            // 
            this.IblTitle.AutoSize = true;
            this.IblTitle.BackColor = System.Drawing.Color.LightSteelBlue;
            this.IblTitle.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.IblTitle.Location = new System.Drawing.Point(301, 12);
            this.IblTitle.Name = "IblTitle";
            this.IblTitle.Size = new System.Drawing.Size(201, 29);
            this.IblTitle.TabIndex = 0;
            this.IblTitle.Text = "История привычек";
            // 
            // Трекер_привычек
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.splitContainer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Трекер_привычек";
            this.Text = "HistoryForm";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelStats.ResumeLayout(false);
            this.panelStats.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label IblTitle;
        private System.Windows.Forms.Label lblPercent;
        private System.Windows.Forms.Label lblStreak;
        private System.Windows.Forms.Label lblMissedCount;
        private System.Windows.Forms.Label lblDoneCount;
        private System.Windows.Forms.Label lblStatTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.MonthCalendar monthCalendar;
        private System.Windows.Forms.ComboBox cmbHabits;
    }
}