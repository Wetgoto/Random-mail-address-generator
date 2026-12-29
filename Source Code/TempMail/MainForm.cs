using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace TempMail
{
    public partial class MainForm : Form
    {
        private static readonly Random Random = new Random();
        private StateStore _store;
        private bool _applyingState;

        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(StateStore store) : this()
        {
            if (store == null)
            {
                throw new ArgumentNullException("store");
            }

            _store = store;
            ApplyStateToUi();
        }

        private AppState State
        {
            get { return _store.State; }
        }

        private void ApplyStateToUi()
        {
            if (_store == null)
            {
                return;
            }

            _applyingState = true;
            try
            {
                var count = State.Settings.Count;
                var minimum = (int)numericUpDown1.Minimum;
                var maximum = (int)numericUpDown1.Maximum;
                if (count < minimum)
                {
                    count = minimum;
                }
                else if (count > maximum)
                {
                    count = maximum;
                }

                numericUpDown1.Value = count;
                comboBox1.Text = State.Settings.Provider ?? string.Empty;
                ClickToCopy.Checked = State.Settings.ClickToCopy;
                RefreshResultList();
                statusLabel.Text = "就绪";
            }
            finally
            {
                _applyingState = false;
            }
        }

        private void RefreshResultList()
        {
            Result.BeginUpdate();
            try
            {
                Result.Items.Clear();
                foreach (var address in State.CurrentResults)
                {
                    var record = FindHistory(address);
                    Result.Items.Add(new ResultEntry(address, record != null && record.IsInvalid));
                }
            }
            finally
            {
                Result.EndUpdate();
            }
        }

        private HistoryRecord FindHistory(string address)
        {
            foreach (var record in State.History)
            {
                if (string.Equals(record.Address, address, StringComparison.OrdinalIgnoreCase))
                {
                    return record;
                }
            }

            return null;
        }

        private bool AddressExists(string address)
        {
            if (FindHistory(address) != null)
            {
                return true;
            }

            foreach (var current in State.CurrentResults)
            {
                if (string.Equals(current, address, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private bool SaveState()
        {
            if (_store == null)
            {
                return false;
            }

            try
            {
                _store.Save();
                return true;
            }
            catch (Exception)
            {
                statusLabel.Text = "保存失败";
                return false;
            }
        }

        private void SyncSettingsFromUi()
        {
            if (_store == null || _applyingState)
            {
                return;
            }

            State.Settings.Count = (int)numericUpDown1.Value;
            State.Settings.Provider = comboBox1.Text.Trim();
            State.Settings.ClickToCopy = ClickToCopy.Checked;
            SaveState();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            SyncSettingsFromUi();
        }

        private void comboBox1_TextChanged(object sender, EventArgs e)
        {
            SyncSettingsFromUi();
        }

        private void ClickToCopy_CheckedChanged(object sender, EventArgs e)
        {
            SyncSettingsFromUi();
        }

        private static string NormalizeProvider(string input)
        {
            var text = (input ?? string.Empty).Trim();
            while (text.StartsWith("@", StringComparison.Ordinal))
            {
                text = text.Substring(1);
            }

            while (text.EndsWith("@", StringComparison.Ordinal))
            {
                text = text.Substring(0, text.Length - 1);
            }

            text = text.Replace(" ", string.Empty).Replace("\t", string.Empty);
            if (text.Length == 0 || text.IndexOf('@') >= 0)
            {
                return null;
            }

            return "@" + text;
        }

        private static string CreateLocalPart()
        {
            const string letters = "abcdefghijklmnopqrstuvwxyz";
            const string characters = letters + "0123456789";
            var length = Random.Next(9, 13);
            var chars = new char[length];
            chars[0] = letters[Random.Next(letters.Length)];
            for (var i = 1; i < length; i++)
            {
                chars[i] = characters[Random.Next(characters.Length)];
            }

            return new string(chars);
        }

        private void generate_Click(object sender, EventArgs e)
        {
            if (_store == null)
            {
                return;
            }

            var input = (comboBox1.Text ?? string.Empty).Trim();
            if (input.Length == 0)
            {
                statusLabel.Text = "请填写邮箱服务商";
                return;
            }

            var suffix = NormalizeProvider(input);
            if (suffix == null)
            {
                statusLabel.Text = "邮箱服务商格式无效";
                return;
            }

            var count = (int)numericUpDown1.Value;
            if (count < 1)
            {
                statusLabel.Text = "生成数量无效";
                return;
            }

            var generated = 0;
            for (var i = 0; i < count; i++)
            {
                string address = null;
                for (var attempt = 0; attempt < 1000; attempt++)
                {
                    var candidate = CreateLocalPart() + suffix;
                    if (!AddressExists(candidate))
                    {
                        address = candidate;
                        break;
                    }
                }

                if (address == null)
                {
                    break;
                }

                State.History.Add(new HistoryRecord
                {
                    Address = address,
                    IsInvalid = false,
                    CreatedAt = DateTimeOffset.Now.ToString("o")
                });
                State.CurrentResults.Add(address);
                generated++;
            }

            if (generated == 0)
            {
                statusLabel.Text = "生成失败，请重试";
                return;
            }

            RefreshResultList();
            if (SaveState())
            {
                statusLabel.Text = "已生成 " + generated + " 个";
            }
        }

        private void Result_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                return;
            }

            e.DrawBackground();

            var item = Result.Items[e.Index];
            var entry = item as ResultEntry;
            var isInvalid = entry != null && entry.IsInvalid;
            var text = entry != null
                ? entry.Address
                : item == null ? string.Empty : item.ToString();
            var textBounds = new Rectangle(
                e.Bounds.X + 12,
                e.Bounds.Y,
                Math.Max(0, e.Bounds.Width - 24),
                e.Bounds.Height);
            var selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            var textColor = isInvalid
                ? Color.Red
                : selected ? SystemColors.HighlightText : Result.ForeColor;
            var textFont = Result.Font;
            var ownsFont = false;
            if (isInvalid)
            {
                textFont = new Font(Result.Font, Result.Font.Style | FontStyle.Strikeout);
                ownsFont = true;
            }

            try
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    text,
                    textFont,
                    textBounds,
                    textColor,
                    TextFormatFlags.Left |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis |
                    TextFormatFlags.NoPrefix);
            }
            finally
            {
                if (ownsFont)
                {
                    textFont.Dispose();
                }
            }

            e.DrawFocusRectangle();
        }

        private void Result_MouseClick(object sender, MouseEventArgs e)
        {
            if (_store == null || !ClickToCopy.Checked || e.Button != MouseButtons.Left)
            {
                return;
            }

            var index = Result.IndexFromPoint(e.Location);
            if (index < 0)
            {
                return;
            }

            var entry = Result.Items[index] as ResultEntry;
            var address = entry != null ? entry.Address : Convert.ToString(Result.Items[index]);
            if (string.IsNullOrWhiteSpace(address))
            {
                return;
            }

            for (var attempt = 0; attempt < 5; attempt++)
            {
                try
                {
                    Clipboard.SetText(address);
                    statusLabel.Text = "已复制";
                    return;
                }
                catch (ExternalException)
                {
                    Thread.Sleep(30);
                }
            }

            statusLabel.Text = "复制失败";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_store == null)
            {
                return;
            }

            var entry = Result.SelectedItem as ResultEntry;
            if (entry == null)
            {
                statusLabel.Text = "请先选择地址";
                return;
            }

            State.CurrentResults.RemoveAll(address =>
                string.Equals(address, entry.Address, StringComparison.OrdinalIgnoreCase));
            State.History.RemoveAll(record =>
                string.Equals(record.Address, entry.Address, StringComparison.OrdinalIgnoreCase));
            RefreshResultList();
            if (SaveState())
            {
                statusLabel.Text = "已删除";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (_store == null)
            {
                return;
            }

            State.CurrentResults.Clear();
            RefreshResultList();
            if (SaveState())
            {
                statusLabel.Text = "已清空当前列表";
            }
        }

        private void sign_Click(object sender, EventArgs e)
        {
            if (_store == null)
            {
                return;
            }

            var entry = Result.SelectedItem as ResultEntry;
            if (entry == null)
            {
                statusLabel.Text = "请先选择地址";
                return;
            }

            entry.IsInvalid = !entry.IsInvalid;
            var record = FindHistory(entry.Address);
            if (record == null)
            {
                record = new HistoryRecord
                {
                    Address = entry.Address,
                    CreatedAt = DateTimeOffset.Now.ToString("o")
                };
                State.History.Add(record);
            }

            record.IsInvalid = entry.IsInvalid;
            Result.Invalidate();
            if (SaveState())
            {
                statusLabel.Text = entry.IsInvalid ? "已标记无效" : "已恢复有效";
            }
        }

        private void history_Click(object sender, EventArgs e)
        {
            using (var form = new HistoryForm(_store))
            {
                form.ShowDialog(this);
                if (form.StateChanged)
                {
                    RefreshResultList();
                    Result.Invalidate();
                }
            }
        }

        private void FileOpen_Click(object sender, EventArgs e)
        {
            if (_store == null)
            {
                return;
            }

            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "打开数据文件";
                dialog.Filter = "JSON 数据文件 (*.json)|*.json|所有文件 (*.*)|*.*";
                dialog.CheckFileExists = true;
                dialog.RestoreDirectory = true;
                var directory = Path.GetDirectoryName(_store.FilePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    dialog.InitialDirectory = directory;
                }

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    _store = StateStore.Load(dialog.FileName);
                    ApplyStateToUi();
                    statusLabel.Text = "已打开";
                }
                catch (Exception exception) when (
                    exception is IOException ||
                    exception is UnauthorizedAccessException ||
                    exception is InvalidDataException)
                {
                    MessageBox.Show(
                        this,
                        "无法打开数据文件。\n" + exception.Message,
                        "打开",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void FileSave_Click(object sender, EventArgs e)
        {
            if (_store == null)
            {
                return;
            }

            if (SaveState())
            {
                statusLabel.Text = "已保存";
            }
        }

        private void FileSaveAs_Click(object sender, EventArgs e)
        {
            if (_store == null)
            {
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "数据另存为";
                dialog.Filter = "JSON 数据文件 (*.json)|*.json|所有文件 (*.*)|*.*";
                dialog.DefaultExt = "json";
                dialog.AddExtension = true;
                dialog.OverwritePrompt = true;
                dialog.FileName = Path.GetFileName(_store.FilePath);
                var directory = Path.GetDirectoryName(_store.FilePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    dialog.InitialDirectory = directory;
                }

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    _store.SaveAs(dialog.FileName);
                    statusLabel.Text = "已保存";
                }
                catch (Exception exception) when (
                    exception is IOException ||
                    exception is UnauthorizedAccessException)
                {
                    MessageBox.Show(
                        this,
                        "保存数据文件失败。\n" + exception.Message,
                        "保存",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_store == null)
            {
                return;
            }

            if (!SaveState())
            {
                var result = MessageBox.Show(
                    this,
                    "保存数据文件失败。\n仍然退出吗？",
                    "保存失败",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (result != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            }
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ProjectLink_Click(object sender, EventArgs e)
        {
            ShowPending("项目链接");
        }

        private void About_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                this,
                "随机邮箱生成器\n版本 " + Application.ProductVersion,
                "关于",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ShowPending(string name)
        {
            statusLabel.Text = "“" + name + "”功能尚未接入。";
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }

        private void Number_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void provider_Click(object sender, EventArgs e)
        {
        }

        private void Result_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}
