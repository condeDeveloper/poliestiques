namespace Conde.Poliestiques;

/// <summary>
/// O juiz cresce os poliestiques do jeito burro: pega cada forma de tamanho k, gruda um palito
/// vizinho em todo lugar possivel, normaliza e joga num conjunto. Guarda TODAS as formas, entao
/// so alcanca tamanhos pequenos, mas nao tem ordem, origem nem regra de "depois".
/// Usa as pontas de cada palito em coordenadas inteiras comuns, nao o ponto medio.
/// </summary>
public static class Juiz
{
    // um palito e o par ordenado das pontas ((x1,y1),(x2,y2)), com a menor primeiro
    static ((int, int), (int, int)) Palito((int, int) p, (int, int) q) =>
        p.CompareTo(q) < 0 ? (p, q) : (q, p);

    static string Chave(IEnumerable<((int x, int y) p, (int x, int y) q)> palitos)
    {
        var l = palitos.ToList();
        int mx = l.Min(s => Math.Min(s.p.x, s.q.x)), my = l.Min(s => Math.Min(s.p.y, s.q.y));
        return string.Join(";", l.Select(s => $"{s.p.x - mx},{s.p.y - my},{s.q.x - mx},{s.q.y - my}").OrderBy(x => x, StringComparer.Ordinal));
    }

    /// <summary>Quantos poliestiques fixos de cada tamanho, de 1 a n.</summary>
    public static long[] Fixos(int n)
    {
        var saida = new long[n + 1];
        var atual = new Dictionary<string, List<((int, int), (int, int))>>
        {
            [Chave(new[] { ((0, 0), (1, 0)) })] = new() { ((0, 0), (1, 0)) },
            [Chave(new[] { ((0, 0), (0, 1)) })] = new() { ((0, 0), (0, 1)) },
        };
        saida[1] = atual.Count;
        for (int k = 2; k <= n; k++)
        {
            var prox = new Dictionary<string, List<((int, int), (int, int))>>();
            foreach (var forma in atual.Values)
            {
                var tem = new HashSet<((int, int), (int, int))>(forma);
                var pontas = forma.SelectMany(s => new[] { s.Item1, s.Item2 }).Distinct();
                foreach (var (x, y) in pontas)
                    foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                    {
                        var novo = Palito((x, y), (x + dx, y + dy));
                        if (tem.Contains(novo)) continue;
                        var maior = new List<((int, int), (int, int))>(forma) { novo };
                        prox.TryAdd(Chave(maior), maior);
                    }
            }
            atual = prox;
            saida[k] = atual.Count;
        }
        return saida;
    }
}
