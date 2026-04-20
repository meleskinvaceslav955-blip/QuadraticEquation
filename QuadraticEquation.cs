using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task1
{
    internal class QuadraticEquation
    {
        private double _a;
        private double _b;
        private double _c;

        private double A
        {
            get; set;
        }

        private double B
        {
            get; set;
        }

        private double C
        {
            get; set;
        }

        public QuadraticEquation(double a, double b, double c)
        {
            A = a;
            B = b;
            C = c;
        }
        public QuadraticEquation(double a)
        {
            A = a;
            B = 0;
            C = 0;
        }

        public static QuadraticEquation operator +(QuadraticEquation a, double t)
        {
            return new QuadraticEquation(
                a.A + t,
                a.B + t,
                a.C + t);
        }

        public static QuadraticEquation operator +(QuadraticEquation a, QuadraticEquation b)
        {
            return new QuadraticEquation(
                a.A + b.A,
                a.B + b.B,
                a.C + b.C);
        }

        public static QuadraticEquation operator ++(QuadraticEquation a)
        {
            return new QuadraticEquation(
                a.A + 1,
                a.B + 1,
                a.C + 1);
        }

        public static QuadraticEquation operator -(QuadraticEquation a, double t)
        {
            return new QuadraticEquation(
                a.A - t,
                a.B - t,
                a.C - t);
        }

        public static QuadraticEquation operator -(QuadraticEquation a, QuadraticEquation b)
        {
            return new QuadraticEquation(
                a.A - b.A,
                a.B - b.B,
                a.C - b.C);
        }

        public static QuadraticEquation operator --(QuadraticEquation a)
        {
            return new QuadraticEquation(
                a.A - 1,
                a.B - 1,
                a.C - 1);
        }

        public static QuadraticEquation operator *(QuadraticEquation a, double t)
        {
            return new QuadraticEquation(
                a.A * t,
                a.B * t,
                a.C * t);
        }

        public static QuadraticEquation operator /(QuadraticEquation a, double t)
        {
            return new QuadraticEquation(
                a.A / t,
                a.B / t,
                a.C / t);
        }

        private double Diskriminant()
        {
            return B * B - 4 * A * C;
        }

        private bool HasRoots()
        {
            if(Diskriminant() < 0) return false;
            else return true;
        }

        public (bool result, double? x1, double? x2) FindRoots()
        {
            if (A != 0)
            {
                if (Diskriminant() < 0)
                {
                    return (false, null, null);
                }
                else if (Diskriminant() > 0)
                {
                    {
                        double x1 = (-B + Math.Sqrt(Diskriminant())) / (2 * A);
                        double x2 = (-B - Math.Sqrt(Diskriminant())) / (2 * A);
                        return (true, x1, x2);
                    }
                }
                else
                {
                    double x1 = (-B) / (2 * A);
                    return (true, x1, null);
                }
            }
            else if (A == 0) {
                 if (B != 0)
                {
                    double x1 = (-C) / B;
                    return (true, x1, null);
                }
                else if ( B == 0 && C == 0) {
                    return (true, null, null);
                }
                else if (B == 0 && C != 0)
                {
                    return (false, null, null);
                }
            }
            return (false, null, null);
        }

        public static bool operator ==(QuadraticEquation a, QuadraticEquation b)
        {
            return (a.A == b.A && a.B == b.B && a.C == b.C);
        }

        public static bool operator !=(QuadraticEquation a, QuadraticEquation b)
        {
            return !(a.A == b.A && a.B == b.B && a.C == b.C);
        }

        public static bool operator true(QuadraticEquation a)
        {
            return a.HasRoots();
        }

        public static bool operator false(QuadraticEquation a)
        {
            return !a.HasRoots();
        }

        public static explicit operator double(QuadraticEquation a)
        {
            return a.A;
        }

        public static explicit operator QuadraticEquation(double a)
        {
            return new QuadraticEquation(a, 0, 0);
        }

        public string ShowQuadraticEquation()
        {
            string? result = "";

            if (A == 1)
            {
                result = "x^2";
            }
            else if (A == 0) 
            {
                result = "";
            }
            else if (A == -1)
            {
                result = "-x^2";
            }
            else if (A > 0)
            {
                result = $"{A}x^2";
            }
            else if (A < 0)
            {
                result = $"-{Math.Abs(A)}x^2";
            }

            if (B == 1)
            {
                result += " +x";
            }
            else if (B == -1)
            {
                result += " -x";
            }
            else if (B > 0)
            {
                result += $" +{B}x";
            }
            else if (B < 0)
            {
                result += $" -{Math.Abs(B)}x";
            }

            if (C > 0)
            {
                result += $" +{C}";
            }
            else if (C < 0)
            {
                result += $" -{Math.Abs(C)}";
            }
            return result;
        }
    }
}
