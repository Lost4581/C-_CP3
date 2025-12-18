namespace CP3_3year
{
    internal class Rectangle<TWidth, THeight> : Figure
    {
        private TWidth _width;
        private THeight _height;

        public override (double X, double Y) MinPoint => (_center.X - Convert.ToDouble(_width) / 2,
                                                          _center.Y - Convert.ToDouble(_height) / 2);
        public override (double X, double Y) MaxPoint => (_center.X + Convert.ToDouble(_width) / 2,
                                                          _center.Y + Convert.ToDouble(_height) / 2);

        public Rectangle(double x, double y, TWidth width, THeight height) : base(x, y)
        {
            _width = width;
            _height = height;
        }
    }
}
