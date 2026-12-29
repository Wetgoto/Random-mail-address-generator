namespace TempMail
{
    partial class MainForm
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
            this.Result = new System.Windows.Forms.ListBox();
            this.Number = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.generate = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.history = new System.Windows.Forms.Button();
            this.statusLabel = new System.Windows.Forms.Label();
            this.delete = new System.Windows.Forms.Button();
            this.sign = new System.Windows.Forms.Button();
            this.ClickToCopy = new System.Windows.Forms.CheckBox();
            this.clean = new System.Windows.Forms.Button();
            this.provider = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.mainMenu = new System.Windows.Forms.MainMenu(this.components);
            this.fileMenuItem = new System.Windows.Forms.MenuItem();
            this.openMenuItem = new System.Windows.Forms.MenuItem();
            this.saveMenuItem = new System.Windows.Forms.MenuItem();
            this.saveAsMenuItem = new System.Windows.Forms.MenuItem();
            this.fileSeparator = new System.Windows.Forms.MenuItem();
            this.exitMenuItem = new System.Windows.Forms.MenuItem();
            this.helpMenuItem = new System.Windows.Forms.MenuItem();
            this.projectLinkMenuItem = new System.Windows.Forms.MenuItem();
            this.aboutMenuItem = new System.Windows.Forms.MenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // Result
            // 
            this.Result.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Result.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Result.FormattingEnabled = true;
            this.Result.IntegralHeight = false;
            this.Result.ItemHeight = 26;
            this.Result.Location = new System.Drawing.Point(8, 94);
            this.Result.Name = "Result";
            this.Result.Size = new System.Drawing.Size(356, 370);
            this.Result.TabIndex = 1;
            this.Result.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Result_MouseClick);
            this.Result.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.Result_DrawItem);
            this.Result.SelectedIndexChanged += new System.EventHandler(this.Result_SelectedIndexChanged);
            // 
            // Number
            // 
            this.Number.AutoSize = true;
            this.Number.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Number.Location = new System.Drawing.Point(4, 9);
            this.Number.Name = "Number";
            this.Number.Size = new System.Drawing.Size(122, 21);
            this.Number.TabIndex = 2;
            this.Number.Text = "单次生成数量：";
            this.Number.Click += new System.EventHandler(this.Number_Click);
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(121, 9);
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(54, 23);
            this.numericUpDown1.TabIndex = 3;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // generate
            // 
            this.generate.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.generate.Location = new System.Drawing.Point(407, 6);
            this.generate.Name = "generate";
            this.generate.Size = new System.Drawing.Size(75, 29);
            this.generate.TabIndex = 4;
            this.generate.Text = "生成";
            this.generate.UseVisualStyleBackColor = true;
            this.generate.Click += new System.EventHandler(this.generate_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(3, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 26);
            this.label1.TabIndex = 5;
            this.label1.Text = "结果";
            // 
            // history
            // 
            this.history.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.history.Location = new System.Drawing.Point(326, 6);
            this.history.Name = "history";
            this.history.Size = new System.Drawing.Size(75, 29);
            this.history.TabIndex = 6;
            this.history.Text = "查看历史";
            this.history.UseVisualStyleBackColor = true;
            this.history.Click += new System.EventHandler(this.history_Click);
            // 
            // statusLabel
            // 
            this.statusLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.statusLabel.BackColor = System.Drawing.Color.Transparent;
            this.statusLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.statusLabel.ForeColor = System.Drawing.Color.DimGray;
            this.statusLabel.Location = new System.Drawing.Point(8, 472);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(478, 20);
            this.statusLabel.TabIndex = 10;
            this.statusLabel.Text = "就绪";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // delete
            // 
            this.delete.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.delete.Location = new System.Drawing.Point(370, 129);
            this.delete.Name = "delete";
            this.delete.Size = new System.Drawing.Size(116, 29);
            this.delete.TabIndex = 11;
            this.delete.Text = "删除";
            this.delete.UseVisualStyleBackColor = true;
            this.delete.Click += new System.EventHandler(this.button1_Click);
            // 
            // sign
            // 
            this.sign.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.sign.Location = new System.Drawing.Point(370, 164);
            this.sign.Name = "sign";
            this.sign.Size = new System.Drawing.Size(116, 29);
            this.sign.TabIndex = 12;
            this.sign.Text = "标记无效";
            this.sign.UseVisualStyleBackColor = true;
            this.sign.Click += new System.EventHandler(this.sign_Click);
            // 
            // ClickToCopy
            // 
            this.ClickToCopy.AutoSize = true;
            this.ClickToCopy.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ClickToCopy.Location = new System.Drawing.Point(370, 199);
            this.ClickToCopy.Name = "ClickToCopy";
            this.ClickToCopy.Size = new System.Drawing.Size(118, 24);
            this.ClickToCopy.TabIndex = 13;
            this.ClickToCopy.Text = "单击快速复制";
            this.ClickToCopy.UseVisualStyleBackColor = true;
            this.ClickToCopy.CheckedChanged += new System.EventHandler(this.ClickToCopy_CheckedChanged);
            // 
            // clean
            // 
            this.clean.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.clean.Location = new System.Drawing.Point(370, 94);
            this.clean.Name = "clean";
            this.clean.Size = new System.Drawing.Size(116, 29);
            this.clean.TabIndex = 14;
            this.clean.Text = "清空列表";
            this.clean.UseVisualStyleBackColor = true;
            this.clean.Click += new System.EventHandler(this.button2_Click);
            // 
            // provider
            // 
            this.provider.AutoSize = true;
            this.provider.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.provider.Location = new System.Drawing.Point(4, 35);
            this.provider.Name = "provider";
            this.provider.Size = new System.Drawing.Size(106, 21);
            this.provider.TabIndex = 15;
            this.provider.Text = "邮箱服务商：";
            this.provider.Click += new System.EventHandler(this.provider_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "@gmail.com",
            "@outlook.com",
            "@yahoo.com",
            "@icloud.com",
            "@aol.com",
            "@163.com",
            "@126.com",
            "@qq.com"});
            this.comboBox1.Location = new System.Drawing.Point(121, 35);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 24);
            this.comboBox1.TabIndex = 16;
            this.comboBox1.TextChanged += new System.EventHandler(this.comboBox1_TextChanged);
            // 
            // mainMenu
            // 
            this.mainMenu.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.fileMenuItem,
            this.helpMenuItem});
            // 
            // fileMenuItem
            // 
            this.fileMenuItem.Index = 0;
            this.fileMenuItem.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.openMenuItem,
            this.saveMenuItem,
            this.saveAsMenuItem,
            this.fileSeparator,
            this.exitMenuItem});
            this.fileMenuItem.Text = "文件(&F)";
            // 
            // openMenuItem
            // 
            this.openMenuItem.Index = 0;
            this.openMenuItem.Text = "打开";
            this.openMenuItem.Click += new System.EventHandler(this.FileOpen_Click);
            // 
            // saveMenuItem
            // 
            this.saveMenuItem.Index = 1;
            this.saveMenuItem.Text = "保存";
            this.saveMenuItem.Click += new System.EventHandler(this.FileSave_Click);
            // 
            // saveAsMenuItem
            // 
            this.saveAsMenuItem.Index = 2;
            this.saveAsMenuItem.Text = "保存为...";
            this.saveAsMenuItem.Click += new System.EventHandler(this.FileSaveAs_Click);
            // 
            // fileSeparator
            // 
            this.fileSeparator.Index = 3;
            this.fileSeparator.Text = "-";
            // 
            // exitMenuItem
            // 
            this.exitMenuItem.Index = 4;
            this.exitMenuItem.Text = "退出";
            this.exitMenuItem.Click += new System.EventHandler(this.Exit_Click);
            // 
            // helpMenuItem
            // 
            this.helpMenuItem.Index = 1;
            this.helpMenuItem.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.projectLinkMenuItem,
            this.aboutMenuItem});
            this.helpMenuItem.Text = "帮助(&H)";
            // 
            // projectLinkMenuItem
            // 
            this.projectLinkMenuItem.Index = 0;
            this.projectLinkMenuItem.Text = "项目链接";
            this.projectLinkMenuItem.Click += new System.EventHandler(this.ProjectLink_Click);
            // 
            // aboutMenuItem
            // 
            this.aboutMenuItem.Index = 1;
            this.aboutMenuItem.Text = "关于";
            this.aboutMenuItem.Click += new System.EventHandler(this.About_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(494, 496);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.provider);
            this.Controls.Add(this.clean);
            this.Controls.Add(this.ClickToCopy);
            this.Controls.Add(this.sign);
            this.Controls.Add(this.delete);
            this.Controls.Add(this.history);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.generate);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.Number);
            this.Controls.Add(this.Result);
            this.Controls.Add(this.statusLabel);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Menu = this.mainMenu;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "随机邮箱生成器";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ListBox Result;
        private System.Windows.Forms.Label Number;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button generate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button history;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button delete;
        private System.Windows.Forms.Button sign;
        private System.Windows.Forms.CheckBox ClickToCopy;
        private System.Windows.Forms.Button clean;
        private System.Windows.Forms.Label provider;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.MainMenu mainMenu;
        private System.Windows.Forms.MenuItem fileMenuItem;
        private System.Windows.Forms.MenuItem openMenuItem;
        private System.Windows.Forms.MenuItem saveMenuItem;
        private System.Windows.Forms.MenuItem saveAsMenuItem;
        private System.Windows.Forms.MenuItem fileSeparator;
        private System.Windows.Forms.MenuItem exitMenuItem;
        private System.Windows.Forms.MenuItem helpMenuItem;
        private System.Windows.Forms.MenuItem projectLinkMenuItem;
        private System.Windows.Forms.MenuItem aboutMenuItem;
    }
}
