using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D3
{
    internal class Pictures
    {
        #region Attributes

        Shapes[] shp; // agrigation relation ? picture has shapes and objects outside this class

        #endregion

        #region Constructors
        public Pictures( Shapes[] _shp)
        {
            shp = _shp;
        }

        #endregion

        #region Methods
        public void DisplayAllShapsArea()
        {
            decimal TotalArea = 0;
            for (int i=0; i < shp.Length; i++)
            {
                TotalArea += shp[i].CalcArea();
            }
            Console.WriteLine($"The total Shaps Area is : {TotalArea}");
        }

        #endregion
    }
}
