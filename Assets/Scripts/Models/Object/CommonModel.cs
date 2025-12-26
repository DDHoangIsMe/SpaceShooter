
using System.Collections.Generic;

namespace SpaceShooter.Model
{
    
    //Block    
    public class ModelBlocks
    {
        public int Width;
        public int Height;
        public ModelBlockForm[] Format;
    }

    public class ModelBlockForm
    {
        public int Idx;
        public bool[] Shape;
    }

    public class ModelTargetsData
    {
        public int Level;
        public int Step;
        public int Grass = 0;
        public int Ice = 0;
        public ModelTarget[] Targets;
    }

    //Playfab
    public class ModelTarget
    {
        public int Type;
        public int Quantity;
    }
}