namespace CP3_3year
{
    internal class Task3<T>
    {
        public T Value { get; private set; }

        public Task3(T value)
        {
            Value = value;
        }

        public void Reset() => Value = default(T);
    }
}
