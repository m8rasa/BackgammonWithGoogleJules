using System.Collections.Generic;

namespace Backgammon.API.Models
{
    public class Board
    {
        public List<Point> Points { get; set; } = new List<Point>(24);
        public List<Checker> WhiteBar { get; set; } = new List<Checker>();
        public List<Checker> BlackBar { get; set; } = new List<Checker>();
        public List<Checker> WhiteOff { get; set; } = new List<Checker>();
        public List<Checker> BlackOff { get; set; } = new List<Checker>();

        public Board()
        {
            for (int i = 0; i < 24; i++)
            {
                Points.Add(new Point { Number = i + 1 });
            }
            SetupInitialPosition();
        }

        private void SetupInitialPosition()
        {
            // White checkers
            Points[0].Checkers.AddRange(new Checker[] { new Checker { Color = PlayerColor.White }, new Checker { Color = PlayerColor.White } });
            Points[11].Checkers.AddRange(new Checker[] { new Checker { Color = PlayerColor.White }, new Checker { Color = PlayerColor.White }, new Checker { Color = PlayerColor.White }, new Checker { Color = PlayerColor.White }, new Checker { Color = PlayerColor.White } });
            Points[16].Checkers.AddRange(new Checker[] { new Checker { Color = PlayerColor.White }, new Checker { Color = PlayerColor.White }, new Checker { Color = PlayerColor.White } });
            Points[18].Checkers.AddRange(new Checker[] { new Checker { Color = PlayerColor.White }, new Checker { Color = PlayerColor.White }, new Checker { Color = PlayerColor.White }, new Checker { Color = PlayerColor.White }, new Checker { Color = PlayerColor.White } });

            // Black checkers
            Points[5].Checkers.AddRange(new Checker[] { new Checker { Color = PlayerColor.Black }, new Checker { Color = PlayerColor.Black }, new Checker { Color = PlayerColor.Black }, new Checker { Color = PlayerColor.Black }, new Checker { Color = PlayerColor.Black } });
            Points[7].Checkers.AddRange(new Checker[] { new Checker { Color = PlayerColor.Black }, new Checker { Color = PlayerColor.Black }, new Checker { Color = PlayerColor.Black } });
            Points[12].Checkers.AddRange(new Checker[] { new Checker { Color = PlayerColor.Black }, new Checker { Color = PlayerColor.Black }, new Checker { Color = PlayerColor.Black }, new Checker { Color = PlayerColor.Black }, new Checker { Color = PlayerColor.Black } });
            Points[23].Checkers.AddRange(new Checker[] { new Checker { Color = PlayerColor.Black }, new Checker { Color = PlayerColor.Black } });
        }
    }
}
