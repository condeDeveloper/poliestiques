using System.Diagnostics;
using Conde.Poliestiques;

if (args.Length == 0)
{
    Console.WriteLine("medidor <contagem|caminhos|grau|lacos|simetria|juiz|tudo> [nMax]");
    return 1;
}

var relogio = Stopwatch.StartNew();
int nMax = args.Length > 1 ? int.Parse(args[1]) : 11;
bool falhou = false;
switch (args[0])
{
    case "contagem": Contagem(); break;
    case "caminhos": Caminhos(); break;
    case "grau": Grau(); break;
    case "lacos": Lacos(); break;
    case "simetria": Simetria(); break;
    case "juiz": JuizIngenuo(); break;
    case "tudo": Contagem(); Caminhos(); Grau(); Lacos(); Simetria(); JuizIngenuo(); break;
    default:
        Console.WriteLine($"nao conheco '{args[0]}'");
        return 1;
}
Console.WriteLine($"({relogio.Elapsed.TotalSeconds:F1} s)");
return falhou ? 1 : 0;

string Confere(long eu, long[] oeis, int i)
{
    if (i >= oeis.Length) return "";
    if (eu != oeis[i]) falhou = true;
    return eu == oeis[i] ? "ok" : $"NAO BATE ({oeis[i]})";
}

void Contagem()
{
    Console.WriteLine(" n          fixos   A096267        livres   A019988     de um lado");
    for (int n = 1; n <= nMax; n++)
    {
        var l = Medidas.Mede(n);
        Console.WriteLine($"{n,2}  {l.Fixos,13:N0}   {Confere(l.Fixos, Oeis.Fixos, n),-7}  {l.Livres,11:N0}   {Confere(l.Livres, Oeis.Livres, n),-7}  {l.UmLado,11:N0}");
    }
}

void Caminhos()
{
    Console.WriteLine("caminhos (sem laco, nenhum vertice de grau 3 ou 4) = autoevitantes / 2 (A001411)");
    Console.WriteLine("ciclos (todo vertice de grau 2) = poligonos autoevitantes (A002931)");
    Console.WriteLine(" n     caminhos   SAW/2        ciclos   A002931");
    for (int n = 1; n <= nMax; n++)
    {
        var l = Medidas.Mede(n);
        long saw = n < Oeis.Autoevitantes.Length ? Oeis.Autoevitantes[n] / 2 : -1;
        string c1 = saw < 0 ? "" : (l.Caminhos == saw ? "ok" : $"NAO BATE ({saw})");
        if (saw >= 0 && l.Caminhos != saw) falhou = true;
        string c2 = n % 2 == 1 ? (l.Ciclos == 0 ? "ok (impar)" : "NAO BATE") : Confere(l.Ciclos, Oeis.Poligonos, n / 2);
        if (n % 2 == 1 && l.Ciclos != 0) falhou = true;
        Console.WriteLine($"{n,2}  {l.Caminhos,11:N0}   {c1,-5}  {l.Ciclos,9:N0}   {c2}");
    }
}

void Grau()
{
    Console.WriteLine("sem nenhum vertice de grau 2, contra A397893 / A397891 / A397892");
    Console.WriteLine(" n     fixos         livres        de um lado");
    for (int n = 1; n <= nMax; n++)
    {
        var l = Medidas.Mede(n);
        Console.WriteLine($"{n,2}  {l.SemGrau2Fixos,7:N0} {Confere(l.SemGrau2Fixos, Oeis.SemGrau2Fixos, n),-3}  {l.SemGrau2Livres,7:N0} {Confere(l.SemGrau2Livres, Oeis.SemGrau2Livres, n),-3}  {l.SemGrau2UmLado,7:N0} {Confere(l.SemGrau2UmLado, Oeis.SemGrau2UmLado, n),-3}");
    }
}

void Lacos()
{
    Console.WriteLine("fixos por numero de lacos (palitos - pontas + 1)");
    for (int n = 1; n <= nMax; n++)
    {
        var l = Medidas.Mede(n);
        var partes = l.PorLacos.Select((c, k) => (c, k)).Where(x => x.c > 0).Select(x => $"{x.k}: {x.c:N0}");
        Console.WriteLine($"{n,2}  arvores {100.0 * l.Arvores / l.Fixos,7:F3}%   {string.Join("   ", partes)}");
    }
}

void Simetria()
{
    Console.WriteLine("livres pelo tamanho do grupo de simetria (1 = nenhuma, 8 = todas)");
    Console.WriteLine(" n        1          2        4       8     sem simetria");
    for (int n = 1; n <= nMax; n++)
    {
        var l = Medidas.Mede(n);
        var s = l.LivresPorSimetria;
        Console.WriteLine($"{n,2}  {s[1],9:N0}  {s[2],9:N0}  {s[4],7:N0}  {s[8],6:N0}     {100.0 * s[1] / l.Livres,6:F2}%");
    }
}

void JuizIngenuo()
{
    int ate = Math.Min(nMax, 9);
    var j = Juiz.Fixos(ate);
    var r = Redelmeier.Conta(ate);
    int div = 0;
    for (int n = 1; n <= ate; n++) if (j[n] != r[n]) div++;
    if (div != 0) falhou = true;
    Console.WriteLine($"crescimento ingenuo contra Redelmeier, n = 1 a {ate}: {div} divergencias ({j[ate]:N0} fixos de {ate})");
}
