using System;

using BubbleSort.Models;

{
    Ordenar ordenar = new Ordenar();
    ordenar.AdicionarNumeros();
    ordenar.Mensagem(); 
    ordenar.InformarNumero(3);  
    ordenar.buscarNumero(ordenar.InformarNumero(3));

}