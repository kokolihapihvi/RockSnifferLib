#:project ../RockSnifferLib.csproj
#:property PublishAot=false

// Run with dotnet run --file tests/ArrangementTuning.cs
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RockSnifferLib.Sniffing;
using ManifestTuning = Rocksmith2014PsarcLib.Psarc.Models.Json.SongArrangement.ArrangementAttributes.ArrangementTuning;

static void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

static ArrangementTuning Native(bool bass, params int[] offsets)
{
    var manifest = new JObject();
    for (var i = 0; i < offsets.Length; i++)
        manifest[$"string{i}"] = offsets[i];
    return new ArrangementTuning(manifest.ToObject<ManifestTuning>()!, 0, 0, bass, extendedRange: true);
}

static ArrangementTuning Cached(string json) => JsonConvert.DeserializeObject<ArrangementTuning>(json)!;

var guitar = new ArrangementTuning(0, 0, 0, 0, 0, 0, 0, 0);
var bass = Native(true, 0, 0, 0, 0, 0, 0);
Check(!guitar.Equals(bass), "Six-string bass matched guitar");
Check(guitar.TuningName == "E Standard" && bass.TuningName == "B E A D G C", "Instrument names");

foreach (var (tuning, name) in new[] {
    (Native(true, -2, 0, 0, 0, 0), "A E A D G"),
    (Native(true, 0, 0, 0, 0, 0, 1), "B E A D G C#"),
    (Native(false, -1, -1, -1, -1, -1, -1, -1), "Bb Eb Ab Db Gb Bb Eb"),
    (Native(false, 0, 0, 0, 0, 0, 0, 0, 0), "F# B E A D G B E"),
    (new ArrangementTuning(-6, -6, -6, -6, -5, -6, 0, 0), "BbEbAbDbGbBb")
})
{
    var cached = Cached(JsonConvert.SerializeObject(tuning));
    Check(cached.TuningName == name && cached.Equals(tuning), name);
    Check(cached.GetHashCode() == tuning.GetHashCode(), "Cached tuning hash");
}

var changed = Native(false, 0, 0, 0, 0, 0, 0, 0, -2);
Check(!changed.Equals(Native(false, 0, 0, 0, 0, 0, 0, 0, 0)), "Ignored eighth string");

var stock = Cached("""
    {"IsBass":true,"String0":-2,"String1":0,"String2":0,"String3":0,
     "String4":0,"String5":0,"CentsOffset":100,"CapoFret":2}
    """);
var dropD = new ArrangementTuning(-2, 0, 0, 0, 0, 0, 0, 0, isBass: true);
Check(new HashSet<ArrangementTuning> { dropD }.Contains(stock), "Stock equality and hash");
Check(stock.TuningName == "Drop D: A466 (Capo Fret 2)", "Capo and cents");
var json = JObject.FromObject(stock);
Check((int)json["String5"]! == 0 && json["StringOffsets"] == null, "Stock add-on fields");

var preview = Cached("""{"IsBass":false,"OpenStringPitches":[34,39,44,49,54,58,63]}""");
Check(preview.Equals(Native(false, -1, -1, -1, -1, -1, -1, -1)), "Earlier preview cache");
Console.WriteLine("Arrangement tuning checks passed.");
