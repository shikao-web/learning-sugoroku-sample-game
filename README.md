# learning-sugoroku-sample-game

## 1. 環境構築（Windows）

※ 前提として、最新バージョンの Unity Hub、Unity Editor 6000.3.24、および Git がインストールされているものとします。

1. 任意のディレクトリまたは指定のディレクトリ配下に、`learning-sugoroku-sample/` ディレクトリを新しく作成します。以下では、選択したディレクトリを `@` と表記します。
2. ターミナルで `@/learning-sugoroku-sample/` ディレクトリを開き、次の 2 つのコマンドを実行します。

```bash
git clone https://github.com/shikao-web/learning-sugoroku-sample-game
git clone https://github.com/shikao-web/learning-sugoroku-sample-analyze
```

補足：[learning-sugoroku-sample-analyze](https://github.com/shikao-web/learning-sugoroku-sample-analyze) は解析ソフトです。詳しい環境構築手順は対象リポジトリの README を参照してください。

3. Unity Hub を開き、「追加」→「ディスクから加える」を選択して、`@/learning-sugoroku-sample/learning-sugoroku-sample-game/` を指定します。
4. 手順 3 で読み込んだプロジェクトを Unity Editor 6000.3.24 で開きます。
5. Unity Editor の Project ウィンドウで、`Assets/Scenes/GameScene` を開きます。
6. 上部メニューから「Window」→「TextMeshPro」→「Import TMP Essential Resources」を選択し、表示されたウィンドウで「Import」をクリックして、必須リソースをインポートします。
7. 「Play」ボタンを押して動作を確認します。

## 2. 実行方法（Windows）

1. 分析リポジトリの README.md に従い、API を起動します。
2.  PowerShellで、次のコマンドを実行します。

```powershell
cd @\learning-sugoroku-sample\learning-sugoroku-sample-game\
$env:SUGOROKU_API_URL = Read-Host 'APIのベースURL'
```

分析サーバーの起動時に表示されるアドレスに `/api/v1` を付けた値を入力します。たとえば、サーバーのアドレスが `http://127.0.0.1:5000` の場合は、次の値を入力します。

```text
http://127.0.0.1:5000/api/v1
```

3. 同じ PowerShell から Unity 6000.3.24f1 を起動します。次の例では、リポジトリのルートディレクトリに移動済みです。すでにプロジェクトを開いている場合は、その Editor を閉じてから実行してください。

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.24f1\Editor\Unity.exe" -projectPath "$($PWD.Path)"
```




4. `Assets/Scenes/GameScene.unity` を開き、「Play」ボタンを押します。名前を入力するか、保存済みの名前を選択してゲームを開始します。同じ名前は同じプレイヤーとして扱います。

盤面は `Assets/Scripts/GenerateFloor.cs`、周回は `MovePlayer.cs`、進行と画面は `GameManager.cs` が担当します。サンプル問題、ヒント、配点は `QuizBank.cs` にまとめています。正解済みのマスに再訪した場合は、出題と加点を省略します。サイコロを振った回数には含めます。

プロジェクトを移すときは `Assets`（.meta を含む）、`Packages`、`ProjectSettings` をまとめて移してください。

## 3. 実行方法（Mac）

1. 分析リポジトリの README.md に従い、API サーバーを起動します。

2. ターミナルで、Unityプロジェクトのディレクトリにいる状態で次のコマンドを実行します。

```bash
cd @/learning-sugoroku-sample/learning-sugoroku-sample-game
export SUGOROKU_API_URL="$(read -p 'APIのベースURL: ' url; echo "$url")"
```

分析サーバーの起動時に表示されるアドレスに `/api/v1` を付けた値を入力します。たとえば、サーバーのアドレスが `http://127.0.0.1:5000` の場合は、次の値を入力します。

```text
http://127.0.0.1:5000/api/v1
```

3. 同じディレクトリで次のコマンドを実行します。

```bash
"/Applications/Unity/Hub/Editor/6000.3.24f1/Unity.app/Contents/MacOS/Unity" \
  -projectPath "$PWD"
```

※ Unity Hub のインストール先やバージョンによって、パスは異なる場合があります。

すでにプロジェクトを開いている場合は、その Editor を閉じてから実行してください。

4. `Assets/Scenes/GameScene.unity` を開き、「Play」ボタンを押します。名前を入力するか、保存済みの名前を選択してゲームを開始します。同じ名前は同じプレイヤーとして扱います。

盤面は `Assets/Scripts/GenerateFloor.cs`、周回は `MovePlayer.cs`、進行と画面は `GameManager.cs` が担当します。サンプル問題、ヒント、配点は `QuizBank.cs` にまとめています。正解済みのマスに再訪した場合は、出題と加点を省略します。サイコロを振った回数には含めます。

プロジェクトを移すときは `Assets`（.meta を含む）、`Packages`、`ProjectSettings` をまとめて移してください。

### 注意事項

- `SUGOROKU_API_URL` はターミナルのセッション単位で設定されます。環境変数を設定したターミナルと同じターミナルから Unity を起動してください。
- Unity のインストール先は、次のコマンドで確認できます。

```bash
ls "/Applications/Unity/Hub/Editor/6000.3.24f1/"
```

- プロジェクトを別のPCに移す場合は、以下のディレクトリをまとめて移してください。
  - `Assets`（`.meta` ファイルを含む）
  - `Packages`
  - `ProjectSettings`

