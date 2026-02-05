using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace D3
{
    internal class Circles : Shapes
    {
        #region Attributes
        private decimal radius;
        #endregion

        #region Constructors
        public Circles(decimal rad)
        {
            radius = rad;
        }
        #endregion

        #region Methods
        public override decimal CalcArea()
        {
            return ((22/7m)*(radius*radius));
        }
        #endregion
    }
}
