using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Connect_4.App_Classes.Models
{
    public class Player
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Color Color { get; set; } // e.g., "Red" or "Yellow"

        public Player(int id, string name)
        {
            Id = id;
            Name = name;
            Color = id == 1 ? Color.Red : Color.Yellow;
        }
    }
}
