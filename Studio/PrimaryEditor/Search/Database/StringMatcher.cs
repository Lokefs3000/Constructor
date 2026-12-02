using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommunityToolkit.Diagnostics;
using CommunityToolkit.HighPerformance;
using Gma.DataStructures.StringSearch;
using Primary.Assets.Types;
using Primary.Collections;
using Primary.Common;
using Primary.Rendering.Assets;
using Quickenshtein;
using TerraFX.Interop.Windows;

namespace PrimaryEditor.Search.Database
{
    public sealed class StringMatcher
    {
        private readonly Dictionary<string, StringValue> _strings;
        private readonly PatriciaSuffixTrie<string> _index;

        internal StringMatcher()
        {
            _strings = new Dictionary<string, StringValue>();
            _index = new PatriciaSuffixTrie<string>(3);
        }

        public void AddString(StringMatchKey str)
        {
            string strId = $"{str.Value}-{str.Id.FileId}-{str.Id.LocalId}";

            ref StringValue value = ref CollectionsMarshal.GetValueRefOrAddDefault(_strings, strId, out bool exists);
            if (exists)
            {
                ++value.DuplicateCount;
                return;
            }

            value = new StringValue(str, 1);
            _index.Add(str.Value.ToLower(), strId);
        }

        public void RemoveString(StringMatchKey str)
        {
            string strId = $"{str.Value}-{str.Id}";

            ref StringValue value = ref CollectionsMarshal.GetValueRefOrNullRef(_strings, strId);
            if (!Unsafe.IsNullRef(in value))
            {
                if (--value.DuplicateCount == 0)
                {
                    _strings.Remove(str.Value.ToLower());
                }
            }
        }

        public void QueryForAllStrings(ref RentedList<StringMatchKey> outputList)
        {
            foreach (var (_, value) in _strings)
            {
                outputList.Add(value.Key);
            }
        }

        public void SearchForString(string queryTerm, ref RentedList<StringMatchKey> valuesThatMatch, int maxResults = int.MaxValue)
        {
            Guard.IsGreaterThan(maxResults, 0);

            int averageDistanceDiv = 0;
            bool hasExactMatch = false;

            using RentedList<(int Score, StringMatchKey Value)> collisionCounts = new RentedList<(int Score, StringMatchKey Value)>();
            foreach (string strId in _index.Retrieve(queryTerm))
            {
                ref StringValue value = ref CollectionsMarshal.GetValueRefOrNullRef(_strings, strId);
                if (!Unsafe.IsNullRef(in value))
                {
                    int score = Levenshtein.GetDistance(queryTerm, value.Key.Value, CalculationOptions.Default);
                    if (score == 0)
                    {
                        hasExactMatch = true;
                        valuesThatMatch.Add(value.Key);

                        if (valuesThatMatch.Count >= maxResults)
                            break;
                    }
                    else if (!hasExactMatch)
                    {
                        averageDistanceDiv += score;
                        collisionCounts.Add((score, value.Key));
                    }
                }
            }

            if (!hasExactMatch && !collisionCounts.IsEmpty)
            {
                int maxDist = (int)((averageDistanceDiv * 1.25) / collisionCounts.Count);
                collisionCounts.AsSpan().Sort(static (x, y) =>
                {
                    int r = x.Score.CompareTo(y.Score);
                    return r == 0 ? x.Value.Value.CompareTo(y.Value.Value, StringComparison.Ordinal) : r;
                });

                for (int i = 0; i < collisionCounts.Count; ++i)
                {
                    (int score, StringMatchKey matchedValue) = collisionCounts[i];
                    if (score > maxDist || valuesThatMatch.Count >= maxResults)
                    {
                        break;
                    }

                    valuesThatMatch.Add(matchedValue);
                }
            }
        }

        private record struct StringValue(StringMatchKey Key, int DuplicateCount) : IEquatable<StringValue>;
    }

    public readonly record struct StringMatchKey(string Value, AssetId Id) : IEquatable<StringMatchKey>
    {
        public override int GetHashCode() => HashCode.Combine(Value.GetDjb2HashCode(), Id);
    }
}
