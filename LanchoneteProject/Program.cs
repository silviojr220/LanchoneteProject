using System.ComponentModel.Design;

namespace LanchoneteProject
{
    public class Cardapio
    {
        public string Nome;
        public string Descricao;
        public decimal ValorBase;



        public Cardapio(string nome, string descricao, decimal valorBase)
        {
            Nome = nome;
            Descricao = descricao;
            ValorBase = valorBase;

        }
        public Cardapio() { }
        public void SetItemCardapio(string nome, string descricao, decimal valorBase)
        {
            Nome = nome;
            Descricao = descricao;
            ValorBase = valorBase;

        }

        public void Menu()
        {
            Console.Write($"{Nome} - {ValorBase} | {Descricao}");
        }

    }

    //Ingredientes extras que aumentam o preço
    class Extras : Cardapio
    {
        decimal[] taxaExtra = { 1, 2, 3 };
    }

    //Bebibidas que tem tamanhos
    class Bebidas : Cardapio
    {

    }


}