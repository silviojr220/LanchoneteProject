using LanchoneteProject;

Cardapio card = new Cardapio("Hamburger", "Descrição de Exemplo", 10.50m);

string[,] arrayInfo = {
            { "Hamburger", "Carne 180g e Queijo Cheddar" },
            { "Batata Frita", "Crocante com Sal e Páprica" },
            { "Refrigerante", "Lata 350ml gelada" },
            { "Pudim", "Sobremesa de leite condensado" },
            { "Pudim2", "Sobremesa de leite condensado" }
        };

decimal[] arrayPrecos = { 25.50m, 12.00m, 6.50m, 8.00m, 9.73m };

// 2. Criando a Lista e carregando os dados dos arrays via for
List<Cardapio> listaCardapio = new List<Cardapio>();

// Usamos GetLength(0) para saber quantas linhas existem na matriz
for (int i = 0; i < arrayInfo.GetLength(0); i++)
{
    listaCardapio.Add(new Cardapio
    {
        Nome = arrayInfo[i, 0],
        Descricao = arrayInfo[i, 1],
        ValorBase = arrayPrecos[i]
    });
}

foreach (var p in listaCardapio)
{
    Console.WriteLine($"{p.Nome,-15} | R$ {p.ValorBase,-7:F2} | {p.Descricao}");
}