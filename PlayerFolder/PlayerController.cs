using PB.MapFolder;

namespace PB.PlayerFolder
{
    internal class PlayerController
    {
        static private PlayerController instance = new PlayerController();
        static public PlayerController Instance { get { return instance; } }
        private PlayerController() { }
        public Player CurrentPlayer { get; set; }
        public void Move(Input input)
        {
            int resetX = CurrentPlayer.PosX; int resetY = CurrentPlayer.PosY;
            switch (input)
            {
                case Input.Up:      CurrentPlayer.PosY--; break;
                case Input.Down:    CurrentPlayer.PosY++; break;
                case Input.Left:    CurrentPlayer.PosX--; break;
                case Input.Right:   CurrentPlayer.PosX++; break;
            }
            if (!MapController.Instance.CheckMove(input, CurrentPlayer.PosX, CurrentPlayer.PosY))
            {
                CurrentPlayer.PosX = resetX; CurrentPlayer.PosY = resetY;
            }
        }
    }
}