using Conde.Poliestiques;

namespace Conde.Poliestiques.Testes;

public class FormaTestes
{
    [Fact]
    public void Cada_palito_toca_seis_outros_e_e_vizinho_deles_de_volta()
    {
        foreach (var (a, b) in new[] { (1, 0), (0, 1), (3, 4), (-2, 5) })
        {
            var v = Celula.Vizinhos(a, b).ToList();
            Assert.Equal(6, v.Distinct().Count());
            foreach (var (va, vb) in v) Assert.Contains((a, b), Celula.Vizinhos(va, vb));
        }
    }

    [Fact]
    public void O_quadrado_de_quatro_palitos_tem_as_8_simetrias_e_um_laco()
    {
        (int, int)[] quadrado = { (1, 0), (0, 1), (2, 1), (1, 2) };
        Assert.Equal((8, 4), Forma.Estabilizador(quadrado));
        var (v, graus, lacos) = Forma.Grafo(quadrado);
        Assert.Equal(4, v);
        Assert.Equal(4, graus[2]);
        Assert.Equal(1, lacos);
    }

    [Fact]
    public void O_L_de_dois_palitos_so_tem_um_espelho()
    {
        (int, int)[] ele = { (1, 0), (0, 1) };
        Assert.Equal((2, 1), Forma.Estabilizador(ele));
    }

    [Fact]
    public void A_cruz_tem_um_vertice_de_grau_4()
    {
        (int, int)[] cruz = { (1, 2), (3, 2), (2, 1), (2, 3) };
        var (v, graus, lacos) = Forma.Grafo(cruz);
        Assert.Equal(5, v);
        Assert.Equal(1, graus[4]);
        Assert.Equal(4, graus[1]);
        Assert.Equal(0, lacos);
    }

    [Fact]
    public void A_normal_ignora_translacao_e_nao_confunde_horizontal_com_vertical()
    {
        Assert.Equal(Forma.Normal(new[] { (1, 0), (3, 0) }), Forma.Normal(new[] { (5, 4), (7, 4) }));
        Assert.NotEqual(Forma.Normal(new[] { (1, 0) }), Forma.Normal(new[] { (0, 1) }));
    }
}
