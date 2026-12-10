using Exercircio9.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exercircio9.Service
{
    public class ServiceProduto
    {

        public void CalcularProduto(Produto produto)
        {
            produto.Preco = produto.Preco * 2;

            

        }

        public void MostrarResultado(Produto produto)
        {

            Console.WriteLine($"O dobro do produto é {produto.Preco}");

        }


    }
}
