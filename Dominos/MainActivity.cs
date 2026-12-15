using Android.App;
using Android.Widget;
using Android.OS;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;
using Android.Graphics;
using Android.Views;
using System.Text.RegularExpressions;

namespace Dominos
{

    [Activity(Label = "Dominos", MainLauncher = true, Exported = true, Icon = "@mipmap/ic_launcher", ConfigurationChanges = Android.Content.PM.ConfigChanges.Orientation | Android.Content.PM.ConfigChanges.ScreenSize)]
    public class MainActivity : Activity
    {

        public List<string> Used = new List<string>();
        public List<string> MyHand = new List<string>();
        public List<string> ComputerHand = new List<string>();
        public List<string> Seen = new List<string>();
        public Random rnd = new Random();
        public bool MyTurn = true;
        private const int DefaultComputerDelayMs = 900;
        private int ComputerDelayMs = DefaultComputerDelayMs;
        private bool showComputerHighlight = true;
        private TextView lastComputerTile;
        private bool reverseScoring;
        private Action<bool> changeGameMode;

        public override bool OnCreateOptionsMenu(IMenu menu)
        {
            MenuInflater.Inflate(Resource.Menu.top_menus, menu);
            return base.OnCreateOptionsMenu(menu);
        }

        public override bool OnPrepareOptionsMenu(IMenu menu)
        {
            // Exclusive menu groups automatically uncheck the other items.
            // Only check the active item; SetChecked(false) can also select an exclusive item.
            menu.FindItem(ComputerDelayMs == 450 ? Resource.Id.SpeedFast :
                ComputerDelayMs == 1500 ? Resource.Id.SpeedSlow : Resource.Id.SpeedNormal)?.SetChecked(true);
            menu.FindItem(Resource.Id.HighlightMoves)?.SetChecked(showComputerHighlight);
            menu.FindItem(reverseScoring ? Resource.Id.ModeReverse : Resource.Id.ModeClassic)?.SetChecked(true);
            return base.OnPrepareOptionsMenu(menu);
        }

        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            if (item.ItemId == Resource.Id.ModeClassic || item.ItemId == Resource.Id.ModeReverse)
            {
                bool reverse = item.ItemId == Resource.Id.ModeReverse;
                if (reverse != reverseScoring) changeGameMode?.Invoke(reverse);
                return true;
            }
            if (item.ItemId == Resource.Id.About)
            {
                var version = PackageManager.GetPackageInfo(PackageName, 0).VersionName;
                new AlertDialog.Builder(this)
                    .SetTitle("About Dominos")
                    .SetMessage(version + "\nCreated by Alex Moir\nAlex@Moir.pw")
                    .SetPositiveButton("OK", (sender, args) => { })
                    .Show();
                return true;
            }
            if (item.ItemId == Resource.Id.HowToPlay)
            {
                new AlertDialog.Builder(this)
                    .SetTitle("How to Play")
                    .SetMessage("Select a domino in your hand, then tap a matching end on the board. "
                        + "Play both horizontal ends to unlock the top and bottom.\n\n"
                        + "Score the exposed pips when their total is a multiple of five. "
                        + "Exposed doubles count twice, including the opening double until both horizontal sides are covered. Unused vertical branches do not score.\n\n"
                        + "If no tile matches, tap Bone Yard to draw. Pass when it is empty. "
                        + "Empty your hand to win the round. Two passes end a blocked round; lowest remaining pip count wins. "
                        + (reverseScoring
                            ? "Reverse: avoid scoring points. The round loser receives the usual rounded round bonus as a penalty. First to 150 loses."
                            : "Round bonuses are rounded to the nearest five. First to 150 wins."))
                    .SetPositiveButton("OK", (sender, args) => { })
                    .Show();
                return true;
            }
            if (item.ItemId == Resource.Id.Close)
            {
                CancelComputerMove();
                Finish();
                return true;
            }
            if (item.ItemId == Resource.Id.HighlightMoves)
            {
                showComputerHighlight = !showComputerHighlight;
                GetPreferences(Android.Content.FileCreationMode.Private).Edit()
                    .PutBoolean("HighlightMoves", showComputerHighlight).Apply();
                if (lastComputerTile != null)
                    lastComputerTile.SetBackgroundColor(showComputerHighlight
                        ? Color.ParseColor("#FFE0D2") : Color.Transparent);
                item.SetChecked(showComputerHighlight);
                return true;
            }
            if (item.ItemId == Resource.Id.SpeedFast || item.ItemId == Resource.Id.SpeedNormal ||
                item.ItemId == Resource.Id.SpeedSlow)
            {
                ComputerDelayMs = item.ItemId == Resource.Id.SpeedFast ? 450
                    : item.ItemId == Resource.Id.SpeedSlow ? 1500 : DefaultComputerDelayMs;
                GetPreferences(Android.Content.FileCreationMode.Private).Edit()
                    .PutInt("ComputerDelayMs", ComputerDelayMs).Apply();
                item.SetChecked(true);
                InvalidateOptionsMenu();
                return true;
            }
            return base.OnOptionsItemSelected(item);
        }

        private Handler computerHandler;
        private Java.Lang.Runnable pendingComputerMove;
        private bool activityPaused = true;
        private Action<Bundle> saveGameState;

        protected override void OnSaveInstanceState(Bundle outState)
        {
            base.OnSaveInstanceState(outState);
            saveGameState?.Invoke(outState);
        }

        private void CancelComputerMove()
        {
            if (pendingComputerMove != null)
                computerHandler?.RemoveCallbacks(pendingComputerMove);
            pendingComputerMove = null;
        }

        private void ScheduleComputerMove(Action move)
        {
            CancelComputerMove();
            pendingComputerMove = new Java.Lang.Runnable(() =>
            {
                if (activityPaused || IsFinishing || IsDestroyed) return;
                pendingComputerMove = null;
                move();
            });
            if (!activityPaused)
                computerHandler.PostDelayed(pendingComputerMove, ComputerDelayMs);
        }

        protected override void OnPause()
        {
            activityPaused = true;
            if (pendingComputerMove != null)
                computerHandler?.RemoveCallbacks(pendingComputerMove);
            base.OnPause();
        }

        protected override void OnResume()
        {
            base.OnResume();
            activityPaused = false;
            if (pendingComputerMove != null)
            {
                computerHandler.RemoveCallbacks(pendingComputerMove);
                computerHandler.PostDelayed(pendingComputerMove, ComputerDelayMs);
            }
        }

        protected override void OnDestroy()
        {
            CancelComputerMove();
            base.OnDestroy();
        }
        public bool Dom1B = false;
        public bool Dom2B = false;
        public bool Dom3B = false;
        public bool Dom4B = false;
        public bool Dom5B = false;
        public bool Dom6B = false;
        public bool Dom7B = false;
        public bool Dom8B = false;
        public bool Dom9B = false;
        public bool Dom10B = false;
        public bool Dom11B = false;
        public bool Dom12B = false;
        public bool Dom13B = false;
        public bool Dom14B = false;
        public bool DoubleCheck = false;
        public bool Change = false;
        public bool LeftCheck = false;
        public bool RightCheck= false;
        public int MyScore = 0;
        public int CompScore = 0;
        public string Vert1 = "";
        public string Vert2 = "";
        public string Horiz1 = "";
        public string Horiz2 = "";
        public string DomCUR = "";
        public int Left;
        public int Right;
        public int Top;
        public int Bot;
        public int V1T;
        public int V1B;
        public int V2T;
        public int V2B;
        public int H1R;
        public int H1L;
        public int H2R;
        public int H2L;

        //Define Domino Tile Horizontal
        public string HL0R0 = "\U0001F031";
        public string HL0R1 = "\U0001F032";
        public string HL0R2 = "\U0001F033";
        public string HL0R3 = "\U0001F034";
        public string HL0R4 = "\U0001F035";
        public string HL0R5 = "\U0001F036";
        public string HL0R6 = "\U0001F037";
        public string HL1R0 = "\U0001F038";
        public string HL1R1 = "\U0001F039";
        public string HL1R2 = "\U0001F03A";
        public string HL1R3 = "\U0001F03B";
        public string HL1R4 = "\U0001F03C";
        public string HL1R5 = "\U0001F03D";
        public string HL1R6 = "\U0001F03E";
        public string HL2R0 = "\U0001F03F";
        public string HL2R1 = "\U0001F040";
        public string HL2R2 = "\U0001F041";
        public string HL2R3 = "\U0001F042";
        public string HL2R4 = "\U0001F043";
        public string HL2R5 = "\U0001F044";
        public string HL2R6 = "\U0001F045";
        public string HL3R0 = "\U0001F046";
        public string HL3R1 = "\U0001F047";
        public string HL3R2 = "\U0001F048";
        public string HL3R3 = "\U0001F049";
        public string HL3R4 = "\U0001F04A";
        public string HL3R5 = "\U0001F04B";
        public string HL3R6 = "\U0001F04C";
        public string HL4R0 = "\U0001F04D";
        public string HL4R1 = "\U0001F04E";
        public string HL4R2 = "\U0001F04F";
        public string HL4R3 = "\U0001F050";
        public string HL4R4 = "\U0001F051";
        public string HL4R5 = "\U0001F052";
        public string HL4R6 = "\U0001F053";
        public string HL5R0 = "\U0001F054";
        public string HL5R1 = "\U0001F055";
        public string HL5R2 = "\U0001F056";
        public string HL5R3 = "\U0001F057";
        public string HL5R4 = "\U0001F058";
        public string HL5R5 = "\U0001F059";
        public string HL5R6 = "\U0001F05A";
        public string HL6R0 = "\U0001F05B";
        public string HL6R1 = "\U0001F05C";
        public string HL6R2 = "\U0001F05D";
        public string HL6R3 = "\U0001F05E";
        public string HL6R4 = "\U0001F05F";
        public string HL6R5 = "\U0001F060";
        public string HL6R6 = "\U0001F061";

        //Define Domino Tile Vertical
        public string VBACK = "\U0001F062";
        public string VT0B0 = "\U0001F063";
        public string VT0B1 = "\U0001F064";
        public string VT0B2 = "\U0001F065";
        public string VT0B3 = "\U0001F066";
        public string VT0B4 = "\U0001F067";
        public string VT0B5 = "\U0001F068";
        public string VT0B6 = "\U0001F069";
        public string VT1B0 = "\U0001F06A";
        public string VT1B1 = "\U0001F06B";
        public string VT1B2 = "\U0001F06C";
        public string VT1B3 = "\U0001F06D";
        public string VT1B4 = "\U0001F06E";
        public string VT1B5 = "\U0001F06F";
        public string VT1B6 = "\U0001F070";
        public string VT2B0 = "\U0001F071";
        public string VT2B1 = "\U0001F072";
        public string VT2B2 = "\U0001F073";
        public string VT2B3 = "\U0001F074";
        public string VT2B4 = "\U0001F075";
        public string VT2B5 = "\U0001F076";
        public string VT2B6 = "\U0001F077";
        public string VT3B0 = "\U0001F078";
        public string VT3B1 = "\U0001F079";
        public string VT3B2 = "\U0001F07A";
        public string VT3B3 = "\U0001F07B";
        public string VT3B4 = "\U0001F07C";
        public string VT3B5 = "\U0001F07D";
        public string VT3B6 = "\U0001F07E";
        public string VT4B0 = "\U0001F07F";
        public string VT4B1 = "\U0001F080";
        public string VT4B2 = "\U0001F081";
        public string VT4B3 = "\U0001F082";
        public string VT4B4 = "\U0001F083";
        public string VT4B5 = "\U0001F084";
        public string VT4B6 = "\U0001F085";
        public string VT5B0 = "\U0001F086";
        public string VT5B1 = "\U0001F087";
        public string VT5B2 = "\U0001F088";
        public string VT5B3 = "\U0001F089";
        public string VT5B4 = "\U0001F08A";
        public string VT5B5 = "\U0001F08B";
        public string VT5B6 = "\U0001F08C";
        public string VT6B0 = "\U0001F08D";
        public string VT6B1 = "\U0001F08E";
        public string VT6B2 = "\U0001F08F";
        public string VT6B3 = "\U0001F090";
        public string VT6B4 = "\U0001F091";
        public string VT6B5 = "\U0001F092";
        public string VT6B6 = "\U0001F093";

        public string Back = "\U000025AF";


        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            computerHandler = new Handler(Looper.MainLooper);
            var preferences = GetPreferences(Android.Content.FileCreationMode.Private);
            ComputerDelayMs = preferences.GetInt("ComputerDelayMs", DefaultComputerDelayMs);
            if (ComputerDelayMs != 450 && ComputerDelayMs != 900 && ComputerDelayMs != 1500)
                ComputerDelayMs = DefaultComputerDelayMs;
            showComputerHighlight = preferences.GetBoolean("HighlightMoves", true);
            reverseScoring = preferences.GetBoolean("ReverseScoring", false);

            // Set our view from the "main" layout resource
            SetContentView(Resource.Layout.main);
            TextView TopLeft = FindViewById<TextView>(Resource.Id.TopLeft);
            TextView TopMid = FindViewById<TextView>(Resource.Id.TopMid);
            TextView TopRight = FindViewById<TextView>(Resource.Id.TopRight);
            TextView MidLeft = FindViewById<TextView>(Resource.Id.MidLeft);
            TextView MidMid = FindViewById<TextView>(Resource.Id.MidMid);
            TextView MidRight = FindViewById<TextView>(Resource.Id.MidRight);
            TextView BotLeft = FindViewById<TextView>(Resource.Id.BotLeft);
            TextView BotMid = FindViewById<TextView>(Resource.Id.BotMid);
            TextView BotRight = FindViewById<TextView>(Resource.Id.BotRight);
            TextView MyDom = FindViewById<TextView>(Resource.Id.MyDom);
            TextView UsedDoms = FindViewById<TextView>(Resource.Id.UsedDoms);
            TextView Dom1 = FindViewById<TextView>(Resource.Id.Dom1);
            TextView Dom2 = FindViewById<TextView>(Resource.Id.Dom2);
            TextView Dom3 = FindViewById<TextView>(Resource.Id.Dom3);
            TextView Dom4 = FindViewById<TextView>(Resource.Id.Dom4);
            TextView Dom5 = FindViewById<TextView>(Resource.Id.Dom5);
            TextView Dom6 = FindViewById<TextView>(Resource.Id.Dom6);
            TextView Dom7 = FindViewById<TextView>(Resource.Id.Dom7);
            TextView Dom8 = FindViewById<TextView>(Resource.Id.Dom8);
            TextView Dom9 = FindViewById<TextView>(Resource.Id.Dom9);
            TextView Dom10 = FindViewById<TextView>(Resource.Id.Dom10);
            TextView Dom11 = FindViewById<TextView>(Resource.Id.Dom11);
            TextView Dom12 = FindViewById<TextView>(Resource.Id.Dom12);
            TextView Dom13 = FindViewById<TextView>(Resource.Id.Dom13);
            TextView Dom14 = FindViewById<TextView>(Resource.Id.Dom14);
            Android.Graphics.Typeface Font = Android.Graphics.Typeface.CreateFromAsset(Assets, "NotoSansSymbols2-Regular.ttf");
            // Keep labels in the normal UI font; the domino font is for symbols.
            MyDom.SetTextColor(Color.Black);
            TopLeft.Typeface = Font;
            TopMid.Typeface = Font;
            MidLeft.Typeface = Font;
            MidMid.Typeface = Font;
            MidRight.Typeface = Font;
            BotLeft.Typeface = Font;
            BotMid.Typeface = Font;
            Dom1.Typeface = Font;
            Dom2.Typeface = Font;
            Dom3.Typeface = Font;
            Dom4.Typeface = Font;
            Dom5.Typeface = Font;
            Dom6.Typeface = Font;
            Dom7.Typeface = Font;
            Dom8.Typeface = Font;
            Dom9.Typeface = Font;
            Dom10.Typeface = Font;
            Dom11.Typeface = Font;
            Dom12.Typeface = Font;
            Dom13.Typeface = Font;
            Dom14.Typeface = Font;
            UsedDoms.Typeface = Font;
            MyDom.SetTextColor(Color.Black);
            TopLeft.SetTextColor(Color.White);
            TopMid.SetTextColor(Color.Black);
            TopRight.SetTextColor(Color.Black);
            MidLeft.SetTextColor(Color.Black);
            MidMid.SetTextColor(Color.Black);
            MidRight.SetTextColor(Color.Black);
            BotLeft.SetTextColor(Color.White);
            BotMid.SetTextColor(Color.Black);
            BotRight.SetTextColor(Color.Black);
            Dom1.SetTextColor(Color.Black);
            Dom2.SetTextColor(Color.Black);
            Dom3.SetTextColor(Color.Black);
            Dom4.SetTextColor(Color.Black);
            Dom5.SetTextColor(Color.Black);
            Dom6.SetTextColor(Color.Black);
            Dom7.SetTextColor(Color.Black);
            Dom8.SetTextColor(Color.Black);
            Dom9.SetTextColor(Color.Black);
            Dom10.SetTextColor(Color.Black);
            Dom11.SetTextColor(Color.Black);
            Dom12.SetTextColor(Color.Black);
            Dom13.SetTextColor(Color.Black);
            Dom14.SetTextColor(Color.Black);
            UsedDoms.SetTextColor(Color.Black);
            UsedDoms.TextSize = 72;
            UsedDoms.SetIncludeFontPadding(false);
            TopRight.TextSize = 14;
            BotRight.TextSize = 16;
            MidMid.TextSize = 60;
            MidLeft.TextSize = 60;
            MidRight.TextSize = 60;
            TopMid.TextSize = 60;
            BotMid.TextSize = 60;
            TopLeft.TextSize = 60;
            BotLeft.TextSize = 60;
            Dom1.TextSize = 55;
            Dom2.TextSize = 55;
            Dom3.TextSize = 55;
            Dom4.TextSize = 55;
            Dom5.TextSize = 55;
            Dom6.TextSize = 55;
            Dom7.TextSize = 55;
            Dom8.TextSize = 55;
            Dom9.TextSize = 55;
            Dom10.TextSize = 55;
            Dom11.TextSize = 55;
            Dom12.TextSize = 55;
            Dom13.TextSize = 55;
            Dom14.TextSize = 55;
            //MidRight.Typeface = Font;
            //BotLeft.Typeface = Font;
            //BotMid.Typeface = Font;
            //BotRight.Typeface = Font;
            TopLeft.Text = "    ";
            TopMid.Text = "    ";
            TopRight.Text = "    ";
            MidLeft.Text = "   ";
            MidMid.Text = "    ";
            MidRight.Text = "    ";
            BotLeft.Text = "   ";
            BotMid.Text = "   ";
            BotRight.Text = "    ";

            const int TargetScore = 150;
            bool roundOver = false, matchOver = false;
            bool topPlayed = false, bottomPlayed = false;
            bool leftDouble = false, rightDouble = false, topDouble = false, bottomDouble = false;
            int passes = 0;
            string lastAction = "";
            bool computerThinking = false;


            void ClearComputerHighlight()
            {
                lastComputerTile?.SetBackgroundColor(Color.Transparent);
                lastComputerTile = null;
            }

            void HighlightComputerTile(TextView tile)
            {
                ClearComputerHighlight();
                lastComputerTile = tile;
                tile.SetBackgroundColor(showComputerHighlight ? Color.ParseColor("#FFE0D2") : Color.Transparent);
            }
            Button NewGame = FindViewById<Button>(Resource.Id.NewGame);
            Button NextRound = FindViewById<Button>(Resource.Id.NextRound);
            TextView Status = FindViewById<TextView>(Resource.Id.GameStatus);
            TextView[] boardEnds = { MidLeft, MidRight, TopMid, BotMid };
            TextView[] boardTiles = { TopLeft, MidLeft, BotLeft, MidMid, MidRight, TopMid, BotMid };
            foreach (var tile in boardEnds)
            {
                tile.TextSize = 16;
                tile.SetHintTextColor(Color.Gray);
            }

            Action SetInitialHand = () =>
            {
                Used.Clear();
                MyHand.Clear();
                ComputerHand.Clear();
                bool Hand = true;
                for (int i = 0; Used.Count < 14; i++)
                {

                    string RndDomino = Convert.ToString(rnd.Next(28));
                    string Domino = GetDominos(RndDomino);
                    bool Check = UsedDomino(Domino);

                    if (Check == false)
                    {

                        if (Hand == true)
                        {
                            MyHand.Add(Domino);
                            Hand = false;
                        }
                        else
                        {
                            ComputerHand.Add(Domino);
                            Hand = true;
                        }
                    }
                }
            };

            Action SetInitialGame = () =>
            {

                do
                {
                    SetInitialHand();
                } while (!MyHand.Exists(d => d[0] == d[2]) && !ComputerHand.Exists(d => d[0] == d[2]));

                if (MyHand.Contains("6|6"))
                {
                    Left = 6;
                    Right = 6;
                    Top = 6;
                    Bot = 6;
                    MidMid.Text = "";
                    MidMid.Append(" " + VT6B6);
                    MyHand.Remove("6|6");
                    Seen.Add("6|6");
                    MyTurn = false;
                }
                else if (ComputerHand.Contains("6|6"))
                {
                    Left = 6;
                    Right = 6;
                    Top = 6;
                    Bot = 6;
                    MidMid.Text = "";
                    MidMid.Append(" " + VT6B6);
                    ComputerHand.Remove("6|6");
                    Seen.Add("6|6");
                    MyTurn = true;
                }
                else if (MyHand.Contains("5|5"))
                {
                    Left = 5;
                    Right = 5;
                    Top = 5;
                    Bot = 5;
                    MidMid.Text = "";
                    MidMid.Append(" " + VT5B5);
                    MyHand.Remove("5|5");
                    Seen.Add("5|5");
                    MyTurn = false;
                    MyScore = MyScore + 10;
                }
                else if (ComputerHand.Contains("5|5"))
                {
                    Left = 5;
                    Right = 5;
                    Top = 5;
                    Bot = 5;
                    MidMid.Text = "";
                    MidMid.Append(" " + VT5B5);
                    ComputerHand.Remove("5|5");
                    Seen.Add("5|5");
                    MyTurn = true;
                    CompScore = CompScore + 10;
                }
                else if (MyHand.Contains("4|4"))
                {
                    Left = 4;
                    Right = 4;
                    Top = 4;
                    Bot = 4;
                    MidMid.Text = "";
                    MidMid.Append(" " + VT4B4);
                    MyHand.Remove("4|4");
                    Seen.Add("4|4");
                    MyTurn = false;
                }
                else if (ComputerHand.Contains("4|4"))
                {
                    Left = 4;
                    Right = 4;
                    Top = 4;
                    Bot = 4;
                    MidMid.Text = "";
                    MidMid.Append(" " + VT4B4);
                    ComputerHand.Remove("4|4");
                    Seen.Add("4|4");
                    MyTurn = true;
                }
                else if (MyHand.Contains("3|3"))
                {
                    Left = 3;
                    Right = 3;
                    Top = 3;
                    Bot = 3;
                    MidMid.Text = "";
                    MidMid.Append(" " + VT3B3);
                    MyHand.Remove("3|3");
                    Seen.Add("3|3");
                    MyTurn = false;
                }
                else if (ComputerHand.Contains("3|3"))
                {
                    Left = 3;
                    Right = 3;
                    Top = 3;
                    Bot = 3;
                    MidMid.Text = "";
                    MidMid.Append(" " + VT3B3);
                    ComputerHand.Remove("3|3");
                    Seen.Add("3|3");
                    MyTurn = true;
                }
                else if (MyHand.Contains("2|2"))
                {
                    Left = 2;
                    Right = 2;
                    Top = 2;
                    Bot = 2;
                    MidMid.Text = "";
                    MidMid.Append(" " + VT2B2);
                    MyHand.Remove("2|2");
                    Seen.Add("2|2");
                    MyTurn = false;
                }
                else if (ComputerHand.Contains("2|2"))
                {
                    Left = 2;
                    Right = 2;
                    Top = 2;
                    Bot = 2;
                    MidMid.Text = "";
                    MidMid.Append(" " + VT2B2);
                    ComputerHand.Remove("2|2");
                    Seen.Add("2|2");
                    MyTurn = true;
                }
                else if (MyHand.Contains("1|1"))
                {
                    Left = 1;
                    Right = 1;
                    Top = 1;
                    Bot = 1;
                    MidMid.Text = "";
                    MidMid.Append(" " + VT1B1);
                    MyHand.Remove("1|1");
                    Seen.Add("1|1");
                    MyTurn = false;
                }
                else if (ComputerHand.Contains("1|1"))
                {
                    Left = 1;
                    Right = 1;
                    Top = 1;
                    Bot = 1;
                    MidMid.Text = "";
                    MidMid.Append(" " + VT1B1);
                    ComputerHand.Remove("1|1");
                    Seen.Add("1|1");
                    MyTurn = true;
                }
                else if (MyHand.Contains("0|0"))
                {
                    Left = 0;
                    Right = 0;
                    Top = 0;
                    Bot = 0;
                    MidMid.Text = "";
                    MidMid.Append(" " + VT0B0);
                    MyHand.Remove("0|0");
                    Seen.Add("0|0");
                    MyTurn = false;
                }
                else if (ComputerHand.Contains("0|0"))
                {
                    Left = 0;
                    Right = 0;
                    Top = 0;
                    Bot = 0;
                    MidMid.Text = "";
                    MidMid.Append(" " + VT0B0);
                    ComputerHand.Remove("0|0");
                    Seen.Add("0|0");
                    MyTurn = true;
                }
            };

            Action SetScoreboard = () =>
            {
                TopRight.Text = (matchOver ? "Game over" : roundOver ? "Round over" : MyTurn ? "Your turn" : computerThinking ? "Comp thinking..." : "Comp turn")
                    + "\nYou: " + MyScore + "\nComp: " + CompScore;
                Status.Text = lastAction + (computerThinking ? "\nComputer is thinking..." : "") + "\nComputer: " + ComputerHand.Count + " tiles • " + (reverseScoring ? "Reverse: first to " + TargetScore + " loses" : "Classic: first to " + TargetScore + " wins");
                NewGame.Enabled = true;
                NextRound.Enabled = roundOver && !matchOver;
            };

            bool CanPlay(string domino)
            {
                return DominoRules.Matches(domino, Left) || DominoRules.Matches(domino, Right)
                    || (LeftCheck && RightCheck && (DominoRules.Matches(domino, Top) || DominoRules.Matches(domino, Bot)));
            }

            void SetBoardHints()
            {
                for (int i = 0; i < boardEnds.Length; i++)
                {
                    bool unlocked = i < 2 || (LeftCheck && RightCheck);
                    boardEnds[i].Hint = roundOver ? "" : unlocked ? "+ " + (i == 0 ? Left : i == 1 ? Right : i == 2 ? Top : Bot) : "Locked";
                    boardEnds[i].Enabled = MyTurn && !roundOver && unlocked;
                }
            }

            Action SetYard = () =>
            {
                int bonesLeft = 28 - Used.Count;
                bool canPlay = MyHand.Exists(CanPlay);
                BotRight.Text = "Bone Yard\n" + bonesLeft + " left"
                    + (MyTurn && !roundOver && !canPlay ? (bonesLeft > 0 ? "\nTap to draw" : "\nTap to pass") : "");
                BotRight.Enabled = MyTurn && !roundOver && !canPlay;
                BotRight.SetTextColor((BotRight.Enabled ? Color.OrangeRed : Color.DarkGray));
            };

            TextView[] handViews = { Dom1, Dom2, Dom3, Dom4, Dom5, Dom6, Dom7, Dom8, Dom9, Dom10, Dom11, Dom12, Dom13, Dom14, FindViewById<TextView>(Resource.Id.Dom15), FindViewById<TextView>(Resource.Id.Dom16), FindViewById<TextView>(Resource.Id.Dom17), FindViewById<TextView>(Resource.Id.Dom18), FindViewById<TextView>(Resource.Id.Dom19), FindViewById<TextView>(Resource.Id.Dom20), FindViewById<TextView>(Resource.Id.Dom21) };
            int extraSelected = -1;
            int SelectedIndex()
            {
                if (Dom1B) return 0;
                if (Dom2B) return 1;
                if (Dom3B) return 2;
                if (Dom4B) return 3;
                if (Dom5B) return 4;
                if (Dom6B) return 5;
                if (Dom7B) return 6;
                if (Dom8B) return 7;
                if (Dom9B) return 8;
                if (Dom10B) return 9;
                if (Dom11B) return 10;
                if (Dom12B) return 11;
                if (Dom13B) return 12;
                if (Dom14B) return 13;
                return extraSelected;
            }

            void RestoreSelection(int index)
            {
                if (index < 0 || index >= MyHand.Count || !MyTurn || roundOver) return;
                if (index == 0) Dom1B = true;
                if (index == 1) Dom2B = true;
                if (index == 2) Dom3B = true;
                if (index == 3) Dom4B = true;
                if (index == 4) Dom5B = true;
                if (index == 5) Dom6B = true;
                if (index == 6) Dom7B = true;
                if (index == 7) Dom8B = true;
                if (index == 8) Dom9B = true;
                if (index == 9) Dom10B = true;
                if (index == 10) Dom11B = true;
                if (index == 11) Dom12B = true;
                if (index == 12) Dom13B = true;
                if (index == 13) Dom14B = true;
                if (index >= 14) extraSelected = index;
                handViews[index].SetTextColor(Color.OrangeRed);
            }
            void ClearExtraSelection()
            {
                extraSelected = -1;
                for (int i = 14; i < handViews.Length; i++)
                    handViews[i].SetTextColor(Color.Black);
            }
            for (int i = 14; i < handViews.Length; i++)
                handViews[i].Typeface = Font;
            var rootView = FindViewById<Android.Views.View>(Resource.Id.game_root);
            void SizeHand()
            {
                int count = Math.Max(1, Math.Min(handViews.Length, MyHand.Count));
                int available = rootView.Width > 0 ? rootView.Width : Resources.DisplayMetrics.WidthPixels;
                int minWidth = (int)Math.Ceiling(32 * Resources.DisplayMetrics.Density);
                int width = Math.Max(minWidth, available / count);
                int height = (int)Math.Ceiling(72 * Resources.DisplayMetrics.Density);
                for (int i = 0; i < handViews.Length; i++)
                {
                    var tile = handViews[i];
                    tile.Visibility = i < MyHand.Count ? Android.Views.ViewStates.Visible : Android.Views.ViewStates.Gone;
                    tile.Enabled = MyTurn && !roundOver && i < MyHand.Count;
                    var lp = tile.LayoutParameters;
                    if (lp.Width != width || lp.Height != height)
                    {
                        lp.Width = width;
                        lp.Height = height;
                        tile.LayoutParameters = lp;
                    }
                    tile.Invalidate();
                }
            }
            rootView.LayoutChange += (sender, args) =>
            {
                if (args.Left != args.OldLeft || args.Right != args.OldRight)
                    SizeHand();
            };

            Action SetHand = () =>
            {
                string[] YourDoms = MyHand.ToArray();
                if (0 < YourDoms.Length)
                {

                    Dom1.Text = Bones(YourDoms[0]);

                    Dom1.TextSize = 55;
                    Dom2.TextSize = 55;
                    Dom3.TextSize = 55;
                    Dom4.TextSize = 55;
                    Dom5.TextSize = 55;
                    Dom6.TextSize = 55;
                    Dom7.TextSize = 55;
                    Dom8.TextSize = 55;
                    Dom9.TextSize = 55;
                    Dom10.TextSize = 55;
                    Dom11.TextSize = 55;
                    Dom12.TextSize = 55;
                    Dom13.TextSize = 55;
                    Dom14.TextSize = 55;
                }
                else
                {
                    Dom1.Text = "";
                }
                if (1 < YourDoms.Length)
                {

                    Dom2.Text = Bones(YourDoms[1]);

                    Dom1.TextSize = 55;
                    Dom2.TextSize = 55;
                    Dom3.TextSize = 55;
                    Dom4.TextSize = 55;
                    Dom5.TextSize = 55;
                    Dom6.TextSize = 55;
                    Dom7.TextSize = 55;
                    Dom8.TextSize = 55;
                    Dom9.TextSize = 55;
                    Dom10.TextSize = 55;
                    Dom11.TextSize = 55;
                    Dom12.TextSize = 55;
                    Dom13.TextSize = 55;
                    Dom14.TextSize = 55;
                }
                else
                {
                    Dom2.Text = "";
                }
                if (2 < YourDoms.Length)
                {

                    Dom3.Text = Bones(YourDoms[2]);

                    Dom1.TextSize = 55;
                    Dom2.TextSize = 55;
                    Dom3.TextSize = 55;
                    Dom4.TextSize = 55;
                    Dom5.TextSize = 55;
                    Dom6.TextSize = 55;
                    Dom7.TextSize = 55;
                    Dom8.TextSize = 55;
                    Dom9.TextSize = 55;
                    Dom10.TextSize = 55;
                    Dom11.TextSize = 55;
                    Dom12.TextSize = 55;
                    Dom13.TextSize = 55;
                    Dom14.TextSize = 55;
                }
                else
                {
                    Dom3.Text = "";
                }
                if (3 < YourDoms.Length)
                {

                    Dom4.Text = Bones(YourDoms[3]);

                    Dom1.TextSize = 55;
                    Dom2.TextSize = 55;
                    Dom3.TextSize = 55;
                    Dom4.TextSize = 55;
                    Dom5.TextSize = 55;
                    Dom6.TextSize = 55;
                    Dom7.TextSize = 55;
                    Dom8.TextSize = 55;
                    Dom9.TextSize = 55;
                    Dom10.TextSize = 55;
                    Dom11.TextSize = 55;
                    Dom12.TextSize = 55;
                    Dom13.TextSize = 55;
                    Dom14.TextSize = 55;
                }
                else
                {
                    Dom4.Text = "";
                }
                if (4 < YourDoms.Length)
                {

                    Dom5.Text = Bones(YourDoms[4]);

                    Dom1.TextSize = 55;
                    Dom2.TextSize = 55;
                    Dom3.TextSize = 55;
                    Dom4.TextSize = 55;
                    Dom5.TextSize = 55;
                    Dom6.TextSize = 55;
                    Dom7.TextSize = 55;
                    Dom8.TextSize = 55;
                    Dom9.TextSize = 55;
                    Dom10.TextSize = 55;
                    Dom11.TextSize = 55;
                    Dom12.TextSize = 55;
                    Dom13.TextSize = 55;
                    Dom14.TextSize = 55;
                }
                else
                {
                    Dom5.Text = "";
                }
                if (5 < YourDoms.Length)
                {

                    Dom6.Text = Bones(YourDoms[5]);

                    Dom1.TextSize = 55;
                    Dom2.TextSize = 55;
                    Dom3.TextSize = 55;
                    Dom4.TextSize = 55;
                    Dom5.TextSize = 55;
                    Dom6.TextSize = 55;
                    Dom7.TextSize = 55;
                    Dom8.TextSize = 55;
                    Dom9.TextSize = 55;
                    Dom10.TextSize = 55;
                    Dom11.TextSize = 55;
                    Dom12.TextSize = 55;
                    Dom13.TextSize = 55;
                    Dom14.TextSize = 55;
                }
                else
                {
                    Dom6.Text = "";
                }
                if (6 < YourDoms.Length)
                {

                    Dom7.Text = Bones(YourDoms[6]);

                    Dom1.TextSize = 55;
                    Dom2.TextSize = 55;
                    Dom3.TextSize = 55;
                    Dom4.TextSize = 55;
                    Dom5.TextSize = 55;
                    Dom6.TextSize = 55;
                    Dom7.TextSize = 55;
                    Dom8.TextSize = 55;
                    Dom9.TextSize = 55;
                    Dom10.TextSize = 55;
                    Dom11.TextSize = 55;
                    Dom12.TextSize = 55;
                    Dom13.TextSize = 55;
                    Dom14.TextSize = 55;
                }
                else
                {
                    Dom7.Text = "";
                }
                if (7 < YourDoms.Length)
                {

                    Dom8.Text = Bones(YourDoms[7]);

                    Dom1.TextSize = 55;
                    Dom2.TextSize = 55;
                    Dom3.TextSize = 55;
                    Dom4.TextSize = 55;
                    Dom5.TextSize = 55;
                    Dom6.TextSize = 55;
                    Dom7.TextSize = 55;
                    Dom8.TextSize = 55;
                    Dom9.TextSize = 55;
                    Dom10.TextSize = 55;
                    Dom11.TextSize = 55;
                    Dom12.TextSize = 55;
                    Dom13.TextSize = 55;
                    Dom14.TextSize = 55;
                }
                else
                {
                    Dom8.Text = "";
                }
                if (8 < YourDoms.Length)
                {

                    Dom9.Text = Bones(YourDoms[8]);

                    Dom1.TextSize = 50;
                    Dom2.TextSize = 50;
                    Dom3.TextSize = 50;
                    Dom4.TextSize = 50;
                    Dom5.TextSize = 50;
                    Dom6.TextSize = 50;
                    Dom7.TextSize = 50;
                    Dom8.TextSize = 50;
                    Dom9.TextSize = 50;
                    Dom10.TextSize = 50;
                    Dom11.TextSize = 50;
                    Dom12.TextSize = 50;
                    Dom13.TextSize = 50;
                    Dom14.TextSize = 50;
                }
                else
                {
                    Dom9.Text = "";
                }
                if (9 < YourDoms.Length)
                {

                    Dom10.Text = Bones(YourDoms[9]);

                    Dom1.TextSize = 45;
                    Dom2.TextSize = 45;
                    Dom3.TextSize = 45;
                    Dom4.TextSize = 45;
                    Dom5.TextSize = 45;
                    Dom6.TextSize = 45;
                    Dom7.TextSize = 45;
                    Dom8.TextSize = 45;
                    Dom9.TextSize = 45;
                    Dom10.TextSize = 45;
                    Dom11.TextSize = 45;
                    Dom12.TextSize = 45;
                    Dom13.TextSize = 45;
                    Dom14.TextSize = 45;
                }
                else
                {
                    Dom10.Text = "";
                }
                if (10 < YourDoms.Length)
                {

                    Dom11.Text = Bones(YourDoms[10]);

                    Dom1.TextSize = 40;
                    Dom2.TextSize = 40;
                    Dom3.TextSize = 40;
                    Dom4.TextSize = 40;
                    Dom5.TextSize = 40;
                    Dom6.TextSize = 40;
                    Dom7.TextSize = 40;
                    Dom8.TextSize = 40;
                    Dom9.TextSize = 40;
                    Dom10.TextSize = 40;
                    Dom11.TextSize = 40;
                    Dom12.TextSize = 40;
                    Dom13.TextSize = 40;
                    Dom14.TextSize = 40;
                }
                else
                {
                    Dom11.Text = "";
                }
                if (11 < YourDoms.Length)
                {

                    Dom12.Text = Bones(YourDoms[11]);

                    Dom1.TextSize = 35;
                    Dom2.TextSize = 35;
                    Dom3.TextSize = 35;
                    Dom4.TextSize = 35;
                    Dom5.TextSize = 35;
                    Dom6.TextSize = 35;
                    Dom7.TextSize = 35;
                    Dom8.TextSize = 35;
                    Dom9.TextSize = 35;
                    Dom10.TextSize = 35;
                    Dom11.TextSize = 35;
                    Dom12.TextSize = 35;
                    Dom13.TextSize = 35;
                    Dom14.TextSize = 35;
                }
                else
                {
                    Dom12.Text = "";
                }
                if (12 < YourDoms.Length)
                {

                    Dom13.Text = Bones(YourDoms[12]);
                }
                else
                {
                    Dom13.Text = "";
                }
                if (13 < YourDoms.Length)
                {

                    Dom14.Text = Bones(YourDoms[13]);

                    Dom1.TextSize = 30;
                    Dom2.TextSize = 30;
                    Dom3.TextSize = 30;
                    Dom4.TextSize = 30;
                    Dom5.TextSize = 30;
                    Dom6.TextSize = 30;
                    Dom7.TextSize = 30;
                    Dom8.TextSize = 30;
                    Dom9.TextSize = 30;
                    Dom10.TextSize = 30;
                    Dom11.TextSize = 30;
                    Dom12.TextSize = 30;
                    Dom13.TextSize = 30;
                    Dom14.TextSize = 30;
                }
                else
                {
                    Dom14.Text = "";
                }
                for (int i = 14; i < handViews.Length; i++)
                    handViews[i].Text = i < YourDoms.Length ? Bones(YourDoms[i]) : "";
                SizeHand();
            };

            Action CheckActive = () =>
            {
                DomCUR = "";
                if (extraSelected >= 14 && extraSelected < MyHand.Count)
                    Bones(MyHand[extraSelected]);
                ClearExtraSelection();
                if (Dom1B == true)
                {
                    Bones(Dom1.Text);
                    Dom1B = false;
                    Dom1.SetTextColor(Color.Black);
                }
                if (Dom2B == true)
                {
                    Bones(Dom2.Text);
                    Dom2B = false;
                    Dom2.SetTextColor(Color.Black);
                }
                if (Dom3B == true)
                {
                    Bones(Dom3.Text);
                    Dom3B = false;
                    Dom3.SetTextColor(Color.Black);
                }
                if (Dom4B == true)
                {
                    Bones(Dom4.Text);
                    Dom4B = false;
                    Dom4.SetTextColor(Color.Black);
                }
                if (Dom5B == true)
                {
                    Bones(Dom5.Text);
                    Dom5B = false;
                    Dom5.SetTextColor(Color.Black);
                }
                if (Dom6B == true)
                {
                    Bones(Dom6.Text);
                    Dom6B = false;
                    Dom6.SetTextColor(Color.Black);
                }
                if (Dom7B == true)
                {
                    Bones(Dom7.Text);
                    Dom7B = false;
                    Dom7.SetTextColor(Color.Black);
                }
                if (Dom8B == true)
                {
                    Bones(Dom8.Text);
                    Dom8B = false;
                    Dom8.SetTextColor(Color.Black);
                }
                if (Dom9B == true)
                {
                    Bones(Dom9.Text);
                    Dom9B = false;
                    Dom9.SetTextColor(Color.Black);
                }
                if (Dom10B == true)
                {
                    Bones(Dom10.Text);
                    Dom10B = false;
                    Dom10.SetTextColor(Color.Black);
                }
                if (Dom11B == true)
                {
                    Bones(Dom11.Text);
                    Dom11B = false;
                    Dom11.SetTextColor(Color.Black);
                }
                if (Dom12B == true)
                {
                    Bones(Dom12.Text);
                    Dom12B = false;
                    Dom12.SetTextColor(Color.Black);
                }
                if (Dom13B == true)
                {
                    Bones(Dom13.Text);
                    Dom13B = false;
                    Dom13.SetTextColor(Color.Black);
                }
                if (Dom14B == true)
                {
                    Bones(Dom14.Text);
                    Dom14B = false;
                    Dom14.SetTextColor(Color.Black);
                }
            };

            // Keep the original played-tile history, sizing the actual glyph advance
            // to the available width. Wrap into balanced rows rather than tiny symbols.
            List<string> seenGlyphs = new List<string>();
            int lastHistoryWidth = -1;
            void SizeSeen()
            {
                int width = UsedDoms.Width > 0 ? UsedDoms.Width : rootView.Width;
                if (width <= 0) width = Resources.DisplayMetrics.WidthPixels;
                lastHistoryWidth = width;
                float available = Math.Max(1, width - UsedDoms.PaddingLeft - UsedDoms.PaddingRight);
                if (seenGlyphs.Count == 0)
                {
                    UsedDoms.Text = "";
                    return;
                }

                float density = Resources.DisplayMetrics.Density;
                float maxSize = 72 * density;
                float minSize = 32 * density;
                float maxAdvance = 1;
                using (var paint = new Paint(UsedDoms.Paint))
                {
                    paint.TextSize = 100;
                    // Use the same maximum glyph width throughout a round.
                    for (int code = 0x1F063; code <= 0x1F093; code++)
                        maxAdvance = Math.Max(maxAdvance, paint.MeasureText(char.ConvertFromUtf32(code) + " "));
                }
                int perRow = DominoRules.HistoryColumns(seenGlyphs.Count, available * 0.98f, minSize, maxAdvance);
                float size = Math.Min(maxSize, available * 0.98f * 100 / (perRow * maxAdvance));
                UsedDoms.SetTextSize(Android.Util.ComplexUnitType.Px, size);

                var history = new StringBuilder();
                for (int i = 0; i < seenGlyphs.Count; i++)
                {
                    if (i > 0) history.Append(i % perRow == 0 ? "\n" : " ");
                    history.Append(seenGlyphs[i]);
                }
                UsedDoms.Text = history.ToString();
            }

            UsedDoms.LayoutChange += (sender, args) =>
            {
                if (UsedDoms.Width > 0 && UsedDoms.Width != lastHistoryWidth)
                    SizeSeen();
            };

            Action SetSeen = () =>
            {
                string[] SeenDoms = Seen.ToArray();
                seenGlyphs.Clear();
                for (int i = 0; i < SeenDoms.Length; i++)
                {
                    Bones(SeenDoms[i]);
                    seenGlyphs.Add(Vert1);
                }
                SizeSeen();
            };

            // Shared placement uses the original four directional branches above.
            bool PlaceLeft()
            {
                Change = false;

                if (DoubleCheck == true && H1R == Left)
                {
                    TopLeft.Text = "";
                    MidLeft.Text = "";
                    BotLeft.Text = "";
                    TopLeft.Append(Vert1 + " ");
                    MidLeft.Append(Vert1);
                    BotLeft.Append(Vert1 + " ");

                    Left = H1L;
                    Change = true;
                }
                else if (H1R == Left)
                {
                    TopLeft.Text = "";
                    MidLeft.Text = "";
                    BotLeft.Text = "";
                    TopLeft.Append(Horiz1 + " ");
                    MidLeft.Append(Horiz1);
                    BotLeft.Append(Horiz1 + " ");
                    Left = H1L;
                    Change = true;
                }
                else if (H2R == Left)
                {
                    TopLeft.Text = "";
                    MidLeft.Text = "";
                    BotLeft.Text = "";
                    TopLeft.Append(Horiz2 + " ");
                    MidLeft.Append(Horiz2);
                    BotLeft.Append(Horiz2 + " ");
                    Left = H2L;
                    Change = true;
                }
                if (Change)
                {
                    LeftCheck = true;
                    leftDouble = DoubleCheck;
                }
                return Change;
            }

            bool PlaceRight()
            {
                Change = false;

                if (DoubleCheck == true && H1L == Right)
                {
                    MidRight.Text = "";
                    MidRight.Append(" " + Vert1);
                    Right = H1R;
                    Change = true;
                }
                else if (H1L == Right)
                {
                    MidRight.Text = "";
                    MidRight.Append(" " + Horiz1);
                    Right = H1R;
                    Change = true;
                }
                else if (H2L == Right)
                {
                    MidRight.Text = "";
                    MidRight.Append(" " + Horiz2);
                    Right = H2R;
                    Change = true;
                }
                if (Change)
                {
                    RightCheck = true;
                    rightDouble = DoubleCheck;
                }
                return Change;
            }

            bool PlaceTop()
            {
                Change = false;

                if (LeftCheck == true && RightCheck == true)
                {
                    if (DoubleCheck == true && V1B == Top)
                    {
                        TopMid.Text = Horiz1;
                        Top = V1B;
                        Change = true;
                    }
                    else if (V1B == Top)
                    {
                        TopMid.Text = Vert1;
                        Top = V1T;
                        Change = true;
                    }
                    else if (V2B == Top)
                    {
                        TopMid.Text = Vert2;
                        Top = V2T;
                        Change = true;
                    }
                }
                if (Change)
                {
                    topPlayed = true;
                    topDouble = DoubleCheck;
                }
                return Change;
            }

            bool PlaceBottom()
            {
                Change = false;

                if (LeftCheck == true && RightCheck == true)
                {
                    if (DoubleCheck == true && V1T == Bot)
                    {
                        BotMid.Text = Horiz1;
                        Bot = V1B;
                        Change = true;
                    }
                    else if (V1T == Bot)
                    {
                        BotMid.Text = Vert1;
                        Bot = V1B;
                        Change = true;
                    }
                    else if (V2T == Bot)
                    {
                        BotMid.Text = Vert2;
                        Bot = V2B;
                        Change = true;
                    }
                }
                if (Change)
                {
                    bottomPlayed = true;
                    bottomDouble = DoubleCheck;
                }
                return Change;
            }

            int ScoreEnds()
            {
                return DominoRules.ScoreEnds(Left, Right, Top, Bot,
                    leftDouble, rightDouble, topDouble, bottomDouble, topPlayed, bottomPlayed, LeftCheck, RightCheck);
            }

            void Award(bool player, int points)
            {
                if (player) MyScore += points;
                else CompScore += points;
            }

            void Refresh()
            {
                SetSeen();
                SetHand();
                SetYard();
                SetBoardHints();
                SetScoreboard();
            }

            void FinishGameIfNeeded()
            {
                int winner = DominoRules.MatchWinner(MyScore, CompScore, TargetScore, reverseScoring);
                if (winner < 0) return;
                matchOver = true;
                roundOver = true;
                lastAction += winner == 0 ? "\nYou win the game!" : "\nComputer wins the game.";
            }

            void FinishRound(bool blocked)
            {
                roundOver = true;
                int mine = DominoRules.PipCount(MyHand);
                int theirs = DominoRules.PipCount(ComputerHand);
                if (MyHand.Count == 0 || (blocked && mine < theirs))
                {
                    int bonus = DominoRules.RoundBonus(blocked ? theirs - mine : theirs);
                    Award(DominoRules.RoundPointsToPlayer(true, reverseScoring), bonus);
                    lastAction += reverseScoring ? "\nYou win the round (Computer +" + bonus + " penalty)." : "\nYou win the round (+" + bonus + ").";
                }
                else if (ComputerHand.Count == 0 || (blocked && theirs < mine))
                {
                    int bonus = DominoRules.RoundBonus(blocked ? mine - theirs : mine);
                    Award(DominoRules.RoundPointsToPlayer(false, reverseScoring), bonus);
                    lastAction += reverseScoring ? "\nComputer wins the round (You +" + bonus + " penalty)." : "\nComputer wins the round (+" + bonus + ").";
                }
                else lastAction += "\nRound tied.";
                FinishGameIfNeeded();
            }

            void Played(bool player, string domino)
            {
                (player ? MyHand : ComputerHand).Remove(domino);
                Seen.Add(domino);
                passes = 0;
                int points = ScoreEnds();
                int exposed = DominoRules.CountEnds(Left, Right, Top, Bot,
                    leftDouble, rightDouble, topDouble, bottomDouble, topPlayed, bottomPlayed, LeftCheck, RightCheck);
                Award(player, points);
                lastAction = (player ? "You played " : "Computer played ") + domino.Replace('|', '-') + " (+" + points + ", ends " + exposed + ")";
                // In Reverse, crossing the losing threshold ends the match immediately,
                // even when the scoring tile also empties a hand.
                if (reverseScoring && DominoRules.MatchWinner(MyScore, CompScore, TargetScore, true) >= 0)
                    FinishGameIfNeeded();
                else if (MyHand.Count == 0 || ComputerHand.Count == 0) FinishRound(false);
                else FinishGameIfNeeded();
            }

            void Pass(bool player)
            {
                passes++;
                lastAction = player ? "You passed." : "Computer passed.";
                if (passes >= 2) FinishRound(true);
            }

            string DrawBone()
            {
                if (Used.Count >= 28) return null;
                string domino;
                do { domino = GetDominos(Convert.ToString(rnd.Next(28))); }
                while (UsedDomino(domino));
                return domino;
            }

            // Computer uses only its own hand and the exposed board. First legal move,
            // preferring an immediate All Fives score (or avoiding points in Reverse), then shedding higher pips.
            void ComputerTurn()
            {
                if (roundOver) return;
                MyTurn = false;
                int drawn = 0;
                while (!ComputerHand.Exists(CanPlay) && Used.Count < 28)
                {
                    ComputerHand.Add(DrawBone());
                    drawn++;
                }
                string best = null;
                int bestDirection = -1, bestRank = int.MinValue;
                int[] ends = { Left, Right, Top, Bot };
                bool[] doubles = { leftDouble, rightDouble, topDouble, bottomDouble };
                for (int d = 0; d < (LeftCheck && RightCheck ? 4 : 2); d++)
                {
                    foreach (string domino in ComputerHand)
                    {
                        if (!DominoRules.Matches(domino, ends[d])) continue;
                        int[] next = (int[])ends.Clone();
                        bool[] nextDouble = (bool[])doubles.Clone();
                        next[d] = DominoRules.OtherEnd(domino, ends[d]);
                        nextDouble[d] = domino[0] == domino[2];
                        int points = DominoRules.ScoreEnds(next[0], next[1], next[2], next[3],
                            nextDouble[0], nextDouble[1], nextDouble[2], nextDouble[3], topPlayed || d == 2, bottomPlayed || d == 3,
                            LeftCheck || d == 0, RightCheck || d == 1);
                        int rank = DominoRules.MoveRank(points, domino, reverseScoring);
                        if (rank > bestRank) { best = domino; bestDirection = d; bestRank = rank; }
                    }
                }
                ClearComputerHighlight();
                if (best == null)
                    Pass(false);
                else
                {
                    Bones(best);
                    bool placed = bestDirection == 0 ? PlaceLeft() : bestDirection == 1 ? PlaceRight() : bestDirection == 2 ? PlaceTop() : PlaceBottom();
                    if (placed)
                    {
                        Played(false, best);
                        string[] directions = { "left", "right", "top", "bottom" };
                        TextView[] endsOnBoard = { MidLeft, MidRight, TopMid, BotMid };
                        HighlightComputerTile(endsOnBoard[bestDirection]);
                        int lineBreak = lastAction.IndexOf('\n');
                        if (lineBreak < 0) lineBreak = lastAction.Length;
                        lastAction = lastAction.Insert(lineBreak, " on the " + directions[bestDirection]);
                    }
                    else { lastAction = "Computer placement failed. Start a new game."; roundOver = true; matchOver = true; }
                }
                if (drawn > 0) lastAction = "Computer drew " + drawn + ". " + lastAction;
                MyTurn = !roundOver;
            }

            void QueueComputerTurn(string previousAction)
            {
                MyTurn = false;
                computerThinking = true;
                lastAction = previousAction;
                Refresh();
                ScheduleComputerMove(() =>
                {
                    if (roundOver) return;
                    computerThinking = false;
                    ComputerTurn();
                    lastAction = previousAction + "\n" + lastAction;
                    Refresh();
                });
            }

            void PlayerMove(Func<bool> place)
            {
                if (!MyTurn || roundOver) return;
                int selected = SelectedIndex();
                if (selected < 0 || selected >= MyHand.Count)
                {
                    Status.Text = "Select a domino first.";
                    return;
                }
                string domino = MyHand[selected];
                Bones(domino);
                if (!place())
                {
                    Status.Text = "That domino does not match this end. Try another end.";
                    return;
                }
                CheckActive();
                ClearComputerHighlight();
                Played(true, domino);
                if (!roundOver)
                    QueueComputerTurn(lastAction);
                else
                    Refresh();
            }

            void StartRound(bool resetScores)
            {
                CancelComputerMove();
                computerThinking = false;
                ClearComputerHighlight();
                CheckActive();
                Seen.Clear();
                LeftCheck = RightCheck = false;
                topPlayed = bottomPlayed = false;
                leftDouble = rightDouble = topDouble = bottomDouble = false;
                roundOver = matchOver = false;
                passes = 0;
                DomCUR = "";
                if (resetScores) { MyScore = 0; CompScore = 0; }
                // Preserve cumulative scores and the original highest-double opening.
                TopLeft.Text = MidLeft.Text = BotLeft.Text = MidRight.Text = TopMid.Text = BotMid.Text = "";
                MidMid.Text = "";
                SetInitialGame();
                lastAction = (MyTurn ? "Computer" : "You") + " opened with " + Seen[0].Replace('|', '-');
                if (MyTurn) HighlightComputerTile(MidMid);
                FinishGameIfNeeded();
                if (!MyTurn && !roundOver)
                    QueueComputerTurn(lastAction);
                else
                    Refresh();
            }

            MidLeft.Click += delegate
            {
                PlayerMove(PlaceLeft);
            };

            MidRight.Click += delegate
            {
                PlayerMove(PlaceRight);
            };

            TopMid.Click += delegate
            {
                PlayerMove(PlaceTop);
            };

            BotMid.Click += delegate
            {
                PlayerMove(PlaceBottom);
            };

            Dom1.Click += delegate
            {
                if (!MyTurn || roundOver || string.IsNullOrEmpty(Dom1.Text)) return;
                ClearExtraSelection();
                if (Dom1B == false)
                {
                    Dom1B = true;
                    Dom1.SetTextColor(Color.OrangeRed);
                }
                else
                {
                    Dom1B = false;
                    Dom1.SetTextColor(Color.Black);
                }

                Dom2B = false;
                Dom2.SetTextColor(Color.Black);
                Dom3B = false;
                Dom3.SetTextColor(Color.Black);
                Dom4B = false;
                Dom4.SetTextColor(Color.Black);
                Dom5B = false;
                Dom5.SetTextColor(Color.Black);
                Dom6B = false;
                Dom6.SetTextColor(Color.Black);
                Dom7B = false;
                Dom7.SetTextColor(Color.Black);
                Dom8B = false;
                Dom8.SetTextColor(Color.Black);
                Dom9B = false;
                Dom9.SetTextColor(Color.Black);
                Dom10B = false;
                Dom10.SetTextColor(Color.Black);
                Dom11B = false;
                Dom11.SetTextColor(Color.Black);
                Dom12B = false;
                Dom12.SetTextColor(Color.Black);
                Dom13B = false;
                Dom13.SetTextColor(Color.Black);
                Dom14B = false;
                Dom14.SetTextColor(Color.Black);

            };

            Dom2.Click += delegate
            {
                if (!MyTurn || roundOver || string.IsNullOrEmpty(Dom2.Text)) return;
                ClearExtraSelection();
                if (Dom2B == false)
                {
                    Dom2B = true;
                    Dom2.SetTextColor(Color.OrangeRed);
                }
                else
                {
                    Dom2B = false;
                    Dom2.SetTextColor(Color.Black);
                }

                Dom1B = false;
                Dom1.SetTextColor(Color.Black);
                Dom3B = false;
                Dom3.SetTextColor(Color.Black);
                Dom4B = false;
                Dom4.SetTextColor(Color.Black);
                Dom5B = false;
                Dom5.SetTextColor(Color.Black);
                Dom6B = false;
                Dom6.SetTextColor(Color.Black);
                Dom7B = false;
                Dom7.SetTextColor(Color.Black);
                Dom8B = false;
                Dom8.SetTextColor(Color.Black);
                Dom9B = false;
                Dom9.SetTextColor(Color.Black);
                Dom10B = false;
                Dom10.SetTextColor(Color.Black);
                Dom11B = false;
                Dom11.SetTextColor(Color.Black);
                Dom12B = false;
                Dom12.SetTextColor(Color.Black);
                Dom13B = false;
                Dom13.SetTextColor(Color.Black);
                Dom14B = false;
                Dom14.SetTextColor(Color.Black);
            };

            Dom3.Click += delegate
            {
                if (!MyTurn || roundOver || string.IsNullOrEmpty(Dom3.Text)) return;
                ClearExtraSelection();
                if (Dom3B == false)
                {
                    Dom3B = true;
                    Dom3.SetTextColor(Color.OrangeRed);
                }
                else
                {
                    Dom3B = false;
                    Dom3.SetTextColor(Color.Black);
                }

                Dom2B = false;
                Dom2.SetTextColor(Color.Black);
                Dom1B = false;
                Dom1.SetTextColor(Color.Black);
                Dom4B = false;
                Dom4.SetTextColor(Color.Black);
                Dom5B = false;
                Dom5.SetTextColor(Color.Black);
                Dom6B = false;
                Dom6.SetTextColor(Color.Black);
                Dom7B = false;
                Dom7.SetTextColor(Color.Black);
                Dom8B = false;
                Dom8.SetTextColor(Color.Black);
                Dom9B = false;
                Dom9.SetTextColor(Color.Black);
                Dom10B = false;
                Dom10.SetTextColor(Color.Black);
                Dom11B = false;
                Dom11.SetTextColor(Color.Black);
                Dom12B = false;
                Dom12.SetTextColor(Color.Black);
                Dom13B = false;
                Dom13.SetTextColor(Color.Black);
                Dom14B = false;
                Dom14.SetTextColor(Color.Black);
            };

            Dom4.Click += delegate
            {
                if (!MyTurn || roundOver || string.IsNullOrEmpty(Dom4.Text)) return;
                ClearExtraSelection();
                if (Dom4B == false)
                {
                    Dom4B = true;
                    Dom4.SetTextColor(Color.OrangeRed);
                }
                else
                {
                    Dom4B = false;
                    Dom4.SetTextColor(Color.Black);
                }

                Dom2B = false;
                Dom2.SetTextColor(Color.Black);
                Dom3B = false;
                Dom3.SetTextColor(Color.Black);
                Dom1B = false;
                Dom1.SetTextColor(Color.Black);
                Dom5B = false;
                Dom5.SetTextColor(Color.Black);
                Dom6B = false;
                Dom6.SetTextColor(Color.Black);
                Dom7B = false;
                Dom7.SetTextColor(Color.Black);
                Dom8B = false;
                Dom8.SetTextColor(Color.Black);
                Dom9B = false;
                Dom9.SetTextColor(Color.Black);
                Dom10B = false;
                Dom10.SetTextColor(Color.Black);
                Dom11B = false;
                Dom11.SetTextColor(Color.Black);
                Dom12B = false;
                Dom12.SetTextColor(Color.Black);
                Dom13B = false;
                Dom13.SetTextColor(Color.Black);
                Dom14B = false;
                Dom14.SetTextColor(Color.Black);
            };

            Dom5.Click += delegate
            {
                if (!MyTurn || roundOver || string.IsNullOrEmpty(Dom5.Text)) return;
                ClearExtraSelection();
                if (Dom5B == false)
                {
                    Dom5B = true;
                    Dom5.SetTextColor(Color.OrangeRed);
                }
                else
                {
                    Dom5B = false;
                    Dom5.SetTextColor(Color.Black);
                }

                Dom2B = false;
                Dom2.SetTextColor(Color.Black);
                Dom3B = false;
                Dom3.SetTextColor(Color.Black);
                Dom4B = false;
                Dom4.SetTextColor(Color.Black);
                Dom1B = false;
                Dom1.SetTextColor(Color.Black);
                Dom6B = false;
                Dom6.SetTextColor(Color.Black);
                Dom7B = false;
                Dom7.SetTextColor(Color.Black);
                Dom8B = false;
                Dom8.SetTextColor(Color.Black);
                Dom9B = false;
                Dom9.SetTextColor(Color.Black);
                Dom10B = false;
                Dom10.SetTextColor(Color.Black);
                Dom11B = false;
                Dom11.SetTextColor(Color.Black);
                Dom12B = false;
                Dom12.SetTextColor(Color.Black);
                Dom13B = false;
                Dom13.SetTextColor(Color.Black);
                Dom14B = false;
                Dom14.SetTextColor(Color.Black);
            };

            Dom6.Click += delegate
            {
                if (!MyTurn || roundOver || string.IsNullOrEmpty(Dom6.Text)) return;
                ClearExtraSelection();
                if (Dom6B == false)
                {
                    Dom6B = true;
                    Dom6.SetTextColor(Color.OrangeRed);
                }
                else
                {
                    Dom6B = false;
                    Dom6.SetTextColor(Color.Black);
                }

                Dom2B = false;
                Dom2.SetTextColor(Color.Black);
                Dom3B = false;
                Dom3.SetTextColor(Color.Black);
                Dom4B = false;
                Dom4.SetTextColor(Color.Black);
                Dom5B = false;
                Dom5.SetTextColor(Color.Black);
                Dom1B = false;
                Dom1.SetTextColor(Color.Black);
                Dom7B = false;
                Dom7.SetTextColor(Color.Black);
                Dom8B = false;
                Dom8.SetTextColor(Color.Black);
                Dom9B = false;
                Dom9.SetTextColor(Color.Black);
                Dom10B = false;
                Dom10.SetTextColor(Color.Black);
                Dom11B = false;
                Dom11.SetTextColor(Color.Black);
                Dom12B = false;
                Dom12.SetTextColor(Color.Black);
                Dom13B = false;
                Dom13.SetTextColor(Color.Black);
                Dom14B = false;
                Dom14.SetTextColor(Color.Black);
            };

            Dom7.Click += delegate
            {
                if (!MyTurn || roundOver || string.IsNullOrEmpty(Dom7.Text)) return;
                ClearExtraSelection();
                if (Dom7B == false)
                {
                    Dom7B = true;
                    Dom7.SetTextColor(Color.OrangeRed);
                }
                else
                {
                    Dom7B = false;
                    Dom7.SetTextColor(Color.Black);
                }

                Dom2B = false;
                Dom2.SetTextColor(Color.Black);
                Dom3B = false;
                Dom3.SetTextColor(Color.Black);
                Dom4B = false;
                Dom4.SetTextColor(Color.Black);
                Dom5B = false;
                Dom5.SetTextColor(Color.Black);
                Dom6B = false;
                Dom6.SetTextColor(Color.Black);
                Dom1B = false;
                Dom1.SetTextColor(Color.Black);
                Dom8B = false;
                Dom8.SetTextColor(Color.Black);
                Dom9B = false;
                Dom9.SetTextColor(Color.Black);
                Dom10B = false;
                Dom10.SetTextColor(Color.Black);
                Dom11B = false;
                Dom11.SetTextColor(Color.Black);
                Dom12B = false;
                Dom12.SetTextColor(Color.Black);
                Dom13B = false;
                Dom13.SetTextColor(Color.Black);
                Dom14B = false;
                Dom14.SetTextColor(Color.Black);
            };

            Dom8.Click += delegate
            {
                if (!MyTurn || roundOver || string.IsNullOrEmpty(Dom8.Text)) return;
                ClearExtraSelection();
                if (Dom8B == false)
                {
                    Dom8B = true;
                    Dom8.SetTextColor(Color.OrangeRed);
                }
                else
                {
                    Dom8B = false;
                    Dom8.SetTextColor(Color.Black);
                }

                Dom2B = false;
                Dom2.SetTextColor(Color.Black);
                Dom3B = false;
                Dom3.SetTextColor(Color.Black);
                Dom4B = false;
                Dom4.SetTextColor(Color.Black);
                Dom5B = false;
                Dom5.SetTextColor(Color.Black);
                Dom6B = false;
                Dom6.SetTextColor(Color.Black);
                Dom7B = false;
                Dom7.SetTextColor(Color.Black);
                Dom1B = false;
                Dom1.SetTextColor(Color.Black);
                Dom9B = false;
                Dom9.SetTextColor(Color.Black);
                Dom10B = false;
                Dom10.SetTextColor(Color.Black);
                Dom11B = false;
                Dom11.SetTextColor(Color.Black);
                Dom12B = false;
                Dom12.SetTextColor(Color.Black);
                Dom13B = false;
                Dom13.SetTextColor(Color.Black);
                Dom14B = false;
                Dom14.SetTextColor(Color.Black);
            };

            Dom9.Click += delegate
            {
                if (!MyTurn || roundOver || string.IsNullOrEmpty(Dom9.Text)) return;
                ClearExtraSelection();
                if (Dom9B == false)
                {
                    Dom9B = true;
                    Dom9.SetTextColor(Color.OrangeRed);
                }
                else
                {
                    Dom9B = false;
                    Dom9.SetTextColor(Color.Black);
                }

                Dom2B = false;
                Dom2.SetTextColor(Color.Black);
                Dom3B = false;
                Dom3.SetTextColor(Color.Black);
                Dom4B = false;
                Dom4.SetTextColor(Color.Black);
                Dom5B = false;
                Dom5.SetTextColor(Color.Black);
                Dom6B = false;
                Dom6.SetTextColor(Color.Black);
                Dom7B = false;
                Dom7.SetTextColor(Color.Black);
                Dom8B = false;
                Dom8.SetTextColor(Color.Black);
                Dom1B = false;
                Dom1.SetTextColor(Color.Black);
                Dom10B = false;
                Dom10.SetTextColor(Color.Black);
                Dom11B = false;
                Dom11.SetTextColor(Color.Black);
                Dom12B = false;
                Dom12.SetTextColor(Color.Black);
                Dom13B = false;
                Dom13.SetTextColor(Color.Black);
                Dom14B = false;
                Dom14.SetTextColor(Color.Black);
            };

            Dom10.Click += delegate
            {
                if (!MyTurn || roundOver || string.IsNullOrEmpty(Dom10.Text)) return;
                ClearExtraSelection();
                if (Dom10B == false)
                {
                    Dom10B = true;
                    Dom10.SetTextColor(Color.OrangeRed);
                }
                else
                {
                    Dom10B = false;
                    Dom10.SetTextColor(Color.Black);
                }

                Dom2B = false;
                Dom2.SetTextColor(Color.Black);
                Dom3B = false;
                Dom3.SetTextColor(Color.Black);
                Dom4B = false;
                Dom4.SetTextColor(Color.Black);
                Dom5B = false;
                Dom5.SetTextColor(Color.Black);
                Dom6B = false;
                Dom6.SetTextColor(Color.Black);
                Dom7B = false;
                Dom7.SetTextColor(Color.Black);
                Dom8B = false;
                Dom8.SetTextColor(Color.Black);
                Dom9B = false;
                Dom9.SetTextColor(Color.Black);
                Dom1B = false;
                Dom1.SetTextColor(Color.Black);
                Dom11B = false;
                Dom11.SetTextColor(Color.Black);
                Dom12B = false;
                Dom12.SetTextColor(Color.Black);
                Dom13B = false;
                Dom13.SetTextColor(Color.Black);
                Dom14B = false;
                Dom14.SetTextColor(Color.Black);
            };

            Dom11.Click += delegate
            {
                if (!MyTurn || roundOver || string.IsNullOrEmpty(Dom11.Text)) return;
                ClearExtraSelection();
                if (Dom11B == false)
                {
                    Dom11B = true;
                    Dom11.SetTextColor(Color.OrangeRed);
                }
                else
                {
                    Dom11B = false;
                    Dom11.SetTextColor(Color.Black);
                }

                Dom2B = false;
                Dom2.SetTextColor(Color.Black);
                Dom3B = false;
                Dom3.SetTextColor(Color.Black);
                Dom4B = false;
                Dom4.SetTextColor(Color.Black);
                Dom5B = false;
                Dom5.SetTextColor(Color.Black);
                Dom6B = false;
                Dom6.SetTextColor(Color.Black);
                Dom7B = false;
                Dom7.SetTextColor(Color.Black);
                Dom8B = false;
                Dom8.SetTextColor(Color.Black);
                Dom9B = false;
                Dom9.SetTextColor(Color.Black);
                Dom10B = false;
                Dom10.SetTextColor(Color.Black);
                Dom1B = false;
                Dom1.SetTextColor(Color.Black);
                Dom12B = false;
                Dom12.SetTextColor(Color.Black);
                Dom13B = false;
                Dom13.SetTextColor(Color.Black);
                Dom14B = false;
                Dom14.SetTextColor(Color.Black);
            };

            Dom12.Click += delegate
            {
                if (!MyTurn || roundOver || string.IsNullOrEmpty(Dom12.Text)) return;
                ClearExtraSelection();
                if (Dom12B == false)
                {
                    Dom12B = true;
                    Dom12.SetTextColor(Color.OrangeRed);
                }
                else
                {
                    Dom12B = false;
                    Dom12.SetTextColor(Color.Black);
                }

                Dom2B = false;
                Dom2.SetTextColor(Color.Black);
                Dom3B = false;
                Dom3.SetTextColor(Color.Black);
                Dom4B = false;
                Dom4.SetTextColor(Color.Black);
                Dom5B = false;
                Dom5.SetTextColor(Color.Black);
                Dom6B = false;
                Dom6.SetTextColor(Color.Black);
                Dom7B = false;
                Dom7.SetTextColor(Color.Black);
                Dom8B = false;
                Dom8.SetTextColor(Color.Black);
                Dom9B = false;
                Dom9.SetTextColor(Color.Black);
                Dom10B = false;
                Dom10.SetTextColor(Color.Black);
                Dom11B = false;
                Dom11.SetTextColor(Color.Black);
                Dom1B = false;
                Dom1.SetTextColor(Color.Black);
                Dom13B = false;
                Dom13.SetTextColor(Color.Black);
                Dom14B = false;
                Dom14.SetTextColor(Color.Black);
            };

            Dom13.Click += delegate
            {
                if (!MyTurn || roundOver || string.IsNullOrEmpty(Dom13.Text)) return;
                ClearExtraSelection();
                if (Dom13B == false)
                {
                    Dom13B = true;
                    Dom13.SetTextColor(Color.OrangeRed);
                }
                else
                {
                    Dom13B = false;
                    Dom13.SetTextColor(Color.Black);
                }

                Dom2B = false;
                Dom2.SetTextColor(Color.Black);
                Dom3B = false;
                Dom3.SetTextColor(Color.Black);
                Dom4B = false;
                Dom4.SetTextColor(Color.Black);
                Dom5B = false;
                Dom5.SetTextColor(Color.Black);
                Dom6B = false;
                Dom6.SetTextColor(Color.Black);
                Dom7B = false;
                Dom7.SetTextColor(Color.Black);
                Dom8B = false;
                Dom8.SetTextColor(Color.Black);
                Dom9B = false;
                Dom9.SetTextColor(Color.Black);
                Dom10B = false;
                Dom10.SetTextColor(Color.Black);
                Dom11B = false;
                Dom11.SetTextColor(Color.Black);
                Dom12B = false;
                Dom12.SetTextColor(Color.Black);
                Dom1B = false;
                Dom1.SetTextColor(Color.Black);
                Dom14B = false;
                Dom14.SetTextColor(Color.Black);
            };

            Dom14.Click += delegate
            {
                if (!MyTurn || roundOver || string.IsNullOrEmpty(Dom14.Text)) return;
                ClearExtraSelection();
                if (Dom14B == false)
                {
                    Dom14B = true;
                    Dom14.SetTextColor(Color.OrangeRed);
                }
                else
                {
                    Dom14B = false;
                    Dom14.SetTextColor(Color.Black);
                }

                Dom2B = false;
                Dom2.SetTextColor(Color.Black);
                Dom3B = false;
                Dom3.SetTextColor(Color.Black);
                Dom4B = false;
                Dom4.SetTextColor(Color.Black);
                Dom5B = false;
                Dom5.SetTextColor(Color.Black);
                Dom6B = false;
                Dom6.SetTextColor(Color.Black);
                Dom7B = false;
                Dom7.SetTextColor(Color.Black);
                Dom8B = false;
                Dom8.SetTextColor(Color.Black);
                Dom9B = false;
                Dom9.SetTextColor(Color.Black);
                Dom10B = false;
                Dom10.SetTextColor(Color.Black);
                Dom11B = false;
                Dom11.SetTextColor(Color.Black);
                Dom12B = false;
                Dom12.SetTextColor(Color.Black);
                Dom13B = false;
                Dom13.SetTextColor(Color.Black);
                Dom1B = false;
                Dom1.SetTextColor(Color.Black);

            };

            for (int i = 14; i < handViews.Length; i++)
            {
                int index = i;
                handViews[index].Click += delegate
                {
                    if (!MyTurn || roundOver || index >= MyHand.Count) return;
                    bool selected = extraSelected == index;
                    CheckActive();
                    if (!selected)
                    {
                        extraSelected = index;
                        handViews[index].SetTextColor(Color.OrangeRed);
                    }
                };
            }

            BotRight.Click += delegate
            {
                if (!MyTurn || roundOver || MyHand.Exists(CanPlay)) return;
                CheckActive();
                if (Used.Count < 28)
                {
                    MyHand.Add(DrawBone());
                    lastAction = MyHand.Exists(CanPlay) ? "You drew a playable domino." : "You drew a domino. Draw again or pass when empty.";
                }
                else
                {
                    ClearComputerHighlight();
                    Pass(true);
                    if (!roundOver)
                    {
                        QueueComputerTurn(lastAction);
                        return;
                    }
                }
                Refresh();
            };

            changeGameMode = reverse =>
            {
                void ApplyMode()
                {
                    reverseScoring = reverse;
                    preferences.Edit().PutBoolean("ReverseScoring", reverseScoring).Apply();
                    Title = reverseScoring ? "Dominos - Reverse" : "Dominos";
                    InvalidateOptionsMenu();
                    StartRound(true);
                }

                if (matchOver) ApplyMode();
                else
                    new AlertDialog.Builder(this)
                        .SetTitle(reverse ? "Reverse Mode" : "Classic Mode")
                        .SetMessage("Start a new match and reset both scores? " +
                            (reverse ? "First to 150 loses." : "First to 150 wins."))
                        .SetPositiveButton("New Game", (sender, args) => ApplyMode())
                        .SetNegativeButton("Cancel", (sender, args) => { InvalidateOptionsMenu(); })
                        .Show();
            };

            NewGame.Click += delegate
            {
                if (matchOver) StartRound(true);
                else
                    new AlertDialog.Builder(this)
                        .SetTitle("New Game")
                        .SetMessage("Abandon this game and reset both scores?")
                        .SetPositiveButton("New Game", (sender, args) => StartRound(true))
                        .SetNegativeButton("Cancel", (sender, args) => { })
                        .Show();
            };
            NextRound.Click += delegate { if (roundOver && !matchOver) StartRound(false); };

            // Save only the existing game variables; no change to the game architecture.
            saveGameState = state =>
            {
                state.PutInt("GameStateVersion", 1);
                state.PutBoolean("ReverseScoring", reverseScoring);
                state.PutStringArray("Used", Used.ToArray());
                state.PutStringArray("MyHand", MyHand.ToArray());
                state.PutStringArray("ComputerHand", ComputerHand.ToArray());
                state.PutStringArray("Seen", Seen.ToArray());
                state.PutIntArray("Ends", new[] { Left, Right, Top, Bot });
                state.PutIntArray("Scores", new[] { MyScore, CompScore });
                state.PutBooleanArray("Flags", new[] { LeftCheck, RightCheck, topPlayed, bottomPlayed,
                    leftDouble, rightDouble, topDouble, bottomDouble, roundOver, matchOver, MyTurn, computerThinking });
                state.PutInt("Passes", passes);
                state.PutString("LastAction", lastAction);
                state.PutInt("SelectedIndex", SelectedIndex());
                state.PutInt("ComputerHighlight", lastComputerTile == null ? -1 : Array.IndexOf(boardTiles, lastComputerTile));
                var tiles = new string[boardTiles.Length];
                for (int i = 0; i < boardTiles.Length; i++) tiles[i] = boardTiles[i].Text ?? "";
                state.PutStringArray("Board", tiles);
            };

            bool RestoreGame(Bundle state)
            {
                if (state == null || state.GetInt("GameStateVersion") != 1) return false;
                var used = state.GetStringArray("Used");
                var mine = state.GetStringArray("MyHand");
                var theirs = state.GetStringArray("ComputerHand");
                var seen = state.GetStringArray("Seen");
                var ends = state.GetIntArray("Ends");
                var scores = state.GetIntArray("Scores");
                var flags = state.GetBooleanArray("Flags");
                var board = state.GetStringArray("Board");
                if (used == null || mine == null || theirs == null || seen == null ||
                    ends == null || ends.Length != 4 || scores == null || scores.Length != 2 ||
                    flags == null || flags.Length != 12 || board == null || board.Length != boardTiles.Length ||
                    !DominoRules.ValidTileState(used, mine, theirs, seen))
                    return false;

                reverseScoring = state.GetBoolean("ReverseScoring", false);
                Title = reverseScoring ? "Dominos - Reverse" : "Dominos";
                Used.AddRange(used);
                MyHand.AddRange(mine);
                ComputerHand.AddRange(theirs);
                Seen.AddRange(seen);
                Left = ends[0]; Right = ends[1]; Top = ends[2]; Bot = ends[3];
                MyScore = scores[0]; CompScore = scores[1];
                LeftCheck = flags[0]; RightCheck = flags[1]; topPlayed = flags[2]; bottomPlayed = flags[3];
                leftDouble = flags[4]; rightDouble = flags[5]; topDouble = flags[6]; bottomDouble = flags[7];
                roundOver = flags[8]; matchOver = flags[9]; MyTurn = flags[10]; computerThinking = flags[11];
                passes = state.GetInt("Passes");
                lastAction = state.GetString("LastAction") ?? "";
                for (int i = 0; i < boardTiles.Length; i++) boardTiles[i].Text = board[i];
                int highlighted = state.GetInt("ComputerHighlight", -1);
                if (highlighted >= 0 && highlighted < boardTiles.Length) HighlightComputerTile(boardTiles[highlighted]);

                if (computerThinking && !roundOver)
                    QueueComputerTurn(lastAction);
                else
                {
                    Refresh();
                    RestoreSelection(state.GetInt("SelectedIndex", -1));
                }
                return true;
            }

            // Our saved game is authoritative, not Android's automatic per-view text state.
            foreach (var tile in boardTiles) tile.SaveEnabled = false;
            foreach (var tile in handViews) tile.SaveEnabled = false;
            foreach (var view in new View[] { TopRight, BotRight, Status, UsedDoms, NewGame, NextRound })
                view.SaveEnabled = false;
            Title = reverseScoring ? "Dominos - Reverse" : "Dominos";
            if (!RestoreGame(savedInstanceState)) StartRound(true);
        }

        public string GetDominos(string dominosvalue)
        {
            //Create Card Names
            NameValueCollection Dominos = new NameValueCollection()
            {

             { "0", "0|0" },{ "1", "1|1" },{ "2", "1|0" },{ "3", "2|2" },{ "4", "2|1" },{ "5", "2|0" },
             { "6", "3|3" },{ "7", "3|2" },{ "8", "3|1" },{ "9", "3|0" },{ "10", "4|4" },{ "11", "4|3" },
             { "12", "4|2" },{ "13", "4|1" },{ "14", "4|0" },{ "15", "5|5" },{ "16", "5|4" },{ "17", "5|3" },
             { "18", "5|2" },{ "19", "5|1" },{ "20", "5|0" },{ "21", "6|6" },{ "22", "6|5" },{ "23", "6|4" },
             { "24", "6|3" },{ "25", "6|2" },{ "26", "6|1" },{ "27", "6|0" }

            };
            return Dominos[dominosvalue];
        }

        public bool UsedDomino(string Domino)
        {
            //Check if card is in use
            bool Check = true;
            if (Used.Contains(Domino))
            {
                Check = true;
            }
            else
            {
                Used.Add(Domino);
                Check = false;
            }
            return Check;
        }

        public string Bones(string Domino)
        {
            //Check if card is in use
            string MyVert = "";
            if (Domino == "0|0" || Domino == VT0B0 || Domino == HL0R0)
            {
                Vert1 = VT0B0;
                Vert2 = VT0B0;
                Horiz1 = HL0R0;
                Horiz2 = HL0R0;
                V1T = 0;
                V1B = 0;
                V2T = 0;
                V2B = 0;
                H1R = 0;
                H1L = 0;
                H2R = 0;
                H2L = 0;
                DomCUR = "0|0";
                DoubleCheck = true;
            }
            else if (Domino == "1|1" || Domino == VT1B1 || Domino == HL1R1)
            {
                Vert1 = VT1B1;
                Vert2 = VT1B1;
                Horiz1 = HL1R1;
                Horiz2 = HL1R1;
                V1T = 1;
                V1B = 1;
                V2T = 1;
                V2B = 1;
                H1L = 1;
                H1R = 1;
                H2L = 1;
                H2R = 1;
                DomCUR = "1|1";
                DoubleCheck = true;
            }
            else if (Domino == "1|0" || Domino == VT1B0 || Domino == VT0B1 || Domino == HL1R0 || Domino == HL0R1)
            {
                Vert1 = VT1B0;
                Vert2 = VT0B1;
                Horiz1 = HL1R0;
                Horiz2 = HL0R1;
                V1T = 1;
                V1B = 0;
                V2T = 0;
                V2B = 1;
                H1L = 1;
                H1R = 0;
                H2L = 0;
                H2R = 1;
                DomCUR = "1|0";
                DoubleCheck = false;
            }
            else if (Domino == "2|2" || Domino == VT2B2 || Domino == HL2R2)
            {
                Vert1 = VT2B2;
                Vert2 = VT2B2;
                Horiz1 = HL2R2;
                Horiz2 = HL2R2;
                V1T = 2;
                V1B = 2;
                V2T = 2;
                V2B = 2;
                H1L = 2;
                H1R = 2;
                H2L = 2;
                H2R = 2;
                DomCUR = "2|2";
                DoubleCheck = true;
            }
            else if (Domino == "2|1" || Domino == VT2B1 || Domino == VT1B2 || Domino == HL2R1 || Domino == HL1R2)
            {
                Vert1 = VT2B1;
                Vert2 = VT1B2;
                Horiz1 = HL2R1;
                Horiz2 = HL1R2;
                V1T = 2;
                V1B = 1;
                V2T = 1;
                V2B = 2;
                H1L = 2;
                H1R = 1;
                H2L = 1;
                H2R = 2;
                DomCUR = "2|1";
                DoubleCheck = false;
            }
            else if (Domino == "2|0" || Domino == VT2B0 || Domino == VT0B2 || Domino == HL2R0 || Domino == HL0R2)
            {
                Vert1 = VT2B0;
                Vert2 = VT0B2;
                Horiz1 = HL2R0;
                Horiz2 = HL0R2;
                V1T = 2;
                V1B = 0;
                V2T = 0;
                V2B = 2;
                H1L = 2;
                H1R = 0;
                H2L = 0;
                H2R = 2;
                DomCUR = "2|0";
                DoubleCheck = false;
            }
            else if (Domino == "3|3" || Domino == VT3B3 || Domino == HL3R3)
            {
                Vert1 = VT3B3;
                Vert2 = VT3B3;
                Horiz1 = HL3R3;
                Horiz2 = HL3R3;
                V1T = 3;
                V1B = 3;
                V2T = 3;
                V2B = 3;
                H1L = 3;
                H1R = 3;
                H2L = 3;
                H2R = 3;
                DomCUR = "3|3";
                DoubleCheck = true;
            }
            else if (Domino == "3|2" || Domino == VT3B2 || Domino == VT2B3 || Domino == HL3R2 || Domino == HL2R3)
            {
                Vert1 = VT3B2;
                Vert2 = VT2B3;
                Horiz1 = HL3R2;
                Horiz2 = HL2R3;
                V1T = 3;
                V1B = 2;
                V2T = 2;
                V2B = 3;
                H1L = 3;
                H1R = 2;
                H2L = 2;
                H2R = 3;
                DomCUR = "3|2";
                DoubleCheck = false;
            }
            else if (Domino == "3|1" || Domino == VT3B1 || Domino == VT1B3 || Domino == HL3R1 || Domino == HL1R3)
            {
                Vert1 = VT3B1;
                Vert2 = VT1B3;
                Horiz1 = HL3R1;
                Horiz2 = HL1R3;
                V1T = 3;
                V1B = 1;
                V2T = 1;
                V2B = 3;
                H1L = 3;
                H1R = 1;
                H2L = 1;
                H2R = 3;
                DomCUR = "3|1";
                DoubleCheck = false;
            }
            else if (Domino == "3|0" || Domino == VT3B0 || Domino == VT0B3 || Domino == HL3R0 || Domino == HL0R3)
            {
                Vert1 = VT3B0;
                Vert2 = VT0B3;
                Horiz1 = HL3R0;
                Horiz2 = HL0R3;
                V1T = 3;
                V1B = 0;
                V2T = 0;
                V2B = 3;
                H1L = 3;
                H1R = 0;
                H2L = 0;
                H2R = 3;
                DomCUR = "3|0";
                DoubleCheck = false;
            }
            else if (Domino == "4|4" || Domino == VT4B4 || Domino == HL4R4)
            {
                Vert1 = VT4B4;
                Vert2 = VT4B4;
                Horiz1 = HL4R4;
                Horiz2 = HL4R4;
                V1T = 4;
                V1B = 4;
                V2T = 4;
                V2B = 4;
                H1L = 4;
                H1R = 4;
                H2L = 4;
                H2R = 4;
                DomCUR = "4|4";
                DoubleCheck = true;
            }
            else if (Domino == "4|3" || Domino == VT4B3 || Domino == VT3B4 || Domino == HL4R3 || Domino == HL3R4)
            {
                Vert1 = VT4B3;
                Vert2 = VT3B4;
                Horiz1 = HL4R3;
                Horiz2 = HL3R4;
                V1T = 4;
                V1B = 3;
                V2T = 3;
                V2B = 4;
                H1L = 4;
                H1R = 3;
                H2L = 3;
                H2R = 4;
                DomCUR = "4|3";
                DoubleCheck = false;
            }
            else if (Domino == "4|2" || Domino == VT4B2 || Domino == VT2B4 || Domino == HL4R2 || Domino == HL2R4)
            {
                Vert1 = VT4B2;
                Vert2 = VT2B4;
                Horiz1 = HL4R2;
                Horiz2 = HL2R4;
                V1T = 4;
                V1B = 2;
                V2T = 2;
                V2B = 4;
                H1L = 4;
                H1R = 2;
                H2L = 2;
                H2R = 4;
                DomCUR = "4|2";
                DoubleCheck = false;
            }
            else if (Domino == "4|1" || Domino == VT4B1 || Domino == VT1B4 || Domino == HL4R1 || Domino == HL1R4)
            {
                Vert1 = VT4B1;
                Vert2 = VT1B4;
                Horiz1 = HL4R1;
                Horiz2 = HL1R4;
                V1T = 4;
                V1B = 1;
                V2T = 1;
                V2B = 4;
                H1L = 4;
                H1R = 1;
                H2L = 1;
                H2R = 4;
                DomCUR = "4|1";
                DoubleCheck = false;
            }
            else if (Domino == "4|0" || Domino == VT4B0 || Domino == VT0B4 || Domino == HL4R0 || Domino == HL0R4)
            {
                Vert1 = VT4B0;
                Vert2 = VT0B4;
                Horiz1 = HL4R0;
                Horiz2 = HL0R4;
                V1T = 4;
                V1B = 0;
                V2T = 0;
                V2B = 4;
                H1L = 4;
                H1R = 0;
                H2L = 0;
                H2R = 4;
                DomCUR = "4|0";
                DoubleCheck = false;
            }
            else if (Domino == "5|5" || Domino == VT5B5 || Domino == HL5R5)
            {
                Vert1 = VT5B5;
                Vert2 = VT5B5;
                Horiz1 = HL5R5;
                Horiz2 = HL5R5;
                V1T = 5;
                V1B = 5;
                V2T = 5;
                V2B = 5;
                H1L = 5;
                H1R = 5;
                H2L = 5;
                H2R = 5;
                DomCUR = "5|5";
                DoubleCheck = true;
            }
            else if (Domino == "5|4" || Domino == VT5B4 || Domino == VT4B5 || Domino == HL5R4 || Domino == HL4R5)
            {
                Vert1 = VT5B4;
                Vert2 = VT4B5;
                Horiz1 = HL5R4;
                Horiz2 = HL4R5;
                V1T = 5;
                V1B = 4;
                V2T = 4;
                V2B = 5;
                H1L = 5;
                H1R = 4;
                H2L = 4;
                H2R = 5;
                DomCUR = "5|4";
                DoubleCheck = false;
            }
            else if (Domino == "5|3" || Domino == VT5B3 || Domino == VT3B5 || Domino == HL5R3 || Domino == HL3R5)
            {
                Vert1 = VT5B3;
                Vert2 = VT3B5;
                Horiz1 = HL5R3;
                Horiz2 = HL3R5;
                V1T = 5;
                V1B = 3;
                V2T = 3;
                V2B = 5;
                H1L = 5;
                H1R = 3;
                H2L = 3;
                H2R = 5;
                DomCUR = "5|3";
                DoubleCheck = false;
            }
            else if (Domino == "5|2" || Domino == VT5B2 || Domino == VT2B5 || Domino == HL5R2 || Domino == HL2R5)
            {
                Vert1 = VT5B2;
                Vert2 = VT2B5;
                Horiz1 = HL5R2;
                Horiz2 = HL2R5;
                V1T = 5;
                V1B = 2;
                V2T = 2;
                V2B = 5;
                H1L = 5;
                H1R = 2;
                H2L = 2;
                H2R = 5;
                DomCUR = "5|2";
                DoubleCheck = false;
            }
            else if (Domino == "5|1" || Domino == VT5B1 || Domino == VT1B5 || Domino == HL5R1 || Domino == HL1R5)
            {
                Vert1 = VT5B1;
                Vert2 = VT1B5;
                Horiz1 = HL5R1;
                Horiz2 = HL1R5;
                V1T = 5;
                V1B = 1;
                V2T = 1;
                V2B = 5;
                H1L = 5;
                H1R = 1;
                H2L = 1;
                H2R = 5;
                DomCUR = "5|1";
                DoubleCheck = false;
            }
            else if (Domino == "5|0" || Domino == VT5B0 || Domino == VT0B5 || Domino == HL5R0 || Domino == HL0R5)
            {
                Vert1 = VT5B0;
                Vert2 = VT0B5;
                Horiz1 = HL5R0;
                Horiz2 = HL0R5;
                V1T = 5;
                V1B = 0;
                V2T = 0;
                V2B = 5;
                H1L = 5;
                H1R = 0;
                H2L = 0;
                H2R = 5;
                DomCUR = "5|0";
                DoubleCheck = false;
            }
            else if (Domino == "6|6" || Domino == VT6B6 || Domino == HL6R6)
            {
                Vert1 = VT6B6;
                Vert2 = VT6B6;
                Horiz1 = HL6R6;
                Horiz2 = HL6R6;
                V1T = 6;
                V1B = 6;
                V2T = 6;
                V2B = 6;
                H1L = 6;
                H1R = 6;
                H2L = 6;
                H2R = 6;
                DomCUR = "6|6";
                DoubleCheck = true;
            }
            else if (Domino == "6|5" || Domino == VT6B5 || Domino == VT5B6 || Domino == HL6R5 || Domino == HL5R6)
            {
                Vert1 = VT6B5;
                Vert2 = VT5B6;
                Horiz1 = HL6R5;
                Horiz2 = HL5R6;
                V1T = 6;
                V1B = 5;
                V2T = 5;
                V2B = 6;
                H1L = 6;
                H1R = 5;
                H2L = 5;
                H2R = 6;
                DomCUR = "6|5";
                DoubleCheck = false;
            }
            else if (Domino == "6|4" || Domino == VT6B4 || Domino == VT4B6 || Domino == HL6R4 || Domino == HL4R6)
            {
                Vert1 = VT6B4;
                Vert2 = VT4B6;
                Horiz1 = HL6R4;
                Horiz2 = HL4R6;
                V1T = 6;
                V1B = 4;
                V2T = 4;
                V2B = 6;
                H1L = 6;
                H1R = 4;
                H2L = 4;
                H2R = 6;
                DomCUR = "6|4";
                DoubleCheck = false;
            }
            else if (Domino == "6|3" || Domino == VT6B3 || Domino == VT3B6 || Domino == HL6R3 || Domino == HL3R6)
            {
                Vert1 = VT6B3;
                Vert2 = VT3B6;
                Horiz1 = HL6R3;
                Horiz2 = HL3R6;
                V1T = 6;
                V1B = 3;
                V2T = 3;
                V2B = 6;
                H1L = 6;
                H1R = 3;
                H2L = 3;
                H2R = 6;
                DomCUR = "6|3";
                DoubleCheck = false;
            }
            else if (Domino == "6|2" || Domino == VT6B2 || Domino == VT2B6 || Domino == HL6R2 || Domino == HL2R6)
            {
                Vert1 = VT6B2;
                Vert2 = VT2B6;
                Horiz1 = HL6R2;
                Horiz2 = HL2R6;
                V1T = 6;
                V1B = 2;
                V2T = 2;
                V2B = 6;
                H1L = 6;
                H1R = 2;
                H2L = 2;
                H2R = 6;
                DomCUR = "6|2";
                DoubleCheck = false;
            }
            else if (Domino == "6|1" || Domino == VT6B1 || Domino == VT1B6 || Domino == HL6R1 || Domino == HL1R6)
            {
                Vert1 = VT6B1;
                Vert2 = VT1B6;
                Horiz1 = HL6R1;
                Horiz2 = HL1R6;
                V1T = 6;
                V1B = 1;
                V2T = 1;
                V2B = 6;
                H1L = 6;
                H1R = 1;
                H2L = 1;
                H2R = 6;
                DomCUR = "6|1";
                DoubleCheck = false;
            }
            else if (Domino == "6|0" || Domino == VT6B0 || Domino == VT0B6 || Domino == HL6R0 || Domino == HL0R6)
            {
                Vert1 = VT6B0;
                Vert2 = VT0B6;
                Horiz1 = HL6R0;
                Horiz2 = HL0R6;
                V1T = 6;
                V1B = 0;
                V2T = 0;
                V2B = 6;
                H1L = 6;
                H1R = 0;
                H2L = 0;
                H2R = 6;
                DomCUR = "6|0";
                DoubleCheck = false;
            }

            MyVert = Vert1;
            return MyVert;
        }

    }
}

