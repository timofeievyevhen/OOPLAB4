using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace LAB4
{
    class MyFrac : IMyNumber<MyFrac>, IComparable<MyFrac>
    {
        private BigInteger nom;
        private BigInteger denom;

        public MyFrac(BigInteger nom, BigInteger denom)
        {
            if (denom == 0)
            {
                throw new DivideByZeroException("Знаменник дробу не може дорівнювати нулю");
            }

            if (denom < 0)
            {
                nom = -nom;
                denom = -denom;
            }

            BigInteger gcd = BigInteger.GreatestCommonDivisor(nom, denom);
            this.nom = nom / gcd;
            this.denom = denom / gcd;
        }

        public MyFrac(int nom, int denom)
        {
            this.nom = nom;
            this.denom = denom;
        }

        public MyFrac(BigInteger number)
        {
            this.nom = nom;
            this.denom = 1;
        }

        public MyFrac Add(MyFrac that)
        {
            return new MyFrac(this.nom * that.denom + this.denom * that.nom, this.denom * that.denom);
        }

        public MyFrac Subtract(MyFrac that)
        {
            return new MyFrac(this.nom * that.denom - this.denom * that.nom, this.denom * that.denom);
        }

        public MyFrac Multiply(MyFrac that)
        {
            return new MyFrac(this.nom * that.nom, this.denom * that.denom);
        }

        public MyFrac Divide(MyFrac that)
        {
            if (that.nom == 0)
            {
                throw new DivideByZeroException("Ділення дробу на нуль");
            }  
            return new MyFrac(this.nom * that.denom, this.denom * that.nom);
        }

        public int CompareTo(MyFrac that)
        {
            if (that == null)
            {
                return 1;
            }

            BigInteger left = this.nom * that.denom;
            BigInteger right = that.nom * this.denom;
            return left.CompareTo(right);
        }

        public override String ToString()
        {
            if (denom == 1)
            {
                return nom.ToString();
            }

            return nom + "/" + denom;
        }
    }
}
