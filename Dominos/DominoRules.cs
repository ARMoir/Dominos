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

        // At a fixed width, adding a tile cannot increase the displayed size.
        public static int HistoryColumns(int count, float availableWidth, float minSize, float maxAdvance)
        {
            int capacity = Math.Max(1, (int)Math.Floor(availableWidth * 100 / (minSize * maxAdvance)));
            return Math.Max(1, Math.Min(count, capacity));
        }

        public static bool ValidTileState(IEnumerable<string> used, IEnumerable<string> mine,
            IEnumerable<string> theirs, IEnumerable<string> seen)
        {
            var all = new HashSet<string>();
            for (int a = 0; a <= 6; a++)
                for (int b = 0; b <= a; b++) all.Add(a + "|" + b);
            var dealt = new HashSet<string>();
            foreach (string tile in used)
                if (!all.Contains(tile) || !dealt.Add(tile)) return false;
            var accounted = new HashSet<string>();
            foreach (var hand in new[] { mine, theirs, seen })
                foreach (string tile in hand)
                    if (!dealt.Contains(tile) || !accounted.Add(tile)) return false;
            return accounted.SetEquals(dealt) && accounted.Count >= 14;
        }

        // Keep Classic's move order exactly as before. In Reverse, points are bad.
        public static int MoveRank(int points, string tile, bool reverse)
        {
            return (reverse ? -points : points) * 100 + tile[0] - '0' + tile[2] - '0';
        }

        // -1 = match continues; 0 = player wins; 1 = computer wins.
        public static int MatchWinner(int playerScore, int computerScore, int target, bool reverse)
        {
            if (playerScore >= target) return reverse ? 1 : 0;
            if (computerScore >= target) return reverse ? 0 : 1;
            return -1;
        }

        public static bool RoundPointsToPlayer(bool playerWonRound, bool reverse)
        {
            return reverse ? !playerWonRound : playerWonRound;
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
