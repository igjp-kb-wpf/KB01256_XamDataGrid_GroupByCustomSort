using Infragistics.Windows.DataPresenter;
using KB1256_XamDataGrid_CustomSort.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KB1256_XamDataGrid_CustomSort
{
    public class SortComparerForPrefecture : IComparer
    {
        public int Compare(object x, object y)
        {
            // 渡されてきた引数をGroupByRecordとして取得する。
            GroupByRecord recordX = x as GroupByRecord;
            GroupByRecord recordY = y as GroupByRecord;

            // DataContextを取得
            MainWindowViewModel vm = recordX.FieldLayout.DataContext as MainWindowViewModel;

            // 該当するデータをそれぞれ取得する。
            Prefecture prefecture1 = vm.Prefectures.FirstOrDefault(pref => pref.PrefectureName == recordX.Value.ToString());
            Prefecture prefecture2 = vm.Prefectures.FirstOrDefault(pref => pref.PrefectureName == recordY.Value.ToString());

            // 戻り値を返す
            if (prefecture1 == null) return 0;
            else if (prefecture2 == null) return 1;
            // 都道府県コード順で並べ替える
            return prefecture1.PrefectureCode.CompareTo(prefecture2.PrefectureCode);
        }
    }
}
