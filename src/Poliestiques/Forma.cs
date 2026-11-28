namespace Conde.Poliestiques;

/// <summary>O que se mede de UM poliestique: grafo (pontas e graus) e simetrias.</summary>
public static class Forma
{
    /// <summary>As 8 simetrias do quadrado, sobre o ponto medio (a, b). A 0 e a identidade; 0..3 sao rotacoes.</summary>
    public static (int, int) Aplica(int g, int a, int b) => g switch
    {
        0 => (a, b),
        1 => (-b, a),
        2 => (-a, -b),
        3 => (b, -a),
        4 => (-a, b),
        5 => (b, a),
        6 => (a, -b),
        _ => (-b, -a),
    };

    /// <summary>
    /// Forma canonica a menos de translacao: desloca pelo menor a e o menor b arredondados
    /// para PAR (translacao da grade anda de 2 em 2 nestas coordenadas) e ordena.
    /// </summary>
    public static long[] Normal(IEnumerable<(int a, int b)> celulas)
    {
        var l = celulas.ToArray();
        int ma = l.Min(c => c.a), mb = l.Min(c => c.b);
        ma = (int)Math.Floor(ma / 2.0) * 2;
        mb = (int)Math.Floor(mb / 2.0) * 2;
        var r = l.Select(c => (long)(c.b - mb) * 1024 + (c.a - ma)).ToArray();
        Array.Sort(r);
        return r;
    }

    /// <summary>Quantas das 8 simetrias levam a forma nela mesma (o estabilizador), e quantas das 4 rotacoes.</summary>
    public static (int todas, int rotacoes) Estabilizador((int a, int b)[] celulas)
    {
        var base0 = Normal(celulas);
        int todas = 1, rot = 1;
        for (int g = 1; g < 8; g++)
        {
            if (Normal(celulas.Select(c => Aplica(g, c.a, c.b))).AsSpan().SequenceEqual(base0))
            {
                todas++;
                if (g < 4) rot++;
            }
        }
        return (todas, rot);
    }

    /// <summary>Numero de pontas (vertices), quantas de cada grau (1 a 4) e o numero de lacos (arestas - vertices + 1).</summary>
    public static (int vertices, int[] graus, int lacos) Grafo((int a, int b)[] celulas)
    {
        var grau = new Dictionary<(int, int), int>();
        foreach (var (a, b) in celulas)
        {
            var (p, q) = Celula.Pontas(a, b);
            grau[p] = grau.GetValueOrDefault(p) + 1;
            grau[q] = grau.GetValueOrDefault(q) + 1;
        }
        var g = new int[5];
        foreach (var d in grau.Values) g[d]++;
        return (grau.Count, g, celulas.Length - grau.Count + 1);
    }
}
