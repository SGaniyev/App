namespace ConsoleApp3
{
    class TENGLAMA : KOMPLEKS
    {
        public TENGLAMA(double r, double i) : base(r, i) { }

        public void Kvadrat(out KOMPLEKS x1, out KOMPLEKS x2)
        {
            x1 = new KOMPLEKS(real, imag);
            x2 = new KOMPLEKS(real, -imag);
        }
    }
}