# 西部の行商人（仮題）

1865 年、大陸横断鉄道が西へ延びていく時代の行商人のゲーム。町ごとの値段の差で儲ける。
鉄道は史実のルートと順番で延び、開通すると線路沿いの値段の差が消えていく。

今あるのは**経済の中核（画面なし）**と、仕様から設計表を出す道具です。画面は後で Avalonia で作ります。

## 特徴：シミュレーションを回さずに正しさを確かめる

世界の更新式を決まった部品だけで組み、式の形から「揺れが必ず収まる」「カオスにならない」「平衡はただ1つ」を証明します。
仕様（`data/`）を変えたら、数秒で設計表を出し直して差分を見ます。詳しくは [docs/design.md](docs/design.md)。

## 動かし方

.NET 10 SDK が要ります。

```bash
dotnet run --project src/Frontier.Report
```

`reports/checks.md`（起こりうる全ての世界の形の検査）と `reports/history.md`（史実の順路の各時点の値段・鉄道の見込み・儲かる旅・納品契約）を出します。違反があれば終了コード 1 で止まります。

```bash
dotnet run --project src/Frontier.Report -c Release -- play
```

行商人の自動操作で 1865〜1871 年を通しで回し、`reports/playthrough.md`・`fog.md`（神の目線との比べ）・`features.md`（運送・情報・預ける・引退の入り切り）を出します（数分）。
`-- early` は始めの所持金を変えて序盤を回し、`reports/early.md` を出します。
`-- seeds` は乱数の種を変えて回し、季節と史実の出来事（`data/variations.json`。時期と強さはゲームごとに乱数で決まる）の効きを `reports/seeds.md` に出します。
シミュレーションは調整のためで、正しさの保証は上の検査が受け持ちます（季節と出来事の倍率の幅の全体で検査します）。

```bash
dotnet build src/Frontier.Play -c Release
./play.sh game.sav new [種] [所持金]
./play.sh game.sav help
```

ボットの代わりに、人や AI が行商人を1手ずつ動かします（`src/Frontier.Core/Game.fs`）。1回の呼び出しで1つの操作をし、セーブ（種と操作の列）から毎回初めから再生して今の状態に戻します。
見えるのはプレイヤーが知りうることだけ（今いる町の値段・覚えている値段と噂・地図と道・自分の持ち物）。町の在庫・平衡・これから起きる出来事は見せません。

```bash
dotnet test
```

## 構成

| 場所 | 中身 |
|---|---|
| `src/Frontier.Core` | 経済の中核（F#）。部品キット・区間の自動微分・検査・平衡・鉄道・バッファロー・旅の損得 |
| `src/Frontier.Report` | 設計表を出す道具 |
| `src/Frontier.Play` と `play.sh` | 行商人を1手ずつ動かす（人や AI が遊ぶ） |
| `tests/Frontier.Tests` | 試験（解析が正しいか、保証が実際に成り立つかの見張り） |
| `data/` | 町・街道・財・出来事などの仕様（JSON） |
| `reports/` | 出力した設計表（コミットして差分を見る） |
| `docs/` | 設計の文書と、史実のデータの出典 |
