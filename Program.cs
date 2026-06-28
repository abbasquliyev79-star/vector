namespace vector
{

    class Vector
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public Vector(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public static Vector operator +(Vector a, Vector b)
        {
            return new Vector(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        public static Vector operator -(Vector a, Vector b)
        {
            return new Vector(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        public static double operator *(Vector a, Vector b)
        {
            return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
        }

        public static Vector operator /(Vector a, double n)
        {
            return new Vector(a.X / n, a.Y / n, a.Z / n);
        }

        public static bool operator >(Vector a, Vector b)
        {
            return a.Length() > b.Length();
        }

        public static bool operator <(Vector a, Vector b)
        {
            return a.Length() < b.Length();
        }

        public static bool operator >=(Vector a, Vector b)
        {
            return a.Length() >= b.Length();
        }

        public static bool operator <=(Vector a, Vector b)
        {
            return a.Length() <= b.Length();
        }

        public static bool operator ==(Vector a, Vector b)
        {
            return a.X == b.X && a.Y == b.Y && a.Z == b.Z;
        }

        public static bool operator !=(Vector a, Vector b)
        {
            return !(a == b);
        }

        public double Length()
        {
            return Math.Sqrt(X * X + Y * Y + Z * Z);
        }

        public override string ToString()
        {
            return $"({X}, {Y}, {Z})";
        }

        public override bool Equals(object obj)
        {
            if (obj is Vector v)
            {
                return this == v;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z);
        }
    }

    class Program
    {
        static void Main()
        {
            Vector v1 = new Vector(2, 3, 4);
            Vector v2 = new Vector(1, 5, 2);

            Console.WriteLine("v1 = " + v1);
            Console.WriteLine("v2 = " + v2);

            Console.WriteLine();

            Console.WriteLine("Toplama: " + (v1 + v2));
            Console.WriteLine("Cixma: " + (v1 - v2));
            Console.WriteLine("Skalyar vurma: " + (v1 * v2));
            Console.WriteLine("Bolme: " + (v1 / 2));

            Console.WriteLine();

            Console.WriteLine("v1 > v2 : " + (v1 > v2));
            Console.WriteLine("v1 < v2 : " + (v1 < v2));
            Console.WriteLine("v1 >= v2 : " + (v1 >= v2));
            Console.WriteLine("v1 <= v2 : " + (v1 <= v2));
            Console.WriteLine("v1 == v2 : " + (v1 == v2));
            Console.WriteLine("v1 != v2 : " + (v1 != v2));

            Console.WriteLine();

            Console.WriteLine(v1.Equals(v2));
            Console.WriteLine(v1.ToString());
        }
    }
}