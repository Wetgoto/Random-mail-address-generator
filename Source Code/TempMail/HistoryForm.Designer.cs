namespace TempMail
{
    partial class HistoryForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.history = new System.Windows.Forms.ListBox();
            this.done = new System.Windows.Forms.Button();
            this.delete_selected = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.sign = new System.Windows.Forms.Button();
            this.search = new System.Windows.Forms.Button();
            this.filter = new System.Windows.Forms.Label();
            this.filterComboBox = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // history
            // 
            this.history.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.history.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.history.FormattingEnabled = true;
            this.history.ItemHeight = 24;
            this.history.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.history.Location = new System.Drawing.Point(12, 42);
            this.history.Name = "history";
            this.history.Size = new System.Drawing.Size(347, 388);
            this.history.TabIndex = 0;
            this.history.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.history_DrawItem);
            // 
            // done
            // 
            this.done.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.done.Location = new System.Drawing.Point(365, 401);
            this.done.Name = "done";
            this.done.Size = new System.Drawing.Size(91, 29);
            this.done.TabIndex = 1;
            this.done.Text = "完成";
            this.done.UseVisualStyleBackColor = true;
            this.done.Click += new System.EventHandler(this.done_Click);
            // 
            // delete_selected
            // 
            this.delete_selected.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.delete_selected.Location = new System.Drawing.Point(365, 42);
            this.delete_selected.Name = "delete_selected";
            this.delete_selected.Size = new System.Drawing.Size(91, 29);
            this.delete_selected.TabIndex = 2;
            this.delete_selected.Text = "删除选中";
            this.delete_selected.UseVisualStyleBackColor = true;
            this.delete_selected.Click += new System.EventHandler(this.delete_selected_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(228, 11);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(150, 23);
            this.textBox1.TabIndex = 3;
            this.textBox1.Tag = "";
            // 
            // sign
            // 
            this.sign.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.sign.Location = new System.Drawing.Point(365, 77);
            this.sign.Name = "sign";
            this.sign.Size = new System.Drawing.Size(91, 29);
            this.sign.TabIndex = 4;
            this.sign.Text = "标记无效";
            this.sign.UseVisualStyleBackColor = true;
            this.sign.Click += new System.EventHandler(this.sign_Click);
            // 
            // search
            // 
            this.search.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.search.Location = new System.Drawing.Point(384, 11);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(56, 26);
            this.search.TabIndex = 5;
            this.search.Text = "搜索";
            this.search.UseVisualStyleBackColor = true;
            this.search.Click += new System.EventHandler(this.button1_Click);
            // 
            // filter
            // 
            this.filter.AutoSize = true;
            this.filter.Font = new System.Drawing.Font("Microsoft YaHei UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.filter.Location = new System.Drawing.Point(22, 13);
            this.filter.Name = "filter";
            this.filter.Size = new System.Drawing.Size(46, 24);
            this.filter.TabIndex = 6;
            this.filter.Text = "筛选";
            // 
            // filterComboBox
            // 
            this.filterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.filterComboBox.FormattingEnabled = true;
            this.filterComboBox.Location = new System.Drawing.Point(74, 11);
            this.filterComboBox.Name = "filterComboBox";
            this.filterComboBox.Size = new System.Drawing.Size(148, 24);
            this.filterComboBox.TabIndex = 7;
            this.filterComboBox.SelectedIndexChanged += new System.EventHandler(this.filterComboBox_SelectedIndexChanged);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button1.ForeColor = System.Drawing.Color.Red;
            this.button1.Location = new System.Drawing.Point(365, 112);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(91, 29);
            this.button1.TabIndex = 8;
            this.button1.Text = "清空";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // HistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(462, 442);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.filterComboBox);
            this.Controls.Add(this.filter);
            this.Controls.Add(this.search);
            this.Controls.Add(this.sign);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.delete_selected);
            this.Controls.Add(this.done);
            this.Controls.Add(this.history);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HistoryForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "历史记录";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox history;
        private System.Windows.Forms.Button done;
        private System.Windows.Forms.Button delete_selected;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button sign;
        private System.Windows.Forms.Button search;
        private System.Windows.Forms.Label filter;
        private System.Windows.Forms.ComboBox filterComboBox;
        private System.Windows.Forms.Button button1;
    }
}
