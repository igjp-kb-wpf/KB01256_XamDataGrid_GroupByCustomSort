# XamDataGrid グループ化列のカスタムソート

XamDataGrid で、グループ化した列を、独自の順序で並べ替えるサンプルです。
`FieldSettings` の `GroupByComparer` に `IComparer` の実装を指定します。
このサンプルでは、都道府県名でグループ化し、グループを都道府県コード順に並べます。

詳しい解説は、KB 記事「[XamDataGrid グループ化列のカスタムソート](https://kb.jp.infragistics.com/?p=1256)」を参照してください。

## ポイント

- [MainWindow.xaml](KB1256_XamDataGrid_CustomSort/MainWindow.xaml): `FieldSettings.GroupByComparer` に比較クラスを指定し、`SortedFields` で都道府県名のグループ化を有効にしています。
- [SortComparerForPrefecture.cs](KB1256_XamDataGrid_CustomSort/SortComparerForPrefecture.cs): 2 つの `GroupByRecord` から都道府県を探し、都道府県コードで比較する `IComparer` です。

## 実行方法

Visual Studio でソリューション `KB1256_XamDataGrid_CustomSort.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.7.2 で、Infragistics WPF 19.1 のアセンブリ (`InfragisticsWPF4.DataPresenter.v19.1`, `InfragisticsWPF4.Editors.v19.1`, `InfragisticsWPF4.v19.1`) を参照しています。作成時点の版のまま保存してあります。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
