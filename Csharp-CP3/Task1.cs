namespace CP3_3year
{
    internal class Task1
    {
        private List<object> objectsList = new List<object>();

        public void FillList(int listLength) 
        {
            Random rnd = new Random();

            for (int i = 0; i < 10; i++)
            {
                if (rnd.Next(2) == 0)
                    objectsList.Add(rnd.Next(1, 100));

                else
                    objectsList.Add((float)(rnd.NextDouble() * 100));
            }
        }

        public float CalculateSum()
        {
            float sum = 0.0f;

            foreach (var item in objectsList)
            {
                if (item is int intValue)
                    sum += intValue;

                else if (item is float floatValue)
                    sum += floatValue;
            }

            return sum;
        }
    }
}
