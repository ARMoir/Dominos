using Dominos;
void Check(bool ok, string name) { if (!ok) throw new Exception(name); }
Check(DominoRules.Matches("6|0", 0) && DominoRules.OtherEnd("6|0", 0) == 6, "6-0");
Check(DominoRules.OtherEnd("6|0", 6) == 0 && !DominoRules.Matches("6|0", 3), "reverse");
Check(DominoRules.ScoreEnds(5,5,5,5,false,false,false,false,false,false)==10, "opening five");
Check(DominoRules.ScoreEnds(6,6,6,6,false,false,false,false,false,false)==0, "opening six");
Check(DominoRules.ScoreEnds(5,0,5,5,true,false,false,false,false,false)==10, "end double");
Check(DominoRules.ScoreEnds(2,3,5,5,false,false,false,false,true,false)==10, "third arm");
Check(DominoRules.ScoreEnds(2,3,5,5,false,false,true,true,true,true)==25, "four arms");
Check(DominoRules.PipCount(new[]{"6|6","2|0","0|0"})==14, "pip count");
Check(DominoRules.RoundBonus(14)==15 && DominoRules.RoundBonus(12)==10 && DominoRules.RoundBonus(0)==0, "bonus rounding");
for(int a=0;a<=6;a++) for(int b=0;b<=a;b++) {
    string tile=$"{a}|{b}";
    Check(DominoRules.Matches(tile,a) && DominoRules.Matches(tile,b),tile);
    Check(DominoRules.OtherEnd(tile,a)==b && DominoRules.OtherEnd(tile,b)==a,tile+" reversed");
}
Console.WriteLine("Domino rule regression tests passed.");
