namespace CP3_3year
{
    internal class Circle<T> : Figure
    {
        public T Radius { get; private set; }
        public double Area => Math.PI * Math.Pow(Convert.ToDouble(Radius), 2);
        public override (double X, double Y) MinPoint => (_center.X - Convert.ToDouble(Radius), _center.Y - Convert.ToDouble(Radius));
        public override (double X, double Y) MaxPoint => (_center.X + Convert.ToDouble(Radius), _center.Y + Convert.ToDouble(Radius));

        public Circle(double x, double y, T radius) : base(x, y) => Radius = radius;

        public void SetRadius<TNew>(TNew newRadius)
        {
            Radius = (T)Convert.ChangeType(newRadius, typeof(T));
        }
    }
}

