using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TempMail
{
    public partial class HistoryForm : Form
    {
        private const string AllProviders = "全部";
        private StateStore _store;
        private bool _updatingFilter;

        public HistoryForm()
        {
            InitializeComponent();
        }

        public HistoryForm(StateStore store) : this()
        {
            if (store == null)
            {
                throw new ArgumentNullException("store");
            }

            _store = store;
            RebuildProviderFilter();
            RefreshHistoryList();
        }

        public bool StateChanged { get; private set; }

        private AppState State
        {
            get { return _store.State; }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if ((keyData & Keys.Control) == Keys.Control &&
                (keyData & Keys.KeyCode) == Keys.A &&
                !textBox1.Focused &&
                _store != null)
            {
                history.BeginUpdate();
                try
                {
                    for (var i = 0; i < history.Items.Count; i++)
                    {
                        history.SetSelected(i, true);
                    }
                }
                finally
                {
                    history.EndUpdate();
                }

                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private static string GetProvider(string address)
        {
            var at = address.LastIndexOf('@');
            return at < 0 ? string.Empty : address.Substring(at);
        }

        private void RebuildProviderFilter()
        {
            var previous = filterComboBox.SelectedItem as string;
            var providers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (_store != null)
            {
                foreach (var record in State.History)
                {
                    var provider = GetProvider(record.Address);
                    if (provider.Length > 0)
                    {
                        providers.Add(provider);
                    }
                }
            }

            var ordered = new List<string>(providers);
            ordered.Sort(StringComparer.OrdinalIgnoreCase);

            _updatingFilter = true;
            try
            {
                filterComboBox.BeginUpdate();
                try
                {
                    filterComboBox.Items.Clear();
                    filterComboBox.Items.Add(AllProviders);
                    foreach (var provider in ordered)
                    {
                        filterComboBox.Items.Add(provider);
                    }

                    var selectedIndex = 0;
                    if (!string.IsNullOrEmpty(previous))
                    {
                        for (var i = 0; i < filterComboBox.Items.Count; i++)
                        {
                            if (string.Equals(
                                filterComboBox.Items[i].ToString(),
                                previous,
                                StringComparison.OrdinalIgnoreCase))
                            {
                                selectedIndex = i;
                                break;
                            }
                        }
                    }

                    filterComboBox.SelectedIndex = selectedIndex;
                }
                finally
                {
                    filterComboBox.EndUpdate();
                }
            }
            finally
            {
                _updatingFilter = false;
            }
        }

        private void RefreshHistoryList()
        {
            if (_store == null)
            {
                return;
            }

            var selected = history.SelectedItem as HistoryRecord;
            var provider = filterComboBox.SelectedItem as string ?? AllProviders;
            var keyword = (textBox1.Text ?? string.Empty).Trim();

            history.BeginUpdate();
            try
            {
                history.Items.Clear();
                for (var i = State.History.Count - 1; i >= 0; i--)
                {
                    var record = State.History[i];
                    var recordProvider = GetProvider(record.Address);
                    if (provider != AllProviders &&
                        !string.Equals(recordProvider, provider, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (keyword.Length > 0 &&
                        record.Address.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        continue;
                    }

                    history.Items.Add(record);
                }
            }
            finally
            {
                history.EndUpdate();
            }

            if (selected != null)
            {
                for (var i = 0; i < history.Items.Count; i++)
                {
                    if (ReferenceEquals(history.Items[i], selected))
                    {
                        history.SelectedIndex = i;
                        break;
                    }
                }
            }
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
                MessageBox.Show(
                    this,
                    "保存数据文件失败。",
                    "历史记录",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private void history_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                return;
            }

            e.DrawBackground();

            var record = history.Items[e.Index] as HistoryRecord;
            var isInvalid = record != null && record.IsInvalid;
            var text = record == null
                ? Convert.ToString(history.Items[e.Index])
                : record.Address;
            var textBounds = new Rectangle(
                e.Bounds.X + 8,
                e.Bounds.Y,
                Math.Max(0, e.Bounds.Width - 16),
                e.Bounds.Height);
            var selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            var textColor = isInvalid
                ? Color.Red
                : selected ? SystemColors.HighlightText : history.ForeColor;
            var textFont = history.Font;
            var ownsFont = false;
            if (isInvalid)
            {
                textFont = new Font(history.Font, history.Font.Style | FontStyle.Strikeout);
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

        private void filterComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_updatingFilter)
            {
                RefreshHistoryList();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RefreshHistoryList();
        }

        private void delete_selected_Click(object sender, EventArgs e)
        {
            if (_store == null)
            {
                return;
            }

            var records = GetSelectedRecords();
            if (records.Count == 0)
            {
                MessageBox.Show(
                    this,
                    "请先选择至少一条历史记录。",
                    "历史记录",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var addresses = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var record in records)
            {
                addresses.Add(record.Address);
            }

            State.History.RemoveAll(record => addresses.Contains(record.Address));
            State.CurrentResults.RemoveAll(address => addresses.Contains(address));
            StateChanged = true;
            SaveState();
            RebuildProviderFilter();
            RefreshHistoryList();
        }

        private void sign_Click(object sender, EventArgs e)
        {
            if (_store == null)
            {
                return;
            }

            var records = GetSelectedRecords();
            if (records.Count == 0)
            {
                MessageBox.Show(
                    this,
                    "请先选择至少一条历史记录。",
                    "历史记录",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var allInvalid = true;
            foreach (var record in records)
            {
                if (!record.IsInvalid)
                {
                    allInvalid = false;
                    break;
                }
            }

            var target = !allInvalid;
            foreach (var record in records)
            {
                record.IsInvalid = target;
            }

            StateChanged = true;
            history.Invalidate();
            SaveState();
        }

        private void done_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (_store == null)
            {
                return;
            }

            if (State.History.Count == 0 && State.CurrentResults.Count == 0)
            {
                MessageBox.Show(
                    this,
                    "没有可清空的历史记录。",
                    "历史记录",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var answer = MessageBox.Show(
                this,
                "确定清空所有历史记录吗？\n当前列表也会一并清空。",
                "清空历史",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            ClearAllHistory();
        }

        private List<HistoryRecord> GetSelectedRecords()
        {
            var records = new List<HistoryRecord>();
            foreach (var item in history.SelectedItems)
            {
                var record = item as HistoryRecord;
                if (record != null)
                {
                    records.Add(record);
                }
            }

            return records;
        }

        private void ClearAllHistory()
        {
            State.History.Clear();
            State.CurrentResults.Clear();
            StateChanged = true;
            SaveState();
            RebuildProviderFilter();
            RefreshHistoryList();
        }
    }
}
