namespace SimplexMethodApp.Models
{
    public readonly struct Fraction : IComparable<Fraction>
    {
        public long Numerator { get; }
        private readonly long _denominator;
        public long Denominator => _denominator == 0 ? 1 : _denominator;
        public bool IsZero => Numerator == 0;
        public bool IsNegative => Numerator < 0;
        public bool IsPositive => Numerator > 0;

        public static readonly Fraction Zero = new(0, 1);
        public static readonly Fraction One = new(1, 1);

        public Fraction(long numerator, long denominator = 1)
        {
            if (denominator == 0)
                throw new DivideByZeroException("Знаменник не може бути нулем");

            if (denominator < 0) { numerator = -numerator; denominator = -denominator; }

            long gcd = Gcd(Math.Abs(numerator), denominator);
            Numerator = numerator / gcd;
            _denominator = denominator / gcd;
        }

        public static Fraction operator +(Fraction a, Fraction b)
            => new(a.Numerator * b.Denominator + b.Numerator * a.Denominator,
               a.Denominator * b.Denominator);
        public static Fraction operator -(Fraction a, Fraction b)
            => new(a.Numerator * b.Denominator - b.Numerator * a.Denominator,
                   a.Denominator * b.Denominator);
        public static Fraction operator *(Fraction a, Fraction b)
            => new(a.Numerator * b.Numerator, a.Denominator * b.Denominator);
        public static Fraction operator /(Fraction a, Fraction b)
            => new(a.Numerator * b.Denominator, a.Denominator * b.Numerator);
        public static Fraction operator -(Fraction a)
            => new(-a.Numerator, a.Denominator);
        public static bool operator ==(Fraction a, Fraction b)
            => a.Numerator == b.Numerator && a.Denominator == b.Denominator;
        public static bool operator !=(Fraction a, Fraction b) => !(a == b);
        public static bool operator <(Fraction a, Fraction b)
            => a.Numerator * b.Denominator < b.Numerator * a.Denominator;
        public static bool operator >(Fraction a, Fraction b) => b < a;
        public static bool operator <=(Fraction a, Fraction b) => !(a > b);
        public static bool operator >=(Fraction a, Fraction b) => !(a < b);

        public static implicit operator Fraction(int value) => new(value);
        public static implicit operator Fraction(long value) => new(value);

        public double ToDouble() => (double)Numerator / Denominator;

        public static bool TryParse(string input, out Fraction result)
        {
            result = Zero;
            if (string.IsNullOrWhiteSpace(input)) return false;

            input = input.Trim().Replace(',', '.');

            int slashIndex = input.IndexOf('/');
            if (slashIndex > 0)
            {
                if (long.TryParse(input[..slashIndex], out long num) &&
                    long.TryParse(input[(slashIndex + 1)..], out long den) &&
                    num != long.MinValue && den != long.MinValue && den != 0)
                {
                    result = new Fraction(num, den);
                    return true;
                }
                return false;
            }

            if (!decimal.TryParse(input,
                    System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var value))
                return false;

            // Shift the decimal point until the numerator is integral.
            long denominator = 1;
            while (value != decimal.Truncate(value))
            {
                if (denominator > long.MaxValue / 10 || Math.Abs(value) > long.MaxValue / 10m)
                    return false;

                value *= 10;
                denominator *= 10;
            }

            if (Math.Abs(value) > long.MaxValue) return false;
            result = new Fraction((long)value, denominator);
            return true;
        }

        public int CompareTo(Fraction other) => (this < other) ? -1 : (this > other) ? 1 : 0;

        public override bool Equals(object? obj) => obj is Fraction f && this == f;

        public override int GetHashCode() => HashCode.Combine(Numerator, Denominator);

        public override string ToString()
        {
            if (Denominator == 1) return Numerator.ToString();
            return $"{Numerator}/{Denominator}";
        }

        private static long Gcd(long a, long b)
        {
            while (b != 0) { long t = b; b = a % b; a = t; }
            return a == 0 ? 1 : a;
        }
    }
}
