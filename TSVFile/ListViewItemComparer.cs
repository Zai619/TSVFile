using System;
using System.Collections;
using System.Windows.Forms;

public class ListViewItemComparer : IComparer
{
    private int _col;
    private SortOrder _order;

    public ListViewItemComparer(int column, SortOrder order)
    {
        _col = column;
        _order = order;
    }

    public int Compare(object x, object y)
    {
        int returnVal = -1;
        string textX = ((ListViewItem)x).SubItems[_col].Text;
        string textY = ((ListViewItem)y).SubItems[_col].Text;

        // 這裡純文字排序，若有數字欄位則需轉型後再比較
        returnVal = string.Compare(textX, textY);

        // 如果是降冪排序，把結果乘以 -1
        if (_order == SortOrder.Descending)
            returnVal *= -1;

        return returnVal;
    }
}