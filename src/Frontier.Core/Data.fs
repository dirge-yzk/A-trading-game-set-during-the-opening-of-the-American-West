/// data/ の JSON を読み、参照の整合を確かめる。
module Frontier.Core.Data

open System.IO
open System.Text.Json
open System.Text.Json.Serialization
open Frontier.Core.Model

let jsonOptions =
    let o =
        JsonFSharpOptions
            .Default()
            .WithUnionInternalTag()
            .WithUnionNamedFields()
            .WithUnionTagName("type")
            .WithUnionUnwrapFieldlessTags()
            .WithSkippableOptionFields()
            .ToJsonSerializerOptions()
    o.PropertyNamingPolicy <- JsonNamingPolicy.CamelCase
    o.ReadCommentHandling <- JsonCommentHandling.Skip
    o.AllowTrailingCommas <- true
    o

let private read<'T> (dir: string) (name: string) : 'T =
    let path = Path.Combine(dir, name)
    try
        JsonSerializer.Deserialize<'T>(File.ReadAllText path, jsonOptions)
    with ex ->
        failwithf "%s を読めない：%s" path ex.Message

/// 参照の誤り（存在しない町・財・出来事を指している等）を全て集める。
let validate (w: World) : string list =
    let goods = w.Goods |> List.map _.Id |> Set.ofList
    let towns = w.Towns |> List.map _.Id |> Set.ofList
    let exts = w.Externals |> List.map _.Id |> Set.ofList
    let routes = w.Routes |> List.map _.Id |> Set.ofList
    let events = w.Chains |> List.collect _.Events |> List.map _.Id |> Set.ofList
    let nodes = Set.union towns exts
    [ for t in w.Towns do
          for m in t.Markets do
              if not (goods.Contains m.Good) then yield $"町 {t.Id} の市場が未知の財 {m.Good} を指す"
              if m.Supply <= 0.0 then yield $"町 {t.Id} の {m.Good} の自給の度合いが正でない"
              match m.LocalPrice with
              | Some p when p <= 0.0<usd/qty> -> yield $"町 {t.Id} の {m.Good} の基準価格が正でない"
              | _ -> ()
          if t.Population <= 0.0 then yield $"町 {t.Id} の人口が正でない"
      for e in w.Externals do
          for KeyValue(g, _) in e.Prices do
              if not (goods.Contains g) then yield $"外の市場 {e.Id} が未知の財 {g} を指す"
      for r in w.Routes do
          if not (nodes.Contains r.A) then yield $"街道 {r.Id} の端 {r.A} が無い"
          if not (nodes.Contains r.B) then yield $"街道 {r.Id} の端 {r.B} が無い"
          if r.Trail.IsNone && r.Rail.IsNone then yield $"街道 {r.Id} に陸路も鉄道も無い"
      for g in w.Goods do
          if g.BasePrice <= 0.0<usd/qty> || g.StockPerCapita <= 0.0<qty> then yield $"財 {g.Id} の基準価格か1人あたり在庫が正でない"
          if g.Elasticity <= 0.0 then yield $"財 {g.Id} の弾力性が正でない"
          if g.RecoveryPerDay <= 0.0</day> || g.RecoveryPerDay > 1.0</day> then yield $"財 {g.Id} の回復の速さが (0,1] の外"
          match g.RecoveryBand with
          | Some b when b < 0.0 -> yield $"財 {g.Id} の回復の幅が負"
          | _ -> ()
          match g.RecoverySlowShare with
          | Some x when x <= 0.0 || x > 1.0 -> yield $"財 {g.Id} の幅の外の回復の割合が (0,1] の外"
          | _ -> ()
          if g.FloorShare <= 0.0 || g.FloorShare >= 1.0 then yield $"財 {g.Id} の床の割合が (0,1) の外"
          match g.Staple with
          | Some sp when sp.DefaultSupply <= g.FloorShare ->
              yield $"日用品 {g.Id} の既定の自給の度合い {sp.DefaultSupply} が床の割合以下（交易が足りないと値段が上限に張り付く）"
          | _ -> ()
      for c in w.Chains do
          for ev in c.Events do
              for r in ev.Requires do
                  if not (events.Contains r) then yield $"出来事 {ev.Id} の前提 {r} が無い"
              match ev.CampTown with
              | Some t when not (towns.Contains t) -> yield $"出来事 {ev.Id} の野営地 {t} が無い"
              | _ -> ()
              for eff in ev.Effects do
                  match eff with
                  | FoundTown t when not (towns.Contains t) -> yield $"出来事 {ev.Id} が未知の町 {t} を作る"
                  | OpenRail r when not (routes.Contains r) -> yield $"出来事 {ev.Id} が未知の街道 {r} を開く"
                  | SetExternalPrice(e, g, _) when not (exts.Contains e && goods.Contains g) ->
                      yield $"出来事 {ev.Id} の外の値段 {e}/{g} が無い"
                  | ScaleTarget(t, g, f) when not (towns.Contains t && goods.Contains g) || f <= 0.0 ->
                      yield $"出来事 {ev.Id} の目標の倍率 {t}/{g} が不正"
                  | _ -> ()
          match c.Rail with
          | Some r ->
              if r.MinMilesPerDay <= 0.0<mi/day> || r.MaxMilesPerDay < r.MinMilesPerDay then
                  yield $"鎖 {c.Id} の工事の速さの幅が不正"
              for KeyValue(g, _) in r.CampDemand do
                  if not (goods.Contains g) then yield $"鎖 {c.Id} の野営地の需要が未知の財 {g} を指す"
          | None -> ()
      for b in w.Buffalo do
          for t in b.Towns do
              if not (towns.Contains t) then yield $"バッファローの地域 {b.Id} の町 {t} が無い"
          if not (goods.Contains b.RobeGood) then yield $"バッファローの地域 {b.Id} の毛皮の財が無い"
          if not (exts.Contains b.HideMarket) then yield $"バッファローの地域 {b.Id} の皮の市場が無い"
          if b.MinShare <= 0.0 then yield $"バッファローの地域 {b.Id} の下限の割合が正でない"
      let lots = w.Investments.Lots
      if lots.MaxPerTown < 1 || lots.SellDiscount < 0.0 || lots.SellDiscount >= 1.0 || lots.AdjustDays < 1.0 || lots.BoomRange.Min <= 0.0 || lots.BoomRange.Max < lots.BoomRange.Min || lots.Anticipation |> List.exists (fun x -> x < 0.0 || x > 1.0) || lots.PhaseLeadDays < 1.0 || lots.PhaseAnticipation < 0.0 || lots.PhaseAnticipation > 1.0 then
          yield "町の土地の決まりが不正"
      for lt in lots.Towns do
          if not (towns.Contains lt.Town) then yield $"土地の町 {lt.Town} が無い"
          if lt.Phases.IsEmpty then yield $"土地の町 {lt.Town} に値段の段階が無い"
          for ph in lt.Phases do
              if ph.After <> "" && not (events.Contains ph.After) then yield $"土地の町 {lt.Town} の段階が未知の出来事 {ph.After} を指す"
              if ph.Value <= 0.0 then yield $"土地の町 {lt.Town} の値段が正でない"
      let army = w.Investments.Army
      if not (towns.Contains army.HqTown) then yield $"軍の本部の町 {army.HqTown} が無い"
      if army.LetEveryDays < 1 || army.OpenDays < 1 || army.OpenDays > 80 || army.BondShare < 0.0 || army.DeadlineDays.Min < 1.0 || army.PriceFactor.Min <= 0.0 then
          yield "軍の納入契約の決まりが不正"
      for post in army.Posts do
          if not (towns.Contains post.Town) then yield $"駐屯地の町 {post.Town} が無い"
          for r in post.Requires do
              if not (events.Contains r) then yield $"駐屯地 {post.Town} が未知の出来事 {r} を指す"
          for ag in post.Goods do
              if not (goods.Contains ag.Good) then yield $"駐屯地 {post.Town} が未知の財 {ag.Good} を指す"
              if ag.Qty.Min <= 0.0 || ag.Qty.Max < ag.Qty.Min then yield $"駐屯地 {post.Town} の {ag.Good} の量が不正"
      for ct in w.Contracts do
          if not (towns.Contains ct.Town) then yield $"契約 {ct.Id} の町 {ct.Town} が無い"
          if not (goods.Contains ct.Good) then yield $"契約 {ct.Id} の財 {ct.Good} が無い"
          for r in ct.Requires do
              if not (events.Contains r) then yield $"契約 {ct.Id} の前提 {r} が無い"
      let sv = w.Services
      let f = sv.Freight
      if f.FeeShare < 0.0 || f.OfferShare < 0.0 || f.OfferWindowDays < 1 || f.AdvanceShare < 0.0 || f.AdvanceShare > 1.0
         || f.DeadlineSlack < 1.0 || f.DeadlineExtraDays < 0 || f.LatePenaltyShare < 0.0 then yield "運送契約の値が不正"
      for t in sv.News.NewspaperTowns @ sv.News.TelegraphTowns do
          if not (towns.Contains t) then yield $"新聞・電信の町 {t} が無い"
      if sv.News.NewspaperPrice < 0.0<usd> || sv.News.TelegraphPerTown < 0.0<usd> then yield "情報の値段が負"
      if sv.RailTravel.CarloadLb <= 0.0<lb> || sv.RailTravel.PassengerFarePerMile < 0.0<usd/mi> || sv.RailTravel.LiveryPerHeadPerDay < 0.0<usd/day> then
          yield "鉄道の旅の値が不正"
      if sv.Endings.IsEmpty then yield "引退の結末が無い"
      elif sv.Endings.Head.MinWorth > 0.0<usd> then yield "一番下の結末は資産 0 から"
      if sv.Endings |> List.pairwise |> List.exists (fun (a, b) -> a.MinWorth >= b.MinWorth) then yield "引退の結末が資産の少ない順でない"
      let v = w.Variation
      let months name (xs: float list) =
          [ if xs.Length <> 12 then yield $"{name} の月ごとの値が 12 個でない"
            if xs |> List.exists (fun x -> x <= 0.0) then yield $"{name} の月ごとの値が正でない" ]
      yield! months "陸路の流れの季節" v.Seasons.TrailFlow
      for sg in v.Seasons.Goods do
          if not (goods.Contains sg.Good) then yield $"季節の財 {sg.Good} が無い"
          if not (List.contains sg.Where [ "all"; "producers"; "consumers" ]) then yield $"季節の財 {sg.Good} の where が不正：{sg.Where}"
          yield! months $"季節の財 {sg.Good}" sg.Months
      let tr = v.Seasons.Travel
      for KeyValue(id, xs) in tr.TrailSpeed do
          if not (goods.Contains id) then yield $"陸路の速さの季節の家畜 {id} が無い"
          yield! months $"陸路の速さの季節 {id}" xs
      yield! months "乾いた区間の水の季節" tr.DryWater
      if tr.Grazing.Length <> 12 || tr.Grazing |> List.exists (fun x -> x < 0.0 || x > 1.0) then yield "草の具合は 0〜1 の 12 個"
      for c in tr.Closures do
          for r in c.Routes do
              match w.Routes |> List.tryFind (fun x -> x.Id = r) with
              | None -> yield $"冬に閉じる道 {r} が無い"
              | Some x when x.Trail.IsNone -> yield $"冬に閉じる道 {r} に陸路が無い"
              | _ -> ()
          if c.Months.IsEmpty || c.Months |> List.exists (fun m -> m < 1 || m > 12) then yield $"冬に閉じる道 {c.Routes} の月が不正"
          for d in c.Draft do
              if not (goods.Contains d) then yield $"冬に閉じる道 {c.Routes} の家畜 {d} が無い"
      let range name (r: Range option) =
          match r with
          | Some r when r.Min <= 0.0 || r.Max < r.Min -> [ $"{name} の幅が不正" ]
          | _ -> []
      for sh in v.Shocks do
          for t in sh.Towns do
              if not (towns.Contains t) then yield $"出来事 {sh.Id} の町 {t} が無い"
          for g in sh.Goods do
              if not (goods.Contains g) then yield $"出来事 {sh.Id} の財 {g} が無い"
          for r in sh.Routes do
              if not (routes.Contains r) then yield $"出来事 {sh.Id} の道 {r} が無い"
          if sh.TargetFactor.IsNone && sh.TrailFactor.IsNone && sh.RailFactor.IsNone then yield $"出来事 {sh.Id} に効きが無い"
          if (sh.TrailFactor.IsSome || sh.RailFactor.IsSome) && sh.Routes.IsEmpty then yield $"出来事 {sh.Id} の道の効きに道が無い"
          if sh.DurationDays < 1 || sh.DurationJitterDays < 0 || sh.DateJitterDays < 0 || sh.DurationJitterDays >= sh.DurationDays then
              yield $"出来事 {sh.Id} の日数が不正"
          yield! range $"出来事 {sh.Id} の目標の倍率" sh.TargetFactor
          yield! range $"出来事 {sh.Id} の陸路の倍率" sh.TrailFactor
          yield! range $"出来事 {sh.Id} の鉄道の倍率" sh.RailFactor
          match sh.RailFactor with
          | Some r when r.Max > 1.0 -> yield $"出来事 {sh.Id} の鉄道の倍率は 1 以下（止める向きだけ）"
          | _ -> ()
          match System.DateOnly.TryParseExact(sh.Date, "yyyy-MM-dd") with
          | true, _ -> ()
          | _ -> yield $"出来事 {sh.Id} の日付が不正"
      let nw = w.Player.News
      if nw.RumorMilesPerDay <= 0.0<mi/day> || nw.RumorGoods < 0 || nw.RumorMinShare < 0.0 || nw.RumorGuessShare < 0.0 || nw.RumorGuessShare >= 1.0 then
          yield "噂の値が不正"
      if w.Player.Ration.IsEmpty then yield "旅の食料が無い"
      for KeyValue(g, q) in w.Player.Ration do
          if not (goods.Contains g) then yield $"旅の食料の財 {g} が無い"
          if q < 0.0<qty/day> then yield $"旅の食料 {g} の量が負"
      if w.Player.RoadsideMarkup < 1.0 then yield "道中で買う値段の倍率は 1 以上"
      if w.Player.TownStay.BoardMultiplier < 1.0 || w.Player.TownStay.LodgingPerDay < 0.0<usd/day> then yield "町に泊まる費用が不正"
      for g in w.Goods do
          match g.Draft, g.Vehicle with
          | Some _, Some _ -> yield $"財 {g.Id} が家畜と荷馬車の両方になっている"
          | Some d, None ->
              if d.PullLb <= 0.0<lb> || d.MilesPerDay <= 0.0<mi/day> || d.FeedPerDay < 0.0<usd/day> || d.WaterLbPerDay < 0.0<lb/day> then
                  yield $"家畜 {g.Id} の性質が不正"
              match d.Grain with
              | Some gr when not (w.Goods |> List.exists (fun x -> x.Id = gr.Good && x.IsCargo)) || gr.QtyPerDay < 0.0<qty/day> ->
                  yield $"家畜 {g.Id} の飼料 {gr.Good} が積荷の財でないか、量が負"
              | _ -> ()
          | None, Some v ->
              if v.CapacityLb <= 0.0<lb> || v.TareLb < 0.0<lb> || v.WearCostPerMile < 0.0<usd/mi> then yield $"荷馬車 {g.Id} の性質が不正"
          | None, None -> ()
      if w.Player.Outfits.IsEmpty then yield "編成の例が無い"
      for o in w.Player.Outfits do
          let parts =
              [ for KeyValue(id, n) in o.Parts do
                    match w.Goods |> List.tryFind (fun g -> g.Id = id) with
                    | Some g when g.IsCargo -> yield Error $"編成 {o.Id} の {id} は家畜でも荷馬車でもない"
                    | Some g when n < 0 -> yield Error $"編成 {o.Id} の {id} の数が負"
                    | Some g -> yield Ok(g, float n)
                    | None -> yield Error $"編成 {o.Id} が未知の財 {id} を指す" ]
          for p in parts do
              match p with
              | Error e -> yield e
              | Ok _ -> ()
          let ok = parts |> List.choose (function Ok x -> Some x | Error _ -> None)
          let pull = ok |> List.sumBy (fun (g, n) -> g.Draft |> Option.map (fun d -> float d.PullLb * n) |> Option.defaultValue 0.0)
          let tare = ok |> List.sumBy (fun (g, n) -> g.Vehicle |> Option.map (fun v -> float v.TareLb * n) |> Option.defaultValue 0.0)
          if pull <= tare then yield $"編成 {o.Id} は家畜の力が荷馬車の自重に足りない（動けない）" ]

let load (dir: string) : World =
    let w =
        { Goods = read<Good list> dir "goods.json" @ read dir "outfit-goods.json"
          Towns = read dir "towns.json"
          Externals = read dir "externals.json"
          Routes = read dir "routes.json"
          Modes = read dir "modes.json"
          Chains = read dir "chains.json"
          Buffalo = read dir "buffalo.json"
          Player = read dir "player.json"
          Contracts = read dir "contracts.json"
          Investments = read dir "investments.json"
          Services = read dir "services.json"
          Variation = read dir "variations.json" }
    match validate w with
    | [] -> w
    | errs -> failwithf "データの参照の誤り：\n  %s" (String.concat "\n  " errs)
