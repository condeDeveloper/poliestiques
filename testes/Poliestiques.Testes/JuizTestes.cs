using Conde.Poliestiques;

namespace Conde.Poliestiques.Testes;

public class JuizTestes
{
    [Fact]
    public void Crescimento_ingenuo_e_Redelmeier_concordam_ate_8()
    {
        Assert.Equal(Juiz.Fixos(8), Redelmeier.Conta(8));
    }

    [Fact]
    public void Redelmeier_bate_com_a_A096267_ate_10()
    {
        Assert.Equal(Oeis.Fixos.Take(11), Redelmeier.Conta(10));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(8)]
    [InlineData(10)]
    public void Caminhos_sao_metade_dos_autoevitantes(int n)
    {
        Assert.Equal(Oeis.Autoevitantes[n] / 2, Medidas.Mede(n).Caminhos);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(8)]
    [InlineData(10)]
    public void Ciclos_sao_os_poligonos_autoevitantes(int n)
    {
        Assert.Equal(Oeis.Poligonos[n / 2], Medidas.Mede(n).Ciclos);
    }

    [Fact]
    public void As_duas_origens_entram_na_conta()
    {
        // a forma cuja menor celula e vertical so aparece na rodada com origem vertical;
        // sem ela, n = 1 daria 1 em vez de 2
        Assert.Equal(2, Redelmeier.Conta(1)[1]);
        Assert.Equal(6, Redelmeier.Conta(2)[2]);
    }
}
