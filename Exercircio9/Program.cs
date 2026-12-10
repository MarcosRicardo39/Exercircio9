global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
using Exercircio9.Model;
using System.Globalization;
using Exercircio9.Service;

namespace Exercircio9;

public class Program
{

    public static void Main()
    {
        Produto produto = new Produto(1,"Computador",60.00m);

        ServiceProduto serviceProduto = new();

        serviceProduto.CalcularProduto(produto);

        serviceProduto.MostrarResultado(produto);
    }




} 
