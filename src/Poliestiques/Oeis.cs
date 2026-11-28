namespace Conde.Poliestiques;

/// <summary>Gabaritos da OEIS, copiados por programa dos registros (posicao 0 = n = 0, nao usada).</summary>
public static class Oeis
{
    /// <summary>A096267: poliestiques fixos com n palitos.</summary>
    public static readonly long[] Fixos = { 0, 2, 6, 22, 88, 372, 1628, 7312, 33466, 155446, 730534, 3466170, 16576874 };

    /// <summary>A019988: poliestiques livres com n palitos.</summary>
    public static readonly long[] Livres = { 0, 1, 2, 5, 16, 55, 222, 950, 4265, 19591, 91678, 434005, 2073783 };

    /// <summary>A001411: caminhos autoevitantes de n passos na grade quadrada, partindo da origem.</summary>
    public static readonly long[] Autoevitantes = { 1, 4, 12, 36, 100, 284, 780, 2172, 5916, 16268, 44100, 120292, 324932 };

    /// <summary>A002931: poligonos autoevitantes de perimetro 2n, a menos de translacao (n = 1, 2, ...).</summary>
    public static readonly long[] Poligonos = { 0, 0, 1, 2, 7, 28, 124 };

    /// <summary>A397893, A397891, A397892: fixos, livres e de um lado sem vertice de grau 2.</summary>
    public static readonly long[] SemGrau2Fixos = { 0, 2, 0, 4, 1, 18, 12, 78, 94, 428, 650, 2378, 4459 };
    public static readonly long[] SemGrau2Livres = { 0, 1, 0, 1, 1, 4, 2, 12, 16, 61, 85, 310, 577 };
    public static readonly long[] SemGrau2UmLado = { 0, 1, 0, 1, 1, 6, 3, 20, 27, 114, 164, 601, 1128 };
}
