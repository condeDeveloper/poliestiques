using Conde.Poliestiques;

namespace Conde.Poliestiques.Testes;

/// <summary>Todo numero do README esta preso aqui. Os valores sairam do medidor.</summary>
public class MedidasTestes
{
    // n, fixos, livres, de um lado
    [Theory]
    [InlineData(1, 2, 1, 1)]
    [InlineData(2, 6, 2, 2)]
    [InlineData(3, 22, 5, 7)]
    [InlineData(4, 88, 16, 25)]
    [InlineData(5, 372, 55, 99)]
    [InlineData(6, 1628, 222, 416)]
    [InlineData(7, 7312, 950, 1854)]
    [InlineData(8, 33466, 4265, 8411)]
    [InlineData(9, 155446, 19591, 38980)]
    [InlineData(10, 730534, 91678, 182829)]
    public void Fixos_livres_e_de_um_lado(int n, long fixos, long livres, long umLado)
    {
        var l = Medidas.Mede(n);
        Assert.Equal((fixos, livres, umLado), (l.Fixos, l.Livres, l.UmLado));
        Assert.Equal(Oeis.Fixos[n], l.Fixos);
        Assert.Equal(Oeis.Livres[n], l.Livres);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(7)]
    [InlineData(10)]
    public void Sem_vertice_de_grau_2_bate_com_as_tres_da_OEIS(int n)
    {
        var l = Medidas.Mede(n);
        Assert.Equal(Oeis.SemGrau2Fixos[n], l.SemGrau2Fixos);
        Assert.Equal(Oeis.SemGrau2Livres[n], l.SemGrau2Livres);
        Assert.Equal(Oeis.SemGrau2UmLado[n], l.SemGrau2UmLado);
    }

    [Fact]
    public void Os_lacos_com_10_palitos()
    {
        var l = Medidas.Mede(10);
        Assert.Equal(new long[] { 672_390, 56_692, 1_446, 6 }, l.PorLacos.Take(4));
        Assert.All(l.PorLacos.Skip(4), x => Assert.Equal(0, x));
    }

    [Theory]
    [InlineData(4, 1)]
    [InlineData(7, 2)]
    [InlineData(10, 3)]
    public void O_primeiro_tamanho_com_k_lacos(int n, int lacos)
    {
        Assert.True(Medidas.Mede(n).PorLacos[lacos] > 0);
        Assert.Equal(0, Medidas.Mede(n - 1).PorLacos[lacos]);
    }

    [Fact]
    [Trait("Category", "Pesado")]
    public void Onze_e_doze_palitos()
    {
        var l11 = Medidas.Mede(11);
        Assert.Equal((3_466_170L, 434_005L, 867_096L), (l11.Fixos, l11.Livres, l11.UmLado));
        Assert.Equal((60_146L, 0L), (l11.Caminhos, l11.Ciclos));
        Assert.Equal((2_378L, 310L, 601L), (l11.SemGrau2Fixos, l11.SemGrau2Livres, l11.SemGrau2UmLado));
        Assert.Equal(new long[] { 3_150_362, 305_796, 9_928, 84 }, l11.PorLacos.Take(4));
        Assert.Equal((432_545L, 1_445L, 15L, 0L), (l11.LivresPorSimetria[1], l11.LivresPorSimetria[2], l11.LivresPorSimetria[4], l11.LivresPorSimetria[8]));

        var l12 = Medidas.Mede(12);
        Assert.Equal((16_576_874L, 2_073_783L, 4_145_168L), (l12.Fixos, l12.Livres, l12.UmLado));
        Assert.Equal(Oeis.Fixos[12], l12.Fixos);
        Assert.Equal(Oeis.Livres[12], l12.Livres);
        Assert.Equal((Oeis.Autoevitantes[12] / 2, Oeis.Poligonos[6]), (l12.Caminhos, l12.Ciclos));
        Assert.Equal((162_466L, 124L), (l12.Caminhos, l12.Ciclos));
        Assert.Equal((4_459L, 577L, 1_128L), (l12.SemGrau2Fixos, l12.SemGrau2Livres, l12.SemGrau2UmLado));
        Assert.Equal(new long[] { 14_877_317, 1_634_304, 64_392, 860, 1 }, l12.PorLacos.Take(5));
        Assert.Equal((2_070_468L, 3_253L, 56L, 6L), (l12.LivresPorSimetria[1], l12.LivresPorSimetria[2], l12.LivresPorSimetria[4], l12.LivresPorSimetria[8]));
        Assert.Equal(2_398, 2 * l12.Livres - l12.UmLado);   // livres iguais ao proprio espelho
    }

    [Fact]
    public void Simetria_total_so_aparece_em_4_e_8_ate_10()
    {
        var com8 = Enumerable.Range(1, 10).Where(n => Medidas.Mede(n).LivresPorSimetria[8] > 0);
        Assert.Equal(new[] { 4, 8 }, com8);
    }

    // n, livres com estabilizador 1, 2, 4 e 8
    [Theory]
    [InlineData(4, 8, 5, 1, 2)]
    [InlineData(5, 39, 14, 2, 0)]
    [InlineData(8, 4109, 142, 12, 2)]
    [InlineData(9, 19274, 310, 7, 0)]
    [InlineData(10, 90965, 694, 19, 0)]
    public void As_simetrias_dos_livres(int n, long s1, long s2, long s4, long s8)
    {
        var s = Medidas.Mede(n).LivresPorSimetria;
        Assert.Equal((s1, s2, s4, s8), (s[1], s[2], s[4], s[8]));
    }
}
