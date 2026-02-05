using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D3
{
    internal class Squares : Rectangels
    {
        #region Constructors
        public Squares(decimal side):base (side,side)
        {
            Height = Width = side;
        }
        #endregion

        #region Methods
        public override decimal CalcArea()
        {
            return Height*Height;
        }

        #endregion
    }
}
