# Poliestiques

Um **poliestique** (*polystick*) é o primo de palito do poliominó: em vez de
quadradinhos colados pelo lado, são **palitos** da grade quadrada colados pela
ponta. Com 3 palitos há 5 formas livres; com 12, há **2.073.783**.

Este repositório conta todos eles até **12 palitos**, fixos, livres e de um lado,
e mede o que a contagem esconde: quantos são caminhos, quantos são laços, quantos
não têm vértice de grau 2 e quantos têm simetria. Cada número que a OEIS publica
foi conferido: são **seis sequências diferentes**.

## Como rodar

```bash
dotnet test testes/Poliestiques.Testes/Poliestiques.Testes.csproj -c Release --filter "Category!=Pesado"
dotnet test testes/Poliestiques.Testes/Poliestiques.Testes.csproj -c Release --filter "Category=Pesado"   # 11 e 12 palitos
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- contagem 12
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- caminhos 12
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- grau 12
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- lacos 12
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- simetria 12
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- juiz
```

O medidor sai com código 1 se qualquer linha não bater com a OEIS.

## Como conta

Cada palito é guardado pelo **ponto médio**, em coordenadas dobradas: o
horizontal `(x,y)-(x+1,y)` vira `(2x+1, 2y)` e o vertical vira `(2x, 2y+1)`. Assim
cada palito toca exatamente 6 outros, 3 em cada ponta.

- **Redelmeier** conta os **fixos** (a menos de translação) sem guardar nenhuma
  forma. A menor célula de uma forma pode ser horizontal ou vertical, então ele
  roda duas vezes, uma com cada origem.
- **Livres e de um lado saem por Burnside**: cada forma fixa entra com o tamanho
  do seu estabilizador (quantas das 8 simetrias do quadrado a levam nela mesma),
  dividido por 8, ou por 4 só com as rotações.
- **O juiz** cresce as formas do jeito burro: gruda um palito em toda ponta de
  toda forma, normaliza e joga num conjunto. Ele usa as pontas em coordenadas
  comuns, não o ponto médio, e alcança até 9 palitos: 155.446 fixos, 0
  divergências.

## A contagem

```
 n          fixos   A096267        livres   A019988     de um lado
 1              2   ok                 1   ok                 1
 2              6   ok                 2   ok                 2
 3             22   ok                 5   ok                 7
 4             88   ok                16   ok                25
 5            372   ok                55   ok                99
 6          1.628   ok               222   ok               416
 7          7.312   ok               950   ok             1.854
 8         33.466   ok             4.265   ok             8.411
 9        155.446   ok            19.591   ok            38.980
10        730.534   ok            91.678   ok           182.829
11      3.466.170   ok           434.005   ok           867.096
12     16.576.874   ok         2.073.783   ok         4.145.168
```

## Caminhos e laços: dois gabaritos de graça

Um poliestique sem laço e sem vértice de grau 3 ou 4 é um **caminho**. Cada
caminho de `n` palitos é percorrido por exatamente dois passeios autoevitantes,
um de cada ponta. Então os caminhos fixos têm de ser a **metade da A001411**. Um
poliestique em que todo vértice tem grau 2 é um **polígono**, e tem de bater com
a **A002931**.

```
 n     caminhos   SAW/2        ciclos   A002931
 4           50   ok             1   ok
 6          390   ok             2   ok
 8        2.958   ok             7   ok
10       22.050   ok            28   ok
11       60.146   ok             0   (impar)
12      162.466   ok           124   ok
```

Os sem vértice de grau 2 também bateram com as três da OEIS (A397893, A397891 e
A397892) de 1 a 12: com 12 palitos são 4.459 fixos, 577 livres e 1.128 de um lado.

## Os laços

Fixos pelo número de laços (`palitos − pontas + 1`):

```
 n   arvores     0            1          2       3     4
 7   95,542%     6.986        324        2
10   92,041%     672.390      56.692     1.446   6
11   90,889%     3.150.362    305.796    9.928   84
12   89,747%     14.877.317   1.634.304  64.392  860   1
```

## As simetrias

Livres pelo tamanho do grupo de simetria (1 = nenhuma, 8 = todas):

```
 n        1          2        4       8     sem simetria
 4          8          5        1       2      50,00%
 8      4.109        142       12       2      96,34%
10     90.965        694       19       0      99,22%
11    432.545      1.445       15       0      99,66%
12  2.070.468      3.253       56       6      99,84%
```

## O que isto mediu

1. **Seis sequências da OEIS conferidas até 12 palitos, sem um erro:** fixos,
   livres, os sem grau 2 (fixos, livres e de um lado) e, por dois atalhos, os
   autoevitantes e os polígonos. De um lado, que não achei publicado, são
   4.145.168 com 12.
2. **Com 12 palitos existe um único poliestique com 4 laços: a grade 2 por 2.**
   O primeiro com 2 laços aparece com 7 palitos, e o primeiro com 3 com 10. A
   fração de árvores cai devagar: 92,04% com 10 e 89,75% com 12.
3. **As 8 simetrias do quadrado só aparecem com 4, 8 e 12 palitos** (2, 2 e 6
   formas). De 1 a 12, nenhum tamanho fora dos múltiplos de 4 tem uma forma
   totalmente simétrica.
4. **Com 12 palitos, 99,84% das formas livres não têm simetria nenhuma**, e as de
   um lado são quase o dobro das livres (4.145.168 contra 2.073.783). O que falta
   para o dobro, 2.398, é o número de formas livres que coincidem com o próprio
   espelho.

## O que as medidas me corrigiram

- **Os números que eu lembrava estavam errados.** Para os livres de 11 e 12
  palitos eu tinha de cabeça 433.799 e 2.073.507, e a OEIS diz 434.005 e
  2.073.783. A contagem bateu com a OEIS, não com a minha memória. Por isso o
  `Oeis.cs` é conferido por programa contra os registros baixados.
- **Escrevi neste README, de cabeça, que 1.602 formas livres de 12 palitos
  coincidem com o espelho.** A conta `2 × 2.073.783 − 4.145.168` dá 2.398. Peguei
  antes de publicar, e o número agora está preso em teste.

## Licença

MIT.
