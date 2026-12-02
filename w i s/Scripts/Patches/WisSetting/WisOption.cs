
namespace wis
{
    
    public class WisOption
    {
        public int Value { get; private set; }
        public int Min { get; }
        public int Max { get; }

        public WisOption(int defaultValue, int min, int max)
        {
            Value = defaultValue;
            Min = min;
            Max = max;
        }

        public void Increase()
        {
            if (Value < Max)
                Value++;
        }

        public void Decrease()
        {
            if (Value > Min)
                Value--;
        }
    }
}
