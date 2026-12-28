using Newtonsoft.Json;
using Rocksmith2014PsarcLib.Psarc.Models.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RockSnifferLib.Sniffing
{
    [Serializable]
    public class ArrangementTuning
    {
        private static ArrangementTuning Guitar(params int[] offsets)
        {
            return new ArrangementTuning(false, offsets, 0, 0);
        }

        private static ArrangementTuning Bass(params int[] offsets)
        {
            return new ArrangementTuning(true, offsets, 0, 0);
        }

        private static readonly Dictionary<ArrangementTuning, string> TuningNames = new()
        {
            [Guitar(12, 12, 12, 12, 12, 12)] = "E Standard",
            [Guitar(11, 11, 11, 11, 11, 11)] = "Eb Standard",
            [Guitar(10, 10, 10, 10, 10, 10)] = "D Standard",
            [Guitar(9, 9, 9, 9, 9, 9)] = "C# Standard",
            [Guitar(8, 8, 8, 8, 8, 8)] = "C Standard",
            [Guitar(7, 7, 7, 7, 7, 7)] = "B Standard",
            [Guitar(6, 6, 6, 6, 6, 6)] = "Bb Standard",
            [Guitar(5, 5, 5, 5, 5, 5)] = "A Standard",
            [Guitar(4, 4, 4, 4, 4, 4)] = "Ab Standard",
            [Guitar(3, 3, 3, 3, 3, 3)] = "G Standard",
            [Guitar(2, 2, 2, 2, 2, 2)] = "F# Standard",
            [Guitar(1, 1, 1, 1, 1, 1)] = "F Standard",
            [Guitar(0, 0, 0, 0, 0, 0)] = "E Standard",
            [Guitar(-1, -1, -1, -1, -1, -1)] = "Eb Standard",
            [Guitar(-2, -2, -2, -2, -2, -2)] = "D Standard",
            [Guitar(-3, -3, -3, -3, -3, -3)] = "C# Standard",
            [Guitar(-4, -4, -4, -4, -4, -4)] = "C Standard",
            [Guitar(-5, -5, -5, -5, -5, -5)] = "B Standard",
            [Guitar(-6, -6, -6, -6, -6, -6)] = "Bb Standard",
            [Guitar(-7, -7, -7, -7, -7, -7)] = "A Standard",
            [Guitar(-8, -8, -8, -8, -8, -8)] = "Ab Standard",
            [Guitar(-9, -9, -9, -9, -9, -9)] = "G Standard",
            [Guitar(-10, -10, -10, -10, -10, -10)] = "F# Standard",
            [Guitar(-11, -11, -11, -11, -11, -11)] = "F Standard",
            [Guitar(-12, -12, -12, -12, -12, -12)] = "E Standard",

            [Bass(12, 12, 12, 12)] = "E Standard",
            [Bass(11, 11, 11, 11)] = "Eb Standard",
            [Bass(10, 10, 10, 10)] = "D Standard",
            [Bass(9, 9, 9, 9)] = "C# Standard",
            [Bass(8, 8, 8, 8)] = "C Standard",
            [Bass(7, 7, 7, 7)] = "B Standard",
            [Bass(6, 6, 6, 6)] = "Bb Standard",
            [Bass(5, 5, 5, 5)] = "A Standard",
            [Bass(4, 4, 4, 4)] = "Ab Standard",
            [Bass(3, 3, 3, 3)] = "G Standard",
            [Bass(2, 2, 2, 2)] = "F# Standard",
            [Bass(1, 1, 1, 1)] = "F Standard",
            [Bass(0, 0, 0, 0)] = "E Standard",
            [Bass(-1, -1, -1, -1)] = "Eb Standard",
            [Bass(-2, -2, -2, -2)] = "D Standard",
            [Bass(-3, -3, -3, -3)] = "C# Standard",
            [Bass(-4, -4, -4, -4)] = "C Standard",
            [Bass(-5, -5, -5, -5)] = "B Standard",
            [Bass(-6, -6, -6, -6)] = "Bb Standard",
            [Bass(-7, -7, -7, -7)] = "A Standard",
            [Bass(-8, -8, -8, -8)] = "Ab Standard",
            [Bass(-9, -9, -9, -9)] = "G Standard",
            [Bass(-10, -10, -10, -10)] = "F# Standard",
            [Bass(-11, -11, -11, -11)] = "F Standard",
            [Bass(-12, -12, -12, -12)] = "E Standard",

            [Guitar(12, 14, 14, 14, 14, 14)] = "F# Drop E",
            [Guitar(11, 13, 13, 13, 13, 13)] = "F Drop Eb",
            [Guitar(10, 12, 12, 12, 12, 12)] = "Drop D",
            [Guitar(9, 11, 11, 11, 11, 11)] = "Eb Drop Db",
            [Guitar(8, 10, 10, 10, 10, 10)] = "D Drop C",
            [Guitar(7, 9, 9, 9, 9, 9)] = "C# Drop B",
            [Guitar(6, 8, 8, 8, 8, 8)] = "C Drop Bb",
            [Guitar(5, 7, 7, 7, 7, 7)] = "B Drop A",
            [Guitar(4, 6, 6, 6, 6, 6)] = "Bb Drop Ab",
            [Guitar(3, 5, 5, 5, 5, 5)] = "A Drop G",
            [Guitar(2, 4, 4, 4, 4, 4)] = "Ab Drop F#",
            [Guitar(1, 3, 3, 3, 3, 3)] = "G Drop F",
            [Guitar(0, 2, 2, 2, 2, 2)] = "F# Drop E",
            [Guitar(-1, 1, 1, 1, 1, 1)] = "F Drop Eb",
            [Guitar(-2, 0, 0, 0, 0, 0)] = "Drop D",
            [Guitar(-3, -1, -1, -1, -1, -1)] = "Eb Drop Db",
            [Guitar(-4, -2, -2, -2, -2, -2)] = "D Drop C",
            [Guitar(-5, -3, -3, -3, -3, -3)] = "C# Drop B",
            [Guitar(-6, -4, -4, -4, -4, -4)] = "C Drop Bb",
            [Guitar(-7, -5, -5, -5, -5, -5)] = "B Drop A",
            [Guitar(-8, -6, -6, -6, -6, -6)] = "Bb Drop Ab",
            [Guitar(-9, -7, -7, -7, -7, -7)] = "A Drop G",
            [Guitar(-10, -8, -8, -8, -8, -8)] = "Ab Drop F#",
            [Guitar(-11, -9, -9, -9, -9, -9)] = "G Drop F",
            [Guitar(-12, -10, -10, -10, -10, -10)] = "F# Drop E",
            [Guitar(-13, -11, -11, -11, -11, -11)] = "F Drop Eb",
            [Guitar(-14, -12, -12, -12, -12, -12)] = "Drop D",

            [Bass(12, 14, 14, 14)] = "F# Drop E",
            [Bass(11, 13, 13, 13)] = "F Drop Eb",
            [Bass(10, 12, 12, 12)] = "Drop D",
            [Bass(9, 11, 11, 11)] = "Eb Drop Db",
            [Bass(8, 10, 10, 10)] = "D Drop C",
            [Bass(7, 9, 9, 9)] = "C# Drop B",
            [Bass(6, 8, 8, 8)] = "C Drop Bb",
            [Bass(5, 7, 7, 7)] = "B Drop A",
            [Bass(4, 6, 6, 6)] = "Bb Drop Ab",
            [Bass(3, 5, 5, 5)] = "A Drop G",
            [Bass(2, 4, 4, 4)] = "Ab Drop F#",
            [Bass(1, 3, 3, 3)] = "G Drop F",
            [Bass(0, 2, 2, 2)] = "F# Drop E",
            [Bass(-1, 1, 1, 1)] = "F Drop Eb",
            [Bass(-2, 0, 0, 0)] = "Drop D",
            [Bass(-3, -1, -1, -1)] = "Eb Drop Db",
            [Bass(-4, -2, -2, -2)] = "D Drop C",
            [Bass(-5, -3, -3, -3)] = "C# Drop B",
            [Bass(-6, -4, -4, -4)] = "C Drop Bb",
            [Bass(-7, -5, -5, -5)] = "B Drop A",
            [Bass(-8, -6, -6, -6)] = "Bb Drop Ab",
            [Bass(-9, -7, -7, -7)] = "A Drop G",
            [Bass(-10, -8, -8, -8)] = "Ab Drop F#",
            [Bass(-11, -9, -9, -9)] = "G Drop F",
            [Bass(-12, -10, -10, -10)] = "F# Drop E",
            [Bass(-13, -11, -11, -11)] = "F Drop Eb",
            [Bass(-14, -12, -12, -12)] = "Drop D",

            [Guitar(0, 0, 2, 2, 2, 0)] = "Open A",
            [Guitar(-5, -3, -3, -1, 0, -1)] = "Open B",
            [Guitar(-4, -2, -2, 0, 1, 0)] = "Open C",
            [Guitar(-2, 0, 0, -1, -2, -2)] = "Open D",
            [Guitar(0, 2, 2, 1, 0, 0)] = "Open E",
            [Guitar(-4, -4, -2, -2, -2, 1)] = "Open F",
            [Guitar(-2, -2, 0, 0, 0, -2)] = "Open G",

            [Guitar(-2, 0, 0, 0, -2, -2)] = "DADGAD",
            [Guitar(-4, -6, -8, -10, -11, -13)] = "Minor Third",
            [Guitar(-8, -9, -10, -11, -11, -12)] = "Major Third",
            [Guitar(0, 0, 0, 0, 1, 1)] = "Fourths",
            [Guitar(-4, -3, -2, -1, 1, 2)] = "Aug Fourths",
            [Guitar(-4, -2, 0, 2, 5, 7)] = "Fifths",
            [Guitar(-2, 0, 0, 0, 0, -2)] = "Double Drop D",
            [Guitar(-4, -2, -2, -2, 1, 0)] = "Nick Drake",
            [Guitar(-4, 0, -2, 0, 1, 0)] = "C6 Modal",
        };

        /// <summary>
        /// Standard tuning in MIDI notes, starting with the lowest string
        /// </summary>
        private static ReadOnlySpan<int> StandardPitches(bool isBass, int count)
        {
            return (isBass, count) switch
            {
                (false, 6) => [40, 45, 50, 55, 59, 64],
                (false, 7) => [35, 40, 45, 50, 55, 59, 64],
                (false, 8) => [30, 35, 40, 45, 50, 55, 59, 64],
                (true, 4) => [28, 33, 38, 43],
                (true, 5) => [23, 28, 33, 38, 43],
                (true, 6) => [23, 28, 33, 38, 43, 48],
                _ => throw new ArgumentOutOfRangeException(nameof(count))
            };
        }

        private static bool IsExtendedWidth(bool isBass, int count)
        {
            if (isBass) return count == 5 || count == 6;

            return count == 7 || count == 8;
        }

        private readonly int[] offsets;
        public bool IsBass { get; }
        public int CentsOffset;
        public int CapoFret;

        // Keep the original JSON properties for add-ons, including stock bass padding.
        public int String0 => offsets[0];
        public int String1 => offsets[1];
        public int String2 => offsets[2];
        public int String3 => offsets[3];
        public int String4 => offsets.Length > 4 ? offsets[4] : 0;
        public int String5 => offsets.Length > 5 ? offsets[5] : 0;

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? ExtendedRangeStringCount => IsExtendedWidth(IsBass, offsets.Length) ? offsets.Length : null;

        // Only extended tunings need extra data in the cache.
        [JsonProperty("StringOffsets", NullValueHandling = NullValueHandling.Ignore)]
        private int[]? ExtendedOffsets => ExtendedRangeStringCount.HasValue ? offsets : null;

        private ArrangementTuning(bool isBass, int[] offsets, int centsOffset, int capoFret)
        {
            var standardCount = isBass ? 4 : 6;
            if (offsets.Length != standardCount && !IsExtendedWidth(isBass, offsets.Length))
                throw new ArgumentException("Unexpected number of string offsets.", nameof(offsets));

            IsBass = isBass;
            this.offsets = offsets;
            CentsOffset = centsOffset;
            CapoFret = capoFret;
        }

        /// <summary>
        /// Invalid tuning
        /// </summary>
        public ArrangementTuning() : this(false, [-999, -999, -999, -999, -999, -999], -999, -999)
        {
        }

        public ArrangementTuning(int string0, int string1, int string2, int string3, int string4, int string5,
            int centsOffset, int capoFret, bool isBass = false)
        {
            IsBass = isBass;
            CentsOffset = centsOffset;
            CapoFret = capoFret;

            if (isBass)
                offsets = [string0, string1, string2, string3];
            else
                offsets = [string0, string1, string2, string3, string4, string5];
        }

        public ArrangementTuning(SongArrangement.ArrangementAttributes.ArrangementTuning tuning,
            int centsOffset, int capoFret, bool isBass = false, bool extendedRange = false)
            : this(isBass, ReadOffsets(tuning, isBass, extendedRange), centsOffset, capoFret)
        {
        }

        private static int[] ReadOffsets(SongArrangement.ArrangementAttributes.ArrangementTuning tuning,
            bool isBass, bool extendedRange)
        {
            if (extendedRange) return tuning.Offsets.ToArray();

            // Stock bass tunings can include two unused strings
            var count = isBass ? 4 : 6;
            var result = new int[count];
            Array.Copy(tuning.Offsets, result, Math.Min(tuning.Offsets.Length, count));

            return result;
        }

        [JsonConstructor]
        private ArrangementTuning(int string0, int string1, int string2, int string3, int string4, int string5,
            int centsOffset, int capoFret, bool isBass, int[]? stringOffsets, int[]? openStringPitches)
            : this(string0, string1, string2, string3, string4, string5, centsOffset, capoFret, isBass)
        {
            if (stringOffsets != null)
            {
                // Ignore malformed cache widths before accessing any indexed properties.
                if (IsExtendedWidth(isBass, stringOffsets.Length))
                    offsets = stringOffsets;
            }
            else if (openStringPitches != null && IsExtendedWidth(isBass, openStringPitches.Length))
            {
                // Earlier RSXR previews cached absolute pitches.
                var standard = StandardPitches(isBass, openStringPitches.Length);
                offsets = new int[standard.Length];
                for (int i = 0; i < offsets.Length; i++)
                    offsets[i] = openStringPitches[i] - standard[i];
            }
        }

        private static readonly string[] SharpNames = ["C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"];
        private static readonly string[] FlatNames = ["C", "Db", "D", "Eb", "E", "F", "Gb", "G", "Ab", "A", "Bb", "B"];

        // Expected letter distance for each interval in semitones. Either spelling of a tritone is valid.
        private static readonly int[] IntervalLetterSteps = [0, 1, 1, 2, 2, 3, -1, 4, 5, 5, 6, 6];

        private static (int intervalMismatches, int signatureSize) SpellingCost(
            int[] pitchClasses, string[] names, string accidentalOrder)
        {
            int intervalMismatches = 0;
            int signatureSize = 0;
            for (int i = 0; i < pitchClasses.Length; i++)
            {
                int pitch = pitchClasses[i];
                string name = names[pitch];
                if (name.Length > 1)
                    signatureSize = Math.Max(signatureSize, accidentalOrder.IndexOf(name[0]) + 1);

                if (i == 0) continue;
                int previous = pitchClasses[i - 1];
                int semitones = (pitch - previous + 12) % 12;
                int letterSteps = (name[0] - names[previous][0] + 7) % 7;
                if (IntervalLetterSteps[semitones] >= 0 && letterSteps != IntervalLetterSteps[semitones])
                    intervalMismatches++;
            }
            return (intervalMismatches, signatureSize);
        }

        /// <summary>
        /// Note names per string, e.g. "DbADG" for bass or "DbADGBE" for guitar.
        /// </summary>
        private string GetRawTuningName()
        {
            var standard = StandardPitches(IsBass, offsets.Length);
            var pitchClasses = new int[offsets.Length];
            for (int i = 0; i < offsets.Length; i++)
                pitchClasses[i] = ((standard[i] + offsets[i]) % 12 + 12) % 12;

            // Preserve familiar interval names (e.g. F# to B is a fourth). Break ties by
            // the fewest key-signature accidentals needed, then prefer flats on an exact tie.
            var sharps = SpellingCost(pitchClasses, SharpNames, "FCGDA");
            var flats = SpellingCost(pitchClasses, FlatNames, "BEADG");
            var names = sharps.CompareTo(flats) < 0 ? SharpNames : FlatNames;
            var separator = ExtendedRangeStringCount.HasValue ? " " : "";
            return string.Join(separator, pitchClasses.Select(pitch => names[pitch]));
        }

        public string TuningName
        {
            get
            {
                var name = TuningNames.TryGetValue(this, out var known) ? known : GetRawTuningName();

                //Calculate estimated hz offset from cents offset, if nonzero
                if (CentsOffset != 0)
                {
                    name = $"{name}: A{Math.Floor(440d * Math.Pow(2d, CentsOffset / 1200d))}";
                }

                //Add capo fret
                if (CapoFret != 0)
                {
                    name = $"{name} (Capo Fret {CapoFret})";
                }

                return name;
            }
        }

        /// <summary>
        /// Check if two tunings are equal, capo fret and cents offset are ignored
        /// </summary>
        /// <returns></returns>
        public override bool Equals(object? obj)
        {
            if (obj is not ArrangementTuning other) return false;

            return IsBass == other.IsBass && offsets.SequenceEqual(other.offsets);
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(IsBass);
            foreach (var offset in offsets)
            {
                hash.Add(offset);
            }

            return hash.ToHashCode();
        }
    }
}
