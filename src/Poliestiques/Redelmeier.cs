namespace Conde.Poliestiques;

/// <summary>
/// Um poliestique (polystick) e um conjunto conexo de n palitos: arestas unitarias da grade
/// quadrada, ligadas quando dividem uma ponta. Cada palito e guardado pelo seu PONTO MEDIO em
/// coordenadas dobradas: horizontal (x,y)-(x+1,y) vira (2x+1, 2y); vertical (x,y)-(x,y+1) vira
/// (2x, 2y+1). Cada palito toca 6 outros (3 em cada ponta).
///
/// O algoritmo de Redelmeier conta os poliestiques FIXOS (a menos de translacao) sem guardar
/// nenhum: cresce a partir de uma celula de origem, so com celulas "depois" dela na ordem
/// (b, a), e cada forma sai uma vez so. Como a menor celula de uma forma pode ser horizontal ou
/// vertical, roda duas vezes: origem horizontal em (1, 0) e origem vertical em (0, 1).
/// </summary>
public sealed class Redelmeier
{
    readonly int _n;
    readonly int _off, _larg;
    readonly bool[] _visto;
    readonly int[] _forma;
    readonly Action<int[], int>? _cada;
    public long[] Fixos { get; }

    Redelmeier(int n, Action<int[], int>? cada)
    {
        _n = n;
        _off = 2 * n + 4;
        _larg = 2 * _off + 1;
        _visto = new bool[_larg * (2 * n + 8)];
        _forma = new int[n];
        _cada = cada;
        Fixos = new long[n + 1];
    }

    /// <summary>
    /// Conta os fixos de 1 a n. Se <paramref name="cada"/> vier, e chamado com as chaves internas
    /// das celulas de cada forma de tamanho exatamente n (traduzir com <see cref="Decodifica"/>).
    /// </summary>
    public static long[] Conta(int n, Action<int[], int>? cada = null)
    {
        var r = new Redelmeier(n, cada);
        r.Roda(1, 0);
        r.Roda(0, 1);
        return r.Fixos;
    }

    int Chave(int a, int b) => b * _larg + (a + _off);
    (int a, int b) De(int k) => (k % _larg - _off, k / _larg);

    bool Permitida(int a, int b, int a0, int b0) => b > b0 || (b == b0 && a >= a0);

    void Roda(int a0, int b0)
    {
        Array.Clear(_visto);
        int origem = Chave(a0, b0);
        _visto[origem] = true;
        var nao = new List<int> { origem };
        Cresce(nao, 0, a0, b0);
    }

    void Cresce(List<int> naoTentadas, int tamanho, int a0, int b0)
    {
        var novas = new List<int>(16);
        while (naoTentadas.Count > 0)
        {
            int c = naoTentadas[^1];
            naoTentadas.RemoveAt(naoTentadas.Count - 1);
            _forma[tamanho] = c;
            int t = tamanho + 1;
            Fixos[t]++;
            if (t == _n)
            {
                _cada?.Invoke(_forma, _n);
                continue;
            }
            novas.Clear();
            var (a, b) = De(c);
            foreach (var (va, vb) in Celula.Vizinhos(a, b))
            {
                if (!Permitida(va, vb, a0, b0)) continue;
                int k = Chave(va, vb);
                if (_visto[k]) continue;
                _visto[k] = true;
                novas.Add(k);
            }
            var proximas = new List<int>(naoTentadas.Count + novas.Count);
            proximas.AddRange(naoTentadas);
            proximas.AddRange(novas);
            Cresce(proximas, t, a0, b0);
            foreach (int k in novas) _visto[k] = false;
        }
    }

    /// <summary>Traduz as chaves internas para (a, b).</summary>
    public static (int a, int b)[] Decodifica(int[] forma, int n, int nMax)
    {
        int off = 2 * nMax + 4, larg = 2 * off + 1;
        var r = new (int, int)[n];
        for (int i = 0; i < n; i++) r[i] = (forma[i] % larg - off, forma[i] / larg);
        return r;
    }
}

/// <summary>Geometria de um palito pelo ponto medio (a, b) em coordenadas dobradas.</summary>
public static class Celula
{
    public static bool Horizontal(int a, int b) => (b & 1) == 0;

    /// <summary>As duas pontas, em coordenadas dobradas (as duas pares).</summary>
    public static ((int, int), (int, int)) Pontas(int a, int b) =>
        Horizontal(a, b) ? ((a - 1, b), (a + 1, b)) : ((a, b - 1), (a, b + 1));

    /// <summary>Os 6 palitos que tocam este: 3 em cada ponta.</summary>
    public static IEnumerable<(int, int)> Vizinhos(int a, int b)
    {
        if (Horizontal(a, b))
        {
            yield return (a - 2, b); yield return (a - 1, b - 1); yield return (a - 1, b + 1);
            yield return (a + 2, b); yield return (a + 1, b - 1); yield return (a + 1, b + 1);
        }
        else
        {
            yield return (a, b - 2); yield return (a - 1, b - 1); yield return (a + 1, b - 1);
            yield return (a, b + 2); yield return (a - 1, b + 1); yield return (a + 1, b + 1);
        }
    }
}
