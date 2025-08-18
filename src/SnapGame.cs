using System;
using SwinGameSDK;
using CardGames.GameLogic;

namespace CardGames
{
    public class SnapGame
    {
        private static Card _testCard = Card.RandomCard();

        public static void LoadResources()
        {
            Bitmap cards;
            cards = SwinGame.LoadBitmapNamed("Cards", "Cards.png");

            // Pick the correct card sprite size depending on your Cards.png
            // (use 82x110 if small, 167x250 if large)
            SwinGame.BitmapSetCellDetails(cards, 167, 250, 13, 5, 53);

            SwinGame.LoadFontNamed("GameFont", "ChunkFive-Regular.otf", 12);
        }

        /// <summary>
        /// Respond to the user input -- with requests affecting myGame
        /// </summary>
        private static void HandleUserInput(Snap myGame)
        {
            SwinGame.ProcessEvents();

            if (SwinGame.KeyTyped(KeyCode.vk_SPACE))
            {
                myGame.FlipNextCard();
            }
            if (myGame.IsStarted) 
                { 
                if ( SwinGame.KeyTyped (KeyCode.vk_LSHIFT) && 
                SwinGame.KeyTyped (KeyCode.vk_RSHIFT)) 
                { 
                //TODO: add sound effects 
                } 
                else if (SwinGame.KeyTyped (KeyCode.vk_LSHIFT)) 
                { 
                myGame.PlayerHit (0); 
                } 
                else if (SwinGame.KeyTyped (KeyCode.vk_RSHIFT)) 
                { 
                myGame.PlayerHit (1); 
                } 
                } 
        }

        /// <summary>
        /// Draws the game to the Window.
        /// </summary>
        private static void DrawGame(Snap myGame)
        {
            SwinGame.ClearScreen(Color.White);

            Card top = myGame.TopCard;
            if (top != null)
            {
                SwinGame.DrawText("Top Card is " + top.ToString(), Color.RoyalBlue, "GameFont", 0, 20);
                SwinGame.DrawText("Player 1 score: " + myGame.Score(0), Color.RoyalBlue, "GameFont", 0, 30);
                SwinGame.DrawText("Player 2 score: " + myGame.Score(1), Color.RoyalBlue, "GameFont", 0, 40);
                SwinGame.DrawCell (SwinGame.BitmapNamed ("Cards"), top.CardIndex, 521, 153);
            }
            else
            {
                SwinGame.DrawText("No card played yet...", Color.RoyalBlue, 0, 20);
            }

            SwinGame.DrawCell (SwinGame.BitmapNamed ("Cards"),52, 155, 153);
            SwinGame.RefreshScreen(60);
        }

        /// <summary>
        /// Updates the game -- it should flip the cards itself once started!
        /// </summary>
        private static void UpdateGame(Snap myGame)
        {
            myGame.Update();
        }

        public static void Main()
        {
            SwinGame.OpenGraphicsWindow("Snap!", 800, 600);
            LoadResources();

            while (false == SwinGame.WindowCloseRequested())
            {
                SwinGame.ProcessEvents();
                SwinGame.ClearScreen(Color.White);

                if (SwinGame.KeyTyped(KeyCode.vk_SPACE))
                {
                    _testCard = Card.RandomCard();
                }

                if (SwinGame.KeyTyped(KeyCode.vk_f))
                {
                    _testCard.TurnOver();
                }

                SwinGame.DrawText("Card generated was: " + _testCard.ToString(), Color.RoyalBlue, 0, 20);
                SwinGame.DrawCell(SwinGame.BitmapNamed("Cards"), _testCard.CardIndex, 160, 50);

                SwinGame.DrawFramerate(0, 0);
                SwinGame.RefreshScreen(60);
            }
        }
    }
}
