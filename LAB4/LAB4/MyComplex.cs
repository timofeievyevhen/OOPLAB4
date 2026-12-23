using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB4
{
    class MyComplex : IMyNumber<MyComplex>
    {
        private double real;
        private double imaginary;

        public MyComplex(double real, double imaginary)
        {
            this.real = real;
            this.imaginary = imaginary;
        }

        public MyComplex(double real)
        {
            this.real = real;
            this.imaginary = 0;
        }

        public MyComplex()
        {
            this.real = 0;
            this.imaginary = 0;
        }

        public MyComplex Add(MyComplex that)
        {
            return new MyComplex(this.real + that.real, this.imaginary + that.imaginary);
        }

        public MyComplex Subtract(MyComplex that)
        {
            return new MyComplex(this.real - that.real, this.imaginary - that.imaginary);
        }

        public MyComplex Multiply(MyComplex that)
        {
            return new MyComplex(this.real * that.real - this.imaginary * that.imaginary, this.real * that.imaginary + this.imaginary * that.real);
        }

        public MyComplex Divide(MyComplex that)
        {
            double d = that.real * that.real + that.imaginary * that.imaginary;

            if (d == 0)
            {
                throw new DivideByZeroException("Ділення комплексного числа на нуль");
            }   

            return new MyComplex((this.real * that.real + this.imaginary * that.imaginary) / d, (this.imaginary * that.real - this.real * that.imaginary) / d);
        }

        public override String ToString()
        {
            if (imaginary < 0)
            {
                return real + "-" + (-imaginary) + "i";
            }

            return real + "+" + imaginary + "i";
        }
    }
}
