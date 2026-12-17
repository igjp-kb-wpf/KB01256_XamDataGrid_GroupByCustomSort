using KB1256_XamDataGrid_CustomSort.Infrastructure;
using KB1256_XamDataGrid_CustomSort.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KB1256_XamDataGrid_CustomSort
{
    public class MainWindowViewModel : ObservableObject
    {
        private ObservableCollection<Prefecture> _prefectures;

        public ObservableCollection<Prefecture> Prefectures
        {
            get { return _prefectures; }
            set { _prefectures = value; OnPropertyChanged(); }
        }

        public MainWindowViewModel()
        {
            _prefectures = new ObservableCollection<Prefecture>();
            _prefectures.Add(new Prefecture() { PrefectureCode = "01", PrefectureName = "北海道" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "02", PrefectureName = "青森県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "03", PrefectureName = "岩手県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "04", PrefectureName = "宮城県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "05", PrefectureName = "秋田県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "06", PrefectureName = "山形県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "07", PrefectureName = "福島県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "08", PrefectureName = "茨城県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "09", PrefectureName = "栃木県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "10", PrefectureName = "群馬県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "11", PrefectureName = "埼玉県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "12", PrefectureName = "千葉県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "13", PrefectureName = "東京都" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "14", PrefectureName = "神奈川県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "15", PrefectureName = "新潟県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "16", PrefectureName = "富山県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "17", PrefectureName = "石川県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "18", PrefectureName = "福井県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "19", PrefectureName = "山梨県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "20", PrefectureName = "長野県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "21", PrefectureName = "岐阜県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "22", PrefectureName = "静岡県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "23", PrefectureName = "愛知県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "24", PrefectureName = "三重県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "25", PrefectureName = "滋賀県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "26", PrefectureName = "京都府" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "27", PrefectureName = "大阪府" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "28", PrefectureName = "兵庫県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "29", PrefectureName = "奈良県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "30", PrefectureName = "和歌山県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "31", PrefectureName = "鳥取県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "32", PrefectureName = "島根県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "33", PrefectureName = "岡山県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "34", PrefectureName = "広島県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "35", PrefectureName = "山口県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "36", PrefectureName = "徳島県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "37", PrefectureName = "香川県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "38", PrefectureName = "愛媛県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "39", PrefectureName = "高知県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "40", PrefectureName = "福岡県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "41", PrefectureName = "佐賀県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "42", PrefectureName = "長崎県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "43", PrefectureName = "熊本県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "44", PrefectureName = "大分県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "45", PrefectureName = "宮崎県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "46", PrefectureName = "鹿児島県" });
            _prefectures.Add(new Prefecture() { PrefectureCode = "47", PrefectureName = "沖縄県" });
        }
    }
}
