using System;

namespace ConsoleApp3
{
    interface IComplex
    {
        KOMPLEKS Add(KOMPLEKS a);
        KOMPLEKS Sub(KOMPLEKS a);
        KOMPLEKS Mul(KOMPLEKS a);
        KOMPLEKS Div(KOMPLEKS a);
    }

    abstract class ComplexBase
    {
        protected double real;
        protected double imag;

        public abstract double GetReal();
        public abstract double GetImag();
        public abstract void SetReal(double r);
        public abstract void SetImag(double i);
    }

    class KOMPLEKS : ComplexBase, IComplex
    {
        public KOMPLEKS()
        {
            real = 0;
            imag = 0;
        }

        public KOMPLEKS(double r, double i)
        {
            real = r;
            imag = i;
        }

        public KOMPLEKS(KOMPLEKS k)
        {
            real = k.real;
            imag = k.imag;
        }

        public override double GetReal() => real;
        public override double GetImag() => imag;
        public override void SetReal(double r) => real = r;
        public override void SetImag(double i) => imag = i;

        public KOMPLEKS Add(KOMPLEKS a)
            => new KOMPLEKS(real + a.real, imag + a.imag);

        public KOMPLEKS Sub(KOMPLEKS a)
            => new KOMPLEKS(real - a.real, imag - a.imag);

        public KOMPLEKS Mul(KOMPLEKS a)
            => new KOMPLEKS(
                real * a.real - imag * a.imag,
                real * a.imag + imag * a.real
            );

        public KOMPLEKS Div(KOMPLEKS a)
        {
            double d = a.real * a.real + a.imag * a.imag;
            return new KOMPLEKS(
                (real * a.real + imag * a.imag) / d,
                (imag * a.real - real * a.imag) / d
            );
        }

        ~KOMPLEKS() { }

        public override string ToString()
        {
            return $"{real} {(imag >= 0 ? "+" : "-")} {Math.Abs(imag)}i";
        }
    }
}