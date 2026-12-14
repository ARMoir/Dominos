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
            bool topPlayed, bool bottomPlayed)
        {
            int total = left * (leftDouble ? 2 : 1) + right * (rightDouble ? 2 : 1);
            if (topPlayed) total += top * (topDouble ? 2 : 1);
            if (bottomPlayed) total += bottom * (bottomDouble ? 2 : 1);
            return total % 5 == 0 ? total : 0;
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
