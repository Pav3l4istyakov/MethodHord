namespace MethodHord
{
    internal class Program
    {

        static double Logarifms(double x)
        {
            return Math.Log(x) - Math.Cos(x);
        }

        static double Proizvodnaya(double x)
        {
            return 1.0 / x + Math.Sin(x);
        }


        static void Main(string[] args)
        {
            double Start = 0.5;

            double End = 3.0;

            double h = 0.1;

            double LeftSide = 0;

            double RightSide = 0;

            double Epsilon = 0.00001;

            bool Found = false;
            for (double x = Start; x < End; x += h)
            {
                if (Logarifms(x) * Logarifms(x + h) < 0)
                {
                    LeftSide = x;
                    RightSide = x + h;
                    Found = true;
                    break;
                }
            }

            if (!Found)
            {
                return;
            }

            double MediumSide = 0;

            for (int i = 1; i <= 3; i++)
            {
                MediumSide = (LeftSide + RightSide) / 2;

                if (Logarifms(LeftSide) * Logarifms(MediumSide) < 0)
                {
                    RightSide = MediumSide;
                }
                else
                {
                    LeftSide = MediumSide;
                }
            }

            MediumSide = (LeftSide + RightSide) / 2;
            double x0 = MediumSide;

            double X = x0;
            int Iter = 0;

            while (true)
            {
                double ProizvCount = Proizvodnaya(X);

                if (Math.Abs(ProizvCount) < 1e-10)
                {
                    return;
                }

                double NewX = X - Logarifms(X) / ProizvCount;
                Iter++;

                if (Math.Abs(NewX - X) < Epsilon)
                {
                    X = NewX;
                    break;
                }

                X = NewX;
            }
        





        }
    }
}

