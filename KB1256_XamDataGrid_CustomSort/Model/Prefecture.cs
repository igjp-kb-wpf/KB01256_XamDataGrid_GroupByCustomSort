using KB1256_XamDataGrid_CustomSort.Infrastructure;
using System;

namespace KB1256_XamDataGrid_CustomSort.Model
{
    public class Prefecture : ObservableObject
    {
        private String _prefectureCode;

        public String PrefectureCode
        {
            get { return _prefectureCode; }
            set { _prefectureCode = value; OnPropertyChanged(); }
        }

        private String _prefectureName;

        public String PrefectureName
        {
            get { return _prefectureName; }
            set { _prefectureName = value; OnPropertyChanged(); }
        }

        public Prefecture()
        {

        }
    }
}
