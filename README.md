# UltraGrid セルの値に応じて行全体の色を変える

UltraGrid で、セルの値に応じて行全体の背景色を変えるサンプルです。
`InitializeRow` イベントで、行ごとにセルの値を調べて、行の `Appearance` を切り替えます。
`Appearance` を行ごとに作るとメモリ消費量が増えるため、`InitializeLayout` イベントで 2 つの `Appearance` を `Layout.Appearances` に登録しておき、それを使い回しています。

詳しい解説は、KB 記事「[UltraGrid セルの値に応じて行全体の色を変える](https://kb.jp.infragistics.com/?p=1817)」を参照してください。

## ポイント

- [Form1.cs](KB1817_UltraGrid_ConditionalRowStyling/Form1.cs): `ultraGrid1_InitializeLayout` でピンクと白の `Appearance` を登録し、`ultraGrid1_InitializeRow` で `StockedAmount` 列が 20 未満の行にピンクを、それ以外に白を設定しています。

## 実行方法

Visual Studio でソリューション `KB1817_UltraGrid_ConditionalRowStyling.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.7.2 です。
Infragistics Windows Forms v19.2 のアセンブリ (`Infragistics4.*.v19.2`) への参照が必要です。サンプルには含まれていないため、該当する版の製品をインストールするか、参照を設定し直してください。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
