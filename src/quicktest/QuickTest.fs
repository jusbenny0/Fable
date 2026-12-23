module QuickTest

open System
open System.Globalization

let inv = CultureInfo.InvariantCulture
let mss = [ 0; 1; 5; 9; 10; 50; 60; 99; 100; 120; 123; 500; 990; 999 ]

let f = [ for n in 1..7 -> String('f', n) ]
let F = [ for n in 1..7 -> String('F', n) ]

let formats =
    [
        for t in f @ F do
            t + " "
            "ss." + t
            "ss" + t
            "HH:mm:ss." + t + "zzz"
            "ss'.'" + t + "'fff'"
            "ss\\." + t + "\\f"
            "\"F\"" + t + "|ss," + t
            "yyyy-MM-ddTHH:mm:ss." + t + "K"
        "%f"
        "%F"
        "ss.%f"
        "ss.%F"
        "f F"
        "fff.FFF"
        "FFF.fff"
        "ffffffff"
        "FFFFFFFF"
        "o"
        "O"
        "s"
        "u"
        "f"
        "F"
        "r"
    ]

let show (name: string) (g: unit -> string) =
    let r =
        try
            "[" + g () + "]"
        with _ ->
            "ERR"

    printfn "%s => %s" name r

let run () =
    for ms in mss do
        for fmt in formats do
            let dt (k: DateTimeKind) (y: int) : DateTime = DateTime(y, 7, 2, 3, 4, 5, ms, k)
            show $"unspec|{ms}|{fmt}" (fun () -> (dt DateTimeKind.Unspecified 2024).ToString(fmt, inv))
            show $"utc|{ms}|{fmt}" (fun () -> (dt DateTimeKind.Utc 2024).ToString(fmt, inv))
            show $"local|{ms}|{fmt}" (fun () -> (dt DateTimeKind.Local 2024).ToString(fmt, inv))
            show $"utc1950|{ms}|{fmt}" (fun () -> (dt DateTimeKind.Utc 1950).ToString(fmt, inv))
            show $"noculture|{ms}|{fmt}" (fun () -> (dt DateTimeKind.Utc 2024).ToString(fmt))
            show $"strformat|{ms}|{fmt}" (fun () -> String.Format("{0:" + fmt + "}", box (dt DateTimeKind.Utc 2024)))

            for h in [ 0.; 2.; -3.5 ] do
                show
                    $"dto{h}|{ms}|{fmt}"
                    (fun () -> DateTimeOffset(2024, 7, 2, 3, 4, 5, ms, TimeSpan.FromHours h).ToString(fmt, inv))

        let t = TimeOnly(3, 4, 5, ms)
        show $"timeonly|{ms}|o" (fun () -> t.ToString("o", inv))
        show $"timeonly|{ms}|T" (fun () -> t.ToString("T", inv))
        let ts = TimeSpan(1, 3, 4, 5, ms)
        show $"timespan|{ms}|c" (fun () -> ts.ToString("c", inv))
        show $"timespan|{ms}|g" (fun () -> ts.ToString("g", inv))
        show $"timespan|{ms}|G" (fun () -> ts.ToString("G", inv))

run ()
