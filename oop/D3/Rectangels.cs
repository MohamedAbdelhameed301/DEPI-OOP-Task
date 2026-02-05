using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D3
{
    internal class Rectangels :Shapes
    {

        #region Constructors
        public Rectangels(decimal h , decimal w):base(h,w) { 
            Height = h;
            Width = w;
        }
        #endregion

        #region Methods

        public override decimal CalcArea()
        {
            return Height * Width;
        }

        #endregion
    }
}
