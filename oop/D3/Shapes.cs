using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D3
{
    internal abstract class Shapes
    {
        #region Attributies
        protected decimal Height;
        protected decimal Width;
        #endregion

        #region Constructors
        protected Shapes()// for circle ctor
        {
            
        }
        public Shapes(decimal _height , decimal _width)
        {
            Height = _height;
            Width = _width;
        }

        #endregion

        #region Methods
        public abstract Decimal CalcArea();

        #endregion

    }
}
