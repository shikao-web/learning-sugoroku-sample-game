# learning-sugoroku-sample-game

## 1. 環境構築（Windows）
※ 前提として、UnityHub最新バージョン、Unity Editer 6000.3.24、Gitがインストールされているものとします。
1. 適当なディレクトリまたは指定のディレクトリ配下に、新たに`learning-sugoroku-sample/`ディレクトリを作成します。以下の説明では、選んだディレクトリを`@`と表現することとします。

2. ターミナルで`@/learning-sugoroku-sample/`ディレクトリを開き、以下の2つのコマンドを実行します。
```bash
git clone https://github.com/shikao-web/learning-sugoroku-sample-game
git clone https://github.com/shikao-web/learning-sugoroku-sample-analyze
```

補足：[https://github.com/shikao-web/learning-sugoroku-sample-analyze](https://github.com/shikao-web/learning-sugoroku-sample-analyze)は解析ソフトです。詳しい環境構築手順は当該リポジトリのREADME.mdをご覧ください。

3. Unity Hubを開き、「追加」→「ディスクから加える」より`@/learning-sugoroku-sample/learning-sugoroku-sample-game/`を選択します。

4. 3で読み込んだプロジェクトをUnity Editer 6000.3.24で開きます。

5. Unity Editer上のProject欄で、`Assets/Scenes/GameScene`を開きます。

6. 上部メニューから「Window」→「TextMeshPro」→「Import TMP Essential Resources」を選択し、開いたウィンドウで「Import TMP Essentials」をクリックして必須リソースをインポートします。

7. 「Play」ボタンを押して動作確認を行います。


## 2. 今後のやること
解析ソフトの開発作業を除く、Unityの開発作業でやることを挙げています。  
（2026/12/12現在）



- タイトル画面の追加
- クイズシステムの実装
- ログ送信スクリプトの開発
- 演出
...etc)




