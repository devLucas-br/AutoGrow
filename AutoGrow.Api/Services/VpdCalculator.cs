namespace AutoGrow.Api.Services;

public static class VpdCalculator
{
    // VPD do ar em kPa (equação de Tetens)
    public static double Calcular(double temp, double umid)
    {
        double pressaoSaturacao = 0.61078 * Math.Exp(17.27 * temp / (temp + 237.3));
        return pressaoSaturacao * (1 - umid / 100.0);
    }
}