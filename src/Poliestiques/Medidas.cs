namespace Conde.Poliestiques;

/// <summary>Tudo que o README afirma sai daqui, e o MedidasTestes prende.</summary>
public static class Medidas
{
    public record Linha(int N, long Fixos, long Livres, long UmLado,
                        long Caminhos, long Ciclos,
                        long SemGrau2Fixos, long SemGrau2Livres, long SemGrau2UmLado,
                        long[] PorLacos, long[] LivresPorSimetria, long Arvores);

    static readonly Dictionary<int, Linha> _cache = new();

    /// <summary>
    /// Uma passada de Redelmeier com n palitos, medindo cada forma fixa. Livres e de um lado
    /// saem por Burnside: soma do estabilizador / 8 (ou das rotacoes / 4). LivresPorSimetria[s]
    /// = quantas formas livres tem estabilizador de tamanho s (1, 2, 4 ou 8).
    /// </summary>
    public static Linha Mede(int n)
    {
        lock (_cache)
            if (_cache.TryGetValue(n, out var l)) return l;
        long somaEst = 0, somaRot = 0, caminhos = 0, ciclos = 0, arv = 0;
        long sg2 = 0, sg2Est = 0, sg2Rot = 0;
        var porLacos = new long[n + 1];
        var fixosPorEst = new long[9];
        var fixos = Redelmeier.Conta(n, (forma, k) =>
        {
            var c = Redelmeier.Decodifica(forma, k, n);
            var (est, rot) = Forma.Estabilizador(c);
            var (_, graus, lacos) = Forma.Grafo(c);
            somaEst += est;
            somaRot += rot;
            fixosPorEst[est]++;
            porLacos[lacos]++;
            if (lacos == 0) arv++;
            if (lacos == 0 && graus[3] == 0 && graus[4] == 0) caminhos++;
            if (graus[1] == 0 && graus[3] == 0 && graus[4] == 0) ciclos++;
            if (graus[2] == 0) { sg2++; sg2Est += est; sg2Rot += rot; }
        });
        var porSim = new long[9];
        foreach (int s in new[] { 1, 2, 4, 8 }) porSim[s] = fixosPorEst[s] * s / 8;
        var linha = new Linha(n, fixos[n], somaEst / 8, somaRot / 4, caminhos, ciclos,
                              sg2, sg2Est / 8, sg2Rot / 4, porLacos, porSim, arv);
        lock (_cache) _cache[n] = linha;
        return linha;
    }
}
