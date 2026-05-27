using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;

namespace TSVFile
{
    public partial class frmTSVFile : Form
    {
        private int _lastSortedColumn = -1;
        private SortOrder _currentSortOrder = SortOrder.None;
        frmAbout about = new frmAbout();
        WordCollection _WordList = new WordCollection();
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, string lp);

        private const int EM_SETCUEBANNER = 0x1501;
        public frmTSVFile()
        {
            InitializeComponent();
        }

        private void UpdateListView(System.Collections.Generic.IEnumerable<WordItem> targetList = null)
        {
            if (targetList == null)
            {
                targetList = _WordList; 
    }
            lvwWord.BeginUpdate(); //暫停重繪
                                   // 清除 ListView 的所有項目
            lvwWord.Items.Clear();
            // 將 WordCollection 物件中的資料載入到 ListView 中
            foreach (WordItem item in targetList)
            {
                // 建立 ListViewItem 物件
                ListViewItem lvi = new ListViewItem(item.Word);
                lvi.SubItems.Add(item.Phonogram);
                lvi.SubItems.Add(item.SoundPath);
                lvi.SubItems.Add(item.Explain);
                // 將 ListViewItem 物件加入到 ListView 中
                lvwWord.Items.Add(lvi);
            }
            lvwWord.EndUpdate(); //重繪;
        }
        private void tsmiAbout_Click(object sender, EventArgs e)
        {
            // 顯示關於視窗
            about.ShowDialog(this);
        }

        private void tsmiOpen_Click(object sender, EventArgs e)
        {
            //string sword = "abacus\tˋæbəkəs\tSound\\A\\abacus.mp3\t<aba-=abax-:一種計算工具>+<-us: calculus 小圓石>";
            //WordItem wordItem = new WordItem(sword);
            //this.tsslMessage.Text = wordItem.ToString();
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "TSV files (*.tsv)|*.tsv|Text files (*.txt)|*.txt|All files\r\n(*.*)|*.*";
            ofd.Title = "開啟檔案";
            ofd.InitialDirectory = Application.StartupPath;

            DialogResult dr = ofd.ShowDialog(this);
            if (dr == DialogResult.OK)
            {
                // 讀取檔案並且將每一行的資料放入字串陣列
                string[] lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                // 將字串陣列的資料載入到 WordCollection 物件中
                _WordList.LoadFromStringArray(lines);
                // 將 WordCollection 物件中的資料載入到 ListView 中
                UpdateListView();
                this.tsslMessage.Text = $"{_WordList.Count} 單字已成功載入";
            }

        }

        private void tsmiFile_Click(object sender, EventArgs e)
        {

        }

        private void tsmiExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmTSVFile_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult dr = MessageBox.Show("確定要離開嗎?", "離開", MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if(dr == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void frmTSVFile_Load(object sender, EventArgs e)
        {
            this.tsslMessage.Text = "";
            SendMessage(txtSearch.TextBox.Handle, EM_SETCUEBANNER, (IntPtr)1, "請輸入關鍵字...");
        }

 

        private void lvwWord_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (e.Column == _lastSortedColumn)
            {
                _currentSortOrder = (_currentSortOrder == SortOrder.Ascending)
                                    ? SortOrder.Descending
                                    : SortOrder.Ascending;
            }
            else
            {
                _currentSortOrder = SortOrder.Ascending;
                _lastSortedColumn = e.Column;
            }

            // 指定比較器並觸發排序
            lvwWord.ListViewItemSorter = new ListViewItemComparer(e.Column, _currentSortOrder);
            lvwWord.Sort();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            // 2. 如果搜尋欄是空的，就直接還原顯示全部單字
            if (string.IsNullOrEmpty(keyword))
            {
                UpdateListView(null); // 傳入 null 代表使用全域的 _WordList
                tsslMessage.Text = $"{_WordList.Count}個單字已成功載入"; // 還原狀態列提示 [cite: 252, 720, 767]
                return;
            }

            var filteredList = _WordList.Where(item =>
                (item.Word != null && item.Word.ToLower().Contains(keyword)) ||
                (item.Explain != null && item.Explain.ToLower().Contains(keyword))
            );

            // 4. 將過濾後的清單倒進 ListView 呈現
            UpdateListView(filteredList);

            tsslMessage.Text = $"找到 {filteredList.Count()} 筆符合的單字";
        }
    }
}
