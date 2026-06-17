using CarteraMineraSistema.App;
using Xunit;

namespace CarteraMineraSistema.Tests
{
    public class CalculadoraInversionTests
    {
        private readonly CalculadoraInversion _calculadora = new CalculadoraInversion();

        [Fact]
        public void CalcularVariacionPorcentual_DatosLectura_Retorna2_7Porciento()
        {
            double montoAnterior = 53130;
            double montoActual = 54556;

            double resultado = _calculadora.CalcularVariacionPorcentual(montoAnterior, montoActual);

            Assert.Equal(2.68, resultado, 1); // aprox 2.7%, tolerancia de 1 decimal
        }

        [Fact]
        public void CalcularIncrementoUSD_DatosLectura_Retorna1426Millones()
        {
            double resultado = _calculadora.CalcularIncrementoUSD(53130, 54556);
            Assert.Equal(1426, resultado);
        }

        [Fact]
        public void SumarProyectosNuevos_SeisProyectos_Retorna3794Millones()
        {
            double[] proyectos = { 1753, 598, 500, 431, 345, 167 };
            double resultado = _calculadora.SumarProyectosNuevos(proyectos);
            Assert.Equal(3794, resultado);
        }

        [Fact]
        public void CalcularVariacionPorcentual_MontoAnteriorCero_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() =>
                _calculadora.CalcularVariacionPorcentual(0, 1000));
        }
    }
}