namespace CP3_3year
{
    internal class Figure
    {
        protected (double X, double Y) _center;

        public Figure(double x, double y) 
        {
            _center.X = x;
            _center.Y = y;
        }

        public virtual (double X, double Y) MinPoint => _center;
        public virtual (double X, double Y) MaxPoint => _center;
    }
}
