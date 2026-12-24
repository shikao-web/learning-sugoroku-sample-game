# learning-sugoroku-sample-game

## 学習すごろくの起動

1. 分析リポジトリの README に従い、API を起動します。
2. Unity を起動する PowerShell で `$env:SUGOROKU_API_URL = Read-Host 'APIのベースURL'` を実行します。分析サーバーの起動時に表示されるアドレスに `/api/v1` を付けた値を入力します。
3. 同じ PowerShell から Unity 6000.3.24f1 を起動します。下の例ではリポジトリのルートに移動済みとします。すでにプロジェクトを開いている場合は、その Editor を閉じてから実行します。

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.24f1\Editor\Unity.exe" -projectPath "$($PWD.Path)"
```

4. `Assets/Scenes/GameScene.unity` を開いて Play を押します。名前を入力するか、保存済みの名前を選んで始めます。同じ名前は同じプレイヤーとして扱います。

盤面は `Assets/Scripts/GenerateFloor.cs`、周回は `MovePlayer.cs`、進行と画面は `GameManager.cs` が担当します。サンプル問題、ヒント、配点は `QuizBank.cs` にまとめています。正解済みのマスに再訪した場合は出題・加点を省略し、サイコロを振った回数には含めます。

プロジェクトを移すときは `Assets`（.meta を含む）、`Packages`、`ProjectSettings` をまとめて移してください。

画面上部の「音 ON／音 OFF」で効果音を切り替えられます。音素材を追加する場合は、Unityが読み込めるオーディオファイルを `Assets/Resources/GameEffects/` に配置してください。ファイル名は、出目が `dice`、正解が `correct`、不正解が `retry`、ゴールが `finish` です。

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

6. 上部メニューから「Window」→「TextMeshPro」→「Import TMP Essential Resources」を選択し、開いたウィンドウで「Import」をクリックして必須リソースをインポートします。

7. 「Play」ボタンを押して動作確認を行います。


## 2. 今後のやること
解析ソフトの開発作業を除く、Unityの開発作業でやることを挙げています。  
（2026/12/12現在）



- タイトル画面の追加
- クイズシステムの実装
- ログ送信スクリプトの開発
- 演出  
...etc)




