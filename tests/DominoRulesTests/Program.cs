using Dominos;
void Check(bool ok, string name) { if (!ok) throw new Exception(name); }
Check(DominoRules.Matches("6|0", 0) && DominoRules.OtherEnd("6|0", 0) == 6, "6-0");
Check(DominoRules.OtherEnd("6|0", 6) == 0 && !DominoRules.Matches("6|0", 3), "reverse");
Check(DominoRules.ScoreEnds(5,5,5,5,false,false,false,false,false,false,false,false)==10, "opening five");
Check(DominoRules.ScoreEnds(6,6,6,6,false,false,false,false,false,false,false,false)==0, "opening six");
Check(DominoRules.ScoreEnds(5,0,5,5,true,false,false,false,false,false,true,true)==10, "end double");
Check(DominoRules.ScoreEnds(2,3,5,5,false,false,false,false,true,false,true,true)==10, "third arm");
Check(DominoRules.ScoreEnds(2,3,5,5,false,false,true,true,true,true,true,true)==25, "four arms");
// Reproduce the screenshot: spinner 6-6, only one side extended.
Check(DominoRules.CountEnds(5,6,6,6,false,false,false,false,false,false,true,false)==17, "6-5 with exposed spinner");
Check(DominoRules.ScoreEnds(5,6,6,6,false,false,false,false,false,false,true,false)==0, "6-5 no score");
Check(DominoRules.ScoreEnds(4,6,6,6,false,false,false,false,false,false,true,false)==0, "6-4 not ten");
Check(DominoRules.ScoreEnds(3,6,6,6,false,false,false,false,false,false,true,false)==15, "4-3 scores fifteen");
Check(DominoRules.CountEnds(5,6,6,6,true,false,false,false,false,false,true,false)==22, "5-5 and spinner");
Check(DominoRules.ScoreEnds(6,3,6,6,false,false,false,false,false,false,false,true)==15, "mirror spinner");
Check(DominoRules.ScoreEnds(3,2,6,6,false,false,false,false,false,false,true,true)==5, "covered spinner");
Check(DominoRules.PipCount(new[]{"6|6","2|0","0|0"})==14, "pip count");
Check(DominoRules.RoundBonus(14)==15 && DominoRules.RoundBonus(12)==10 && DominoRules.RoundBonus(0)==0, "bonus rounding");
for(int a=0;a<=6;a++) for(int b=0;b<=a;b++) {
    string tile=$"{a}|{b}";
    Check(DominoRules.Matches(tile,a) && DominoRules.Matches(tile,b),tile);
    Check(DominoRules.OtherEnd(tile,a)==b && DominoRules.OtherEnd(tile,b)==a,tile+" reversed");
}
Console.WriteLine("Domino rule regression tests passed.");

Check(DominoRules.HistoryColumns(1, 400, 32, 100) == 1, "one large history tile");
for (int width = 100; width <= 1000; width += 25)
{
    int previous = 0;
    for (int n = 1; n <= 28; n++)
    {
        int columns = DominoRules.HistoryColumns(n, width, 32, 100);
        Check(columns >= previous && columns <= n, "history never grows as tiles are added");
        previous = columns;
    }
}

Check(DominoRules.MatchWinner(149, 145, 150, false) == -1 && DominoRules.MatchWinner(149,145,150,true) == -1, "no early winner");
Check(DominoRules.MatchWinner(150, 145, 150, false) == 0 && DominoRules.MatchWinner(145,155,150,false) == 1, "classic winners");
Check(DominoRules.MatchWinner(150, 145, 150, true) == 1 && DominoRules.MatchWinner(145,155,150,true) == 0, "reverse losers");
Check(DominoRules.MoveRank(5,"6|6",false) > DominoRules.MoveRank(0,"0|0",false), "classic prefers points");
Check(DominoRules.MoveRank(0,"0|0",true) > DominoRules.MoveRank(5,"6|6",true), "reverse avoids points");
Check(DominoRules.MoveRank(5,"6|6",true) > DominoRules.MoveRank(10,"0|0",true), "reverse minimizes forced points");
Check(DominoRules.RoundPointsToPlayer(true,false) && !DominoRules.RoundPointsToPlayer(false,false), "classic round bonus");
Check(!DominoRules.RoundPointsToPlayer(true,true) && DominoRules.RoundPointsToPlayer(false,true), "reverse round penalty");
// Simulate complete rounds using the production scoring/orientation helpers.
// This is a headless model, not an Android instrumentation test.
var random = new Random(20261214);
var tiles = new List<string>();
for (int a = 0; a <= 6; a++) for (int b = 0; b <= a; b++) tiles.Add($"{a}|{b}");
int blockedRounds = 0, emptyRounds = 0, totalMoves = 0;
for (int game = 0; game < 2000; game++)
{
    bool reverse = game >= 1000;
    if (game == 1000) random = new Random(20261214);
    List<string>[] hands;
    List<string> yard, used, seen;
    string opening;
    int turn;
    do
    {
        var shuffled = tiles.OrderBy(_ => random.Next()).ToList();
        hands = new[] { shuffled.Take(7).ToList(), shuffled.Skip(7).Take(7).ToList() };
        used = shuffled.Take(14).ToList();
        yard = shuffled.Skip(14).ToList();
        opening = used.Where(t => t[0] == t[2]).OrderByDescending(t => t[0]).FirstOrDefault();
    } while (opening == null);
    turn = hands[0].Contains(opening) ? 0 : 1;
    hands[turn].Remove(opening);
    seen = new List<string> { opening };
    int[] ends = Enumerable.Repeat(opening[0] - '0', 4).ToArray();
    bool[] played = new bool[4], doubles = new bool[4];
    int[] scores = new int[2];
    scores[turn] = DominoRules.ScoreEnds(ends[0], ends[1], ends[2], ends[3], false, false, false, false, false, false, false, false);
    turn = 1 - turn;
    int passes = 0, turns = 0;
    Check(DominoRules.ValidTileState(used, hands[0], hands[1], seen), "initial deal");
    while (hands[0].Count > 0 && hands[1].Count > 0 && passes < 2)
    {
        Check(++turns <= 60, "round termination");
        int limit = played[0] && played[1] ? 4 : 2;
        List<(string tile, int direction, int points, int rank)> Legal()
        {
            var moves = new List<(string, int, int, int)>();
            foreach (string tile in hands[turn])
            for (int d = 0; d < limit; d++)
            {
                if (!DominoRules.Matches(tile, ends[d])) continue;
                int[] next = (int[])ends.Clone();
                bool[] nd = (bool[])doubles.Clone(), np = (bool[])played.Clone();
                next[d] = DominoRules.OtherEnd(tile, ends[d]);
                nd[d] = tile[0] == tile[2];
                np[d] = true;
                int points = DominoRules.ScoreEnds(next[0],next[1],next[2],next[3],nd[0],nd[1],nd[2],nd[3],np[2],np[3],np[0],np[1]);
                moves.Add((tile,d,points,DominoRules.MoveRank(points,tile,reverse)));
            }
            return moves;
        }
        var legal = Legal();
        while (legal.Count == 0 && yard.Count > 0)
        {
            string drawn = yard[0]; yard.RemoveAt(0); hands[turn].Add(drawn); used.Add(drawn);
            Check(DominoRules.ValidTileState(used, hands[0], hands[1], seen), "draw preserves tiles");
            legal = Legal();
        }
        if (legal.Count == 0) { Check(yard.Count == 0, "pass only with empty yard"); passes++; }
        else
        {
            var move = turn == 1 ? legal.OrderByDescending(x => x.rank).First() : legal[random.Next(legal.Count)];
            if (turn == 1 && reverse) Check(move.points == legal.Min(x => x.points), "reverse computer minimizes points");
            Check(move.direction < limit && DominoRules.Matches(move.tile, ends[move.direction]), "legal move");
            ends[move.direction] = DominoRules.OtherEnd(move.tile, ends[move.direction]);
            played[move.direction] = true;
            doubles[move.direction] = move.tile[0] == move.tile[2];
            Check(hands[turn].Remove(move.tile), "tile removed");
            seen.Add(move.tile); passes = 0; totalMoves++;
            int sum = DominoRules.CountEnds(ends[0],ends[1],ends[2],ends[3],doubles[0],doubles[1],doubles[2],doubles[3],played[2],played[3],played[0],played[1]);
            Check(move.points == (sum % 5 == 0 ? sum : 0), "predicted score matches played score");
            scores[turn] += move.points;
        }
        Check(DominoRules.ValidTileState(used, hands[0], hands[1], seen), "no duplicates or lost tiles");
        Check(used.Count + yard.Count == 28 && used.Concat(yard).Distinct().Count() == 28, "whole set accounted for");
        Check(hands[0].Count <= 21 && hands[1].Count <= 21, "hand capacity");
        turn = 1 - turn;
    }
    if (passes == 2) blockedRounds++; else emptyRounds++;
    Check(scores.All(x => x >= 0 && x % 5 == 0), "score multiples");
    Check(!DominoRules.ValidTileState(used.Concat(new[]{used[0]}), hands[0], hands[1], seen), "reject duplicate snapshot");
}
Check(blockedRounds > 0 && emptyRounds > 0, "both round endings covered");
Console.WriteLine($"2000 simulated rounds (1000 per mode): {emptyRounds} empty, {blockedRounds} blocked, {totalMoves} moves.");
