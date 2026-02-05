namespace D3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // create an array of shapes
            Shapes[] s = new Shapes[] {
                new Rectangels(5,3),
                new Rectangels(4,2),
                new Squares(5),
                new Squares(2),
                new Circles(5),
                new Circles(7)
            };

            // object from picture class
            Pictures pic = new Pictures(s);
            pic.DisplayAllShapsArea();



        }
    }
}
