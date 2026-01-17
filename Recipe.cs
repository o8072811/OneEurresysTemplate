using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneEuresysTemplate
{
    [Serializable]
    public class ProStats
    {
      public int TotalCount, OKCount, NGCount;
    }
    public class IDCompare
    {
      public bool Checked = true;
    }
    public class Chipping
    {
        public bool Enable = false;
        public double DefectArea = 40;
        public bool[] chkCornerChipEnable;
        public double[] MaxCornerArea;

        public Chipping()
        {
            MaxCornerArea = new double[4] { 10.0, 10.0, 10.0, 10.0 };
            chkCornerChipEnable = new bool[4] { true, false, false, true };
        }
   }

    [Serializable]
    public class Bali
    {
        public bool Enable { get; set; } = false;
        public double DefectArea { get; set; } = 40;
    }

    [Serializable]
    public class General
    {
        public bool IsLightBackground { get; set; } = true;
        public double PixelSize { get; set; } = 1.0;
        public double EdgeInspRange { get; set; } = 10700;
        public bool IsFlipColumn { get; set; } = true;
        public bool IsFlipRow { get; set; } = true;
        public bool IsCommunicate { get; set; } = false;
    }
    [Serializable]
    public class Recipe
    {
        public ProStats ProStats { get; private set; } = new ProStats();
        public IDCompare IDCompare { get; private set; } = new IDCompare();
        public Chipping Chipping { get; private set; } = new Chipping();
        public Bali Bali { get; private set; } = new Bali();
        public General General { get; private set; } = new General();

        public void Create()
        {
            ProStats = new ProStats();
            IDCompare = new IDCompare();
            Chipping = new Chipping();
            Bali = new Bali();
            General = new General();
        }

        public static Recipe Load(string fileName)
        {
            Recipe rcp = Utilities.JsonDeserialize<Recipe>(fileName);
            return rcp;
        }

        public void Save(string fileName)
        {
            Utilities.JsonSerialize(fileName, this);
        }
    }
}