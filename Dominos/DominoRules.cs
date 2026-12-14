using System;
using System.Collections.Generic;

namespace Dominos
{
    // Small, platform-independent rules used by both sides of the original Activity.
    public static class DominoRules
    {
        public static bool Matches(string tile, int end)
        {
            return tile[0] - '0' == end || tile[2] - '0' == end;
        }

        public static int OtherEnd(string tile, int end)
        {
            if (!Matches(tile, end)) throw new ArgumentException("Tile does not match");
            return tile[0] - '0' == end ? tile[2] - '0' : tile[0] - '0';
        }

        public static int ScoreEnds(int left, int right, int top, int bottom,
            bool leftDouble, bool rightDouble, bool topDouble, bool bottomDouble,
            bool topPlayed, bool bottomPlayed, bool leftPlayed, bool rightPlayed)
        {
            int total = CountEnds(left, right, top, bottom, leftDouble, rightDouble,
                topDouble, bottomDouble, topPlayed, bottomPlayed, leftPlayed, rightPlayed);
            return total % 5 == 0 ? total : 0;
        }

        public static int CountEnds(int left, int right, int top, int bottom,
            bool leftDouble, bool rightDouble, bool topDouble, bool bottomDouble,
            bool topPlayed, bool bottomPlayed, bool leftPlayed, bool rightPlayed)
        {
            // The opening double counts both halves until both horizontal sides
            // are covered. Before any play, count the spinner only once.
            if (!leftPlayed && !rightPlayed) return left + right;
            int total = left * (!leftPlayed || leftDouble ? 2 : 1)
                      + right * (!rightPlayed || rightDouble ? 2 : 1);
            if (topPlayed) total += top * (topDouble ? 2 : 1);
            if (bottomPlayed) total += bottom * (bottomDouble ? 2 : 1);
            return total;
        }

        public static int PipCount(IEnumerable<string> hand)
        {
            int pips = 0;
            foreach (string tile in hand) pips += tile[0] - '0' + tile[2] - '0';
            return pips;
        }

        public static int RoundBonus(int pips)
        {
            return (Math.Max(0, pips) + 2) / 5 * 5;
        }
    }
}
